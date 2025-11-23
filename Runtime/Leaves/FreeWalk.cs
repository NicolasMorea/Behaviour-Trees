using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class FreeWalk : LeafNode
    {
        #region Public variables
        public float walkSpeed;
        #endregion
        #region General variables
        private Rigidbody2D RB;
        #endregion
        public override void OnStart()
        {
            RB = GetContext().RB;
        }
        protected override NodeState Evaluate()
        {
            treeOwner.HorizontalVelocity = walkSpeed*GetContext().facingRight;
            state = NodeState.RUNNING;
            return state;
        }
        protected override void OnCheck()
        {
            RB.linearVelocity = Vector2.zero;
            base.OnCheck();
        }
    }
}
