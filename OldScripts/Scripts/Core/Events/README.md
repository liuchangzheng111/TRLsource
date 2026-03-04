# 事件系统重构完成

## 已完成的工作

### 1. 核心事件系统
- ✅ `IGameEvent` 接口 - 所有事件的基础接口
- ✅ `GameEventBus` - 类型安全的事件总线（单例）
- ✅ 支持泛型事件订阅和发布
- ✅ 异常处理机制

### 2. 事件数据类
已创建以下事件数据类：

#### 游戏阶段事件
- `GameStageChangedEvent` - 游戏阶段变化
- `PreparationPhaseStartEvent` - 准备阶段开始
- `PreparationPhaseEndEvent` - 准备阶段结束
- `BattleStartEvent` - 战斗开始
- `BattleEndEvent` - 战斗结束
- `RoundStartEvent` - 回合开始
- `RoundEndEvent` - 回合结束
- `GameOverEvent` - 游戏结束

#### 棋子事件
- `ChampionSpawnedEvent` - 棋子生成
- `ChampionDeathEvent` - 棋子死亡
- `ChampionMovedEvent` - 棋子移动
- `ChampionUpgradedEvent` - 棋子升级
- `ChampionCombatStartEvent` - 棋子战斗开始
- `ChampionResetEvent` - 棋子重置
- `ChampionAddedToInventoryEvent` - 棋子添加到备战席
- `ChampionRemovedFromInventoryEvent` - 棋子从备战席移除
- `ChampionDeployedEvent` - 棋子部署到战场
- `ChampionUndeployedEvent` - 棋子从战场撤回

#### 经济事件
- `GoldChangedEvent` - 金币变化
- `ShopRefreshedEvent` - 商店刷新
- `ChampionPurchasedEvent` - 棋子购买
- `ChampionSoldEvent` - 棋子出售
- `ExperiencePurchasedEvent` - 经验购买
- `PlayerLevelUpEvent` - 玩家升级
- `PopulationChangedEvent` - 人口变化

#### 战斗事件
- `DamageDealtEvent` - 伤害事件
- `PlayerTakeDamageEvent` - 玩家受到伤害
- `PlayerHealedEvent` - 玩家回复生命值
- `PlayerHPChangedEvent` - 玩家生命值变化

#### 其他事件
- `BonusActivatedEvent` / `BonusDeactivatedEvent` - 羁绊事件
- `EquipmentEquippedEvent` / `EquipmentUnequippedEvent` - 装备事件
- `DebuffAppliedEvent` / `DebuffRemovedEvent` - Debuff事件
- `UIUpdateEvent` / `ShowChampionInfoEvent` / `HideChampionInfoEvent` - UI事件

### 3. GamePlayController 事件集成
已在 `GamePlayController` 中添加以下事件发布：
- ✅ 金币变化事件（购买棋子时）
- ✅ 游戏阶段变化事件
- ✅ 准备阶段开始/结束事件
- ✅ 战斗开始/结束事件
- ✅ 回合开始事件
- ✅ 棋子战斗开始事件
- ✅ 玩家受到伤害事件
- ✅ 玩家生命值变化事件
- ✅ 棋子死亡事件（需要调用者传递参数）
- ✅ 游戏结束事件

## 使用示例

### 订阅事件
```csharp
private void Start()
{
    GameEventBus.Instance.Subscribe<GoldChangedEvent>(OnGoldChanged);
    GameEventBus.Instance.Subscribe<BattleStartEvent>(OnBattleStart);
}

private void OnGoldChanged(GoldChangedEvent eventData)
{
    Debug.Log($"金币: {eventData.NewGold}");
}

private void OnBattleStart(BattleStartEvent eventData)
{
    Debug.Log("战斗开始！");
}

private void OnDestroy()
{
    if (GameEventBus.Instance != null)
    {
        GameEventBus.Instance.Unsubscribe<GoldChangedEvent>(OnGoldChanged);
        GameEventBus.Instance.Unsubscribe<BattleStartEvent>(OnBattleStart);
    }
}
```

### 发布事件
```csharp
// 发布带数据的事件
GameEventBus.Instance.Publish(new GoldChangedEvent(oldGold, newGold));

// 发布无数据的事件
GameEventBus.Instance.Publish(new BattleStartEvent());
```

## 下一步工作

### 需要迁移的系统
1. **UIController** - 订阅事件，实现事件驱动的UI更新
2. **ChampionController** - 发布棋子相关事件
3. **ChampionShop** - 发布商店相关事件
4. **ChampionBonusEffect** - 发布羁绊相关事件
5. **EquipmentManager** - 发布装备相关事件
6. **DebuffController** - 发布Debuff相关事件

### 迁移步骤
1. 在目标系统中订阅相关事件
2. 将直接调用替换为事件发布
3. 测试确保功能正常
4. 逐步移除旧的直接调用代码

## 注意事项

1. **OnChampionDeath 方法签名已更改**
   - 旧：`OnChampionDeath()`
   - 新：`OnChampionDeath(ChampionController champion, ChampionController killer = null)`
   - 已在 `ChampionController` 中修复调用

2. **事件系统是类型安全的**
   - 使用泛型避免类型转换错误
   - 编译时检查类型匹配

3. **必须取消订阅**
   - 在 `OnDestroy()` 中取消所有订阅
   - 避免内存泄漏

4. **空引用检查**
   - 发布事件前检查 `GameEventBus.Instance != null`

## 文件结构

```
Assets/asoliddev - Auto Chess/Scripts/Core/
├── IGameEvent.cs                    # 事件接口
├── GameEventBus.cs                  # 事件总线
└── Events/
    ├── GameStageEvents.cs          # 游戏阶段事件
    ├── ChampionEvents.cs           # 棋子事件
    ├── EconomyEvents.cs            # 经济事件
    ├── CombatEvents.cs             # 战斗事件
    ├── BonusEvents.cs              # 羁绊事件
    ├── EquipmentEvents.cs          # 装备事件
    ├── DebuffEvents.cs             # Debuff事件
    ├── UIEvents.cs                 # UI事件
    ├── 事件系统使用指南.md          # 使用文档
    └── README.md                   # 本文件
```
