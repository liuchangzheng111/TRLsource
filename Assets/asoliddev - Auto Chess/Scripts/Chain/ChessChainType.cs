using UnityEngine;

/// <summary>
/// 羁绊类型 - ScriptableObject资源
/// </summary>
[CreateAssetMenu(fileName = "NewChessChainType", menuName = "AutoChess/Chess Chain Type", order = 2)]
public class ChessChainType : ScriptableObject
{
    [Header("基础信息")]
    [Tooltip("羁绊显示名称")]
    public string displayName = "羁绊名称";
    
    [Tooltip("羁绊图标")]
    public Sprite icon;

    [Tooltip("描述文本")]
    [TextArea(2, 4)]
    public string description;

    [Tooltip("层级文本")]
    public string[] chainLevelDescription;

    [Header("羁绊配置")]
    [Tooltip("羁绊配置数据")]
    public ChessChain chain;
    
    [Header("显示设置")]
    [Tooltip("是否为特殊羁绊（特殊羁绊会优先显示在列表前面）")]
    public bool isSpecialChain = false;
    
    /// <summary>
    /// 获取当前激活的羁绊等级
    /// </summary>
    /// <param name="chessCount">当前该羁绊类型的棋子数量</param>
    /// <returns>激活的等级（0表示未激活）</returns>
    public int GetActiveLevel(int chessCount)
    {
        if (chain == null)
        {
            return 0;
        }
        
        return chain.GetActiveLevel(chessCount);
    }
    
    /// <summary>
    /// 检查是否激活了指定等级
    /// </summary>
    /// <param name="chessCount">当前该羁绊类型的棋子数量</param>
    /// <param name="level">要检查的等级（1-based）</param>
    /// <returns>是否激活</returns>
    public bool IsLevelActive(int chessCount, int level)
    {
        if (chain == null)
        {
            return false;
        }
        
        return chain.IsLevelActive(chessCount, level);
    }
}
