# if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using UnityEditor.Experimental.GraphView;
using UnityEditor;
using BehaviourTreeNS;

namespace BehaviourTreeNS {
    // gere l affichage d un noeud dans l editeur( aussi en runtime)
    public class NodeView : UnityEditor.Experimental.GraphView.Node {
        public Action<NodeView> OnNodeSelected;
        public SerializedBehaviourTree serializer;
        public Node node;
        public Port input;
        public Port output;
        public NodeView NodeParent {
            get {
                if(node is RootNode)
                {
                    return null;
                }
                using (IEnumerator<Edge> iter = input.connections.GetEnumerator()) {
                    iter.MoveNext();
                    return iter.Current?.output.node as NodeView;
                }
            }
        }
        public List<NodeView> NodeChildren {
            get {
                // This is untested and may not work. Possibly output should be input.
                List<NodeView> children = new List<NodeView>();
                foreach(var edge in output.connections) {
                    NodeView child = edge.output.node as NodeView;
                    if (child != null) {
                        children.Add(child);
                    }
                }
                return children;
            }
        }
        public NodeView(SerializedBehaviourTree tree, Node node) : base(AssetDatabase.GetAssetPath(AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Editor/NodeView.uxml"))) 
        {
            this.serializer = tree;
            this.node = node;
            //check if node is of type subTree, if yes, set the title to the name of the subTree
            this.title = node.GetType().Name;
            this.viewDataKey = node.guid;

            style.left = node.position.x;
            style.top = node.position.y;

            //on affiche des ports qui depende du type de noeud
            CreateInputPorts();
            CreateOutputPorts();

            //la classe correspond au type de noeud, chaque type est associé à une classe qu on peut retrouver dans le fichier nodeView.uss
            //surtout pr modifier l apparence ne le faite pas directement dans le fichier mais dans le UI builder sinon ca va tt casser
            //et il faut faire attention à bien verifier que le lien entre le fichier uss et uxml ne soit pas rompu
            //sinon je te tappe
            SetupClasses();
 
            //lien entre le noeud coté serialisedObject et le noeud coté graphview
            UpdateProperties();
            // SetChildrenIndex();
            // SetChildrenSpecialTag();
            // SetupDataBinding();

            this.AddManipulator(new DoubleClickNode());
        }
        
        public void SetupDataBinding() 
        {
            var nodeProp = serializer.FindNode(serializer.Nodes, node);
            if (nodeProp != null) {
                this.Q<Label>("title-label").style.color = new StyleColor(Color.white);

                if(node is SubTree subTree && subTree.treeAsset != null)
                {
                    // add "SB" to the title to indicate that it is a subTree
                    this.title = "SubT " + subTree.treeAsset.name;
                }
                else
                {
                    this.title = node.GetType().Name;
                }

                Label descriptionLabel = this.Q<Label>("description");
                
                if(node.description == "")
                {
                    var autoDescriptionProp = nodeProp.FindPropertyRelative("autoDescription");
                    descriptionLabel.BindProperty(autoDescriptionProp);
                }
                else
                {
                    var descriptionProp = nodeProp.FindPropertyRelative("description");
                    descriptionLabel.BindProperty(descriptionProp);
                }

                if(node.specialTag != ""){
                    if(node.specialTag == "error")
                    {
                        this.Q<Label>("title-label").style.color = new StyleColor(Color.red);
                        return;
                    }
                    var indexProp = nodeProp.FindPropertyRelative("specialTag");
                    Label indexLabel = this.Q<Label>("index");
                    indexLabel.BindProperty(indexProp);
                    return;
                }
                if(node.index != -1){
                        var indexProp = nodeProp.FindPropertyRelative("index");
                        Label indexLabel = this.Q<Label>("index");
                        indexLabel.BindProperty(indexProp);
                }
            }
        }

        private void SetupClasses() {
            if(node is SubTree){
                AddToClassList("subTree");
            } else if (node is LeafNode) {
                AddToClassList("action");
            } else if (node is OperatorNode) {
                AddToClassList("composite");
            } else if (node is DecoratorNode) {
                AddToClassList("decorator");
            } else if (node is RootNode) {
                AddToClassList("root");
            } else if (node is CheckNode) {
                AddToClassList("neutral");
            }
        }

        private void CreateInputPorts() {
            if (node is LeafNode) {
                input = new NodePort(Direction.Input, Port.Capacity.Single);
            } else if (node is CheckNode) {
                input = new NodePort(Direction.Input, Port.Capacity.Single);
            } else if (node is OperatorNode) {
                input = new NodePort(Direction.Input, Port.Capacity.Single);
            } else if (node is DecoratorNode) {
                input = new NodePort(Direction.Input, Port.Capacity.Single);
            } else if (node is RootNode) {

            }

            if (input != null) {
                input.portName = "";
                input.style.flexDirection = FlexDirection.Column;
                inputContainer.Add(input);
            }
        }

        private void CreateOutputPorts() {
            if (node is LeafNode || node is CheckNode) {
            } else if (node is OperatorNode) {
                output = new NodePort(Direction.Output, Port.Capacity.Multi);
            } else if (node is DecoratorNode) {
                output = new NodePort(Direction.Output, Port.Capacity.Single);
            } else if (node is RootNode) {
                output = new NodePort(Direction.Output, Port.Capacity.Single);
            }

            if (output != null) {
                output.portName = "";
                output.style.flexDirection = FlexDirection.ColumnReverse;
                outputContainer.Add(output);
            }
        }

        public override void SetPosition(Rect newPos) {
            base.SetPosition(newPos);
            Vector2 position = new Vector2(newPos.xMin, newPos.yMin);
            serializer.SetNodePosition(node, position);
            // Debug.Log("Set position: " + position);
            NodeView parent = NodeParent;
            if(parent != null)
            {
                // Debug.Log("Parent: " + NodeParent.node.GetType().Name);
                parent.UpdateProperties();
            }
        }

        public override void OnSelected() {
            base.OnSelected();
            if (OnNodeSelected != null) {
                OnNodeSelected.Invoke(this);
            }
        }
        public void UpdateProperties()
        {
            SortChildren();
            SetChildrenIndex();
            SetChildrenSpecialTag();
            SetAutoDescription();
            SetupDataBinding();
        }

        public void SortChildren() {
            if (node is OperatorNode operatorNode) {
                operatorNode.children.Sort(SortByHorizontalPosition);
            }
        }
        //update l'index du child pour pouvoir l'afficher dans l'editeur
        public void SetChildrenIndex(){
            if (node is OperatorNode operatorNode) {
                for (int i = 0; i < operatorNode.children.Count; i++) {
                    operatorNode.children[i].index = i;
                }
            }
            else if(node is RootNode rootNode){
                if(rootNode.child != null){
                    rootNode.child.index = -1;
                }
                rootNode.index = -1;
            }
            else if(node is DecoratorNode decoratorNode){
                if(decoratorNode.child != null){
                    decoratorNode.child.index = -1;
                }
            }
        }
        //permet d'ajouter un tag special à un child qui appartient à un oprator avec une logique differente en fonction de l'index du child
        //totalement optionnel
        public void SetChildrenSpecialTag(){
            
            if(node is RootNode rootNode){
                if(rootNode.child != null){
                    rootNode.child.specialTag = "";
                }
            }
            else if(node is DecoratorNode decoratorNode){
                if(decoratorNode.child != null){
                    decoratorNode.child.specialTag = "";
                }
            }
            else if(node is OperatorNode operatorNode){
                for (int i = 0; i < operatorNode.children.Count; i++) {
                    operatorNode.children[i].specialTag = operatorNode.GetCustomChildName(i);
                }
                }
            }

        public void SetAutoDescription()
        {
            node.SetAutoDescription();
        }
        // l'ordre d execution des noeuds est de gauche à droite
        private int SortByHorizontalPosition(Node left, Node right) {
            return left.position.x < right.position.x ? -1 : 1;
        }
        //update des classe en runtime
        //comme les autres classe ca se modifie dans le UI builder et pas dans le fichier uss sinon l'ordi s'autodetruit
        public void UpdateState() {

            RemoveFromClassList("running");
            RemoveFromClassList("failure");
            RemoveFromClassList("success");

            if (Application.isPlaying) {
                switch (node.state) {
                    case NodeState.RUNNING:
                        if (node.isActive) 
                        {
                            AddToClassList("running");
                        }
                        else 
                        {
                            AddToClassList("failure");
                        }
                        break;
                    case NodeState.FAIL:
                        AddToClassList("failure");
                        break;
                    case NodeState.SUCCESS:
                        AddToClassList("success");
                        break;
                }
            }
        }
    }
}
# endif