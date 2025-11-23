using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Sequencer : OperatorNode
    {
        //Sequence operator
        protected override NodeState Evaluate()
        {
            bool anyChildIsRunning = false;
            foreach (Node _child in children)
            {
                switch (_child.Visit())
                {
                    case NodeState.FAIL:
                        state = NodeState.FAIL;
                        return state;
                    case NodeState.SUCCESS:
                        continue;
                    case NodeState.RUNNING:
                        anyChildIsRunning = true;
                        continue;
                    default:
                        state = NodeState.SUCCESS;
                        return state;
                }
            }
            state = anyChildIsRunning ? NodeState.RUNNING : NodeState.SUCCESS;
            return state;
        }
    }
}