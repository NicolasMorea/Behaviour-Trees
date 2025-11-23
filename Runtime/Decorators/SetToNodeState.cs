using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class SetToNodeState : DecoratorNode
    {
        public NodeState forcedState;
        protected override NodeState Evaluate()
        {
            child.Visit();
            return forcedState;
        }
    }
}