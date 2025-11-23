using UnityEngine;

namespace BehaviourTreeNS {

    [System.Serializable]
    public class SubTree : LeafNode {
        
        [Tooltip("Behaviour tree asset to run as a subtree")] public BehaviourTree treeAsset;
        [HideInInspector] public BehaviourTree treeInstance;

        public override void OnInit() 
        {
            if (treeAsset) 
            {
                // Debug.Log("Instantiating subtree");
                treeInstance = treeAsset.Clone();
                // Debug.Log("Binding subtree");
                treeInstance.Bind(treeOwner);
                // Debug.Log("treeInstance node nb: " + treeInstance.nodes.Count);
                treeInstance.SetCurrentRoot(treeInstance.rootNode);
                if (treeInstance.rootNode.GetChildren().Count == 0)
                {
                    Debug.Log("Empty tree (no children assigned to the root)");
                }
                treeInstance.OnStart();
            }
            else
            {
                Debug.LogError("SubTree node has no tree asset assigned");
            }
        }
        protected override NodeState Evaluate()
        {
            // Debug.Log("Evaluating subtree of name: " + treeAsset.name);
            if (treeInstance) 
            {
                state = treeInstance.Iterate();
                // Debug.Log("Evaluated");
                return state;
            }
            Debug.LogWarning("SubTree node has no tree asset assigned");
            state = NodeState.FAIL;
            return state;
        }
    }
}