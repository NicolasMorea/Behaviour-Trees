using Entity.Player;
using UnityEngine;

namespace BehaviourTreeNS
{
    public enum RangeCheckType
    {
        PlayerIsInEnemyRange,
        Custom,
    }
    [System.Serializable]
    public class RangeCheck : CheckNode
    {
        [SerializeField] private float range;
        [SerializeField] private RangeCheckType rangeCheckType;
        [Header("Custom")]
        private Transform target;
        private Transform origin;

        public override void OnStart()
        {
            switch (rangeCheckType)
            {
                case RangeCheckType.PlayerIsInEnemyRange:
                    target = IM.player.transform;
                    origin = treeOwner.transform;
                    return;
                case RangeCheckType.Custom:
                    //target = (Transform)blackboard.GetObject<Transform>(custom_target_name);
                    //origin = (Transform)blackboard.GetObject<Transform>(custom_origin_name);
                    Debug.LogError("To fix");
                    if (target == null || origin == null)
                        Debug.LogError("target or origin of range check node is null");
                    return;
            }
        }

        protected override NodeState Evaluate()
        {
            Vector3 targetpos = target.position;
            Vector3 originpos = origin.position;
            float distance = Vector3.Distance(targetpos, originpos);;
            if (distance <= range)
            {
                return NodeState.SUCCESS;
            }
            else
            {
                return NodeState.FAIL;
            }
        }

        public override void OnDrawGizmos()
        {
            base.OnDrawGizmos();
            if (origin != null)
            {
                if (state == NodeState.SUCCESS)
                {
                    Gizmos.color = Color.green;
                }
                else
                {
                    Gizmos.color = Color.red;
                }
                Gizmos.DrawWireSphere(origin.position, range);
            }
        }
    }
}