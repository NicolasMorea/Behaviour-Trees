using Entity.Player;
using UnityEngine;

namespace BehaviourTreeNS
{
    public enum FlipType
    {
        CheckFlip,
        ForceFlip,
        FacePlayer,
    }
    [System.Serializable]
    public class SetFlip : CheckNode
    {
        [SerializeField] private FlipType flipType;
        protected override NodeState Evaluate()
        {
            switch (flipType)
            {
                case FlipType.CheckFlip:
                    if (GetContext().facingRight == 1 && GetContext().HorizontalVelocity < -0.2f)
                    {
                        GetContext().Flip();
                    }
                    else if (GetContext().facingRight == -1 && GetContext().HorizontalVelocity > 0.2f)
                    {
                        GetContext().Flip();
                    }
                    return NodeState.SUCCESS;
                case FlipType.ForceFlip:
                    GetContext().Flip();
                    return NodeState.SUCCESS;
                case FlipType.FacePlayer:
                    GetContext().FlipTowards(IM.player.transform.position);
                    return NodeState.SUCCESS;
                default:
                    Debug.LogWarning("Flip type not implemented in set flip node");
                    return NodeState.FAIL;
            }
        }
    }
}