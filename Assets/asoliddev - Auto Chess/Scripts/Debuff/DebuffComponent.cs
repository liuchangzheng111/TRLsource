using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Debuff组件 - 管理棋子的Debuff
/// </summary>
[RequireComponent(typeof(ChessPiece))]
public class DebuffComponent : MonoBehaviour
{
    private ChessPiece _chessPiece;
    private ImmunitySystem _immunitySystem;
    
    // 当前激活的Debuff字典（Key: DebuffData的实例ID或名称，Value: DebuffInstance）
    private Dictionary<string, DebuffInstance> _activeDebuffs = new Dictionary<string, DebuffInstance>();
    
    // 属性
    public Dictionary<string, DebuffInstance> ActiveDebuffs => new Dictionary<string, DebuffInstance>(_activeDebuffs);
    public int ActiveDebuffCount => _activeDebuffs.Count;
    
    private void Awake()
    {
        _chessPiece = GetComponent<ChessPiece>();
        // ImmunitySystem已创建，但功能将在第三阶段完善
        _immunitySystem = new ImmunitySystem(_chessPiece);
    }
    
    private void Start()
    {
        // 订阅事件
        SubscribeToEvents();
    }
    
    private void Update()
    {
        // 更新所有Debuff
        UpdateDebuffs(Time.deltaTime);
    }
    
