using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS {
    [System.Serializable]
    public abstract class DecoratorNode : Node {

        [SerializeReference]
        [HideInInspector] 
        public Node child;
        public override List<Node> GetChildren(){
            List<Node> childrenList = new List<Node>();
            if(child != null)
                childrenList.Add(child);
            return childrenList;
        }
    }
}
