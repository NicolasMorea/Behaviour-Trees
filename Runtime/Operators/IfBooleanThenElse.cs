using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class IfBooleanThenElse : OperatorNode
    {
        /*by default, acts a sequencer on remaining, non condition bounded children.
        A condition bound child is a child associated to a boolean gate value before getting evaluated.
        If a condition is true, it will return the state of the child bound to said condition. 
        If multiple are true, it will order a sequencer on remaining children.*/
        [System.Serializable] 
        internal class BooleanDescriptor 
        {
            [SerializeField] internal string name;
            [SerializeField, Tooltip("Reset to False the boolean once the child has been reset")] internal bool onExecReset;
            [SerializeField, Tooltip("Once the bound child returns something else than running, reset the boolean.")] internal bool resetAfterRunning;
            [SerializeField, Tooltip("The boolean condition has to be set to False for the child to execute")] internal bool booleanToFalse;
            [SerializeField, Tooltip("The current state of the boolean variable in the blackboard")] internal bool boolState;
        }
        [Tooltip("The names of the booleans in the blackboard"), SerializeField] private List<BooleanDescriptor> conditions;
        private int nConditions = 0;
        [SerializeField, Tooltip("Once all condition bound nodes have been checked, also check the <<Else>> nodes")] private bool SequencerOnElse;
        private List<Node> remainingUnboundChildren;

        public override void OnStart()
        {
            // Debug.Log(children.Count + " children.Count");
            if(nConditions > children.Count)
            {
                Debug.Log("IfBooleanThenElse : Too many conditions supplied in node");
                return;
            }
            nConditions = conditions.Count;
            remainingUnboundChildren = new List<Node>(children);
            remainingUnboundChildren.RemoveRange(0,conditions.Count);
        }
        protected override NodeState Evaluate() 
        {
            /*Debug.Log(multConditions[0]);
            Debug.Log(booleanNames[0]);
            Debug.Log(equalToList[0]);*/
            remainingUnboundChildren = new List<Node>(children);
            remainingUnboundChildren.RemoveRange(0,conditions.Count);
            bool anyChildIsRunning = false;
            List<Node> childrenToCheck = new List<Node>();
            for(int i=0; i < nConditions; i++)
            {
                //conditions[i].boolState = blackboard.GetBool(conditions[i].name);
                if(conditions[i].boolState==!conditions[i].booleanToFalse)
                {
                    childrenToCheck.Add(children[i]);
                }
            }
            if(SequencerOnElse)
            {
                childrenToCheck = childrenToCheck.Concat(remainingUnboundChildren).ToList();
            }
            if(childrenToCheck.Count == 0)
            {
                childrenToCheck = remainingUnboundChildren;
            }
            if(remainingUnboundChildren.Count == 0 && childrenToCheck.Count == 0)
            {
                state = NodeState.FAIL;
                return state;
            }
            for(int i = 0; i < childrenToCheck.Count; i++)
            {
                Node _child = childrenToCheck[i];
                if((i < conditions.Count) && (conditions[i].onExecReset || conditions[i].resetAfterRunning))
                {
                    if(conditions[i].resetAfterRunning && _child.state != NodeState.RUNNING)
                    {
                        //blackboard.SetBool(conditions[i].name, !conditions[i].boolState);
                        //conditions[i].boolState = blackboard.GetBool(conditions[i].name);
                    }
                    else if(!conditions[i].resetAfterRunning)
                    {
                        //blackboard.SetBool(conditions[i].name, !conditions[i].boolState);
                        //conditions[i].boolState = blackboard.GetBool(conditions[i].name);
                    }
                }
                switch(_child.Visit())
                {
                    case NodeState.FAIL:
                        state = NodeState.FAIL;
                        continue;
                    case NodeState.SUCCESS:
                        state = NodeState.SUCCESS;
                        continue;
                    case NodeState.RUNNING:
                        anyChildIsRunning = true;
                        continue;
                }
            }
            state = anyChildIsRunning ? NodeState.RUNNING : NodeState.SUCCESS;
            return state;
        }
        public override string GetCustomChildName(int index)
        {
            if(index < conditions.Count)
            {
                return conditions[index].name;
            }
            else
            {
                return (index-conditions.Count).ToString();
            }
        }
    }
}

