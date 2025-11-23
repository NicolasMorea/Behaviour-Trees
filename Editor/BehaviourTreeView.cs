# if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.Experimental.GraphView;
using System;
using System.Linq;
using System.Reflection;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using BehaviourTreeNS;

namespace BehaviourTreeNS {
    // [UxmlElement]
    public class BehaviourTreeView : GraphView {
        // graphview est pas dans unity de base donc on rajoute un factory pour pouvoir le faire apparaitre dans le menu (puis le rajouter à la fenetre via le UXML)
        //cf UI Builder
        [Obsolete]
        public new class UxmlFactory : UxmlFactory<BehaviourTreeView, GraphView.UxmlTraits> { }

        //les truc a faire quand on selectionne un noeud, notemment l'update de l'inspector
        public Action<NodeView> OnNodeSelected;

        protected override bool canCopySelection => true;

        // protected override bool canCutSelection => false;

        protected override bool canPaste => true;

        protected override bool canDuplicateSelection => true;

        protected override bool canDeleteSelection => true;
        bool dontUpdateModel = false;

        //l'abre sous forme serialisée
        SerializedBehaviourTree serializer;

        [Serializable]
        class CopyPasteData {
            public List<string> nodeGuids = new List<string>();

            public void AddGraphElements(IEnumerable<GraphElement> elementsToCopy) {
                foreach (var element in elementsToCopy) {
                    NodeView nodeView = element as NodeView;
                    if (nodeView != null && nodeView.node is not RootNode) {
                        nodeGuids.Add(nodeView.node.guid);
                    }
                }
            }
        }

        class EdgeToCreate {
            public NodeView parent;
            public NodeView child;
        };

        public BehaviourTreeView()
        {
            //les grilles c est cool
            Insert(0, new GridBackground());

            //ce qui permet de bouger sur la grille
            this.AddManipulator(new ContentZoomer());
            this.AddManipulator(new ContentDragger());
            // this.AddManipulator(new HierarchySelector());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            serializeGraphElements = (items) => {
                CopyPasteData copyPasteData = new CopyPasteData();
                copyPasteData.AddGraphElements(items);
                string data = JsonUtility.ToJson(copyPasteData);
                return data;
            };

            unserializeAndPaste = (operationName, data) => {
                serializer.BeginBatch();

                ClearSelection();

                CopyPasteData copyPasteData = JsonUtility.FromJson<CopyPasteData>(data);
                Dictionary<string, string> oldToNewMapping = new Dictionary<string, string>();

                // Gather all nodes to copy
                List<NodeView> nodesToCopy = new List<NodeView>();
                foreach (var nodeGuid in copyPasteData.nodeGuids) {
                    NodeView nodeView = FindNodeView(nodeGuid);
                    nodesToCopy.Add(nodeView);
                }

                // Gather all edges to create
                List<EdgeToCreate> edgesToCreate = new List<EdgeToCreate>();
                foreach (var nodeGuid in copyPasteData.nodeGuids) {
                    NodeView nodeView = FindNodeView(nodeGuid);
                    var nodesParent = nodeView.NodeParent;
                    if (nodesToCopy.Contains(nodesParent)) {
                        EdgeToCreate newEdge = new EdgeToCreate();
                        newEdge.parent = nodesParent;
                        newEdge.child = nodeView;
                        edgesToCreate.Add(newEdge);
                    }
                }

                // Copy all nodes
                foreach (var nodeView in nodesToCopy)
                {
                    Node newNode = serializer.CopyNode(nodeView.node, nodeView.node.position + Vector2.one * 50);
                    

                    NodeView newNodeView = CreateNodeView(newNode);
                    AddToSelection(newNodeView);

                    // Map old to new guids so edges can be cloned.
                    oldToNewMapping[nodeView.node.guid] = newNode.guid;
                }

                // Copy all edges
                foreach(var edge in edgesToCreate) {
                    NodeView oldParent = edge.parent;
                    NodeView oldChild = edge.child;

                    // These should already have been created.
                    NodeView newParent = FindNodeView(oldToNewMapping[oldParent.node.guid]);
                    NodeView newChild = FindNodeView(oldToNewMapping[oldChild.node.guid]);

                    serializer.AddChild(newParent.node, newChild.node);
                    AddChild(newParent, newChild);
                }
                serializer.Save();

                serializer.EndBatch();
            };

