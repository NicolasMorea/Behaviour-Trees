using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{

    [System.Serializable]
    public abstract class OperatorNode : Node
    {
        [HideInInspector]
        [SerializeReference]
        public List<Node> children = new List<Node>();
        public virtual string GetCustomChildName(int index){
            return "";
        }
        public override List<Node> GetChildren()
        {
            List<Node> childrenList = new List<Node>();
            if (children != null)
                return children;
            return childrenList;
        }
    }
}