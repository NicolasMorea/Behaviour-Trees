using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Timer : CheckNode
    {
        //Will return RUNNING if played n times 
        [SerializeField] private float time = 5;
        //n = end count
        [SerializeField] private bool restartsOnCheck = true;
        [SerializeField] private bool restartsOnExitOverride = true;
        private float startTime = 0f;
        [SerializeField] private NodeState OnGoingState = NodeState.FAIL;
        [SerializeField] private NodeState EndState = NodeState.SUCCESS;
        private bool canRestart = true;
        protected override void OnCheck(){
            if(canRestart){
                canRestart = false;
                startTime = Time.time;
                // isActive = true; 
            }
            if(restartsOnCheck){
                startTime = Time.time; //resets timer if Enters Node
                // isActive = true; 
            }
            base.OnCheck();
        }
        protected override void OnExitOverride(){
            if(restartsOnExitOverride){
                canRestart = true;
            }
            base.OnExitOverride();
        }
        protected override NodeState Evaluate()
        {
            if(Time.time - startTime < time){
                return OnGoingState;
            }
            else{
                return EndState;
            }
        }
    }
}