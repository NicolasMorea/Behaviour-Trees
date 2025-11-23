using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities;
using Combat.Attacks;
using Combat.Health;
using Combat;

namespace BehaviourTreeNS
{
    [Serializable, Flags]
    public enum ChoiceOptions
    {
        Attack = 1,
        Defense = 2,
        Flee = 4,
    }
    [Serializable]
    public class ActionChoice : OperatorNode
    {
        [SerializeField] private ChoiceOptions choiceType;
        [SerializeField] private Pattern pattern;
        [SerializeField] private List<float> weights;
        // [Range(0,1), SerializeField, Tooltip("The lower the bias, the less likely an action is to be chosen.")] private float attackBias = 1, defenseBias = 1, fleeBias = 1;
        
        // private EntityAttackHandler combatHandler;
        // private HealthHandler healthHandler;
        private int count;

        private Node currentAction;
        public override void OnStart()
        {
            currentAction = children[0]; 
            // combatHandler = GetContext().enemyAttackHandler.Value;
            // healthHandler = GetContext().healthHandler.Value;
            // count = OtherUtility.CountSelectedFlags(choiceType);
            // if(count != children.Count)
            // {
            //     Debug.LogError("Choice node has wrong number of children");
            // }
            // if(pattern == Pattern.RandomWeighted) {weights = RandomUtility.CheckIfCorrectWeights(weights, children.Count);}
        }
        protected override NodeState Evaluate()
        {
            // if(currentAction.state == NodeState.RUNNING)
            // {
            //     state = currentAction.Visit();
            //     return state;
            // }
            // else
            // {
            //     switch(pattern)
            //     {
            //         case Pattern.PureRandom:
            //             currentAction = RandomUtility.ReturnRandomElement(children);
            //             state = currentAction.Visit();
            //             return state;
            //         case Pattern.RandomWeighted:
            //             currentAction = RandomUtility.ReturnRandomWeightedElement(children, weights);
            //             state = currentAction.Visit();
            //             return state;
            //         case Pattern.Statistic:
            //             currentAction = RandomUtility.ReturnRandomWeightedElement(children, GetWeightsForActions());
            //             //Debug.Log("current Action is attack : " + (currentAction == children[0]));
            //             state = currentAction.Visit();
            //             return state;
            //     };
            //     return NodeState.FAIL;
            // }
            return NodeState.FAIL;
        }
        private List<float> GetWeightsForActions() 
        {
            int a = 0;
            List<float> w = new List<float>();
            for(int i = 0; i < children.Count; i++)
            {
                w.Add(1);
            }
            if(choiceType.HasFlag(ChoiceOptions.Attack))
            {
                // w[a] *= combatHandler.lastAttackReception == AttackReception.Hit ? 1 : attackBias; 
                //if the last attack was a hit, increase the chance of attacking again
                a++;
            }
            else if(choiceType.HasFlag(ChoiceOptions.Defense))
            {
                // w[a] *= (combatHandler.lastAttackReception == AttackReception.Blocked || combatHandler.lastAttackReception == AttackReception.Parried) ? 1 : defenseBias;
                //if last attack was parried or blocked increase the chance of defending
                a++;
            }
            else if(choiceType.HasFlag(ChoiceOptions.Flee))
            {
                //the lower the health, the higher the chance of fleeing
                // w[a] *= (1-healthHandler.currentHealth / healthHandler.maxHealth) * fleeBias;
            }
            return RandomUtility.CheckIfCorrectWeights(w, count);
        }
        public override string GetCustomChildName(int index)
        {
            int c = 0;
            foreach (ChoiceOptions value in Enum.GetValues(typeof(ChoiceOptions)))
            {
                if ((choiceType & value) != 0)
                {
                    if (c == index)
                    {
                        return value.ToString();
                    }
                    c++;
                }
            }
            return "error"; 
        }
    }
}
