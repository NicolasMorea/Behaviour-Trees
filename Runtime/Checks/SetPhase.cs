using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class SetPhase : CheckNode
    {
        public override string nodeDescription { get => "Set the phase of a phaser node"; }
        public string phaserName;
        
        [Header("Classic Phase")]
        // public EnemyPhases classicPhase;

        [Header("Custom Phase")]
        public bool customPhase = false;
        public bool customPhaseForceEntry = false;
        public int customPhaseIndex = 0;
        protected override NodeState Evaluate()
        {
            if(customPhase)
            {
                // if(debugNode) Debug.Log("Setting phase " + customPhaseIndex + " for phaser " + phaserName);
                // GetContext().SetCustomPhase(phaserName, customPhaseIndex);
            }
            else
            {
                // if(debugNode) Debug.Log("Setting phase " + classicPhase + " for phaser " + phaserName);
                // GetContext().SetState(classicPhase, customPhaseForceEntry);
            }
            state = NodeState.SUCCESS;
            return state;
        }
    }
}
