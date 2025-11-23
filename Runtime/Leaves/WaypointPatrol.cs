using System.Collections.Generic;
using Entity.Enemy;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class WaypointPatrol : LeafNode
    {   
        private readonly Transform transform;
        private readonly List<Transform> waypoints;
        private bool idle;
        private float idleTimer = 0;
        private readonly float idleTimeAtWaypoint;
        private readonly float patrolWalkSpeed;
        private int currentWaypoint = 0;
        private int flip = 0;
        private readonly float waypointDetectionThreshold = 0.25f;
        private Vector2 gravityDir = new Vector2(0,-1); //TODO changer ce vecteur dynamiquement en fonction de la gravité
        private Vector2 walkDir = - (Vector2)Vector3.Cross(new Vector2(0,-1),Vector3.forward); //TODO meme probleme
        private Rigidbody2D RB;
        private EnemyAnimHandler animator;
        
        public WaypointPatrol(Transform _transform, List<Transform> _waypoints, float _idleTimeAtWaypoint, float _patrolWalkSpeed)
        {
            transform = _transform;
            waypoints = _waypoints;
            idleTimeAtWaypoint = _idleTimeAtWaypoint;
            patrolWalkSpeed = _patrolWalkSpeed;
            //animator = transform.GetComponent<Animator>();
        }

        public override void OnStart()
        {
            animator = GetContext().enemyAnimHandler;
            RB = GetContext().RB;
        }
        
        protected override NodeState Evaluate()
        {
            //Debug.Log(blackboard);
            DoPatrol();
            state = NodeState.RUNNING;
            return state;
        }
        private void DoPatrol()
        {
            Vector3 nextDir = waypoints[currentWaypoint].position - transform.position;
            //Debug.Log(Mathf.Abs(Vector3.Dot(nextDir,walkDir)));
            if(Mathf.Abs(Vector3.Dot(nextDir,walkDir)) <= waypointDetectionThreshold)
            {
                RB.linearVelocity = Vector2.zero;
                currentWaypoint = (currentWaypoint + 1) % waypoints.Count;
                flip = (flip + 1) % 2;
                //animator.SetBool("idle", true);
                idle = true;
                //Debug.Log("Enemy is Idle");
            }
            if (idle)
            {
                idleTimer += Time.deltaTime;
                if(idleTimer >= idleTimeAtWaypoint)
                {
                    //animator.SetBool("walk", true);
                    Quaternion rotation = Quaternion.AngleAxis(flip*180, Vector3.up);
                    transform.rotation = rotation;
                    idleTimer = 0f;
                    idle = false;
                    //Debug.Log("Enemy is back to walking");
                }
            }
            if(!idle)
            {
                // on garde la composante verticale et on set la composante horizontale vers le prochain waypoint
                RB.linearVelocity = Mathf.Sign(Vector3.Dot(nextDir, (Vector3)walkDir)) * patrolWalkSpeed * walkDir + Vector2.Dot(RB.linearVelocity, gravityDir) * gravityDir;
                //RB.velocity = nextDir.normalized * patrolWalkSpeed + Vector3.Cross(nextDir.normalized, Vector3.forward);

                //transform.position += patrolWalkSpeed * nextDir.normalized /100;
            }
            //Debug.Log(RB.velocity.x);
            animator.SetFloat("XVelocity",Mathf.Abs(RB.linearVelocity.x));
        }
        protected override void OnEntry()
        {
            Debug.Log("Patroling");
            animator.SetBool("Patrol",true);
            base.OnEntry();
        }
        protected override void OnExitOverride()
        {
            RB.linearVelocity = Vector2.zero;
            animator.SetFloat("XVelocity",0);
            animator.SetBool("SwitchPatrolAware",true);
            base.OnExitOverride();
            animator.SetBool("Patrol",false);
            Debug.Log("no more patrol");
            
            //MonoBehaviour.StartCoroutine(SwitchTimer());
        }
        // IEnumerator SwitchTimer()
        // {
        //     yield return new WaitForSeconds(0.5f);
        //     animator.SetBool("SwitchPatrolAware",false);
        // }
    }
}
