using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    public enum BlackBoardSetType
    {
        Float,
        Int,
        Bool,
    }
    public enum FloatSetType
    {
        FixedValue,
        Time,

    }
    [System.Serializable]
    public class SetBlackBoard : CheckNode
    {
        /*[Space(30)]
        [SerializeField] private BlackBoardSetType setType;
        [Space(30)]
        [SerializeField] private FloatSetType floatSetType;
        [SerializeField] private float SetFloatValue = 0;
        [Space(30)]
        [SerializeField] private int SetIntValue = 0;
        [Space(30)]
        [SerializeField] private bool SetBoolTrue = true;
        
        protected override NodeState Evaluate()
        {
            switch (setType)
            {
                case BlackBoardSetType.Float:
                switch (floatSetType)
                {
                    case FloatSetType.FixedValue:
                        break;
                    case FloatSetType.Time:
                        SetFloatValue = Time.time;
                        break;
                }
                    //blackboard.SetFloat(BlackboardVariableName, SetFloatValue);
                    return NodeState.SUCCESS;
                case BlackBoardSetType.Int:
                    //blackboard.SetInt(BlackboardVariableName, SetIntValue);
                    return NodeState.SUCCESS;
                case BlackBoardSetType.Bool:
                    //blackboard.SetBool(BlackboardVariableName, SetBoolTrue);
                    return NodeState.SUCCESS;
                default:
                    Debug.LogWarning("Blackboard set type not implemented in set blackboard node");
                    return NodeState.FAIL;
            }
        }*/
        protected override NodeState Evaluate()
        {
            return NodeState.SUCCESS;
        }
    }
}