# Debuff系统开发架构设计书

## 一、系统概述

### 1.1 设计目标
- 实现一个灵活、可扩展的Debuff系统
- 符合现有项目的组件化、事件驱动架构
- 支持多种Debuff类型和效果
- 支持免疫系统和Debuff叠加机制
- 提供完整的UI显示和交互

### 1.2 设计原则
- **组件化设计**：Debuff作为组件附加到ChessPiece上
- **数据驱动**：使用ScriptableObject定义Debuff数据
- **事件驱动**：通过EventSystem进行模块间通信
- **可扩展性**：支持自定义Debuff效果和免疫规则

---

## 二、核心架构设计

### 2.1 系统分层结构

```
┌─────────────────────────────────────┐
│         UI层 (DebuffUI)              │
│  - DebuffIconUI                     │
│  - DebuffTooltipUI                  │
│  - DebuffBarUI                      │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│     组件层 (DebuffComponent)        │
│  - DebuffComponent                  │
│  - DebuffInstance                   │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│     数据层 (ScriptableObject)        │
│  - DebuffData                       │
│  - DebuffEffectData                 │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│     效果层 (DebuffEffect)           │
│  - IDebuffEffect (接口)             │
│  - 各种具体效果实现                  │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│     管理/免疫层                      │
│  - DebuffManager                    │
│  - ImmunitySystem                   │
└─────────────────────────────────────┘
```

---

## 三、详细设计

### 3.1 数据层设计

#### 3.1.1 DebuffData (ScriptableObject)
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/DebuffData.cs`

```csharp
[CreateAssetMenu(fileName = "NewDebuff", menuName = "AutoChess/Debuff", order = 3)]
public class DebuffData : ScriptableObject
{
    [Header("基础信息")]
    [Tooltip("Debuff显示名称")]
    public string displayName = "Debuff名称";
    
    [Tooltip("Debuff图标")]
    public Sprite icon;
    
    [Tooltip("Debuff描述")]
    [TextArea(2, 4)]
    public string description;
    
    [Header("持续时间配置")]
    [Tooltip("基础持续时间（秒）")]
    public float baseDuration = 5f;
    
    [Tooltip("是否可叠加（相同Debuff可叠加层数）")]
    public bool canStack = false;
    
    [Tooltip("最大叠加层数（如果canStack为true）")]
    public int maxStackCount = 1;
    
    [Tooltip("叠加时刷新持续时间（true=刷新，false=叠加时间）")]
    public bool refreshOnStack = true;
    
    [Header("Debuff类型")]
    [Tooltip("Debuff类型标识（用于免疫系统）")]
    public DebuffType debuffType;
    
    [Tooltip("Debuff等级（1-3，用于高级Debuff替换低级）")]
    public int debuffLevel = 1;
    
    [Header("效果配置")]
    [Tooltip("Debuff效果数据列表")]
    public List<DebuffEffectData> effects = new List<DebuffEffectData>();
    
    [Header("视觉效果")]
    [Tooltip("Debuff特效预制件（可选）")]
    public GameObject effectPrefab;
    
    [Tooltip("Debuff颜色（用于UI显示）")]
    public Color debuffColor = Color.red;
}
```

#### 3.1.2 DebuffEffectData (ScriptableObject)
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/DebuffEffectData.cs`

```csharp
[System.Serializable]
public class DebuffEffectData
{
    [Header("效果类型")]
    [Tooltip("效果类型")]
    public DebuffEffectType effectType;
    
    [Header("效果参数")]
    [Tooltip("效果数值（根据effectType不同含义不同）")]
    public float value;
    
    [Tooltip("是否为百分比效果（true=百分比，false=固定值）")]
    public bool isPercentage = false;
    
    [Tooltip("效果间隔时间（秒，用于持续效果，0表示立即生效）")]
    public float interval = 0f;
    
    [Header("条件")]
    [Tooltip("触发条件（可选）")]
    public DebuffTriggerCondition triggerCondition = DebuffTriggerCondition.Always;
}
```

