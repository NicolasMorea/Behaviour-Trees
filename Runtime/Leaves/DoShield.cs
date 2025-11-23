using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Combat.Shield;
using Combat.Attacks;
using Combat;
using Utilities;

namespace BehaviourTreeNS
{
    public class DoShield : LeafNode
    {
        // public Vector2 ShieldTimeMinMax = new Vector2(1, 3);
        // private EnemyShieldHandler ownerShieldHandler;
        // private float shieldingTime;
        // private float countShieldingTime;
        // public override void OnStart()
        // {
        //     ownerShieldHandler = treeOwner.transform.GetComponent<EnemyShieldHandler>();
        // }
        // protected override void OnCheck()
        // {
        //     shieldingTime = Random.Range(ShieldTimeMinMax.x, ShieldTimeMinMax.y);
        //     // isActive = true;
        //     // ownerShieldHandler.isShieldActive = true;
        //     Debug.Log("Shield activated");
        // }
        // protected override void OnEntry()
        // {
        //     base.OnEntry();
        //     countShieldingTime = 0f;
        // }
        // protected override NodeState Evaluate()
        // {
        //     if(ownerShieldHandler.staticShield)
        //     {
        //         treeOwner.HorizontalVelocity = 0f;
        //         treeOwner.VerticalVelocity = 0f;
        //     }
        //     if(ownerShieldHandler.isShieldActive)
        //     {
        //         if(countShieldingTime < shieldingTime)
        //         {
        //             Debug.Log("Shielding " + countShieldingTime + " / " + shieldingTime);
        //             countShieldingTime += Time.deltaTime;
        //             state = NodeState.RUNNING;
        //             return state;
        //         }
        //         else
        //         {
        //             // ownerShieldHandler.isShieldActive = false;
        //             Debug.Log("Shield deactivated");
        //             state = NodeState.SUCCESS;
        //             return state;
        //         }
        //     }
        //     if(!isActive){
        //         state = NodeState.FAIL;
        //         return state;
        //     }
        //     else{
        //         // isActive = false;
        //         state = NodeState.SUCCESS;
        //         return state;
        //     }
        // }
    }
}