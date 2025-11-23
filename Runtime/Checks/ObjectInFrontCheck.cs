using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class ObjectInFrontCheck : CheckNode
    {
        //Returns SUCCESS if the check sees an object in the raycast according to the layerMask.
        #region Serializable
        public float range;
        public List<LayerMask> layersToCheck;

        [Header("Custom")]
        public int originIndex;
        // private Transform origin;
        #endregion

        #region Private
        private LayerMask allLayers;
        #endregion

        public override void OnStart()
        {
            // origin = GetContext().transforms[originIndex];
            foreach (LayerMask layer in layersToCheck)
            {
                allLayers += layer;
            }
            return;
        }
        protected override NodeState Evaluate()
        {
            // if (Physics2D.Raycast(origin.position, GetContext().transform.right * GetContext().facingRight, range, allLayers))
            // {
            //     state = NodeState.SUCCESS;
            //     return state;
            // }
            state = NodeState.FAIL;
            return state;
        }
        public override void OnDrawGizmos()
        {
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
            //     Gizmos.DrawRay(origin.position, GetContext().transform.right * range * GetContext().facingRight);
            // }
            base.OnDrawGizmos();
        }
    }
}
