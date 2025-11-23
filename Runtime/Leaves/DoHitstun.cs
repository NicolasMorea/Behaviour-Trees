using UnityEngine;
using Combat;
using Combat.Attacks;

namespace BehaviourTreeNS
{
    public class DoHitstun : LeafNode
    {
        private EntityAttackHandler combatHandler;
        private bool isHitstun;
        private float timer;
        [SerializeField] private float hitstunTime;
        public override void OnStart()
        {
            combatHandler = GetContext().enemyAttackHandler.Value;
        }
        protected override void OnEntry()
        {
            isHitstun = true;
            timer = 0f;
            // combatHandler.InterruptAttack(AttackReception.Hit);
            combatHandler.InterruptAttack();
        }
        protected override void OnCheck(){
            if(timer < hitstunTime)
            {
                timer += Time.deltaTime;
            }
            else{
                isHitstun = false;
            }
        }
        protected override NodeState Evaluate()
        {
            if(!isActive){
                state = NodeState.FAIL;
                return state;
            }
            if(isHitstun){
                state = NodeState.RUNNING;
                return state;
            }
            else{
                // isActive = false;
                state = NodeState.SUCCESS;
                return state;
            }
        }
    }
}
