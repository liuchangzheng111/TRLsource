using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 棋子的护盾管理器（支持多来源护盾）
/// </summary>
public class ChessShield
{
    /// <summary>
    /// 单个护盾实例
    /// </summary>
    private class ShieldInstance
    {
        /// <summary>
        /// 护盾唯一来源标识
        /// </summary>
        public string sourceId;

        /// <summary>
        /// 护盾初始总数值
        /// </summary>
        public float totalValue;

        /// <summary>
        /// 护盾当前剩余数值
        /// </summary>
        public float currentValue;

        /// <summary>
        /// 护盾持续时间（秒，0表示永久存在直到被打破）
        /// </summary>
        public float duration;

        /// <summary>
        /// 护盾剩余时间（秒）
        /// </summary>
        public float remainingTime;

        /// <summary>
        /// 护盾是否已过期
        /// </summary>
        public bool IsExpired => duration > 0 && remainingTime <= 0;
    }

    /// <summary>
    /// 所有活跃的护盾实例（未过期且未被打破）
    /// </summary>
    private List<ShieldInstance> activeShields = new List<ShieldInstance>();

    /// <summary>
    /// 当前总护盾值（所有活跃护盾剩余值之和）
    /// </summary>
    public float TotalCurrentShield => activeShields.Sum(s => s.currentValue);

    /// <summary>
    /// 当前总护盾最大值（所有活跃护盾最大值之和）
    /// </summary>
    public float TotalMaxShield => activeShields.Sum(s => s.totalValue);

    /// <summary>
    /// 添加护盾（支持多来源）
    /// </summary>
    /// <param name="sourceId">护盾来源标识（同一来源用相同ID）</param>
    /// <param name="amount">护盾数值</param>
    /// <param name="duration">持续时间（0表示永久）</param>
    /// <param name="behavior">同一来源的护盾行为：叠加/覆盖/刷新持续时间</param>
    public void AddShield(string sourceId, float amount, float duration, ShieldBehavior behavior = ShieldBehavior.Overwrite)
    {
        if (amount <= 0) return;

        //查找同一来源的已有护盾
        var existingShield = activeShields.FirstOrDefault(s => s.sourceId == sourceId);

        if (existingShield != null)
        {
            //处理同一来源的护盾行为
            switch (behavior)
            {
                case ShieldBehavior.Overwrite: //覆盖：直接替换数值和时间
                    existingShield.totalValue = amount;
                    existingShield.currentValue = amount;
                    existingShield.duration = duration;
                    existingShield.remainingTime = duration;
                    break;
                case ShieldBehavior.RefreshDuration: //仅刷新持续时间，数值不变
                    existingShield.remainingTime = duration;
                    existingShield.duration = duration; 
                    break;
                case ShieldBehavior.RefreshOrOverlay: //刷新时间+叠加数值
                    existingShield.totalValue += amount;
                    existingShield.currentValue += amount;
                    existingShield.remainingTime = duration; //刷新持续时间
                    existingShield.duration = duration;
                    break;
            }
        }
        else
        {
            //新增护盾实例
            activeShields.Add(new ShieldInstance
            {
                sourceId = sourceId,
                totalValue = amount,
                currentValue = amount,
                duration = duration,
                remainingTime = duration
            });
        }

        // 此处可添加护盾视觉效果逻辑（如按来源显示不同特效）
        // UpdateShieldVisuals();
    }

    /// <summary>
    /// 每帧更新护盾（处理过期）
    /// </summary>
    /// <param name="deltaTime">帧间隔时间</param>
    public void Update(float deltaTime)
    {
        //移除已过期的护盾
        activeShields.RemoveAll(s => s.IsExpired);

        //更新剩余时间（只处理有持续时间的护盾）
        foreach (var shield in activeShields.Where(s => s.duration > 0))
        {
            shield.remainingTime -= deltaTime;
        }
    }

    /// <summary>
    /// 吸收伤害（从护盾中扣除，返回未被吸收的伤害）
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="absorbOrder">吸收顺序（先加先扣/后加先扣）</param>
    /// <returns>未被护盾吸收的剩余伤害</returns>
    public float AbsorbDamage(float damage, ShieldAbsorbOrder absorbOrder = ShieldAbsorbOrder.OldestFirst)
    {
        float remainingDamage = damage;
        if (remainingDamage <= 0 || activeShields.Count == 0)
            return remainingDamage;

        //按吸收顺序排序护盾（创建临时列表避免修改原集合）
        var shieldsToAbsorb = absorbOrder == ShieldAbsorbOrder.OldestFirst
            ? new List<ShieldInstance>(activeShields)                           //先加的先扣
            : new List<ShieldInstance>(activeShields.AsEnumerable().Reverse()); //后加的先扣

        foreach (var shield in shieldsToAbsorb)
        {
            if (remainingDamage <= 0) break;

            //护盾吸收伤害
            if (shield.currentValue >= remainingDamage)
            {
                shield.currentValue -= remainingDamage;
                remainingDamage = 0;
            }
            else
            {
                remainingDamage -= shield.currentValue;
                shield.currentValue = 0; //护盾被打破
            }
        }

        //移除已打破的护盾（currentValue为0）
        activeShields.RemoveAll(s => s.currentValue <= 0);

        return remainingDamage;
    }

    /// <summary>
    /// 移除特定来源的护盾
    /// </summary>
    /// <param name="sourceId">来源标识</param>
    public void RemoveShieldBySource(string sourceId)
    {
        activeShields.RemoveAll(s => s.sourceId == sourceId);

        //移除对应视觉效果
        //RemoveShieldVisualBySource(sourceId);
    }

    /// <summary>
    /// 重置所有护盾（全部清除）
    /// </summary>
    public void Reset()
    {
        activeShields.Clear();

        //清除所有视觉效果
        //ClearAllShieldVisuals();
    }

    /// <summary>
    /// 获取特定来源的护盾剩余值（用于特殊逻辑判断）
    /// </summary>
    public float GetShieldValueBySource(string sourceId)
    {
        return activeShields.FirstOrDefault(s => s.sourceId == sourceId)?.currentValue ?? 0;
    }

    /// <summary>
    /// 同一来源护盾的处理行为
    /// </summary>
    public enum ShieldBehavior
    {
        Overwrite,       //覆盖（替换数值和时间）
        RefreshDuration, //仅刷新持续时间（数值不变）
        RefreshOrOverlay //刷新时间并叠加数值（默认）
    }

    /// <summary>
    /// 护盾吸收伤害的顺序
    /// </summary>
    public enum ShieldAbsorbOrder
    {
        OldestFirst,  //先添加的护盾先吸收
        NewestFirst   //后添加的护盾先吸收
    }
}