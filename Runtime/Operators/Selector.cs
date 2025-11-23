using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    public class Selector: OperatorNode
    {
        protected int current = -1;
        protected int previous;
        protected override NodeState Evaluate()
        {
            previous = current;
            int i = 0;
            foreach(Node _child in children)
            {
                switch(_child.Visit())
                {
                    case NodeState.FAIL:
                        i++;
                        continue;
                    case NodeState.SUCCESS:
                        current = i;
                        CheckChange();
                        state = NodeState.SUCCESS;
                        return NodeState.SUCCESS;
                    case NodeState.RUNNING:
                        current = i;
                        CheckChange();
                        state = NodeState.RUNNING;
                        return NodeState.RUNNING;
                    default:
                        i++;
                        Debug.Log("Selector: weird behaviour : check selector");
                        continue;
                }
            }
            state = NodeState.FAIL;
            return state;
        }

        private void CheckChange(){
            if (previous != current && previous != -1) {
                children[previous].Abort();
            }
        }
        protected override void OnEntry()
        {
            //Debug.Log("entering selector");
            current = -1;
        }
    }
}
