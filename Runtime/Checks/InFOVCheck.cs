using System.Collections.Generic;
using Entity.Player;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class InFOVCheck : CheckNode
    {
        [Min(0), SerializeField] private float range;
        [Range(0,360), SerializeField] private float fovAngularOpening;
        [SerializeField] private List<LayerMask> layersToCheck;

        #region Serializable
        [Header("Custom")]
        [SerializeField] private string custom_origin_name;
        //[Tooltip("if null, player is set by default"), SerializeField] private string custom_target_name;
        [SerializeField] private Transform origin;
        [SerializeField] private int originIndex;
        private Transform target;
        #endregion

        #region Private
        private LayerMask allLayers;
        private Vector2 coneBisector;
        #endregion

        public override void OnStart()
        {
            //origin = (Transform)blackboard.GetObject<Transform>(custom_origin_name);
            target = IM.player.transform;
            // origin = GetContext().transforms[originIndex];
            foreach (LayerMask layer in layersToCheck)
            {
                allLayers += layer;
            }
            return;
        }
        protected override NodeState Evaluate()
        {
            coneBisector = treeOwner.transform.right * GetContext().facingRight; //Currently looks straight forward
            if(InFOV(coneBisector, fovAngularOpening))
            {
                state = NodeState.SUCCESS;
                return state;
            } 
            else
            {
                state = NodeState.FAIL;
                return state;
            }
        }
        public bool InFOV(Vector3 _coneBisector, float _angularOpening)
        {
            Vector3 rayToPlayer = target.position-origin.position;
            float cosAngle = Vector3.Dot(rayToPlayer.normalized, _coneBisector);
            if((rayToPlayer.magnitude >= range) || (cosAngle < 0)) //checking if player is too far away or behind
            {
                return false;
            }
            else if((Mathf.Acos(cosAngle) < _angularOpening * Mathf.PI / 360) && Physics2D.Raycast(origin.position, rayToPlayer, rayToPlayer.magnitude, allLayers))
            {
                return true;
            }
            return false;
        }
        public override void OnDrawGizmos()
        {
            base.OnDrawGizmos();
            if(state == NodeState.SUCCESS)
            {
                Gizmos.color = Color.green;
            }
            else
            {
                Gizmos.color = Color.red;
            }
            //Gizmos.DrawLine(origin.position, origin.position + Quaternion.AngleAxis(fovAngularOpening/2, Vector3.forward) * coneBisector * range); 
            //Gizmos.DrawLine(origin.position, origin.position + Quaternion.AngleAxis(-fovAngularOpening/2, Vector3.forward) * coneBisector * range);
            Gizmos.color = Color.yellow;
            //Gizmos.DrawLine(origin.position, target.position);
        }
    }
}