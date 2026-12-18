using UnityEngine;

public class AnimStateExitAction : StateMachineBehaviour
{
    [SerializeField]
    private string animIdPropertyName;

    [SerializeField]
    private int idleAnimId = 0;

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetInteger(animIdPropertyName, idleAnimId);
    }
}
