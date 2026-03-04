using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏数据配置 - 存储所有可用的棋子数据
/// </summary>
[CreateAssetMenu(fileName = "GameData", menuName = "AutoChess/Game Data")]
public class GameData : ScriptableObject
{
    [Header("棋子数据")]
    [Tooltip("所有可购买的棋子数据列表")]
    [SerializeField] private List<ChessData> _chessDataList = new List<ChessData>();
    
    /// <summary>
    /// 获取所有棋子数据
    /// </summary>
    public List<ChessData> GetAllChessData()
    {
        return new List<ChessData>(_chessDataList);
    }
    
    /// <summary>
    /// 获取指定费用的棋子数据
    /// </summary>
    public List<ChessData> GetChessDataByCost(int cost)
    {
        List<ChessData> result = new List<ChessData>();
        foreach (var chess in _chessDataList)
        {
            if (chess != null && chess.cost == cost)
            {
                result.Add(chess);
            }
        }
        return result;
    }
    
    /// <summary>
    /// 验证数据
    /// </summary>
    private void OnValidate()
    {
        // 注意：不在这里移除空引用，因为Unity编辑器在添加新元素时会先创建null元素
        // 如果立即删除，会导致无法添加新元素
        
        // 检查是否有重复的棋子
        HashSet<string> names = new HashSet<string>();
        foreach (var chess in _chessDataList)
        {
            if (chess != null)
            {
                if (names.Contains(chess.chessName))
                {
                    Debug.LogWarning($"Duplicate chess name found: {chess.chessName}");
                }
                else
                {
                    names.Add(chess.chessName);
                }
            }
        }
    }
    
    /// <summary>
    /// 清理空引用（在需要时手动调用，例如保存前）
    /// </summary>
    [ContextMenu("Clean Null References")]
    private void CleanNullReferences()
    {
        int removedCount = _chessDataList.RemoveAll(chess => chess == null);
        if (removedCount > 0)
        {
            Debug.Log($"Removed {removedCount} null references from chess data list.");
        }
    }
}

