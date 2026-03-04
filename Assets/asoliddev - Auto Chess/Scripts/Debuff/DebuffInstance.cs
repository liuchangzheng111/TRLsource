using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Debuff运行时实例
/// </summary>
[System.Serializable]
public class DebuffInstance
{
    public DebuffData debuffData;
    public float remainingTime;
    public int stackCount;
    public ChessPiece source;  // Debuff来源（可选）
    public float appliedTime;  // 应用时间
    
    // 效果实例列表
    private List<IDebuffEffect> _activeEffects = new List<IDebuffEffect>();
    
    public DebuffInstance(DebuffData data, ChessPiece target, ChessPiece source = null)
    {
        debuffData = data;
        remainingTime = data != null ? data.baseDuration : 0f;
        stackCount = 1;
        this.source = source;
        appliedTime = Time.time;
        
        // 初始化效果（暂时留空，等效果系统实现后再完善）
        // InitializeEffects(target);
    }
    
    /// <summary>
    /// 初始化效果
    /// </summary>
    public void InitializeEffects(ChessPiece target)
    {
        if (debuffData == null || debuffData.effects == null || target == null) return;
        
        foreach (var effectData in debuffData.effects)
        {
            // 暂时留空，等DebuffEffectFactory实现后再调用
            // var effect = DebuffEffectFactory.CreateEffect(effectData, target, this);
            // if (effect != null)
            // {
            //     _activeEffects.Add(effect);
            // }
        }
    }
    
    /// <summary>
    /// 更新Debuff（每帧调用）
    /// </summary>
    public void Update(float deltaTime)
    {
        remainingTime -= deltaTime;
        
        // 更新所有效果
        foreach (var effect in _activeEffects)
        {
            if (effect != null)
            {
                effect.Update(deltaTime);
            }
        }
    }
    
    /// <summary>
    /// 应用效果
    /// </summary>
    public void ApplyEffects()
    {
        foreach (var effect in _activeEffects)
        {
            if (effect != null)
            {
                effect.Apply();
            }
        }
    }
    
    /// <summary>
    /// 移除效果
    /// </summary>
    public void RemoveEffects()
    {
        foreach (var effect in _activeEffects)
        {
            if (effect != null)
            {
                effect.Remove();
            }
        }
        _activeEffects.Clear();
    }
    
    /// <summary>
    /// 检查是否过期
    /// </summary>
    public bool IsExpired()
    {
        return remainingTime <= 0f;
    }
    
    /// <summary>
    /// 叠加Debuff
    /// </summary>
    public void Stack(DebuffInstance other)
    {
        if (debuffData == null || other == null || other.debuffData == null) return;
        
        if (debuffData.refreshOnStack)
        {
            // 刷新持续时间
            remainingTime = debuffData.baseDuration;
        }
        else
        {
            // 叠加时间
            remainingTime += other.remainingTime;
        }
        
        // 增加层数
        stackCount = Mathf.Min(stackCount + 1, debuffData.maxStackCount);
    }
    
    /// <summary>
    /// 添加效果实例（供效果系统调用）
    /// </summary>
    public void AddEffect(IDebuffEffect effect)
    {
        if (effect != null && !_activeEffects.Contains(effect))
        {
            _activeEffects.Add(effect);
        }
    }
    
    /// <summary>
    /// 移除效果实例（供效果系统调用）
    /// </summary>
    public void RemoveEffect(IDebuffEffect effect)
    {
        if (effect != null)
        {
            _activeEffects.Remove(effect);
        }
    }
}
