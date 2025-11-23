using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTreeNS
{
    public enum WaitUntilType
    {
        FixedPeriod,
        UntilEndTrigger,
    }


    [System.Serializable]
    public class Wait : LeafNode
    {
        [Tooltip("velocity is set to 0 when waiting"), SerializeField] private bool staticWait;

        public WaitUntilType waitUntilType = WaitUntilType.FixedPeriod;
        public float duration = 1;
        // public bool animFinished;
        public bool randomWait;
        public float randomWaitRangeInf, randomWaitRangeMax;
        float startTime = 0f;
        float animTime = 0f;
        // bool WaitOneFrame = false; // TODO changer ca c est moche, c est pour attendre une frame et etre sur qu on va recup le temps de la bonne anim
        // private Rigidbody2D RB;
        // private bool hasEndTriggered = false;
        public override void OnStart()
        {
            // RB = GetContext().RB;
            // set isAnimFinished to true on treeOwner.AnimFinished
            // treeOwner.AnimFinished += FinishAnim;
            // GetContext().OnEndTrigger += EndTrigger;
        }
        protected override void OnCheck()
        {
            // isActive = true;
            
            startTime = Time.time;
            if(randomWait)
            {
                duration = Random.Range(randomWaitRangeInf, randomWaitRangeMax);
            }
            if(staticWait)
            {
                treeOwner.HorizontalVelocity = 0;
                treeOwner.VerticalVelocity = 0;
            }
            if(waitUntilType == WaitUntilType.UntilEndTrigger)
            {
                animTime = GetContext().enemyAnimHandler.GetAnimLength();
                if(debugNode) Debug.Log("Wait node will wait " + animTime + " for clip " + GetContext().enemyAnimHandler.GetCurrentClipName() + " beginnig at " + startTime);
                // WaitOneFrame = true;
                
                // hasEndTriggered = false;
            }
        }
        // private void EndTrigger()
        // {
        //     if(waitUntilType == WaitUntilType.UntilEndTrigger && isActive)
        //     {
        //         hasEndTriggered = true;
        //         return;
        //     }
        //     // isAnimFinished = true;
        // }
        protected override void OnExitOverride()
        {
            // isActive = false;
            startTime = -duration;
            base.OnExitOverride();
        }
        protected override NodeState Evaluate()
        {
            // if(waitUntilType == WaitUntilType.UntilEndTrigger)
            // {
            //     Debug.Log("anim time : " + GetContext().animHandler.GetAnimLength() + " for clip " + GetContext().animHandler.GetCurrentClipName() + " at " + Time.time);
            // }
            switch (waitUntilType)
            {
                case WaitUntilType.FixedPeriod:
                    float timeRemaining = Time.time - startTime;
                    if (timeRemaining > duration)
                    {
                        state = NodeState.SUCCESS;
                        return state;
                    }
                    state = NodeState.RUNNING;
                    return state;
                case WaitUntilType.UntilEndTrigger:
                    float CurrentAnimTime = GetContext().enemyAnimHandler.GetAnimLength();
                    if(animTime != CurrentAnimTime)
                    {
                        animTime = CurrentAnimTime;
                        if(debugNode) Debug.LogWarning("after "+ (Time.time - startTime) + " wait node detected new clip " + GetContext().enemyAnimHandler.GetCurrentClipName() +  " with length " + CurrentAnimTime);
                    }
                    // if(hasEndTriggered)
                    // {
                    //     state = NodeState.SUCCESS;
                    //     hasEndTriggered = false;
                    // }
                    if(Time.time - startTime > animTime)
                    {
                        if(debugNode) Debug.Log("Wait end trigger at "+ (Time.time - startTime) + " seconds, out anim is " + GetContext().enemyAnimHandler.GetCurrentClipName());
                        state = NodeState.SUCCESS;
                    }
                    else
                    {
                        state = NodeState.RUNNING;
                    }
                    return state;
                    // if(isAnimFinished)
                    // {
                    //     isAnimFinished = false;
                    //     state = NodeState.SUCCESS;
                    //     return state;
                    // }
                    // else
                    // {
                    //     state = NodeState.RUNNING;
                    //     return state;
                    // }
                default:
                    return NodeState.FAIL;
            }
        }
    }
}
