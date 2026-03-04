using UnityEngine;

/// <summary>
/// 治疗数据 - 用于传递治疗事件信息
/// </summary>
public class HealData
{
    /// <summary>
    /// 目标棋子
    /// </summary>
    public ChessPiece Target { get; set; }
    
    /// <summary>
    /// 治疗量
    /// </summary>
    public float Amount { get; set; }
    
    /// <summary>
    /// 实际治疗量（考虑最大生命值限制）
    /// </summary>
    public float ActualAmount { get; set; }
    
    /// <summary>
    /// 治疗来源（可选，用于标识治疗来源）
    /// </summary>
    public string Source { get; set; }
    
    public HealData(ChessPiece target, float amount, float actualAmount, string source = "")
    {
        Target = target;
        Amount = amount;
        ActualAmount = actualAmount;
        Source = source;
    }
}
