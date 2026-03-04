using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 这个类用于检测攻击动画何时播放完毕
/// </summary>
public class AttackBehaviour : StateMachineBehaviour
{
    //当一个转换开始且状态机开始评估此状态时，调用 OnStateEnter
    //override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    //在 OnStateEnter 和 OnStateExit 回调之间的每个 Update 帧调用 OnStateUpdate
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    ///当一个转换结束且状态机完成对此状态的评估时，调用 OnStateExit
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Debug.Log("attack anim finished");

        animator.gameObject.transform.parent.GetComponent<ChessAnimation>().OnAttackAnimationFinished();
    }

    // 在 Animator.OnAnimatorMove() 之后立即调用 OnStateMove
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // 在 Animator.OnAnimatorIK() 之后立即调用 OnStateIK
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
