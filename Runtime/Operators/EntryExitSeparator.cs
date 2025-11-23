using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS {
    [System.Serializable]
    public class EntryExitSeparator : OperatorNode {
        public bool exitOnExitNodeFail = true;
        public override void OnStart()
        {
            if(children.Count < 3){
                Debug.LogError("EntryExitSeparator must have 3 children");
            }
            base.OnStart();
        }

        protected override NodeState Evaluate() {
            if(!isActive){
                state = children[0].Visit();
                if(state == NodeState.SUCCESS){
                    state = children[1].Visit();
                    if(exitOnExitNodeFail){
                        if(state != NodeState.FAIL){
                            children[2].Visit();
                            return NodeState.RUNNING;
                        }
                        else{
                            return NodeState.FAIL;
                        }
                    }
                    else{
                        if(state != NodeState.SUCCESS){
                            children[2].Visit();
                            return NodeState.RUNNING;
                        }
                        else{
                            return NodeState.FAIL;
                        }
                    }
                }
                else{
                    return NodeState.FAIL;
                }
            }
            else{
                state = children[1].Visit();
                if(exitOnExitNodeFail){
                        if(state != NodeState.FAIL){
                            children[2].Visit();
                            return NodeState.RUNNING;
                        }
                        else{
                            children[2].Abort();
                            return NodeState.SUCCESS;
                        }
                    }
                else{
                    if(state != NodeState.SUCCESS){
                        children[2].Visit();
                        return NodeState.RUNNING;
                    }
                    else{
                        children[2].Abort();
                        return NodeState.SUCCESS;
                    }
                }

            }
        }

        public override string GetCustomChildName(int index){
            if(index == 0){
                return "entry";
            }
            else if(index == 1){
                return "exit";
            }
            else if(index ==2){
                return "action";
            }
            else{
                return "error";
            }
        }
    }
}