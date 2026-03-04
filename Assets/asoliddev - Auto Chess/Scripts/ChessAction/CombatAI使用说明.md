# CombatAI 战斗AI组件使用说明

## 概述

`CombatAI` 是棋子的战斗AI组件，负责处理战斗时的目标寻找、移动和攻击逻辑。它参考了旧代码 `ChampionController` 的战斗逻辑，并进行了扩展。

## 核心功能

### 1. 目标寻找系统

#### 优先索敌模式（TargetPriority）

```csharp
public enum TargetPriority
{
    Closest,        // 最近的目标（默认）
    LowestHealth,   // 生命值最低的目标
    HighestThreat,  // 威胁最高的目标（被最多敌人锁定的）
    Random          // 随机目标
}
```

**使用方式**：
- 在Unity编辑器中为每个棋子设置 `targetPriority`
- 或在代码中动态设置：`combatAI.targetPriority = TargetPriority.LowestHealth;`

#### 仇恨值（EnmityValue）

- 影响目标选择，值越大越容易被选中
- 可以通过技能、装备等动态修改

### 2. 不可选中系统

```csharp
// 设置不可选中状态（持续指定时间）
combatAI.SetInvulnerable(2.0f); // 2秒内不可选中

// 检查是否不可选中
bool isInvulnerable = combatAI.IsInvulnerable;
```

**特性**：
- 不可选中的目标不会被选为攻击目标
- 自动计时，时间到后自动解除
- 可用于实现技能效果（如无敌、闪现等）

### 3. 眩晕系统

```csharp
// 设置眩晕状态（持续指定时间）
combatAI.SetStunned(1.5f); // 1.5秒内眩晕

// 检查是否眩晕
bool isStunned = combatAI.IsStunned;
```

**特性**：
- 眩晕状态下无法寻找目标、移动或攻击
- 自动计时，时间到后自动解除
- 可用于实现控制技能效果

### 4. 攻击系统

#### 攻击流程

1. **目标搜索**：每0.1秒尝试寻找新目标（如果当前无目标）
2. **距离判断**：计算与目标的距离
3. **移动/攻击**：
   - 在攻击范围内 → 执行攻击
   - 不在攻击范围内 → 移动到目标位置
4. **攻击冷却**：根据攻击速度计算冷却时间

#### 攻击范围

- 基础攻击范围：从 `ChessStats.AttackRange` 获取
- 可扩展：支持debuff影响（如黑暗debuff减少攻击范围）

### 5. 锁定者系统

每个棋子维护一个锁定者列表（`TargetingEnemies`），记录有多少敌人正在攻击它。

**用途**：
- 统计威胁值
- 实现"优先攻击威胁最高的目标"逻辑
- 可用于实现技能效果（如嘲讽、保护等）

## 使用示例

### 基础使用

```csharp
// 获取CombatAI组件
CombatAI combatAI = chessPiece.GetComponent<CombatAI>();

// 检查战斗状态
if (combatAI.IsInCombat)
{
    ChessPiece target = combatAI.CurrentTarget;
    if (target != null)
    {
        Debug.Log($"正在攻击: {target.Data.chessName}");
    }
}
```

### 设置优先索敌

```csharp
// 设置为优先攻击生命值最低的目标
combatAI.targetPriority = TargetPriority.LowestHealth;

// 设置为优先攻击威胁最高的目标
combatAI.targetPriority = TargetPriority.HighestThreat;
```

### 应用状态效果

```csharp
// 技能：无敌2秒
combatAI.SetInvulnerable(2.0f);

// 技能：眩晕1.5秒
combatAI.SetStunned(1.5f);
```

### 手动控制目标

```csharp
// 重置当前目标（会从目标的锁定者列表中移除自己）
combatAI.ResetTarget();

// 手动设置目标（不推荐，通常由AI自动选择）
// combatAI.SetTarget(target); // 私有方法，需要通过其他方式
```

## 扩展点

### 1. 添加特殊debuff目标优先级

在 `FindTarget()` 方法中添加特殊逻辑：

