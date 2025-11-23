using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public struct PhaseType
    {
        // public EnemyPhases state;
        public int index;
    }
    [System.Serializable]
    public class Phases : OperatorNode
    {
        [Tooltip("int of the node, can be accessed with specific behaviour from the root node")] public string phaser_name = "name id";
        [Tooltip("intitial children executed")] public int initial = 0;
        public List<PhaseType> speicalPhases = new List<PhaseType>();
        protected int current = 0;
        protected int previous = -1;
        public override void OnStart()
        {
            if(phaser_name == "" || phaser_name == null)
            {
                Debug.LogError("BT error : Phases node has no phaser name");
                return;
            }
            foreach (PhaseType phase in speicalPhases)
            {
                if(phase.index >= children.Count || phase.index < 0)
                {
                    Debug.LogError("BT error : Phase index : " + phase.index + " is out of range for " + phaser_name + " with " + children.Count + " children");
                    return;
                }
            }
            // check if there are no duplicates of index in special phases
            for (int i = 0; i < speicalPhases.Count; i++)
            {
                for (int j = i + 1; j < speicalPhases.Count; j++)
                {
                    if(speicalPhases[i].index == speicalPhases[j].index)
                    {
                        // Debug.LogError("BT error : Duplicate phase index : " + speicalPhases[i].index + " in " + phaser_name + "for states " + speicalPhases[i].state + " and " + speicalPhases[j].state);
                        return;
                    }
                }
            }
            previous = -1;
            if (initial >= children.Count)
            {
                Debug.LogError("BT error : Initial phase index is out of range");
                initial = 0;
                return;
            }
            // GetContext().SetCustomPhase(phaser_name,initial);
            current = initial;
            base.OnStart();
        }

        // public void TrySetPhase(EnemyPhases state)
        // {
        //     foreach (PhaseType phase in speicalPhases)
        //     {
        //         if(phase.state == state)
        //         {
        //             Debug.Log("Setting phase to " + phase.index + " for " + phaser_name + " : Success");
    
        //             // GetContext().SetCustomPhase(phaser_name,phase.index);
        //             return;
        //         }
        //     }
        //     Debug.LogWarning("Phase " + state + " not found in " + phaser_name);
        // }

        protected override NodeState Evaluate()
        {
            previous = current;
            
            // current = GetContext().GetPhaserPhase(phaser_name);
            if(children.Count <= current)
            {
                Debug.LogError("BT error : Phase index is out of range");
                return NodeState.FAIL;
            }
            
            // current = GetContext().phasesIndex;
            // current = 0;
            // Debug.Log("current phase index : " + current);
            CheckChange();
            state = children[current].Visit();
            return state;
            // return NodeState.SUCCESS;
        }
        private void CheckChange()
        {
            if (previous != current && previous != -1) 
            {
                // Debug.Log("switching phase from " + previous + " to " + current);
                children[previous].Abort();
            }
        }
        public override string GetCustomChildName(int index)
        {
            foreach (PhaseType phase in speicalPhases)
            {
                if(phase.index == index)
                {
                    // return phase.state.ToString();
                }
            }
            return index.ToString();
        }
    }
}