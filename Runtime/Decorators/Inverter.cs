using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Inverter : OperatorNode
    {
        protected override NodeState Evaluate()
        {
            foreach(Node _child in children)
            {
                switch(_child.Visit())
                {
                    case NodeState.FAIL:
                        return NodeState.SUCCESS;
                    case NodeState.SUCCESS:
                        return NodeState.FAIL;
                    default:
                        return NodeState.RUNNING;
                }
            }
            return NodeState.FAIL;
        }
    }
}