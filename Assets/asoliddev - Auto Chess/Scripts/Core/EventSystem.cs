using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏事件类型枚举
/// </summary>
public enum GameEventType
{
    // 战斗事件
    BattleStart,                          // 战斗开始
    BattleEnd,                            // 战斗结束
    ChessPieceDeath,                      // 棋子死亡
    ChessPieceSpawn,                      // 棋子生成
    ChessPieceCombatStart,                // 棋子战斗开始
    ChessPieceReset,                      // 棋子重置
    PlayerTakeDamage,                     // 玩家受到伤害
    PlayerHealed,                         // 玩家治疗
    PlayerHPChanged,                      // 玩家血量变化
    
    // 经济事件
    GoldChanged,                          // 金币变化
    ShopRefreshed,                        // 商店刷新
    ChessPiecePurchased,                  // 棋子购买
    ChessPieceSold,                       // 棋子出售
    ExperiencePurchased,                  // 经验购买
    ExperienceAcquired,                   // 经验获得
    PlayerLevelUp,                        // 玩家升级
    PopulationChanged,                    // 人口变化
    
    // 部署事件
    ChessPieceAddedToInventory,           // 棋子添加到备战席
    ChessPieceRemovedFromInventory,       // 棋子从备战席移除
    ChessPieceDeployed,                   // 棋子部署到战场
    ChessPieceUndeployed,                 // 棋子从战场撤回
    
    // 棋子事件
    ChessPieceLevelUp,                    // 棋子升级
    EquipmentEquipped,                    // 装备装备
    EquipmentUnequipped,                  // 装备卸下
    
    // UI事件
    UIUpdate,                             // UI更新
    ShowChessInfo,                        // 显示棋子信息
    HideChessInfo,                        // 隐藏棋子信息
    
    // 羁绊事件
    ChainActivated,                       // 羁绊激活
    ChainDeactivated,                     // 羁绊失效
    ChainLevelChanged,                    // 羁绊等级变化
    
    // 战斗伤害事件
    DamageDealt,                          // 伤害造成（data: AttackResult）
    HealDealt,                            // 治疗造成（data: HealData）
    
    // Debuff事件
    DebuffApplied,                        // Debuff应用（data: DebuffEventData）
    DebuffRemoved,                        // Debuff移除（data: DebuffEventData）
    DebuffStacked,                        // Debuff叠加（data: DebuffStackEventData）
    DebuffRefreshed,                      // Debuff刷新（data: DebuffEventData）
            
    // 游戏流程事件
    RoundStart,                           // 回合开始
    RoundEnd,                             // 回合结束
    PreparationPhaseStart,                // 准备阶段开始    
    PreparationPhaseEnd,                  // 准备阶段结束
    GameOver,                             // 游戏结束
}

/// <summary>
/// 事件系统 - 用于解耦各模块之间的通信
/// </summary>
public class EventSystem : MonoBehaviour
{
    private static EventSystem _instance;
    public static EventSystem Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EventSystem>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("EventSystem");
                    _instance = go.AddComponent<EventSystem>();
                }
            }
            return _instance;
        }
    }
    
    private Dictionary<GameEventType, List<Action<object>>> _eventHandlers = 
        new Dictionary<GameEventType, List<Action<object>>>();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    public void Subscribe(GameEventType eventType, Action<object> handler)
    {
        if (!_eventHandlers.ContainsKey(eventType))
        {
            _eventHandlers[eventType] = new List<Action<object>>();
        }
        
        if (!_eventHandlers[eventType].Contains(handler))
        {
            _eventHandlers[eventType].Add(handler);
        }
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    public void Unsubscribe(GameEventType eventType, Action<object> handler)
    {
        if (_eventHandlers.ContainsKey(eventType))
        {
            _eventHandlers[eventType].Remove(handler);
        }
    }
    
    /// <summary>
    /// 发布事件
    /// </summary>
    public void Publish(GameEventType eventType, object data = null)
    {
        if (_eventHandlers.ContainsKey(eventType))
        {
            // 创建副本以避免在迭代时修改列表
            var handlers = new List<Action<object>>(_eventHandlers[eventType]);
            foreach (var handler in handlers)
            {
                try
                {
                    handler?.Invoke(data);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error invoking event handler for {eventType}: {e}");
                }
            }
        }
    }
    
    /// <summary>
    /// 清除所有事件订阅（用于场景切换）
    /// </summary>
    public void Clear()
    {
        _eventHandlers.Clear();
    }
}

