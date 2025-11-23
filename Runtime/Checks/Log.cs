using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Log : CheckNode
    {
        [TextArea] public string message;
        protected override NodeState Evaluate()
        {
            Debug.Log($"{message}");
            state = NodeState.SUCCESS;
            return state;
        }
    }
}