```csharp
private ChessPiece FindTarget()
{
    // 优先处理水烛debuff目标
    ChessPiece waterCandleTarget = GetWaterCandleTarget();
    if (waterCandleTarget != null && !IsTargetInvulnerable(waterCandleTarget))
    {
        return waterCandleTarget;
    }
    
    // 处理困惑debuff（攻击友军）
    if (HasDebuff("困惑"))
    {
        return FindClosestTarget(GetAllChesses()); // 包括友军
    }
    
    // 正常逻辑...
}
```

### 2. 添加debuff影响攻击范围

在 `GetEffectiveAttackRange()` 方法中添加：

```csharp
private float GetEffectiveAttackRange()
{
    float baseRange = _chessPiece.Stats.AttackRange;
    
    // 黑暗debuff影响
    if (HasDebuff("黑暗1"))
    {
        baseRange = Mathf.Max(1, baseRange - 1);
    }
    else if (HasDebuff("黑暗2"))
    {
        baseRange = Mathf.Max(1, baseRange - 6);
    }
    else if (HasDebuff("黑暗3"))
    {
        baseRange = 1;
    }
    
    return baseRange;
}
```

### 3. 添加新的优先索敌模式

1. 在 `TargetPriority` 枚举中添加新类型
2. 在 `FindTarget()` 的switch语句中添加case
3. 实现对应的查找方法

### 4. 自定义攻击逻辑

可以重写 `PerformAttack()` 方法或添加新的攻击类型：

```csharp
// 在AttackComponent中添加新方法
public AttackResult AttackMagical(ChessPiece target)
{
    return AttackSystem.PerformMagicalAttack(target);
}

// 在CombatAI中使用
private void PerformAttack()
{
    // 根据棋子类型选择攻击方式
    if (_chessPiece.Data.isMagicType)
    {
        _attackComponent.AttackMagical(_currentTarget);
    }
    else
    {
        _attackComponent.AttackPhysical(_currentTarget);
    }
}
```

## 与旧代码的对应关系

| 旧代码 | 新代码 | 说明 |
|--------|--------|------|
| `ChampionController.FindTarget()` | `CombatAI.FindTarget()` | 目标寻找逻辑 |
| `ChampionController.TryAttackNewTarget()` | `CombatAI.TryFindNewTarget()` | 尝试寻找新目标 |
| `ChampionController.isInvulnerable` | `CombatAI.IsInvulnerable` | 不可选中状态 |
| `ChampionController.isStunned` | `CombatAI.IsStunned` | 眩晕状态 |
| `ChampionController.target` | `CombatAI.CurrentTarget` | 当前目标 |
| `ChampionController.targetingEnemies` | `CombatAI.TargetingEnemies` | 锁定者列表 |

## 注意事项

1. **自动初始化**：`CombatAI` 会在 `ChessPieceHelper.InitializeChessPiece()` 时自动添加
2. **战斗状态管理**：战斗开始时自动调用 `EnterCombat()`，结束时调用 `ExitCombat()`
3. **事件订阅**：自动订阅 `ChessPieceCombatStart` 和 `ChessPieceReset` 事件
4. **内存管理**：在 `OnDestroy()` 中自动取消订阅和清理资源
5. **NavMeshAgent**：需要确保场景中有NavMesh，否则无法移动

## 待实现功能（TODO）

1. **特殊debuff目标优先级**：
   - 水烛debuff强制锁定
   - 困惑debuff攻击友军
   - 热恋debuff攻击同阵营

2. **debuff影响**：
   - 黑暗debuff减少攻击范围
   - 其他debuff效果

3. **技能系统集成**：
   - 技能释放逻辑
   - 技能冷却管理

4. **动画和音效**：
   - 攻击动画播放
   - 攻击音效播放

5. **高级AI行为**：
   - 走位逻辑
   - 技能释放时机
   - 战术选择

## 调试建议

1. **查看当前目标**：在Inspector中查看 `CombatAI` 组件的 `Current Target`
2. **查看战斗状态**：检查 `Is In Combat`、`Is Attacking`、`Is Stunned` 等标志
3. **查看锁定者**：检查 `Targeting Enemies` 列表，了解有多少敌人正在攻击此棋子
4. **日志输出**：在关键方法中添加 `Debug.Log` 来跟踪行为

---

**版本**: 1.0  
**最后更新**: 2024

