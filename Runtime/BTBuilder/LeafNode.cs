namespace BehaviourTreeNS
{
    [System.Serializable]
    public abstract class LeafNode : Node
    {
        protected string animName;
        protected override void OnEntry() 
        {
            //animator.SetTrigger(animName);
            base.OnEntry();
        }
        
        protected override void OnExitOverride()
        {
            //Debug.Log("current behaviour overriden");
            base.OnExitOverride();
        }
        // public void SetAnimator(Animator _animator)
        // {
        //     _animator = animator;
        // }
    }
}