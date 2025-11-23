using Entity.Player;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class IsCloseMoving : CheckNode
    {
        [SerializeField] private float speedDetectionThreshold;
        protected override NodeState Evaluate()
        {
            float speed = IM.player.currentVelocity.sqrMagnitude;
            if(speed > speedDetectionThreshold)
            {
                state = NodeState.SUCCESS;
                return state;
            }
            state = NodeState.FAIL;
            return state;
        }
    }
}
