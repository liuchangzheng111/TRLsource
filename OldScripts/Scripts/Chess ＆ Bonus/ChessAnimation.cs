using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 控制棋子的动画
/// </summary>
public class ChessAnimation : MonoBehaviour
{

    private GameObject characterModel;
    private Animator animator;
    private ChessController ChessController;

    private Vector3 lastFramePosition;

    private float currentMovementSpeed = 0f;

    void Start()
    {
        //获取棋子模型
        characterModel = this.transform.Find("character").gameObject;
       
        //获取动画
        animator = characterModel.GetComponent<Animator>();
        ChessController = this.transform.GetComponent<ChessController>();
    }

    void Update()
    {
        //计算移动速度（使用平滑过渡）
        Vector3 currentPosition = transform.position;
        currentMovementSpeed = Vector3.Distance(currentPosition, lastFramePosition) / Time.deltaTime;

        //设置移动速度参数（与攻击速度分离）
        animator.SetFloat("movementSpeed", currentMovementSpeed);

        //存储最后一帧位置
        lastFramePosition = currentPosition;

        //同步攻击速度
        SetAttackSpeed(ChessController.attackSpeed);
    }

    /// <summary>
    /// 设置攻击动画速度（1.0 = 正常速度）
    /// </summary>
    public void SetAttackSpeed(float speed)
    {
        // 限制在合理范围内
        float  currentAttackSpeed = Mathf.Clamp(speed, 0.1f, 5f);

        //寒冷Debuff影响
        if (ChessController.debuffController.activeDebuffs.ContainsKey("寒冷1"))
        {
            currentAttackSpeed *= 0.8f;
        }
        else if (ChessController.debuffController.activeDebuffs.ContainsKey("寒冷2"))
        {
            currentAttackSpeed *= 0.6f;
        }
        else if (ChessController.debuffController.activeDebuffs.ContainsKey("寒冷3"))
        {
            currentAttackSpeed *= 0.4f;
        }

        //黑暗Debuff影响
        if (ChessController.debuffController.activeDebuffs.ContainsKey("黑暗1"))
        {
            currentAttackSpeed *= 0.8f;
        }
        else if (ChessController.debuffController.activeDebuffs.ContainsKey("黑暗2"))
        {
            currentAttackSpeed *= 0.6f;
        }
        else if (ChessController.debuffController.activeDebuffs.ContainsKey("黑暗3"))
        {
            currentAttackSpeed *= 0.4f;
        }

        // 设置动画速度参数
        animator.SetFloat("attackSpeed", currentAttackSpeed);
    }

    /// <summary>
    /// 执行攻击动画
    /// </summary>
    public void DoAttack(bool isAttacking)
    {
        animator.SetBool("isAttacking", isAttacking);

        // 重置攻击动画以确保每次攻击都能播放
        if (isAttacking)
        {
            animator.Play("Attack", -1, 0f);
        }
    }

    /// <summary>
    /// 攻击动画完成时调用
    /// </summary>
    public void OnAttackAnimationFinished()
    {
        animator.SetBool("isAttacking", false);

        ChessController.OnAttackAnimationFinished();

        //Debug.Log("OnAttackAnimationFinished");

    }

    /// <summary>
    /// 设置动画状态
    /// </summary>
    /// <returns></returns>
    public void IsAnimated(bool b)
    {
        animator.enabled = b;
    }
}
