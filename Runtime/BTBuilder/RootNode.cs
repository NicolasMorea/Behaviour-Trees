using System.Collections;
using System.Collections.Generic;
using Combat;
using UnityEngine;

namespace BehaviourTreeNS {

    [System.Serializable]
    public class RootNode : Node {

        [SerializeReference]
        [HideInInspector]
        public Node child;
        // public int hitPhaserNodeIndex = 0;
        // public int hitPhaseIndex = 0;
        // public int stunPhaserNodeIndex = 0;
        // public int stunPhaseIndex = 0;
        // public int deathPhaserIndex = 0;
        // public int deathPhaseIndex = 0;
        //[SerializeField] protected bool hasDefaultNode;
        protected override NodeState Evaluate() {
            return child.Visit();
        }
        public override List<Node> GetChildren(){
            List<Node> childrenList = new List<Node>();
            if(child != null)
                childrenList.Add(child);
            return childrenList;
        }
    }
}