using System.Collections;
using System.Collections.Generic;
using Entity.Player;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Walk : LeafNode
    {
        [SerializeField] private int targetIndex;
        private Transform target;
        #region Public variables
        [SerializeField] private float walkSpeed;
        [SerializeField] private bool stopsOnSuccess = true;
        [SerializeField] private bool followPlayer;
        #endregion
        #region General variables
        private Rigidbody2D RB;
        [SerializeField]
        private float StopTreshold = 0.05f;
        #endregion
        public override void OnStart()
        {
            RB = GetContext().RB;
        }
        protected override NodeState Evaluate()
        {
            Vector2 rightDir = treeOwner.transform.right;
            if(followPlayer)
            {
                target = IM.player.transform;
            }
            else
            {
                // target = GetContext().transforms[targetIndex];
            }
            Vector2 nextDir = (Vector2)(target.position - treeOwner.transform.position);
            // we check the remaining distance on to the horizontal direction
            if(Mathf.Abs(Vector2.Dot(nextDir,rightDir)) < StopTreshold)
            {
                return NodeState.SUCCESS;
            }
            else
            {
                //we keep the vertical velocity and add the walk velocity in the horizontal direction
                treeOwner.HorizontalVelocity = Mathf.Sign(Vector2.Dot(nextDir,rightDir)) * walkSpeed;
                return NodeState.RUNNING;
            }
        }
        protected override void OnExitSuccess()
        {
            if(stopsOnSuccess){
                RB.linearVelocity = Vector2.zero;
            }
            base.OnExitSuccess();
        }
        public override void OnDrawGizmos() {
            base.OnDrawGizmos();
            if(target != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(treeOwner.transform.position, target.position);
            }
        }
    }
}