            canPasteSerializedData = (data) => {
                return true;
            };
            //pour avoir une grille encore plus cool
            var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Editor/BehaviourTreeEditorWindow.uss");
            styleSheets.Add(styleSheet);

            viewTransformChanged += OnViewTransformChanged;
        }

        //update de la vue quand on bouge sur la grille
        void OnViewTransformChanged(GraphView graphView) {
            // Vector3 position = contentViewContainer.transform.position;
            // Vector3 scale = contentViewContainer.transform.scale;
            // serializer.SetViewTransform(position, scale);
        }

        public NodeView FindNodeView(Node node) {
            return GetNodeByGuid(node.guid) as NodeView;
        }

        public NodeView FindNodeView(string guid) {
            return GetNodeByGuid(guid) as NodeView;
        }

        public void ClearView() {
            graphViewChanged -= OnGraphViewChanged;
            DeleteElements(graphElements.ToList());
            graphViewChanged += OnGraphViewChanged;
        }
        //voila la fonction importante qui affiche l'abre
        public void PopulateView(SerializedBehaviourTree tree) {
            if (tree.tree == null) {
                Debug.Log("probleme dans l import de l'abre, Tree is null");
            }
            //Debug.Log("PopulatingView");
            serializer = tree;
            
            ClearView();
            if(tree.tree.rootNode == null){
                Debug.Log("probleme dans l import de l'abre, rootNode is null");
            }
            Debug.Assert(serializer.tree.rootNode != null);

            // Creates node view
            serializer.tree.nodes.ForEach(n => CreateNodeView(n));

            // Create edges
            serializer.tree.nodes.ForEach(n => {
                var children = BehaviourTree.GetChildren(n);
                children.ForEach(c => {
                    NodeView parentView = FindNodeView(n);
                    NodeView childView = FindNodeView(c);
                    Debug.Assert(parentView != null, "Invalid parent after deserialising");
                    Debug.Assert(childView != null, $"Null child view after deserialising parent{parentView.node.GetType().Name}");

                    Edge edge = parentView.output.ConnectTo(childView.input);
                    AddElement(edge);
                });
            });

            // Set view
            // contentViewContainer.transform.position = serializer.tree.viewPosition;
            // contentViewContainer.transform.scale = serializer.tree.viewScale;
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter) {
            return ports.ToList().Where(endPort =>
            endPort.direction != startPort.direction &&
            endPort.node != startPort.node).ToList();
        }
        public void UpdateGraphNodes()
        {
            nodes.ForEach((n) => {
                //Debug.Log("Sorting");
                NodeView view = n as NodeView;
                view.UpdateProperties();
                // view.SortChildren();
                // view.SetChildrenIndex();
                // view.SetChildrenSpecialTag();
            });

            nodes.ForEach((n) => {
                NodeView view = n as NodeView;
                view.SetupDataBinding();
            });
        }
        private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange) {
            //Debug.Log("GraphViewChanged");

            if (dontUpdateModel) {
                return graphViewChange;
            }
            List<GraphElement> blockedDeletes = new List<GraphElement>();
            if (graphViewChange.elementsToRemove != null) {
                graphViewChange.elementsToRemove.ForEach(elem => {
                    NodeView nodeView = elem as NodeView;
                    if (nodeView != null) {
                        if (nodeView.node is not RootNode) {
                            OnNodeSelected(null);
                            serializer.DeleteNode(nodeView.node);
                        } else {
                            blockedDeletes.Add(elem);
                        }
                    }

                    Edge edge = elem as Edge;
                    if (edge != null) {
                        NodeView parentView = edge.output.node as NodeView;
                        NodeView childView = edge.input.node as NodeView;
                        serializer.RemoveChild(parentView.node, childView.node);
                    }
                });
            }

            if (graphViewChange.edgesToCreate != null) {
                graphViewChange.edgesToCreate.ForEach(edge => {
                    NodeView parentView = edge.output.node as NodeView;
                    NodeView childView = edge.input.node as NodeView;
                    //Debug.Log("Adding child");
                    serializer.AddChild(parentView.node, childView.node);
                });
            }

            UpdateGraphNodes();

            foreach(var elem in blockedDeletes) {
                graphViewChange.elementsToRemove.Remove(elem);  
            }

            return graphViewChange;
        }

        //permet de creer des nodes a partir de leur type
        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt) {
            CreateNodeWindow.Show(evt.mousePosition, null);
            // Vector2 nodePosition = this.ChangeCoordinatesTo(contentViewContainer, evt.localMousePosition);
            // {
            //     var types = TypeCache.GetTypesDerivedFrom<LeafNode>();
            //     foreach (var type in types) {
            //         evt.menu.AppendAction($"[Leaf]/{type.Name}", (a) => CreateNode(type, nodePosition, null));
            //     }
            // }
            // {
            //     var types = TypeCache.GetTypesDerivedFrom<CheckNode>();
            //     foreach (var type in types) {
            //         evt.menu.AppendAction($"[Check]/{type.Name}", (a) => CreateNode(type, nodePosition,null));
            //     }
            // }

            // {
            //     var types = TypeCache.GetTypesDerivedFrom<OperatorNode>();
            //     foreach (var type in types) {
            //         evt.menu.AppendAction($"[Operator]/{type.Name}", (a) => CreateNode(type, nodePosition,null));
            //     }
            // }

            // {
            //     var types = TypeCache.GetTypesDerivedFrom<DecoratorNode>();
            //     foreach (var type in types) {
            //         evt.menu.AppendAction($"[Decorator]/{type.Name}", (a) => CreateNode(type, nodePosition,null));
            //     }
            // }
        }

        void SelectFolder(string path) {

            if (path[path.Length - 1] == '/')
                path = path.Substring(0, path.Length - 1);

            // Load object
            UnityEngine.Object obj = AssetDatabase.LoadAssetAtPath(path, typeof(UnityEngine.Object));

            // Select the object in the project folder
            Selection.activeObject = obj;

            // Also flash the folder yellow to highlight it
            EditorGUIUtility.PingObject(obj);
        }

        public NodeView CreateNode(System.Type type, Vector2 position, NodeView parentView) {
            // creer la node dans le scriptable object
            serializer.BeginBatch();

            // Update model
            Node node = serializer.CreateNode(type, position);
            if (parentView != null) {
                serializer.AddChild(parentView.node, node);
            }

            // Update View
            NodeView nodeView = CreateNodeView(node);
            if (parentView != null) {
                AddChild(parentView, nodeView);
            }

            serializer.EndBatch();

            return nodeView;
        }

        public NodeView CreateNodeWithChild(System.Type type, Vector2 position, NodeView childView) {
            serializer.BeginBatch();

            // Update Model
            Node node = serializer.CreateNode(type, position);

            // Delete the childs previous parent
            foreach(var connection in childView.input.connections) {
                var childParent = connection.output.node as NodeView;
                serializer.RemoveChild(childParent.node, childView.node);
            }
            // Add as child of new node.
            serializer.AddChild(node, childView.node);

            // Update View
            NodeView nodeView = CreateNodeView(node);
            if (nodeView != null) {
                AddChild(nodeView, childView);
            }

            serializer.EndBatch();
            return nodeView;
        }

        public NodeView CreateNodeView(Node node) {
            NodeView nodeView = new NodeView(serializer, node);
            // update de l inspecteur
            nodeView.OnNodeSelected = OnNodeSelected;
            //fonction intrinseque au l'UI
            AddElement(nodeView);
            return nodeView;
        }

        // NodeView CreateNodeView(Node node) {
        //     NodeView nodeView = new NodeView(node, BehaviourTreeEditorWindow.Instance.nodeXml);
        //     AddElement(nodeView);
        //     nodeView.OnNodeSelected = OnNodeSelected;
        //     return nodeView;
        // }

        public void AddChild(NodeView parentView, NodeView childView) {
            
            // Delete Previous output connections
            if (parentView.output.capacity == Port.Capacity.Single) {
                RemoveElements(parentView.output.connections);
            }

            // Delete previous child's parent
            RemoveElements(childView.input.connections);

            CreateEdgeView(parentView, childView);
        }

        void CreateEdgeView(NodeView parentView, NodeView childView) {
            Edge edge = parentView.output.ConnectTo(childView.input);
            AddElement(edge);
        }

        public void RemoveElements(IEnumerable<GraphElement> elementsToRemove) {
            dontUpdateModel = true;
            DeleteElements(elementsToRemove); // Just need to delete the ui elements without causing a graphChangedEvent here.
            dontUpdateModel = false;
        }

        public void UpdateNodeStates() {
            nodes.ForEach(n => {
                NodeView view = n as NodeView;
                view.UpdateState();
            });
        }
        public void SelectNode(NodeView nodeView) {
            ClearSelection();
            if (nodeView != null) {
                AddToSelection(nodeView);
            }
        }
    }
}
# endif