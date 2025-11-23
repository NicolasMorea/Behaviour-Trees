using Entity.Enemy.Pathfinding;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class PathFind : LeafNode
    {
        // private PathfinderHandler pathfinderHandler;
        public override void OnStart()
        {
            // pathfinderHandler = GetContext().pathfinderHandler.Value;
            // if (pathfinderHandler == null)
            // {
            //     Debug.LogError("BT " + treeOwner.gameObject.name + " context has a pathfind node but no pathfinder handler");
            // }
        }
        protected override void OnCheck()
        {
            base.OnCheck();
        }
        protected override void OnEntry()
        {
            // pathfinderHandler.tryFindPath = true;
            base.OnEntry();
        }
        protected override NodeState Evaluate()
        {
            state = NodeState.RUNNING;
            return state;
        }
        protected override void OnExitOverride()
        {
            // pathfinderHandler.tryFindPath = false;
            base.OnExitOverride();
        }
    }
}