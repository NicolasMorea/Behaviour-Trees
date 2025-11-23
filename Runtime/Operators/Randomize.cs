using Utilities;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace BehaviourTreeNS
{
    [System.Serializable]
    //Executes one random node out of a selection of nodes
    public class Randomize : OperatorNode
    {
        [Range(0, 1), SerializeField] private List<float> weights;
        public override void OnStart()
        {
            weights = RandomUtility.CheckIfCorrectWeights(weights, children.Count);
        }
        protected override NodeState Evaluate()
        {
            return RandomUtility.ReturnRandomWeightedElement(children, weights).Visit();
        }
    }
}