#### 3.1.3 枚举定义
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/DebuffEnums.cs`

```csharp
/// <summary>
/// Debuff类型枚举（用于免疫系统）
/// </summary>
public enum DebuffType
{
    None,
    Bleeding,        // 流血
    ArmorBreak,      // 碎甲
    Poison,          // 中毒
    Darkness,        // 黑暗
    Electrified,     // 带电
    Cold,            // 寒冷
    Stench,          // 恶臭
    Stun,            // 眩晕
    Curse,           // 诅咒
    Infatuation,     // 热恋
    Confusion,       // 困惑
    Weakness,        // 虚弱
    DrugResistance,  // 耐药
    WaterCandle,     // 水烛（特殊）
    // ... 其他类型
}

/// <summary>
/// Debuff效果类型
/// </summary>
public enum DebuffEffectType
{
    None,
    // 属性修改
    ReduceAttack,           // 降低攻击力
    ReduceDefense,          // 降低防御
    ReduceAttackSpeed,      // 降低攻击速度
    ReduceMoveSpeed,        // 降低移动速度
    ReduceMagicResist,      // 降低魔法抗性
    
    // 持续伤害
    DamageOverTime,         // 持续伤害
    
    // 控制效果
    Stun,                   // 眩晕
    Silence,                // 沉默
    Slow,                   // 减速
    
    // 特殊效果
    Taunt,                  // 嘲讽（强制攻击）
    Mark,                   // 标记（增加受到的伤害）
    // ... 其他效果
}

/// <summary>
/// Debuff触发条件
/// </summary>
public enum DebuffTriggerCondition
{
    Always,                  // 总是触发
    OnAttack,               // 攻击时
    OnTakeDamage,           // 受到伤害时
    OnDealDamage,           // 造成伤害时
    OnDeath,                // 死亡时
}
```

---

### 3.2 运行时实例设计

#### 3.2.1 DebuffInstance
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/DebuffInstance.cs`

```csharp
/// <summary>
/// Debuff运行时实例
/// </summary>
[System.Serializable]
public class DebuffInstance
{
    public DebuffData debuffData;
    public float remainingTime;
    public int stackCount;
    public ChessPiece source;  // Debuff来源（可选）
    public float appliedTime;  // 应用时间
    
    // 效果实例列表
    private List<IDebuffEffect> _activeEffects = new List<IDebuffEffect>();
    
    public DebuffInstance(DebuffData data, ChessPiece target, ChessPiece source = null)
    {
        debuffData = data;
        remainingTime = data.baseDuration;
        stackCount = 1;
        this.source = source;
        appliedTime = Time.time;
        
        // 初始化效果
        InitializeEffects(target);
    }
    
    /// <summary>
    /// 初始化效果
    /// </summary>
    private void InitializeEffects(ChessPiece target)
    {
        if (debuffData == null || debuffData.effects == null) return;
        
        foreach (var effectData in debuffData.effects)
        {
            var effect = DebuffEffectFactory.CreateEffect(effectData, target, this);
            if (effect != null)
            {
                _activeEffects.Add(effect);
            }
        }
    }
    
    /// <summary>
    /// 更新Debuff（每帧调用）
    /// </summary>
    public void Update(float deltaTime)
    {
        remainingTime -= deltaTime;
        
        // 更新所有效果
        foreach (var effect in _activeEffects)
        {
            effect.Update(deltaTime);
        }
    }
    
    /// <summary>
    /// 应用效果
    /// </summary>
    public void ApplyEffects()
    {
        foreach (var effect in _activeEffects)
        {
            effect.Apply();
        }
    }
    
    /// <summary>
    /// 移除效果
    /// </summary>
    public void RemoveEffects()
    {
        foreach (var effect in _activeEffects)
        {
            effect.Remove();
        }
        _activeEffects.Clear();
    }
    
    /// <summary>
    /// 检查是否过期
    /// </summary>
    public bool IsExpired()
    {
        return remainingTime <= 0f;
    }
    
    /// <summary>
    /// 叠加Debuff
    /// </summary>
    public void Stack(DebuffInstance other)
    {
        if (debuffData.refreshOnStack)
        {
            // 刷新持续时间
            remainingTime = debuffData.baseDuration;
        }
        else
        {
            // 叠加时间
            remainingTime += other.remainingTime;
        }
        
        // 增加层数
        stackCount = Mathf.Min(stackCount + 1, debuffData.maxStackCount);
    }
}
```

