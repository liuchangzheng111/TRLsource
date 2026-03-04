using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 人口系统 - 管理可上场的棋子数量
/// </summary>
public class PopulationSystem
{
    private int _maxPopulation;
    private int _currentPopulation;
    private List<ChessPiece> _deployedChesses = new List<ChessPiece>();
    
    public int MaxPopulation => _maxPopulation;
    public int CurrentPopulation => _currentPopulation;
    public int AvailableSlots => _maxPopulation - _currentPopulation;
    public bool IsFull => _currentPopulation >= _maxPopulation;
    
    /// <summary>
    /// 设置最大人口（由等级系统调用）
    /// </summary>
    public void SetMaxPopulation(int maxPopulation)
    {
        _maxPopulation = maxPopulation;
        
        // 如果当前人口超过新上限，需要移除多余的棋子
        if (_currentPopulation > _maxPopulation)
        {
            int excess = _currentPopulation - _maxPopulation;
            RemoveExcessChesses(excess);
        }
        
        EventSystem.Instance?.Publish(GameEventType.PopulationChanged, new PopulationData
        {
            current = _currentPopulation,
            max = _maxPopulation
        });
    }
    
    /// <summary>
    /// 尝试部署棋子
    /// </summary>
    public bool TryDeployChess(ChessPiece chess)
    {
        if (chess == null) return false;
        if (IsFull) return false;
        if (_deployedChesses.Contains(chess)) return false;
        
        _deployedChesses.Add(chess);
        _currentPopulation++;
        
        EventSystem.Instance?.Publish(GameEventType.PopulationChanged, new PopulationData
        {
            current = _currentPopulation,
            max = _maxPopulation
        });
        
        return true;
    }
    
    /// <summary>
    /// 移除棋子
    /// </summary>
    public bool RemoveChess(ChessPiece chess)
    {
        if (chess == null) return false;
        if (!_deployedChesses.Contains(chess)) return false;
        
        _deployedChesses.Remove(chess);
        _currentPopulation = Mathf.Max(0, _currentPopulation - 1);
        
        EventSystem.Instance?.Publish(GameEventType.PopulationChanged, new PopulationData
        {
            current = _currentPopulation,
            max = _maxPopulation
        });
        
        return true;
    }
    
    /// <summary>
    /// 移除多余的棋子（当人口上限降低时）
    /// </summary>
    private void RemoveExcessChesses(int count)
    {
        // 从列表末尾移除（可以改为更智能的策略，比如移除最弱的棋子）
        for (int i = 0; i < count && _deployedChesses.Count > 0; i++)
        {
            var chess = _deployedChesses[_deployedChesses.Count - 1];
            RemoveChess(chess);
            
            // 将棋子移回备战席或出售
            // TODO: 实现将棋子移回备战席的逻辑
        }
    }
    
    /// <summary>
    /// 清空所有已部署的棋子
    /// </summary>
    public void Clear()
    {
        _deployedChesses.Clear();
        _currentPopulation = 0;
        
        EventSystem.Instance?.Publish(GameEventType.PopulationChanged, new PopulationData
        {
            current = _currentPopulation,
            max = _maxPopulation
        });
    }
    
    /// <summary>
    /// 获取所有已部署的棋子
    /// </summary>
    public List<ChessPiece> GetDeployedChesses()
    {
        return new List<ChessPiece>(_deployedChesses);
    }
}

/// <summary>
/// 人口数据（用于事件传递）
/// </summary>
public class PopulationData
{
    public int current;
    public int max;
}

