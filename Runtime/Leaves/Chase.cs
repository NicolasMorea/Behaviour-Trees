using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Chase : LeafNode
    {   
        public Transform mainTransform;
        public Animator animator;
        public Transform targetTransform;
        public NavMeshAgent agent;

        private float targetDetectionThreshold = 20f;
        private float targetContactThreshold = 0.01f;
        protected override NodeState Evaluate()
        {
            Vector3 distanceToTarget = targetTransform.position - mainTransform.position;
            if(distanceToTarget.magnitude > targetContactThreshold)
            {
                //agent.isStopped = false;
                //agent.SetDestination(targetTransform.position);
                state = NodeState.RUNNING;
                return state;
            }
            if(distanceToTarget.magnitude > targetDetectionThreshold)
            {
                //agent.isStopped = true;
                Debug.Log("Chase Failed");
                state = NodeState.FAIL;
                return state;
            }
            else
            {
                //agent.isStopped = true;
                Debug.Log("Chase Complete");
                state = NodeState.SUCCESS;
                return state;
            }
        }
    }
}