---

### 3.3 组件层设计

#### 3.3.1 DebuffComponent
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/DebuffComponent.cs`

```csharp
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
        
        // 检查免疫
        if (_immunitySystem.IsImmuneTo(debuffData.debuffType))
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
```

---

### 3.4 免疫系统设计

#### 3.4.1 ImmunitySystem
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/ImmunitySystem.cs`

```csharp
/// <summary>
/// 免疫系统 - 检查棋子对特定Debuff的免疫
/// </summary>
public class ImmunitySystem
{
    private ChessPiece _chessPiece;
    private HashSet<DebuffType> _immunities = new HashSet<DebuffType>();
    
    public ImmunitySystem(ChessPiece chessPiece)
    {
        _chessPiece = chessPiece;
        UpdateImmunities();
    }
    
    /// <summary>
    /// 检查是否对指定Debuff类型免疫
    /// </summary>
    public bool IsImmuneTo(DebuffType debuffType)
    {
        UpdateImmunities(); // 每次检查时更新（因为装备可能变化）
        return _immunities.Contains(debuffType);
    }
    
    /// <summary>
    /// 更新免疫列表（从装备、羁绊等获取）
    /// </summary>
    private void UpdateImmunities()
    {
        _immunities.Clear();
        
        if (_chessPiece == null) return;
        
        // 检查装备免疫
        CheckEquipmentImmunities();
        
        // 检查羁绊免疫
        CheckChainImmunities();
        
        // 检查其他来源的免疫（如技能、状态等）
        // CheckOtherImmunities();
    }
    
    /// <summary>
    /// 检查装备免疫
    /// </summary>
    private void CheckEquipmentImmunities()
    {
        if (_chessPiece.EquipmentComponent == null) return;
        
        var equippedItems = _chessPiece.EquipmentComponent.EquippedItems;
        var specialEquipments = _chessPiece.EquipmentComponent.SpecialEquipments;
        
        // 检查常规装备
        foreach (var equipment in equippedItems)
        {
            AddEquipmentImmunities(equipment);
        }
        
        // 检查特殊装备
        foreach (var equipment in specialEquipments)
        {
            AddEquipmentImmunities(equipment);
        }
    }
    
    /// <summary>
    /// 添加装备提供的免疫
    /// </summary>
    private void AddEquipmentImmunities(EquipmentData equipment)
    {
        if (equipment == null || equipment.immunities == null) return;
        
        foreach (var immunity in equipment.immunities)
        {
            _immunities.Add(immunity);
        }
    }
    
    /// <summary>
    /// 检查羁绊免疫
    /// </summary>
    private void CheckChainImmunities()
    {
        if (ChainManager.Instance == null) return;
        
        bool isPlayerSide = _chessPiece.IsPlayerSide;
        
        // 检查血月羁绊免疫流血
        // TODO: 根据实际羁绊系统实现
        // if (ChainManager.Instance.HasActiveChain(ChessChainType.BloodMoon, isPlayerSide))
        // {
        //     _immunities.Add(DebuffType.Bleeding);
        // }
    }
    
    /// <summary>
    /// 添加临时免疫（用于技能等）
    /// </summary>
    public void AddTemporaryImmunity(DebuffType debuffType, float duration)
    {
        // TODO: 实现临时免疫
    }
}
```

---

### 3.5 效果系统设计

#### 3.5.1 IDebuffEffect接口
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/Effects/IDebuffEffect.cs`

```csharp
/// <summary>
/// Debuff效果接口
/// </summary>
public interface IDebuffEffect
{
    /// <summary>
    /// 应用效果
    /// </summary>
    void Apply();
    
    /// <summary>
    /// 移除效果
    /// </summary>
    void Remove();
    
    /// <summary>
    /// 更新效果（每帧调用）
    /// </summary>
    void Update(float deltaTime);
}
```

#### 3.5.2 DebuffEffectFactory
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/Effects/DebuffEffectFactory.cs`

