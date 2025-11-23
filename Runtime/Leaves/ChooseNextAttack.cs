using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Combat;
using Combat.Attacks;
using Utilities;
using Entity.Player;
using Gravity;

namespace BehaviourTreeNS
{
    [System.Serializable]
    internal class StatisticalProbabilityFactors
    {
        [Header("Attack Distance")]
        [SerializeField, Range(0,1), Tooltip("The higher this bias is, the stronger the distance dependency is.")] internal float distanceDilatationBias = 1;
        [SerializeField, Range(0,1), Tooltip("This bias considers sweetspots for attacks. Comparing to the player position, the enemy will greatly decrease it's chance of attack if the attack is unlikely to be a close hit.")] internal float sweetspotDilatationBias = 1;
        [SerializeField, Range(0,1), Tooltip("This bias aims to reduce, if wanted, the probability of executing a rangedAttack.")] internal float rangedAttackBias = 1;
        [Header("Attack Environement"), Space(20)]
        [SerializeField, Range(0,1), Tooltip("This bias is for cases when the player and the enemy are not in the same gravity field.")] internal float gravityBias = 1;
        [Header("Attack History"), Space(20)]
        [SerializeField, Range(0,1), Tooltip("This bias handles if the previous attack was parried. If this bias is high the enemy will be much more likely to use a Heavy or Special attack")] internal float previouslyParriedBias = 1;
        [SerializeField, Range(0,1), Tooltip("This bias handles if the previous attack was parried. If this bias is high the enemy will be much more likely to use a Special attack or light attack")] internal float previouslyBlockedBias = 1;
        [SerializeField, Range(0,1), Tooltip("This bias allows for attack to be less likely to repeat. If 0, the enemy will never do the same attack twice.")] internal float previouslyUsedAttack = 1;
        [Header("Attack Direction"), Space(20)]
        [SerializeField, Range(0.5f,1), Tooltip("This bias strengthens the likely-ness of executing an attack in the correct direction. If low, the FOV of where the attack direction is vs. the actual vect between the enemy and the player will be small")] internal float directionalBias = 1;    
    }
    [System.Serializable]
    public class ChooseNextAttack : LeafNode
    {
        #region Tools
        private EntityAttackHandler ownerCombatHandler;
        private GravityHandler enemyGravityHandler, playerGravityHandler;
        // private List<Attack> attackStructures;
        #endregion
        // [Tooltip("In inspector for debug purposes. Next attack chosen to be performed")] public Attack nextAttack;
        // [Tooltip("In inspector for debug purposes. Last attack that was performed")] public Attack lastAttack;
        // [Tooltip("In inspector for debug purposes. Next attackStructure chosen to be performed")] public int nextAttackIndex;
        // [Tooltip("In inspector for debug purposes. Last attackStructure chosen to be performed")] public int lastAttackIndex;
        [Header("AttackPattern")]
        [SerializeField] private Pattern attackPattern;
        [Header("Statistic Parameters")]
        //Statistical approach is all about modifying weights for each attack in potentialAttackStructuresW 
        //based on the player and enemy statistics.
        private Dictionary<int, float> potentialAttackStructuresW;
        // private List<int> potentialAttackWeights;
        [Space(30)]
        [SerializeField] private StatisticalProbabilityFactors probabilityFactors;

        [Header("Random Parameters")]
        //Random approach follows weighting pre-indicated by the designer.
        [Range(0, 1), SerializeField] private List<float> weights;


        public override void OnStart()
        {
            ownerCombatHandler = GetContext().enemyAttackHandler.Value;
            // attackStructures =  ownerCombatHandler.attacks;
            
            enemyGravityHandler = GetContext().gravityHandler;
            playerGravityHandler = IM.player.gravityHandler;
            ResetPotentialAttackHandlers();
            // nextAttackStructure = 0;
            // nextAttack = nextAttackStructure.attack;
            /*By default, the enemy is always able to attack using directional attacks, follow attacks 
            and area of effect attacks. These attacks are always available.*/

            /*Probability of said attacks is incremented if the enemy is further from the player and if the player and
            the enemy are in different gravity zones, for example*/
            
            //To atleast have an attack always available, we add the first attack in the list to the baseAttackHandlers to baseAttackHandlers
            //not using or operators for ordering in the list
            
            // if(attackPattern == Pattern.RandomWeighted) 
            //     {RandomUtility.CheckIfCorrectWeights(weights, ownerCombatHandler.attacks.Count);}
            // else if(attackPattern == Pattern.Statistic)
            //     {ResetPotentialAttackHandlers();}
        }
        private void ResetPotentialAttackHandlers()
        {
            // potentialAttackStructuresW = new Dictionary<int, float>();
            // for(int i = 0; i < ownerCombatHandler.attacks.Count; i++)
            // {
            //     potentialAttackStructuresW.Add(i, 1f);
            //     //all weighted to 1. This is the default value, to be then modified by the statistical approach, and then normalized.
            //     //All attacks are also possible at the moment.
            // }

            // initiate PotentialAttackWeights as a array of one with the size of the number of attacks.
            // potentialAttackWeights = new List<int>();
            // for(int i = 0; i < ownerCombatHandler.attacks.Count; i++)
            // {
            //     potentialAttackWeights.Add(1);
            // }
        }

