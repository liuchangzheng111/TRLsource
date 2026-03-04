using UnityEngine;

/// <summary>
/// 羁绊配置数据 - 定义羁绊的激活条件和效果
/// </summary>
[System.Serializable]
public class ChessChain
{
    [Header("羁绊层级配置")]
    [Tooltip("羁绊层级数（最多支持多少层）")]
    public int chainLevelMax;
    
    [Tooltip("激活羁绊的层数数组（例如：[2, 4, 6, 8] 表示2个激活1级，4个激活2级等）")]
    public int[] chainEnable;

    [Header("羁绊颜色层级配置")]
    [Tooltip("羁绊颜色数（最多支持多少颜色）")]
    public int chainColorMax;

    [Tooltip("羁绊颜色改变的层数数组")]
    public int[] chainColorChange;

    [Header("效果配置")]
    [Tooltip("效果预制件（可选，用于视觉特效）")]
    public GameObject effectPrefab;
    
    /// <summary>
    /// 获取当前激活的羁绊等级
    /// </summary>
    /// <param name="chessCount">当前该羁绊类型的棋子数量</param>
    /// <returns>激活的等级（0表示未激活，1表示第1级，以此类推）</returns>
    public int GetActiveLevel(int chessCount)
    {
        if (chainEnable == null || chainEnable.Length == 0)
        {
            return 0;
        }
        
        // 从最高等级开始检查
        for (int i = chainEnable.Length - 1; i >= 0; i--)
        {
            if (chessCount >= chainEnable[i])
            {
                return i + 1; // 返回等级（1-based）
            }
        }
        
        return 0; // 未激活
    }
    
    /// <summary>
    /// 检查是否激活了指定等级
    /// </summary>
    /// <param name="chessCount">当前该羁绊类型的棋子数量</param>
    /// <param name="level">要检查的等级（1-based）</param>
    /// <returns>是否激活</returns>
    public bool IsLevelActive(int chessCount, int level)
    {
        if (level < 1 || level > chainEnable.Length)
        {
            return false;
        }
        
        int requiredCount = chainEnable[level - 1];
        return chessCount >= requiredCount;
    }
    
    /// <summary>
    /// 获取下一级所需的棋子数量
    /// </summary>
    /// <param name="chessCount">当前该羁绊类型的棋子数量</param>
    /// <returns>下一级所需的棋子数量，如果已满级则返回-1</returns>
    public int GetNextLevelRequirement(int chessCount)
    {
        int currentLevel = GetActiveLevel(chessCount);
        
        if (currentLevel >= chainEnable.Length)
        {
            return -1; // 已满级
        }
        
        return chainEnable[currentLevel];
    }
}