```csharp
/// <summary>
/// Debuff效果工厂
/// </summary>
public static class DebuffEffectFactory
{
    /// <summary>
    /// 创建效果实例
    /// </summary>
    public static IDebuffEffect CreateEffect(DebuffEffectData effectData, ChessPiece target, DebuffInstance debuffInstance)
    {
        if (effectData == null || target == null) return null;
        
        switch (effectData.effectType)
        {
            case DebuffEffectType.ReduceAttack:
                return new ReduceAttackEffect(effectData, target, debuffInstance);
            case DebuffEffectType.ReduceDefense:
                return new ReduceDefenseEffect(effectData, target, debuffInstance);
            case DebuffEffectType.DamageOverTime:
                return new DamageOverTimeEffect(effectData, target, debuffInstance);
            case DebuffEffectType.Stun:
                return new StunEffect(effectData, target, debuffInstance);
            case DebuffEffectType.Slow:
                return new SlowEffect(effectData, target, debuffInstance);
            // ... 其他效果
            default:
                Debug.LogWarning($"Unknown debuff effect type: {effectData.effectType}");
                return null;
        }
    }
}
```

#### 3.5.3 具体效果实现示例
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/Effects/`

**示例1: ReduceAttackEffect.cs**
```csharp
/// <summary>
/// 降低攻击力效果
/// </summary>
public class ReduceAttackEffect : IDebuffEffect
{
    private DebuffEffectData _effectData;
    private ChessPiece _target;
    private DebuffInstance _debuffInstance;
    private float _originalAttack;
    private bool _isApplied = false;
    
    public ReduceAttackEffect(DebuffEffectData effectData, ChessPiece target, DebuffInstance debuffInstance)
    {
        _effectData = effectData;
        _target = target;
        _debuffInstance = debuffInstance;
    }
    
    public void Apply()
    {
        if (_isApplied || _target == null || _target.Stats == null) return;
        
        _originalAttack = _target.Stats.PhysicalAttack;
        
        float reduction = _effectData.isPercentage 
            ? _originalAttack * (_effectData.value / 100f)
            : _effectData.value;
        
        _target.Stats.PhysicalAttack = Mathf.Max(0, _originalAttack - reduction);
        _isApplied = true;
    }
    
    public void Remove()
    {
        if (!_isApplied || _target == null || _target.Stats == null) return;
        
        _target.Stats.PhysicalAttack = _originalAttack;
        _isApplied = false;
    }
    
    public void Update(float deltaTime)
    {
        // 持续效果可能需要每帧更新
    }
}
```

**示例2: DamageOverTimeEffect.cs**
```csharp
/// <summary>
/// 持续伤害效果
/// </summary>
public class DamageOverTimeEffect : IDebuffEffect
{
    private DebuffEffectData _effectData;
    private ChessPiece _target;
    private DebuffInstance _debuffInstance;
    private float _timer = 0f;
    
    public DamageOverTimeEffect(DebuffEffectData effectData, ChessPiece target, DebuffInstance debuffInstance)
    {
        _effectData = effectData;
        _target = target;
        _debuffInstance = debuffInstance;
    }
    
    public void Apply()
    {
        // DOT效果在Update中处理
    }
    
    public void Remove()
    {
        // 清理
    }
    
    public void Update(float deltaTime)
    {
        if (_target == null || !_target.IsAlive) return;
        
        _timer += deltaTime;
        
        if (_effectData.interval > 0 && _timer >= _effectData.interval)
        {
            _timer = 0f;
            
            // 造成伤害
            float damage = _effectData.value * _debuffInstance.stackCount;
            if (_target.HealthComponent != null && _target.HealthComponent.HealthSystem != null)
            {
                _target.HealthComponent.HealthSystem.TakeDamage(damage);
            }
        }
    }
}
```

---

### 3.6 管理器设计

#### 3.6.1 DebuffManager
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/DebuffManager.cs`