        protected override void OnCheck()
        {
            if(debugNode)
            {
                Debug.Log("ChooseNextAttackNode");
            }
            switch(attackPattern)
            {
                case Pattern.PureRandom:
                    SetNextAttack(RandomUtility.ReturnRandomElement(potentialAttackStructuresW.Keys.ToList()));
                    break;
                case Pattern.RandomWeighted:
                    ResetPotentialAttackHandlers();
                    SetNextAttack(RandomUtility.ReturnRandomWeightedElement(potentialAttackStructuresW.Keys.ToList(), weights));

                    // ownerCombatHandler.SwitchToNextAttack();s
                    break;
                case Pattern.Statistic:
                    ResetPotentialAttackHandlers();
                    SetStatisticAttack();
                    // ownerCombatHandler.SwitchToNextAttack();
                    // Construct the log string by iterating through the dictionary.
                    /*foreach (KeyValuePair<AttackStructure, float> kvp in potentialAttackStructuresW)
                    {
                        Debug.Log($"Attack Name : {kvp.Key.attack.name} of probability : {kvp.Value}\n");
                    }*/
                    break;
            }
        }
        private void SetStatisticAttack()
        {
//             //This path sets an attack probability based on player and enemy statistics.
//             //Of course, this is subject to change and to parameters that can be tweaked.
//             Vector2 playerPos = IM.player.transform.position;
//             Vector2 enemyPos = ownerCombatHandler.transform.position;
//             Vector2 vect = enemyPos - playerPos;

//             Vector2 relativeVect = Quaternion.AngleAxis(Vector2.Angle(Vector3.up, ownerCombatHandler.transform.up),Vector3.forward)*vect;
//             float distance = vect.magnitude;
//             bool isSameGravityField = enemyGravityHandler.rightDir == playerGravityHandler.rightDir;

//             float distanceFactor = probabilityFactors.distanceDilatationBias*distance/(1+probabilityFactors.distanceDilatationBias*distance);
//             //First step is finding potential attacks, and associating to attacks relative weights.
//             //1) : add modifiers according to distance
//             //2) : add modifiers according to gravity
//             //3) : add modifiers according to sweetspot
//             for(int i = 0; i < ownerCombatHandler.attacks.Count; i++)
//             {
// #region 1) Angle Bias
//                 //Getting the direction of the attack. 
//                 //Debug.Log("attackstructure is not null " + attackStructures[i].attack != null);
//                 Vector2 attackVect = GetDirection(ownerCombatHandler.attacks[i].attackDirection, vect);
//                 float angle = Vector2.Angle(attackVect, vect);
//                 float normalizedAngleBias = 1 - (angle <= probabilityFactors.directionalBias * 90 ? angle:1)/180;
//                 //First we deal with directional bias for attacks.
//                 //NormalizedAngleBias favors attacks that are in the direction of the player.
//                 potentialAttackStructuresW[i] *= normalizedAngleBias;
// #endregion
// #region 2) PreviouslyUsed bias
//                 //This step is to diversify attacks.
//                 if(ownerCombatHandler.lastAttackIndex == i) 
//                 {
//                     potentialAttackStructuresW[i] *= probabilityFactors.previouslyUsedAttack;
//                 }
// #endregion
// #region 3) Ranged attack bias
//                 //we are using a x/(1+x) type statistical function to get a value between 0 and 1, where x = vect.magnitude.
//                 //To this we also add our natural distanceDilatationBias, to be tweaked.
//                 float sweetspotDistance = Mathf.Abs(ownerCombatHandler.attacks[i].attackRange - distance);
//                 float sweetspotDistanceFactor = 1-probabilityFactors.sweetspotDilatationBias*sweetspotDistance/(1+probabilityFactors.sweetspotDilatationBias*sweetspotDistance); //this means that when the melee attack is close to the sweetspot, the probability of it being chosen is higher, and the sweetspotFactor is therefore lower
//                 //We affect this sweetspotDistanceFactor to every attack.
//                 potentialAttackStructuresW[i] *= sweetspotDistanceFactor;
//                 //If DistanceFactor is low, that means the player is close to the enemy, and therefore ranged attacks become less likely.
//                 if(ownerCombatHandler.attacks[i].attackType == AttackType.Ranged)
//                 {
//                     potentialAttackStructuresW[i] *= distanceFactor*probabilityFactors.rangedAttackBias;
//                 }
// #endregion
// #region 4) Melee Attack bias
//                 else{
//                     //Melee attacks are less likely if the player is in a different gravity field
//                     if(!isSameGravityField)
//                     {
//                         //diminish probability of melee attacks if player and enemy are in different gravity fields
//                         potentialAttackStructuresW[i] *= probabilityFactors.gravityBias;
//                     }
//                     //Melee attacks are more likely if the player is close to the enemy. distanceFactor is smaller if distance is small.
//                     //Melee attacks are more likely to be chosen if the player is close to the sweetspot. sweetspotDistanceFactor is smaller if sweetspotDistance is small.
//                     potentialAttackStructuresW[i] *= (1-distanceFactor)*sweetspotDistanceFactor;
//                 }
// #endregion
// #region 4) Previously parried or previously blocked bias.
//                 if(ownerCombatHandler.attacks[i].attackProperty == AttackProperty.Light){
//                     potentialAttackStructuresW[i] *= ownerCombatHandler.lastAttackReception == AttackReception.Parried ? 1-probabilityFactors.previouslyParriedBias:1;
//                 }
//                 else if(ownerCombatHandler.attacks[i].attackProperty == AttackProperty.Heavy){
//                     potentialAttackStructuresW[i] *= ownerCombatHandler.lastAttackReception == AttackReception.Blocked ? 1-probabilityFactors.previouslyBlockedBias:1;
//                 }
//             }
// #endregion
#region 5) Normalization
            //We normalize the weights so that they sum to 1.
            float sum = 0;
            foreach(KeyValuePair<int, float> entry in potentialAttackStructuresW)
            {
                sum += entry.Value;
            }
            for(int i = 0; i < potentialAttackStructuresW.Count; i++)
            {
                float normalizedWeight = potentialAttackStructuresW.ElementAt(i).Value/sum;
                potentialAttackStructuresW[potentialAttackStructuresW.ElementAt(i).Key] = normalizedWeight;
            }
#endregion
#region 6) Set Next Attack
        
            SetNextAttack(RandomUtility.ReturnRandomWeightedElement(potentialAttackStructuresW.Keys.ToList(), potentialAttackStructuresW.Values.ToList()));
#endregion
        }
        private Vector2 GetDirection(AttackDirection attackDir, Vector2 vect)
        {
            Transform t = ownerCombatHandler.transform;
            //Debug.Log("is ownercombathandler null" + ownerCombatHandler != null);
            //Debug.Log("is direction null" + attackDir != null);
            return attackDir switch
            {
                AttackDirection.Front => t.right,
                AttackDirection.Back => -t.right,
                AttackDirection.Up => t.up,
                AttackDirection.Down => -t.up,
                _ => vect //return Identity for the angle
            };
        }
        private void SetNextAttack(int nextAttack)
        {
            // if(nextAttack < 0 || nextAttack >= ownerCombatHandler.attacks.Count)
            // {
            //     Debug.LogError("Next attack is out of bounds");
            //     return;
            // }
            // if(debugNode)
            // {
            //     Debug.Log("Next attack is " + ownerCombatHandler.attacks[nextAttack].name);
            // }
            // ownerCombatHandler.nextAttackIndex = nextAttack;
            // if(ownerCombatHandler.IsAttacking())
            // {
            //     Debug.LogWarning("Trying to set a new attack even though enemy is already attacking");
            // }
            // ownerCombatHandler.SwitchToNextAttack();
        }
        protected override NodeState Evaluate()
        {
            // if(ownerCombatHandler.currentAttackIndex >= 0)
            // {
            //     if(debugNode) Debug.Log("ChooseNextAttackNode Success");
            //     // nextAttack = nextAttackStructure.attack;
            //     return NodeState.SUCCESS;
            // }
            // else
            // {
            //     if(debugNode) Debug.Log("ChooseNextAttackNode failed");
                
            //     return NodeState.FAIL;
            // }
            return NodeState.FAIL;
        }
        public override void OnDrawGizmos()
        {
            /*Vector2 playerPos = Player.instance.transform.position;
            Vector2 enemyPos = ownerCombatHandler.transform.position;
            Vector2 vect = enemyPos - playerPos;
            Vector2 relativeVect = Quaternion.AngleAxis(Vector2.Angle(Vector3.up, ownerCombatHandler.transform.up),Vector3.forward)*vect;
            Gizmos.DrawLine(enemyPos, enemyPos+vect);
            Gizmos.DrawLine(enemyPos, enemyPos+relativeVect);*/
        }
    }
}
