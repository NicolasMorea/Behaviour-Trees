using UnityEngine;

namespace BehaviourTreeNS 
{
    using Entity.Enemy;
    
    [System.Serializable]
    public class Death : LeafNode
    {
        private Transform enemy;
        // private DeadBody deadBody;
        public override void OnStart()
        {
            if(GetContext() == null)
            {
                Debug.LogError("Enemy can die but context has no dead body");
            }
            enemy = treeOwner.transform;
            // deadBody = GetContext().deadBody.Value;
        }
        protected override NodeState Evaluate()
        {
            // if(deadBody == null)
            // {
            //     Debug.LogError("No dead body, enemy can't die");
            //     return NodeState.FAIL;
            // }
            // deadBody.gameObject.SetActive(true);
            // deadBody.transform.parent = null;
            enemy.gameObject.SetActive(false);
            Object.Destroy(enemy.gameObject);
            Debug.Log("Enemy Death body should have spawned");
            return NodeState.RUNNING;
        }
        protected override void OnExitOverride()
        {
            
            base.OnExitOverride();
        }
    }
}