```csharp
/// <summary>
/// Debuff管理器 - 全局Debuff管理（可选）
/// </summary>
public class DebuffManager : MonoBehaviour
{
    private static DebuffManager _instance;
    public static DebuffManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<DebuffManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("DebuffManager");
                    _instance = go.AddComponent<DebuffManager>();
                }
            }
            return _instance;
        }
    }
    
    // Debuff资源库（可选，如果需要集中管理）
    private Dictionary<string, DebuffData> _debuffLibrary = new Dictionary<string, DebuffData>();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeDebuffLibrary();
    }
    
    /// <summary>
    /// 初始化Debuff资源库
    /// </summary>
    private void InitializeDebuffLibrary()
    {
        // 从Resources文件夹加载所有DebuffData
        DebuffData[] debuffs = Resources.LoadAll<DebuffData>("Debuffs");
        foreach (var debuff in debuffs)
        {
            _debuffLibrary[debuff.name] = debuff;
        }
    }
    
    /// <summary>
    /// 获取Debuff数据
    /// </summary>
    public DebuffData GetDebuffData(string debuffName)
    {
        if (_debuffLibrary.ContainsKey(debuffName))
        {
            return _debuffLibrary[debuffName];
        }
        return null;
    }
    
    /// <summary>
    /// 应用Debuff到目标
    /// </summary>
    public bool ApplyDebuff(ChessPiece target, DebuffData debuffData, ChessPiece source = null)
    {
        if (target == null || debuffData == null) return false;
        
        var debuffComponent = target.GetComponent<DebuffComponent>();
        if (debuffComponent == null)
        {
            debuffComponent = target.gameObject.AddComponent<DebuffComponent>();
        }
        
        return debuffComponent.AddDebuff(debuffData, source);
    }
    
    /// <summary>
    /// 应用Debuff到目标（通过名称）
    /// </summary>
    public bool ApplyDebuff(ChessPiece target, string debuffName, ChessPiece source = null)
    {
        var debuffData = GetDebuffData(debuffName);
        if (debuffData == null)
        {
            Debug.LogWarning($"Debuff not found: {debuffName}");
            return false;
        }
        
        return ApplyDebuff(target, debuffData, source);
    }
}
```

---

### 3.7 事件系统扩展

#### 3.7.1 添加Debuff相关事件
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Core/EventSystem.cs`

在 `GameEventType` 枚举中添加：
```csharp
// Debuff事件
DebuffApplied,              // Debuff应用
DebuffRemoved,              // Debuff移除
DebuffStacked,              // Debuff叠加
DebuffRefreshed,            // Debuff刷新
```

#### 3.7.2 事件数据类
**位置**: `Assets/asoliddev - Auto Chess/Scripts/Debuff/DebuffEventData.cs`

```csharp
/// <summary>
/// Debuff事件数据
/// </summary>
public class DebuffEventData
{
    public ChessPiece chessPiece;
    public DebuffData debuffData;
}

