using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class RandomState : LeafNode
    {
        [Range(0, 1)] public float probabilitySuccess;
        private float sum;
        protected override NodeState Evaluate()
        {
            float rd = Random.Range(0f, 1f);
            if(rd < probabilitySuccess)
            {
                state = NodeState.SUCCESS;
                return state;
            }
            state = NodeState.FAIL;
            return state;
        }
    }
}