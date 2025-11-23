using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    public class CircularObjectCheck : CheckNode
    {
        //Returns SUCCESS if the circle touches the layers
        #region Serializable
        public List<LayerMask> layersToCheck;
        public float rangeRadius;
        [SerializeField] private int originIndex;
        [Header("Custom")]
        // private Transform origin;
        #endregion

        #region Private
        private LayerMask allLayers;
        #endregion
        public override void OnStart()
        {
            // origin = GetContext().transforms[originIndex];
            foreach(LayerMask layer in layersToCheck)
            {
                allLayers+=layer;
            }
            return;
        }
        protected override NodeState Evaluate()
        {
            // if(Physics2D.OverlapCircle(origin.position, rangeRadius, allLayers))
            // {
            //     state = NodeState.SUCCESS;
            //     return state;
            // }
            state = NodeState.FAIL; //Ex : enemy is not grounded
            return state;
        }
        public override void OnDrawGizmos()
        {
            base.OnDrawGizmos();
            // if (origin != null)
            // {
            //     if (state == NodeState.SUCCESS)
            //     {
            //         Gizmos.color = Color.green;
            //     }
            //     else
            //     {
            //         Gizmos.color = Color.red;
            //     }
            //     Gizmos.DrawWireSphere(origin.position, rangeRadius);
            // }
        }
    }
}