/// <summary>
/// Debuff叠加事件数据
/// </summary>
public class DebuffStackEventData : DebuffEventData
{
    public int stackCount;
}
```

---

### 3.8 UI层设计

#### 3.8.1 DebuffBarUI
**位置**: `Assets/asoliddev - Auto Chess/Scripts/UI/DebuffBarUI.cs`

```csharp
/// <summary>
/// Debuff栏UI - 显示棋子身上的所有Debuff
/// </summary>
public class DebuffBarUI : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private Transform _debuffContainer;
    [SerializeField] private GameObject _debuffIconPrefab;
    
    private ChessPiece _chessPiece;
    private Dictionary<string, GameObject> _debuffIcons = new Dictionary<string, GameObject>();
    
    private void Start()
    {
        SubscribeToEvents();
    }
    
    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }
    
    /// <summary>
    /// 初始化（绑定到棋子）
    /// </summary>
    public void Initialize(ChessPiece chessPiece)
    {
        _chessPiece = chessPiece;
        UpdateDebuffDisplay();
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Subscribe(GameEventType.DebuffApplied, OnDebuffApplied);
            EventSystem.Instance.Subscribe(GameEventType.DebuffRemoved, OnDebuffRemoved);
            EventSystem.Instance.Subscribe(GameEventType.DebuffStacked, OnDebuffStacked);
        }
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.DebuffApplied, OnDebuffApplied);
            EventSystem.Instance.Unsubscribe(GameEventType.DebuffRemoved, OnDebuffRemoved);
            EventSystem.Instance.Unsubscribe(GameEventType.DebuffStacked, OnDebuffStacked);
        }
    }
    
    /// <summary>
    /// 更新Debuff显示
    /// </summary>
    private void UpdateDebuffDisplay()
    {
        if (_chessPiece == null) return;
        
        var debuffComponent = _chessPiece.GetComponent<DebuffComponent>();
        if (debuffComponent == null) return;
        
        var activeDebuffs = debuffComponent.ActiveDebuffs;
        
        // 移除不存在的Debuff图标
        var keysToRemove = new List<string>();
        foreach (var kvp in _debuffIcons)
        {
            if (!activeDebuffs.ContainsKey(kvp.Key))
            {
                keysToRemove.Add(kvp.Key);
            }
        }
        
        foreach (var key in keysToRemove)
        {
            Destroy(_debuffIcons[key]);
            _debuffIcons.Remove(key);
        }
        
        // 添加或更新Debuff图标
        foreach (var kvp in activeDebuffs)
        {
            if (_debuffIcons.ContainsKey(kvp.Key))
            {
                // 更新现有图标
                UpdateDebuffIcon(_debuffIcons[kvp.Key], kvp.Value);
            }
            else
            {
                // 创建新图标
                CreateDebuffIcon(kvp.Key, kvp.Value);
            }
        }
    }
    
    /// <summary>
    /// 创建Debuff图标
    /// </summary>
    private void CreateDebuffIcon(string key, DebuffInstance debuffInstance)
    {
        if (_debuffIconPrefab == null || _debuffContainer == null) return;
        
        GameObject iconObj = Instantiate(_debuffIconPrefab, _debuffContainer);
        var iconComponent = iconObj.GetComponent<DebuffIconUI>();
        if (iconComponent != null)
        {
            iconComponent.Initialize(debuffInstance);
        }
        
        _debuffIcons[key] = iconObj;
    }
    
    /// <summary>
    /// 更新Debuff图标
    /// </summary>
    private void UpdateDebuffIcon(GameObject iconObj, DebuffInstance debuffInstance)
    {
        var iconComponent = iconObj.GetComponent<DebuffIconUI>();
        if (iconComponent != null)
        {
            iconComponent.UpdateDisplay(debuffInstance);
        }
    }
    
    /// <summary>
    /// 事件回调：Debuff应用
    /// </summary>
    private void OnDebuffApplied(object data)
    {
        if (data is DebuffEventData eventData && eventData.chessPiece == _chessPiece)
        {
            UpdateDebuffDisplay();
        }
    }
    
    /// <summary>
    /// 事件回调：Debuff移除
    /// </summary>
    private void OnDebuffRemoved(object data)
    {
        if (data is DebuffEventData eventData && eventData.chessPiece == _chessPiece)
        {
            UpdateDebuffDisplay();
        }
    }
    
    /// <summary>
    /// 事件回调：Debuff叠加
    /// </summary>
    private void OnDebuffStacked(object data)
    {
        if (data is DebuffStackEventData eventData && eventData.chessPiece == _chessPiece)
        {
            UpdateDebuffDisplay();
        }
    }
}
```

#### 3.8.2 DebuffIconUI
**位置**: `Assets/asoliddev - Auto Chess/Scripts/UI/DebuffIconUI.cs`

```csharp
/// <summary>
/// Debuff图标UI - 单个Debuff的显示
/// </summary>
public class DebuffIconUI : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private Image _iconImage;
    [SerializeField] private TextMeshProUGUI _stackText;
    [SerializeField] private Image _durationFill;
    
    private DebuffInstance _debuffInstance;
    private DebuffIconTrigger _trigger;
    
    public void Initialize(DebuffInstance debuffInstance)
    {
        _debuffInstance = debuffInstance;
        _trigger = GetComponent<DebuffIconTrigger>();
        if (_trigger != null)
        {
            _trigger.Initialize(_debuffInstance);
        }
        UpdateDisplay(_debuffInstance);
    }
    
    public void UpdateDisplay(DebuffInstance debuffInstance)
    {
        if (debuffInstance == null || debuffInstance.debuffData == null) return;
        
        _debuffInstance = debuffInstance;
        
        // 更新图标
        if (_iconImage != null && debuffInstance.debuffData.icon != null)
        {
            _iconImage.sprite = debuffInstance.debuffData.icon;
        }
        
        // 更新层数显示
        if (_stackText != null)
        {
            if (debuffInstance.stackCount > 1)
            {
                _stackText.text = debuffInstance.stackCount.ToString();
                _stackText.gameObject.SetActive(true);
            }
            else
            {
                _stackText.gameObject.SetActive(false);
            }
        }
        
        // 更新持续时间进度条
        if (_durationFill != null && debuffInstance.debuffData.baseDuration > 0)
        {
            float fillAmount = debuffInstance.remainingTime / debuffInstance.debuffData.baseDuration;
            _durationFill.fillAmount = fillAmount;
        }
    }
    
    private void Update()
    {
        if (_debuffInstance != null && _durationFill != null)
        {
            float fillAmount = _debuffInstance.remainingTime / _debuffInstance.debuffData.baseDuration;
            _durationFill.fillAmount = fillAmount;
        }
    }
}
```

#### 3.8.3 DebuffTooltipUI
**位置**: `Assets/asoliddev - Auto Chess/Scripts/UI/DebuffTooltipUI.cs`

```csharp
/// <summary>
/// Debuff提示UI - 显示Debuff详细信息
/// </summary>
public class DebuffTooltipUI : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private GameObject _tooltipPanel;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _durationText;
    [SerializeField] private TextMeshProUGUI _stackText;
    
    private DebuffInstance _currentDebuff;
    
    public void Show(DebuffInstance debuffInstance)
    {
        if (debuffInstance == null || debuffInstance.debuffData == null) return;
        
        _currentDebuff = debuffInstance;
        
        if (_tooltipPanel != null)
        {
            _tooltipPanel.SetActive(true);
        }
        
        UpdateContent();
    }
    
    public void Hide()
    {
        if (_tooltipPanel != null)
        {
            _tooltipPanel.SetActive(false);
        }
        _currentDebuff = null;
    }
    
    private void UpdateContent()
    {
        if (_currentDebuff == null || _currentDebuff.debuffData == null) return;
        
        var data = _currentDebuff.debuffData;
        
        if (_nameText != null)
        {
            _nameText.text = data.displayName;
        }
        
        if (_descriptionText != null)
        {
            _descriptionText.text = data.description;
        }
        
        if (_durationText != null)
        {
            _durationText.text = $"剩余时间: {Mathf.CeilToInt(_currentDebuff.remainingTime)}s";
        }
        
        if (_stackText != null)
        {
            if (_currentDebuff.stackCount > 1)
            {
                _stackText.text = $"层数: {_currentDebuff.stackCount}";
                _stackText.gameObject.SetActive(true);
            }
            else
            {
                _stackText.gameObject.SetActive(false);
            }
        }
    }
    
    private void Update()
    {
        if (_currentDebuff != null)
        {
            UpdateContent();
        }
    }
}
```

---

## 四、开发步骤

### 4.1 第一阶段：基础框架
1. ✅ 创建 `DebuffData` ScriptableObject
2. ✅ 创建 `DebuffInstance` 类
3. ✅ 创建 `DebuffComponent` 组件
4. ✅ 创建枚举定义文件
5. ✅ 扩展 `EventSystem` 添加Debuff事件

### 4.2 第二阶段：效果系统
1. ✅ 创建 `IDebuffEffect` 接口
2. ✅ 创建 `DebuffEffectFactory`
3. ✅ 实现基础效果（降低攻击、降低防御、持续伤害等）
4. ✅ 实现控制效果（眩晕、沉默、减速等）

### 4.3 第三阶段：免疫系统
1. ✅ 创建 `ImmunitySystem` 类
2. ✅ 实现装备免疫检查
3. ✅ 实现羁绊免疫检查
4. ✅ 扩展 `EquipmentData` 添加免疫字段（`List<DebuffType> immunities`）

### 4.4 第四阶段：UI系统
1. ✅ 创建 `DebuffBarUI`
2. ✅ 创建 `DebuffIconUI`
3. ✅ 创建 `DebuffTooltipUI`
4. ✅ 创建 `DebuffIconTrigger`（鼠标悬停）

### 4.5 第五阶段：集成与测试
1. ✅ 在 `ChessPiece` 初始化时添加 `DebuffComponent`
2. ✅ 在攻击系统中集成Debuff应用逻辑
3. ✅ 测试各种Debuff效果
4. ✅ 测试免疫系统
5. ✅ 优化性能

---

## 五、使用示例

### 5.1 应用Debuff
```csharp
// 方式1：通过DebuffManager
DebuffManager.Instance.ApplyDebuff(targetChess, debuffData, sourceChess);

