using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class SetNextWaypoint : CheckNode
    {
        [SerializeField] private List<int> waypointIndexes;
        private List<Transform> waypoints;
        int current_waypoint = 0;
        public override void OnStart()
        {
            if (waypointIndexes.Count == 0)
            {
                Debug.LogError("waypoints list of 'set next waypoint' node is null");
                return;
            }
            waypoints = new List<Transform>();
            foreach (int i in waypointIndexes)
            {
                //Transform waypoint = (Transform)blackboard.GetObject<Transform>(name);
                // Transform waypoint = GetContext().transforms[i];
                // if (waypoint == null)
                // {
                //     Debug.LogWarning("waypoint of 'set next waypoint' node is null, removing from list");
                //     continue;
                // }
                // waypoints.Add(waypoint);
            }
            //blackboard.SetObject(currentWaypointName, waypoints[0]);
            base.OnStart();
        }
        protected override NodeState Evaluate()
        {
            current_waypoint++;
            if (current_waypoint >= waypoints.Count)
            {
                current_waypoint = 0;
            }
            //blackboard.SetObject(currentWaypointName, waypoints[current_waypoint]);
            return NodeState.SUCCESS;
        }
    }
}