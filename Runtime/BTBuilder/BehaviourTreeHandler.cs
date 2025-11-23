using UnityEngine;
using Entity.Enemy;

namespace BehaviourTreeNS
{

    public class BehaviourTreeHandler : MonoBehaviour
    {
        // [SerializeField] private BehaviourTree treeObject; // scriptable object
        public BehaviourTree tree; // instance if the tree in runtime
        [SerializeField] private EnemyHandler context;
        // public Blackboard blackboard;
        #region  Physics 
        private Vector2 newVelocity = Vector2.zero;
        private bool UpdateHVelocity = false;
        private bool UpdateVVelocity = false;
        // public Action AnimFinished;
        // [HideInInspector] public int[] phasesIndexes = new int[10];
        // [HideInInspector] public bool animFinished = false;
        #endregion

        void Awake()
        {
            tree = tree.Clone();
            tree.Bind(this);
        }
        // Start is called before the first frame update
        void Start()
        {
            if (tree.rootNode == null)
            {
                Debug.Log("Empty tree (no root assigned)");
            }
            //treeDict = GetPreorderedTreeFromRoot(tree.rootNode);
            tree.SetCurrentRoot(tree.rootNode);
            if (tree.rootNode.GetChildren().Count == 0)
            {
                Debug.Log("Empty tree (no children assigned to the root)");
            }
            tree.OnStart();
        }

        // Update is called once per frame
        void Update()
        {
            // if (tree && context.isTreeActive)
            // {
            //     tree.Iterate();
            // }
        }
        void FixedUpdate()
        {
            if (UpdateHVelocity)
            {
                context.HorizontalVelocity = newVelocity.x;
                UpdateHVelocity = false;
            }
            if (UpdateVVelocity)
            {
                context.VerticalVelocity = newVelocity.y;
                UpdateVVelocity = false;
            }
        }
        [HideInInspector]
        public float HorizontalVelocity
        {
            get
            {
                return context.HorizontalVelocity;
            }
            set
            {
                newVelocity.x = value;
                UpdateHVelocity = true;
            }
        }
        [HideInInspector]
        public float VerticalVelocity
        {
            get
            {
                return context.VerticalVelocity;
            }
            set
            {
                newVelocity.y = value;
                UpdateVVelocity = true;
            }
        }

        // public void AnimFinishTrigger()
        // {
        //     StartCoroutine(AnimFinished());
        // }

        // private void AnimationFinish()
        // {
        // AnimFinished?.Invoke();
        // animFinished = true;
        // yield return new WaitForSeconds(0.2f);
        // animFinished = false;
        // }


        /*public Dictionary<Node, List<Node>> GetPreorderedTreeFromRoot(RootNode _root)
        {
            if (_root.GetChildren().Count == 0)
            {
                Debug.Log("Failure : root has no children");
                return null;
            }
            Dictionary<Node, List<Node>> _tree = new Dictionary<Node, List<Node>>();
            Stack<Node> _stack = new Stack<Node>();
            _stack.Push(_root);
            while (_stack.Count != 0)
            {
                Node _current = _stack.Pop();
                _current.visited = true;
                //_current.rootNode = _root;
                // _current.treeBuild = _treeStructure;
                //_current.treeOwner = _treeOwner;
                // _current.animator = _animator;
                // _current.RB = _RB;
                List<Node> _currentChildren = _current.GetChildren();
                _tree.Add(_current, _currentChildren);
                if (_currentChildren.Count != 0)
                {
                    foreach (Node _child in _currentChildren)
                    {
                        if (!_child.visited)
                        {
                            _stack.Push(_child);
                        }
                    }
                }
            }
            return _tree;
        }*/

        public EnemyHandler GetContext()
        {
            return context;
        }
        // public List<T> GetSubTypes<T>() where T : class
        // {
        //     return tree.GetNodesOfType<T>();
        // }
        #region Events
        // public void ProcessHit()
        // {
        //     Debug.Log("Process Hit");


        // }
        // public void ProcessStun()
        // {
        //     Debug.Log("Process Stun");
        //     context.SetPhase(tree.rootNode.stunPhaserNodeIndex, tree.rootNode.stunPhaseIndex);
        // }
        // public void ProcessDeath()
        // {
        //     Debug.Log("Process Death");
        //     context.SetPhase(tree.rootNode.deathPhaserIndex, tree.rootNode.deathPhaseIndex);
        // }

        #endregion

        #region Gizmos

        private void OnDrawGizmosSelected()
        {
            if (!tree)
            {
                return;
            }

            BehaviourTree.Traverse(tree.rootNode, (n) =>
            {
                if (n.drawGizmos)
                {
                    n.OnDrawGizmos();
                }
            });

        }
        #endregion
    }
}