using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Loop : DecoratorNode
    {
        public bool restartOnSuccess = true;
        public bool restartOnFailure = false;
        protected override NodeState Evaluate()
        {
            switch (child.Visit())
            {
                case NodeState.RUNNING:
                    return NodeState.RUNNING;
                case NodeState.SUCCESS:
                    if (restartOnSuccess)
                    {
                        return NodeState.RUNNING;
                    }
                    else
                    {
                        return NodeState.FAIL;
                    }
                case NodeState.FAIL:
                    if (restartOnFailure)
                    {
                        return NodeState.RUNNING;
                    }
                    else
                    {
                        return NodeState.FAIL;
                    }
            }
            return NodeState.FAIL;
        }
    }
}