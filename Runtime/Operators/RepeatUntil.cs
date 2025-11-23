using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class RepeatUntil : OperatorNode
    {
        private Node condition, action;
        public bool rootChange = true;

        /*This node is a two-children node. First node is a condition, second node is the action.
        While CONDITION returns SUCCESS, do ACTION. 
        CONDITION can be multiple nodes in an operator*/
        public override void OnStart()
        {
            condition = children[0];
            action = children[1];
        }
        protected override NodeState Evaluate()
        {
            //checks should return SUCCESS or FAIL
            if(condition.Visit() != NodeState.FAIL)
            {
                action.Visit();
                return NodeState.RUNNING;
            }
            else
            {
                if(rootChange){
                    treeOwner.tree.SetCurrentRoot(treeOwner.tree.rootNode);
                }
                return NodeState.FAIL;
            }
        }
        public override string GetCustomChildName(int index){
            if(index == 0){
                return "condition";
            }
            else if(index == 1){
                return "action";
            }
            else{
                return "error";
            }
        }
        protected override void OnEntry()
        {
            if(rootChange && condition.Visit() == NodeState.SUCCESS)
            {
                treeOwner.tree.SetCurrentRoot(this);
            }
        }
        protected override void OnCheck()
        {
            if(rootChange){
                treeOwner.tree.SetCurrentRoot(treeOwner.tree.rootNode);
            }
        }
    }
}