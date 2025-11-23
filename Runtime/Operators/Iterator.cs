using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Iterator : OperatorNode
    {
        protected int current;
        public bool ResetOnFailure = true;
        protected override void OnCheck()
        {
            current = 0;
            if(debugNode) Debug.Log("Iterator Reset");
        }
        protected override NodeState Evaluate()
        {
            for (int i = current; i < children.Count; ++i)
            {
                current = i;
                var child = children[current];

                switch (child.Visit())
                {
                    case NodeState.RUNNING:
                        state = NodeState.RUNNING;
                        return state;
                    case NodeState.FAIL:
                        if(ResetOnFailure)
                        {
                            state = NodeState.FAIL;
                        }
                        else
                        {
                            state = NodeState.RUNNING;    
                        }
                        return state;
                    case NodeState.SUCCESS:
                        continue;
                }
            }
            return NodeState.SUCCESS;
        }
    }
}