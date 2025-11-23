using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS {
    [System.Serializable]
    public class Supplement : OperatorNode {
        [Space(25)]
        public bool DoOnEntry;
        public int OnEntryChildIndex = 1;
        [Space(25)]
        public bool DoOnExitSuccess;
        public int OnExitSuccessChilIndex = 1;
        [Space(25)]
        public bool DoOnExitOverride;
        public int OnExitOverrideChildIndex  = 1;
        [Space(25)]
        public bool DoOnCheck;
        public int OnCheckChildIndex = 1;
        public override void OnStart(){
            if(children.Count < 2){
                Debug.LogError("Supplement node must have at least 2 chlidren");
            }
            base.OnStart();
        }
        protected override void OnCheck()
        {
            if(DoOnCheck){
                children[OnCheckChildIndex].Visit();
            }
            base.OnCheck();
        }

        protected override void OnEntry()
        {
            if(DoOnEntry){
                children[OnEntryChildIndex].Visit();
            }
            base.OnEntry();
        }

        protected override void OnExitOverride()
        {
            if(DoOnExitOverride){
                children[OnExitOverrideChildIndex].Visit();
            }
            base.OnExitOverride();
        }
        protected override void OnExitSuccess(){
            if(DoOnExitOverride){
                children[OnExitSuccessChilIndex].Visit();
            }
            base.OnExitSuccess();
        }

        

        protected override NodeState Evaluate() {
            return children[0].Visit();
        }

        public override string GetCustomChildName(int index){
            if(index == 0){
                return "Main";
            }
            string name = "";
            if(DoOnEntry && index == OnEntryChildIndex){
                name += "entry ";
            }
            if(DoOnCheck && index == OnCheckChildIndex){
                name += " check ";
            }
            if(DoOnExitOverride && index == OnExitOverrideChildIndex){
                name += " exitOver ";
            }
            if(DoOnExitSuccess && index == OnExitSuccessChilIndex){
                name += " exitSuc";
            }
            if(name != ""){
                return name;
            }
            return "error";
        }
    }
}