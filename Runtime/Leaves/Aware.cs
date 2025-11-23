using UnityEngine;
using Og.SmartFields;

namespace BehaviourTreeNS 
{
    [System.Serializable]
    public class Aware : LeafNode
    {
        // private readonly Animator animator;
        // private readonly Rigidbody2D RB;
        public Optional<float> Test;
        public Aware()
        {
            //TODO : aware logic
        }
        protected override NodeState Evaluate()
        {
            // animator.SetFloat("XVelocity",Mathf.Abs(RB.velocity.x));
            return NodeState.RUNNING;
        }
        protected override void OnEntry()
        {
            Debug.Log("Aware");
            // animator.SetBool("Aware", true);
            base.OnEntry();
        }
        protected override void OnExitOverride()
        {
            Debug.Log("no more Aware");
            // animator.SetBool("Aware", false);
            base.OnExitOverride();
        }
    }
}
