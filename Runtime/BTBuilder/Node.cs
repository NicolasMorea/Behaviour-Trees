using System.Collections;
using System.Collections.Generic;
using Entity.Enemy;
using UnityEngine;
using Utilities;

namespace BehaviourTreeNS
{
    public enum NodeState
    {
        RUNNING, //Action is currently underway
        //INACTIVE, //Action is not happening at the moment
        SUCCESS, //Action has completed or check is true
        FAIL, //Action has failed or check is false
    }
    // public enum NodeType
    // {
    //     Leaf, //Leaf : no child. RUNNING unless SUCCESS or FAIL of behaviour
    //     Check, //Check : no child. SUCCESS or FAIL
    //     Decorator, //Decorator : 1 child. Modifies behaviour of child (ex : NOT GATE)
    //     Composite, //Composite : Multiple children. Children are executed one by one before returning FAIL or SUCCESS
    //     ParallelComposite, //ParallelComposite : Multiple children. All children are executed before returning SUCCESS, FAIL or RUNNING
    //     Loop, //Loop : condition + action as a repeat node; temporarily changes root of system in order to only execute in tree
    //     Unknown //Default
    // }
    [System.Serializable]
    public abstract class Node
    {
        #region Variables
        protected BehaviourTreeHandler treeOwner;
        // protected ContextBase context;
        //Describes the state we are looking at   
        [HideInInspector] public NodeState state = NodeState.FAIL;
        //Describes the architecture of the surrounding nodes
        [HideInInspector] public Node parent;
        //[HideInInspector] public RootNode rootNode;
        //public List<Node> children = new List<Node>();
        //Tags node according to its behaviour
        //public NodeType nodeType;
        //Allows to pre-order nodes on build
        [HideInInspector] public int index = -1;
        [HideInInspector] public string specialTag;
        //Allows to build node dictionary
        [HideInInspector] public bool visited = false;
        [HideInInspector] public bool isActive = false;
        private bool wasActive = false;
        [HideInInspector] public string guid = System.Guid.NewGuid().ToString();
        [HideInInspector] public Vector2 position;
        [TextArea] public string description;
        public virtual string nodeDescription { get ; private set;}
        [HideInInspector] [TextArea] public string autoDescription;
        public bool drawGizmos = false;
        public bool debugNode = false;
        #endregion
        public Node()
        {
            parent = null;
        }
        public void SetTreeOwner(BehaviourTreeHandler _treeOwner) => treeOwner = _treeOwner;

        //handles entry and exit of nodes
        public NodeState Visit()
        {
            if (!isActive && !wasActive)
            {
                isActive = true;
                //we check the node, if we should not enter isActive is set to false in OnCheck
                OnCheck();

                //if node is not active, it is not running and we don t enter node
                if(isActive)
                {
                    OnEntry();
                }
            }
            state = Evaluate();

            if (isActive && state != NodeState.RUNNING)
            {
                if (state == NodeState.SUCCESS)
                {
                    OnExitSuccess();
                }
                else if (state == NodeState.FAIL)
                {
                    OnExitFail();
                }
                else
                {
                    OnExitOverride();
                }
                isActive = false;
            }
            else if(!isActive && wasActive)
            {
                Debug.Log("Node was active but is not anymore so exit");
                OnExitOverride();
            }
            wasActive = isActive;
            //check if should enter
            // else
            // {
            //     if (state == NodeState.RUNNING)
            //     {
            //         OnEntry();
            //         isActive = true;
            //     }
            // }
            return state;
        }

        //Called on every iteration
        protected virtual NodeState Evaluate() => NodeState.FAIL;
        public virtual List<Node> GetChildren() => new List<Node>();

        protected EnemyHandler GetContext()
        {
            return treeOwner.GetContext();
        }

        //Allows nodes to be connected to their parent
        private void Link(Node _node)
        {
            _node.parent = this;
        }
        public void Abort()
        {
            // if (isActive)
            // {
            // }
            OnExitOverride();
            BehaviourTree.Traverse(this, (node) =>
            {
                // if (node.isActive)
                // {
                //     node.isActive = false;
                //     node.state = NodeState.FAIL;
                // }
                node.OnExitOverride();
            });
        }
        //Called in Editor
        public virtual void OnInit() {
            // Nothing to do here
        }
        // Called when starting the gameObject
        public virtual void OnStart() { }
        // Called when entering the node
        protected virtual void OnCheck() { }
        // Called at the end of the behaviour if aborted or overridden
        protected virtual void OnEntry() { }
        protected virtual void OnExitOverride()
        {
            isActive = false;
            wasActive = false;
            state = NodeState.FAIL;
        }
        // Called at the end of the behaviour if Success 
        protected virtual void OnExitSuccess() 
        {
            isActive = false;
            wasActive = false;
            // state = NodeState.SUCCESS;
        }
        // Called at the behaviour if Fail
        protected virtual void OnExitFail()
        {
            isActive = false;
            wasActive = false;
            state = NodeState.FAIL;
        }

        public virtual void SetAutoDescription()
        {
            autoDescription = null;
        }
        public virtual void OnDrawGizmos() { }
    }
}

