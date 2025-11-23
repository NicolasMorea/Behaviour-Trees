using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    public enum StateNodePossibilites
    {
        EntryState,
        HitState,
        DeathState
    }
    
    public class StateNode: OperatorNode
    {
        public List<StateNodePossibilites> stateNames;
        public int defaultState = 0;
        protected int current = 0;
        protected int previous = -1;
        protected override NodeState Evaluate()
        {
            CheckChange();
            previous = current;
            state = children[current].Visit();
            return state;
        }
        private void OnValidate() 
        {
            if(defaultState >= stateNames.Count)
            {
                defaultState = 0;
            }
        }
        public override void OnStart()
        {
            current = defaultState;
            previous = -1;
            // GetContext().OnHit += () => ChangeState(StateNodePossibilites.HitState);
            // GetContext().OnDeath += () => ChangeState(StateNodePossibilites.DeathState);
            base.OnStart();
        }

        protected void ChangeState(StateNodePossibilites state)
        {

        }
        public override string GetCustomChildName(int index)
        {
            if(index < stateNames.Count)
            {
                return stateNames[index].ToString();
            }
            else
            {
                return "error";
            }
        }
        private void CheckChange(){
            if (previous != current && previous != -1) 
            {
                children[previous].Abort();
            }
        }
    }
}
