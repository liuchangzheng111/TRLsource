using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 棋子池 - 管理所有可购买的棋子及其稀有度
/// </summary>
public class ChessPool
{
    private Dictionary<ChessRarity, List<ChessData>> _chessPoolByRarity;
    private List<ChessData> _allChesses;
    
    /// <summary>
    /// 初始化棋子池
    /// </summary>
    public void Initialize(List<ChessData> allChesses)
    {
        _allChesses = allChesses ?? new List<ChessData>();
        _chessPoolByRarity = new Dictionary<ChessRarity, List<ChessData>>();
        
        // 初始化每个稀有度的列表
        foreach (ChessRarity rarity in System.Enum.GetValues(typeof(ChessRarity)))
        {
            _chessPoolByRarity[rarity] = new List<ChessData>();
        }
        
        // 根据费用分类棋子（费用对应稀有度）
        foreach (var chess in _allChesses)
        {
            ChessRarity rarity = GetRarityFromCost(chess.cost);
            if (_chessPoolByRarity.ContainsKey(rarity))
            {
                _chessPoolByRarity[rarity].Add(chess);
            }
        }
    }
    
    /// <summary>
    /// 根据费用获取稀有度
    /// </summary>
    private ChessRarity GetRarityFromCost(int cost)
    {
        cost = Mathf.Clamp(cost, 1, 5);
        return (ChessRarity)cost;
    }
    
    /// <summary>
    /// 根据商店等级和稀有度概率获取随机棋子
    /// </summary>
    public ChessData GetRandomChess(int shopLevel)
    {
        if (_allChesses == null || _allChesses.Count == 0)
        {
            Debug.LogWarning("ChessPool is empty!");
            return null;
        }
        
        // 根据商店等级计算各稀有度的出现概率
        float[] rarityProbabilities = GetRarityProbabilities(shopLevel);
        
        // 随机选择稀有度
        ChessRarity selectedRarity = SelectRarityByProbability(rarityProbabilities);
        
        // 从该稀有度的棋子列表中随机选择一个
        if (_chessPoolByRarity.ContainsKey(selectedRarity) && 
            _chessPoolByRarity[selectedRarity].Count > 0)
        {
            var chesses = _chessPoolByRarity[selectedRarity];
            return chesses[Random.Range(0, chesses.Count)];
        }
        
        // 如果该稀有度没有棋子，从所有棋子中随机选择
        return _allChesses[Random.Range(0, _allChesses.Count)];
    }
    
    /// <summary>
    /// 根据商店等级获取各稀有度的出现概率
    /// </summary>
    public float[] GetRarityProbabilities(int shopLevel)
    {
        // 概率表：[Common, Uncommon, Rare, Epic, Legendary]
        // 商店等级越高，高稀有度棋子出现概率越高
        float[][] probabilityTable = new float[][]
        {
            new float[] { 1.0f, 0.0f, 0.0f, 0.0f, 0.0f },               // 等级1: 100% 1费
            new float[] { 1.0f, 0.0f, 0.0f, 0.0f, 0.0f },               // 等级2: 100% 1费
            new float[] { 0.75f, 0.25f, 0.0f, 0.0f, 0.0f },             // 等级3: 75%  1费, 25%  2费
            new float[] { 0.55f, 0.30f, 0.15f, 0.0f, 0.0f },            // 等级4: 55%  1费, 30%  2费, 15%  3费
            new float[] { 0.45f, 0.33f, 0.20f, 0.02f, 0.0f },           // 等级5: 45%  1费, 33%  2费, 20%  3费, 2%  4费
            new float[] { 0.30f, 0.40f, 0.25f, 0.05f, 0.0f },           // 等级6: 30%  1费, 40%  2费, 25%  3费, 5%  4费
            new float[] { 0.19f, 0.30f, 0.35f, 0.15f, 0.01f },          // 等级7: 19%  1费, 30%  2费, 35%  3费, 15% 4费, 1%  5费
            new float[] { 0.18f, 0.25f, 0.32f, 0.22f, 0.03f },          // 等级8: 18%  1费, 25%  2费, 32%  3费, 22% 4费, 3%  5费
            new float[] { 0.10f, 0.15f, 0.25f, 0.35f, 0.15f },          // 等级9: 10%  1费, 15%  2费, 25%  3费, 35% 4费, 15% 5费
            new float[] { 0.05f, 0.10f, 0.20f, 0.40f, 0.25f }           // 等级10: 5%  1费, 10%  2费, 20%  3费, 40% 4费, 25% 5费
        };
        
        int levelIndex = Mathf.Clamp(shopLevel - 1, 0, probabilityTable.Length - 1);
        return probabilityTable[levelIndex];
    }
    
    /// <summary>
    /// 根据概率选择稀有度
    /// </summary>
    private ChessRarity SelectRarityByProbability(float[] probabilities)
    {
        float random = Random.Range(0f, 1f);
        float cumulative = 0f;
        
        for (int i = 0; i < probabilities.Length; i++)
        {
            cumulative += probabilities[i];
            if (random <= cumulative)
            {
                return (ChessRarity)(i + 1);
            }
        }
        
        // 默认返回1费
        return ChessRarity.Common;
    }
    
    /// <summary>
    /// 获取指定稀有度的所有棋子
    /// </summary>
    public List<ChessData> GetChessesByRarity(ChessRarity rarity)
    {
        if (_chessPoolByRarity.ContainsKey(rarity))
        {
            return new List<ChessData>(_chessPoolByRarity[rarity]);
        }
        return new List<ChessData>();
    }
    
    /// <summary>
    /// 获取所有棋子
    /// </summary>
    public List<ChessData> GetAllChesses()
    {
        return new List<ChessData>(_allChesses);
    }
}