    private void OnDestroy()
    {
        // 清理所有Debuff
        ClearAllDebuffs();
        UnsubscribeFromEvents();
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeath, OnChessPieceDeath);
            EventSystem.Instance.Subscribe(GameEventType.BattleEnd, OnBattleEnd);
        }
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceDeath, OnChessPieceDeath);
            EventSystem.Instance.Unsubscribe(GameEventType.BattleEnd, OnBattleEnd);
        }
    }
    
    /// <summary>
    /// 添加Debuff
    /// </summary>
    /// <param name="debuffData">Debuff数据</param>
    /// <param name="source">来源棋子（可选）</param>
    /// <returns>是否成功添加</returns>
    public bool AddDebuff(DebuffData debuffData, ChessPiece source = null)
    {
        if (debuffData == null || _chessPiece == null) return false;
        
        // 检查免疫（第三阶段完善功能）
        if (_immunitySystem != null && _immunitySystem.IsImmuneTo(debuffData.debuffType))
        {
            Debug.Log($"{_chessPiece.Data.chessName} 免疫 {debuffData.displayName}");
            return false;
        }
        
        string debuffKey = GetDebuffKey(debuffData);
        
        // 检查是否已存在
        if (_activeDebuffs.ContainsKey(debuffKey))
        {
            var existingDebuff = _activeDebuffs[debuffKey];
            
            // 检查是否可以叠加
            if (debuffData.canStack)
            {
                // 叠加Debuff
                existingDebuff.Stack(new DebuffInstance(debuffData, _chessPiece, source));
                PublishDebuffStacked(debuffData, existingDebuff.stackCount);
            }
            else
            {
                // 刷新持续时间
                existingDebuff.remainingTime = debuffData.baseDuration;
                PublishDebuffRefreshed(debuffData);
            }
            
            return true;
        }
        
        // 检查高级Debuff替换低级
        if (debuffData.debuffLevel > 1)
        {
            string baseKey = GetBaseDebuffKey(debuffData);
            if (_activeDebuffs.ContainsKey(baseKey))
            {
                var lowerDebuff = _activeDebuffs[baseKey];
                if (lowerDebuff.debuffData.debuffLevel < debuffData.debuffLevel)
                {
                    // 移除低级Debuff
                    RemoveDebuff(baseKey);
                }
            }
        }
        
        // 创建新的Debuff实例
        var debuffInstance = new DebuffInstance(debuffData, _chessPiece, source);
        _activeDebuffs[debuffKey] = debuffInstance;
        
        // 初始化效果（第二阶段实现）
        debuffInstance.InitializeEffects(_chessPiece);
        
        // 应用效果
        debuffInstance.ApplyEffects();
        
        // 发布事件
        PublishDebuffApplied(debuffData);
        
        return true;
    }
    
    /// <summary>
    /// 移除Debuff
    /// </summary>
    /// <param name="debuffData">Debuff数据</param>
    public void RemoveDebuff(DebuffData debuffData)
    {
        if (debuffData == null) return;
        
        string debuffKey = GetDebuffKey(debuffData);
        RemoveDebuff(debuffKey);
    }
    
    /// <summary>
    /// 移除Debuff（内部方法）
    /// </summary>
    private void RemoveDebuff(string debuffKey)
    {
        if (!_activeDebuffs.ContainsKey(debuffKey)) return;
        
        var debuffInstance = _activeDebuffs[debuffKey];
        var debuffData = debuffInstance.debuffData;
        
        // 移除效果
        debuffInstance.RemoveEffects();
        
        // 从字典中移除
        _activeDebuffs.Remove(debuffKey);
        
        // 发布事件
        PublishDebuffRemoved(debuffData);
    }
    
    /// <summary>
    /// 清除所有Debuff
    /// </summary>
    public void ClearAllDebuffs()
    {
        var debuffKeys = new List<string>(_activeDebuffs.Keys);
        foreach (var key in debuffKeys)
        {
            RemoveDebuff(key);
        }
    }
    
    /// <summary>
    /// 检查是否有指定类型的Debuff
    /// </summary>
    public bool HasDebuff(DebuffType debuffType)
    {
        foreach (var kvp in _activeDebuffs)
        {
            if (kvp.Value.debuffData.debuffType == debuffType)
            {
                return true;
            }
        }
        return false;
    }
    
    /// <summary>
    /// 获取指定类型的Debuff实例
    /// </summary>
    public DebuffInstance GetDebuff(DebuffType debuffType)
    {
        foreach (var kvp in _activeDebuffs)
        {
            if (kvp.Value.debuffData.debuffType == debuffType)
            {
                return kvp.Value;
            }
        }
        return null;
    }
    
    /// <summary>
    /// 更新所有Debuff
    /// </summary>
    private void UpdateDebuffs(float deltaTime)
    {
        var expiredDebuffs = new List<string>();
        
        foreach (var kvp in _activeDebuffs)
        {
            kvp.Value.Update(deltaTime);
            
            if (kvp.Value.IsExpired())
            {
                expiredDebuffs.Add(kvp.Key);
            }
        }
        
        // 移除过期的Debuff
        foreach (var key in expiredDebuffs)
        {
            RemoveDebuff(key);
        }
    }
    
    /// <summary>
    /// 获取Debuff的键值
    /// </summary>
    private string GetDebuffKey(DebuffData debuffData)
    {
        // 使用DebuffData的实例ID或名称作为键
        return debuffData.name;
    }
    
    /// <summary>
    /// 获取基础Debuff键值（用于高级Debuff替换）
    /// </summary>
    private string GetBaseDebuffKey(DebuffData debuffData)
    {
        // 返回基础类型的键（不包含等级）
        return debuffData.debuffType.ToString();
    }
    
    /// <summary>
    /// 事件回调：棋子死亡
    /// </summary>
    private void OnChessPieceDeath(object data)
    {
        if (data is ChessPiece chess && chess == _chessPiece)
        {
            ClearAllDebuffs();
        }
    }
    
    /// <summary>
    /// 事件回调：战斗结束
    /// </summary>
    private void OnBattleEnd(object data)
    {
        // 战斗结束时清除所有Debuff（可选，根据需求决定）
        // ClearAllDebuffs();
    }
    
    #region 事件发布
    
    private void PublishDebuffApplied(DebuffData debuffData)
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.DebuffApplied, new DebuffEventData
            {
                chessPiece = _chessPiece,
                debuffData = debuffData
            });
        }
    }
    
    private void PublishDebuffRemoved(DebuffData debuffData)
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.DebuffRemoved, new DebuffEventData
            {
                chessPiece = _chessPiece,
                debuffData = debuffData
            });
        }
    }
    
    private void PublishDebuffStacked(DebuffData debuffData, int stackCount)
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.DebuffStacked, new DebuffStackEventData
            {
                chessPiece = _chessPiece,
                debuffData = debuffData,
                stackCount = stackCount
            });
        }
    }
    
    private void PublishDebuffRefreshed(DebuffData debuffData)
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.DebuffRefreshed, new DebuffEventData
            {
                chessPiece = _chessPiece,
                debuffData = debuffData
            });
        }
    }
    
    #endregion
}
