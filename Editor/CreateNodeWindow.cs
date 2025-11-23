# if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.Experimental.GraphView;

namespace BehaviourTreeNS {

    public class CreateNodeWindow : ScriptableObject, ISearchWindowProvider {

        Texture2D icon;
        BehaviourTreeView treeView;
        NodeView source;
        bool isSourceParent;

        public void Initialise(BehaviourTreeView treeView, NodeView source, bool isSourceParent) {
            this.treeView = treeView;
            this.source = source;
            this.isSourceParent = isSourceParent;

            icon = new Texture2D(1, 1);
            icon.SetPixel(0, 0, new Color(0, 0, 0, 0));
            icon.Apply();
        }

        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context) {

            var tree = new List<SearchTreeEntry>
            {
                new SearchTreeGroupEntry(new GUIContent("Create Node"), 0),
            };

            // Action nodes can only be added as children

            // Condition nodes can only be added as children
            // if (isSourceParent || source == null) 
            // {
            //     tree.Add(new SearchTreeGroupEntry(new GUIContent("Decorators")) { level = 1 });
            //     var types = TypeCache.GetTypesDerivedFrom<DecoratorNode>();
            //     foreach (var type in types) {
            //         System.Action invoke = () => CreateNode(type, context);
            //         tree.Add(new SearchTreeEntry(new GUIContent($"{type.Name}")) { level = 2, userData = invoke });
            //     }
            // }
                
            {
                tree.Add(new SearchTreeGroupEntry(new GUIContent("Operator")) { level = 1 });
                {
                    var types = TypeCache.GetTypesDerivedFrom<OperatorNode>();
                    foreach (var type in types) {
                        System.Action invoke = () => CreateNode(type, context);
                        tree.Add(new SearchTreeEntry(new GUIContent($"{type.Name}")) { level = 2, userData = invoke });
                    }
                }
            }

            {
                tree.Add(new SearchTreeGroupEntry(new GUIContent("Decorators")) { level = 1 });
                {
                    var types = TypeCache.GetTypesDerivedFrom<DecoratorNode>();
                    foreach (var type in types) {
                        System.Action invoke = () => CreateNode(type, context);
                        tree.Add(new SearchTreeEntry(new GUIContent($"{type.Name}")) {level = 2, userData = invoke});
                    }
                }
            }

            if (isSourceParent || source == null)
            {
                tree.Add(new SearchTreeGroupEntry(new GUIContent("Check")) { level = 1 });
                var types = TypeCache.GetTypesDerivedFrom<CheckNode>();
                foreach (var type in types) {
                    System.Action invoke = () => CreateNode(type, context);
                    tree.Add(new SearchTreeEntry(new GUIContent($"{type.Name}")) {level = 2,userData = invoke });
                }
            }

            if (isSourceParent || source == null)
            {
                tree.Add(new SearchTreeGroupEntry(new GUIContent("Leaf")) { level = 1 });
                var types = TypeCache.GetTypesDerivedFrom<LeafNode>();
                foreach (var type in types) {
                    System.Action invoke = () => CreateNode(type, context);
                    tree.Add(new SearchTreeEntry(new GUIContent($"{type.Name}")) {level = 2,userData = invoke });
                    // Ignore condition types
                    // if (!type.IsSubclassOf(typeof(DecoratorNode))) {
                        
                    // }
                }
            }
            return tree;
        }

        public bool OnSelectEntry(SearchTreeEntry searchTreeEntry, SearchWindowContext context) 
        {
            System.Action invoke = (System.Action)searchTreeEntry.userData;
            invoke();
            return true;
        }

        public void CreateNode(System.Type type, SearchWindowContext context) {
            BehaviourTreeEditorWindow editorWindow = BehaviourTreeEditorWindow.Instance;
            
            var windowMousePosition = editorWindow.rootVisualElement.ChangeCoordinatesTo(editorWindow.rootVisualElement.parent, context.screenMousePosition - editorWindow.position.position);
            var graphMousePosition = editorWindow.treeView.contentViewContainer.WorldToLocal(windowMousePosition);
            var nodeOffset = new Vector2(-75, -20);
            var nodePosition = graphMousePosition + nodeOffset;

            // #TODO: Unify this with CreatePendingScriptNode
            NodeView createdNode;
            if (source != null) {
                if (isSourceParent) {
                    createdNode = treeView.CreateNode(type, nodePosition, source);
                } else {
                    createdNode = treeView.CreateNodeWithChild(type, nodePosition, source);
                }
            } else {
                createdNode = treeView.CreateNode(type, nodePosition, null);
            }

            treeView.SelectNode(createdNode);
        }

        public static void Show(Vector2 mousePosition, NodeView source, bool isSourceParent = false) {
            Vector2 screenPoint = GUIUtility.GUIToScreenPoint(mousePosition);
            CreateNodeWindow searchWindowProvider = ScriptableObject.CreateInstance<CreateNodeWindow>();
            searchWindowProvider.Initialise(BehaviourTreeEditorWindow.Instance.treeView, source, isSourceParent);
            SearchWindowContext windowContext = new SearchWindowContext(screenPoint, 240, 320);
            SearchWindow.Open(windowContext, searchWindowProvider);
        }
    }
}

#endif