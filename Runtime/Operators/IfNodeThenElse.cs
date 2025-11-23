using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace BehaviourTreeNS
{
    [System.Serializable]
    public class IfNodeThenElse : OperatorNode
    {
        private Node condition, actionYes, actionNot;
        private NodeState conditionState;
        public override void OnStart()
        {
            condition = children[0]; //should not return RUNNING.
            actionYes = children[1];
            if(children.Count == 3)
            {
                actionNot = children[2];
            }
            if(children.Count < 2 || children.Count > 3)
            {
                Debug.Log("Children number is incorrect in IfNodeThenElse");
            }
        }
        protected override NodeState Evaluate() 
        {
            conditionState = children[0].Visit();
            switch(conditionState)
            {
                case NodeState.RUNNING:
                    Debug.Log("Condition is returning RUNNING in IfNodeThenElse");
                    break;
                case NodeState.SUCCESS:
                    state = actionYes.Visit();
                    return state;
                case NodeState.FAIL:
                    if(children.Count == 3)
                    {
                        state = actionNot.Visit();
                        return state;
                    }
                    else
                    {
                        return conditionState;
                    }
            }
            state = NodeState.FAIL;
            return state;
        }
    }
}

