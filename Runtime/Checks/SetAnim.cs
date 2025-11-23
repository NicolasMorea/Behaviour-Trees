using System.Collections.Generic;
using Entity.Enemy;
using UnityEngine;

namespace BehaviourTreeNS
{
    public enum AnimUpdateType
    {
        UpdateHorizontalAbsVelocity,
        Trigger,
        Bool,
    }
    [System.Serializable]
    public class AnimUpdate
    {
        public string Anim_param_name;
        public AnimUpdateType whatToUpdate;
        [Space(30)]
        public bool SetBoolTrue = true;
    }
    [System.Serializable]
    public class SetAnim : CheckNode
    {
        public List<AnimUpdate> tasks;
        private bool isNodeValid = true;
        private EnemyAnimHandler animHandler;
        public override void OnStart()
        {
            isNodeValid = true;
            animHandler = GetContext().enemyAnimHandler;
            if(animHandler == null)
            {
                Debug.LogError("AnimHandler is null in SetAnim");
                isNodeValid = false;
                return;
            }
            foreach (AnimUpdate task in tasks)
            {
                if (!animHandler.HasParameter(task.Anim_param_name))
                {
                    Debug.LogError("Animator does not have parameter : " + task.Anim_param_name);
                    isNodeValid = false;
                    return;
                }
            }
        }
        protected override NodeState Evaluate()
        {
            if (isNodeValid == false)
            {
                return NodeState.FAIL;
            }
            foreach (AnimUpdate task in tasks)
            {
                switch (task.whatToUpdate)
                {
                    case AnimUpdateType.Trigger:
                        if(debugNode) Debug.Log("BT anim trigger : " + task.Anim_param_name);
                        animHandler.SetTrigger(task.Anim_param_name);
                        continue;
                    case AnimUpdateType.Bool:
                        if(debugNode) Debug.Log("BT anim bool : " + task.Anim_param_name + " : " + task.SetBoolTrue);
                        animHandler.SetBool(task.Anim_param_name, task.SetBoolTrue);
                        continue;
                    case AnimUpdateType.UpdateHorizontalAbsVelocity:
                        if(debugNode) Debug.Log("BT anim float : " + task.Anim_param_name + " : " + Mathf.Abs(Vector2.Dot(GetContext().RB.linearVelocity, treeOwner.transform.right)));
                        animHandler.SetFloat(task.Anim_param_name, Mathf.Abs(Vector2.Dot(GetContext().RB.linearVelocity, treeOwner.transform.right)));
                        continue;
                    // case AnimUpdateType.UpdateAttack:
                    //     Attack attack = GetContext().attackHandler.GetAttack();
                    //     if(attack == null)
                    //     {
                    //         Debug.LogWarning("No attack found, cannot update attack");
                    //         return NodeState.FAIL;
                    //     }
                    //     if(debugNode) Debug.Log("BT anim attack : " + attack.name + " : " + attack.attackIndex);
                    //     //Debug.LogWarning("nextAttack : " + nextAttack.name);
                    //     animHandler.SetInt("attackIndex", attack.attackIndex);
                    //     animHandler.SetTrigger("Attack");
                    //     GetContext().BeginAttack();
                    //     continue;
                    default:
                        Debug.LogWarning("AnimUpdateType not implemented");
                        return NodeState.FAIL;
                }
            }
            return NodeState.SUCCESS;
        }

        // public static bool HasParameter(string paramName, Animator animator)
        // {
        //     foreach (AnimatorControllerParameter param in animator.parameters)
        //     {
        //         if (param.name == paramName)
        //             return true;
        //     }
        //     return false;
        // }

        public override void SetAutoDescription() {
            if(tasks == null)
            {
                return;
            }
            autoDescription = "";
            foreach (AnimUpdate task in tasks)
            {
                string updateType = task.whatToUpdate.ToString();
                //truncate the string to keep only the beginning

                if (updateType.Length > 4)
                {
                    updateType = updateType.Substring(0, 4);
                }

                autoDescription += task.Anim_param_name + " : " + updateType + "\n";
            }
        }
    }
}