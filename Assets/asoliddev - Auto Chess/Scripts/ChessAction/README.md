# 攻击系统使用指南

## 概述

攻击系统（AttackSystem）是一个类似生命值系统的核心系统，用于处理棋子的攻击计算、伤害处理等功能。

## 文件结构

```
ChessAction/
├── ChessAction.cs          # Action枚举定义
├── AttackSystem.cs         # 攻击系统核心类
├── AttackComponent.cs      # Unity组件（挂载到GameObject）
├── AttackResult.cs         # 攻击结果数据结构
└── AttackEventArgs.cs      # 攻击事件参数
```

## 核心类说明

### 1. AttackSystem
攻击系统的核心类，负责：
- 计算物理伤害（考虑护甲）
- 计算魔法伤害（考虑魔法抗性）
- 计算真实伤害（无视防御）
- 处理暴击判定
- 应用伤害到目标

### 2. AttackComponent
Unity组件，用于挂载到棋子GameObject上，提供便捷的攻击接口。

### 3. AttackResult
攻击结果数据结构，包含：
- 攻击是否成功
- 伤害类型
- 基础伤害和最终伤害
- 护盾伤害和生命值伤害
- 是否暴击
- 目标棋子

## 使用方法

### 基本使用

```csharp
// 1. 获取攻击组件
var attackComponent = chessPiece.GetComponent<AttackComponent>();

// 2. 执行物理攻击
AttackResult result = attackComponent.AttackPhysical(targetChess);

// 3. 检查攻击结果
if (result.Success)
{
    Debug.Log($"造成 {result.FinalDamage} 点伤害");
    if (result.IsCritical)
    {
        Debug.Log("暴击！");
    }
}
```

### 魔法攻击

```csharp
// 执行魔法攻击
AttackResult result = attackComponent.AttackMagical(targetChess);
```

### 真实伤害

```csharp
// 执行真实伤害（无视防御）
AttackResult result = attackComponent.AttackTrueDamage(targetChess, 100f);
```

### 订阅事件

```csharp
// 订阅攻击事件
attackComponent.AttackSystem.OnAttack += OnAttack;
attackComponent.AttackSystem.OnDamageDealt += OnDamageDealt;

void OnAttack(object sender, AttackEventArgs e)
{
    Debug.Log($"攻击: {e.Result.GetDamageInfo()}");
}

void OnDamageDealt(object sender, DamageDealtEventArgs e)
{
    Debug.Log($"造成伤害: {e.Result.FinalDamage}");
}
```

## 伤害计算规则

### 物理伤害
```
基础伤害 = 攻击者的物理攻击力
暴击伤害 = 基础伤害 × 暴击倍率（如果触发暴击）
最终伤害 = 暴击伤害 × (1 - 护甲减免) × (1 - 伤害减免)
护甲减免 = min(目标护甲 × 1%, 50%)
至少造成1点伤害
```

### 魔法伤害
```
基础伤害 = 攻击者的法强
暴击伤害 = 基础伤害 × 暴击倍率（如果触发暴击）
最终伤害 = 暴击伤害 × (1 - 魔法抗性) × (1 - 伤害减免)
至少造成1点伤害
```

### 真实伤害
```
最终伤害 = 伤害值 × (1 - 伤害减免)
至少造成1点伤害
```

### 护盾处理
```
1. 先消耗目标的护盾
2. 剩余伤害扣除生命值
3. 如果护盾完全吸收伤害，则不扣除生命值
```

## 与生命值系统的集成

攻击系统会自动与生命值系统集成：

```csharp
// AttackSystem 会自动调用 HealthSystem.ApplyDamage()
// HealthSystem 会处理护盾和生命值的扣除
// 两者通过事件系统解耦
```

## 示例：完整的攻击流程

```csharp
public class ChessCombat : MonoBehaviour
{
    private ChessPiece attacker;
    private ChessPiece target;
    private AttackComponent attackComponent;
    
    void Start()
    {
        attacker = GetComponent<ChessPiece>();
        attackComponent = GetComponent<AttackComponent>();
        
        // 订阅攻击事件
        attackComponent.AttackSystem.OnAttack += OnAttack;
    }
    
    void AttackTarget()
    {
        if (target == null || !target.IsAlive) return;
        
        // 执行攻击
        AttackResult result = attackComponent.AttackPhysical(target);
        
        if (result.Success)
        {
            Debug.Log($"攻击成功！造成 {result.FinalDamage} 点伤害");
            
            // 可以在这里添加特效、音效等
            ShowDamageEffect(result);
        }
    }
    
    void OnAttack(object sender, AttackEventArgs e)
    {
        // 处理攻击事件
        Debug.Log(e.Result.GetDamageInfo());
    }
    
    void ShowDamageEffect(AttackResult result)
    {
        // 显示伤害数字、特效等
        // TODO: 实现视觉效果
    }
}
```

## 注意事项

1. **组件依赖**: AttackComponent 需要 ChessPiece 组件
2. **属性同步**: 如果攻击者属性发生变化，需要调用 `UpdateAttackerStats()` 更新
3. **护盾处理**: 护盾由 HealthSystem 管理，AttackSystem 会自动处理
4. **事件订阅**: 记得在适当的时候取消订阅事件，避免内存泄漏

## 扩展功能

### 添加自定义伤害类型

```csharp
// 在 AttackSystem 中添加新方法
public AttackResult PerformCustomDamage(ChessPiece target, float damage, float customMultiplier)
{
    // 自定义伤害计算逻辑
    float finalDamage = damage * customMultiplier;
    // ... 应用伤害
}
```

### 添加伤害修正器

```csharp
// 可以在 AttackSystem 中添加伤害修正器列表
private List<IDamageModifier> _damageModifiers = new List<IDamageModifier>();

// 在计算伤害时应用所有修正器
foreach (var modifier in _damageModifiers)
{
    damage = modifier.ModifyDamage(damage);
}
```

## 与现有系统的关系

```
AttackSystem
    ↓ (计算伤害)
AttackResult
    ↓ (应用伤害)
HealthSystem.ApplyDamage()
    ↓ (处理护盾和生命值)
HealthChangedEventArgs
    ↓ (触发事件)
其他系统（UI、特效等）
```

---

**祝使用愉快！** ⚔️

