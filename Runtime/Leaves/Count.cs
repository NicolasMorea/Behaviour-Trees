using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    [System.Serializable]
    public class Count : LeafNode
    {
        //Will return RUNNING if played n times 
        public int n = 1;
        //n = end count
        private int i = 0;
        //i = dynamic count

        protected override void OnEntry()
        {
            base.OnEntry();
            i = 0; //resets counter if Enters Node (and node has not been iterated in last frame)
        }
        protected override NodeState Evaluate()
        {
            i++;
            if(i<n)
            {
                return NodeState.RUNNING;
            }            
            else if(i == n)
            {
                return NodeState.FAIL; 
            }   
            i = 0;
            return NodeState.FAIL;
            //counter has ended. will return running on next entry.
        }
    }
}