// 方式2：直接通过组件
var debuffComponent = targetChess.GetComponent<DebuffComponent>();
debuffComponent.AddDebuff(debuffData, sourceChess);
```

### 5.2 检查Debuff
```csharp
var debuffComponent = chessPiece.GetComponent<DebuffComponent>();
if (debuffComponent.HasDebuff(DebuffType.Poison))
{
    // 处理中毒逻辑
}
```

### 5.3 移除Debuff
```csharp
var debuffComponent = chessPiece.GetComponent<DebuffComponent>();
debuffComponent.RemoveDebuff(debuffData);
```

---

## 六、扩展性设计

### 6.1 自定义Debuff效果
1. 实现 `IDebuffEffect` 接口
2. 在 `DebuffEffectFactory` 中注册
3. 在 `DebuffEffectData` 中选择效果类型

### 6.2 自定义免疫规则
1. 在 `ImmunitySystem` 中添加检查逻辑
2. 或通过装备/羁绊数据配置

### 6.3 自定义Debuff类型
1. 在 `DebuffType` 枚举中添加新类型
2. 创建对应的 `DebuffData` 资源

---

## 七、注意事项

1. **性能优化**：避免每帧创建大量对象，使用对象池
2. **事件订阅**：确保及时取消订阅，避免内存泄漏
3. **数据一致性**：确保Debuff移除时正确恢复属性
4. **UI更新**：使用事件驱动更新UI，避免轮询
5. **测试覆盖**：充分测试叠加、免疫、刷新等边界情况

---

## 八、文件结构

```
Assets/asoliddev - Auto Chess/Scripts/Debuff/
├── DebuffData.cs                    # Debuff数据定义
├── DebuffEffectData.cs              # Debuff效果数据
├── DebuffEnums.cs                   # 枚举定义
├── DebuffInstance.cs                # Debuff运行时实例
├── DebuffComponent.cs                # Debuff组件
├── ImmunitySystem.cs                 # 免疫系统
├── DebuffManager.cs                  # Debuff管理器
├── DebuffEventData.cs                # 事件数据类
├── Effects/
│   ├── IDebuffEffect.cs             # 效果接口
│   ├── DebuffEffectFactory.cs       # 效果工厂
│   ├── ReduceAttackEffect.cs        # 降低攻击效果
│   ├── ReduceDefenseEffect.cs       # 降低防御效果
│   ├── DamageOverTimeEffect.cs      # 持续伤害效果
│   ├── StunEffect.cs                # 眩晕效果
│   └── ...                          # 其他效果
└── UI/
    ├── DebuffBarUI.cs               # Debuff栏UI
    ├── DebuffIconUI.cs              # Debuff图标UI
    ├── DebuffTooltipUI.cs           # Debuff提示UI
    └── DebuffIconTrigger.cs         # Debuff图标触发器
```

---

## 九、总结

本设计书提供了一个完整的、符合现有项目架构的Debuff系统设计方案。系统采用组件化、事件驱动、数据驱动的设计理念，具有良好的可扩展性和可维护性。开发时按照阶段逐步实现，确保每个阶段的功能完整性和稳定性。
