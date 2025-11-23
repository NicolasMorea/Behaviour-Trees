using UnityEngine;
using Combat;
// using Combat.Attacks;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class DoAttack : LeafNode
    {   
        // private AttackHandler ownerCombatHandler;
        // private Attack currentAttack;
        public override void OnStart()
        {
            // ownerCombatHandler = GetContext().enemyAttackHandler.Value;
        }
        // private Attack currentAttack;
        protected override void OnCheck(){
            // ownerCombatHandler.SwitchToAttack(ownerCombatHandler.nextAttackIndex);
            // currentAttack = ownerCombatHandler.GetAttack();
            // if(debugNode) Debug.Log("entering DoAttack node with attack: " + currentAttack.name);
            // currentAttack = currentAttackStructure.attack;
            //Debug.Log("DoAttack: " + currentAttack.name);
            // isActive = true;
        }
        protected override void OnEntry()
        {
            // GetContext().SetState(EnemyPhases.Attack);
            base.OnEntry();
        }
        protected override NodeState Evaluate()
        {
            //Debug.Log("isAttacking : " + ownerCombatHandler.isAttacking);
            // if(currentAttackStructure.staticAttack  && ownerCombatHandler.IsAttacking())
            // {
                //GetContext().RB.velocity = Vector2.zero;
            // }
            // if(!isActive)
            // {
            //     state = NodeState.FAIL;
            //     return state;
            // }

            // if(currentAttack == null)
            // {
            //     Debug.LogWarning("No attack found");
            //     state = NodeState.FAIL;
            //     return state;
            // }
            // if(ownerCombatHandler.IsAttacking() || ownerCombatHandler.readyToAttack){
            //     if(currentAttack.staticAttack)
            //     {
            //         treeOwner.HorizontalVelocity = 0;
            //         treeOwner.VerticalVelocity = 0;
            //     }
            //     state = NodeState.RUNNING;
            //     return state;
            // }
            // else{
            //     if(debugNode) Debug.Log("DoAttack: " + currentAttack.name + " is not active anymore");
            //     // isActive = false;
            //     // currentAttack.isAttacking = false;
            //     state = NodeState.SUCCESS;
            //     return state;
            // }
            return NodeState.SUCCESS;
        }
    }
}