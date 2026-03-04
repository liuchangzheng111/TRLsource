using UnityEngine;

/// <summary>
/// 攻击结果 - 存储攻击计算的结果信息
/// </summary>
[System.Serializable]
public class AttackResult
{
    /// <summary>
    /// 攻击是否成功
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// 伤害类型
    /// </summary>
    public Action DamageType { get; set; }
    
    /// <summary>
    /// 基础伤害值
    /// </summary>
    public float BaseDamage { get; set; }
    
    /// <summary>
    /// 最终伤害值（考虑防御后）
    /// </summary>
    public float FinalDamage { get; set; }
    
    /// <summary>
    /// 护盾伤害
    /// </summary>
    public float ShieldDamage { get; set; }
    
    /// <summary>
    /// 生命值伤害
    /// </summary>
    public float HealthDamage { get; set; }
    
    /// <summary>
    /// 是否暴击
    /// </summary>
    public bool IsCritical { get; set; }
    
    /// <summary>
    /// 目标棋子
    /// </summary>
    public ChessPiece Target { get; set; }
    
    /// <summary>
    /// 失败的攻击结果
    /// </summary>
    public static AttackResult Failed => new AttackResult { Success = false };
    
    /// <summary>
    /// 获取伤害信息字符串（用于调试）
    /// </summary>
    public string GetDamageInfo()
    {
        if (!Success)
        {
            return "Attack Failed";
        }
        
        string criticalText = IsCritical ? " [CRITICAL]" : "";
        return $"{DamageType}: {BaseDamage} -> {FinalDamage} (Shield: {ShieldDamage}, Health: {HealthDamage}){criticalText}";
    }
}

