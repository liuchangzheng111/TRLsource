# Unity 自走棋项目

这是一个使用Unity和C#开发的类似云顶之弈的自走棋游戏项目。

## 📁 项目结构

```
Scripts/
├── Core/                  # 核心系统
│   ├── EventSystem.cs    # 事件系统（解耦模块通信）
│   └── GameManager.cs    # 游戏管理器（管理游戏流程）
│
├── Chess/                 # 棋子系统
│   ├── ChessPiece.cs     # 棋子主类
│   ├── ChessData.cs      # 棋子数据配置（ScriptableObject）
│   ├── ChessStats.cs     # 棋子运行时属性
│   ├── HealthComponent.cs # 生命值组件
│   └── HealthSystem.cs   # 生命值系统
│
├── Battle/                # 战斗系统
│   └── BattleManager.cs  # 战斗管理器
│
├── Economics/             # 经济系统
│   └── EconomyManager.cs # 经济管理器
│
├── Equipment/             # 装备系统（待实现）
├── UI/                    # UI系统（待实现）
├── Map/                   # 地图系统（待实现）
└── Utils/                 # 工具类（待实现）
```

## 🎮 核心系统

### 1. 事件系统 (EventSystem)
- 用于解耦各模块之间的通信
- 支持订阅/发布模式
- 单例模式，全局可用

**使用示例**:
```csharp
// 订阅事件
EventSystem.Instance.Subscribe(GameEventType.BattleStart, OnBattleStart);

// 发布事件
EventSystem.Instance.Publish(GameEventType.BattleStart, null);

// 取消订阅
EventSystem.Instance.Unsubscribe(GameEventType.BattleStart, OnBattleStart);
```

### 2. 游戏管理器 (GameManager)
- 管理游戏整体流程
- 控制游戏状态（准备/战斗/结算）
- 管理回合数

### 3. 棋子系统
- **ChessPiece**: 棋子主类，管理所有组件
- **ChessData**: ScriptableObject配置数据
- **ChessStats**: 运行时属性（可动态修改）
- **HealthSystem**: 生命值、护盾、状态效果系统

### 4. 战斗系统
- **BattleManager**: 管理战斗流程
- **BattleField**: 8x8战斗场地

### 5. 经济系统
- **EconomyManager**: 管理金币、利息、连胜/连败
- **ShopSystem**: 商店刷新和购买

## 🚀 快速开始

### 1. 创建事件系统
在场景中会自动创建EventSystem GameObject（单例模式）。

### 2. 创建游戏管理器
```csharp
// GameManager会自动创建单例
GameManager.Instance.StartGame();
```

### 3. 创建棋子数据
1. 在Unity编辑器中右键 → Create → AutoChess → Chess Data
2. 配置棋子属性（生命值、攻击力等）
3. 将ChessData赋值给ChessPiece组件

### 4. 使用生命值系统
```csharp
var healthSystem = new HealthSystem(100f, 10f, 0f);

// 造成伤害
var damage = new HealthModification(50f, DamageType.Physical, source);
healthSystem.ApplyModification(damage);

// 订阅事件
healthSystem.OnDeath += OnChessDeath;
```

## 📝 开发进度

### ✅ 已完成
- [x] 事件系统
- [x] 游戏管理器框架
- [x] 生命值系统
- [x] 棋子基础框架
- [x] 战斗管理器框架
- [x] 经济管理器框架

### 🚧 进行中
- [ ] 棋子AI系统
- [ ] 技能系统
- [ ] 装备系统
- [ ] UI系统

### 📋 待实现
- [ ] 羁绊系统
- [ ] 商店UI
- [ ] 战斗动画
- [ ] 音效系统
- [ ] 存档系统

## 📚 文档

详细设计文档请参考：
- [开发流程文档.md](./开发流程文档.md)
- [游戏设计文档.md](./游戏设计文档.md)
- [项目架构设计.md](./项目架构设计.md)

## 🛠️ 技术栈

- **Unity**: 2021.3 LTS 或更高版本
- **C#**: .NET Framework 4.x
- **架构模式**: MVC/MVP + 组件化设计
- **数据配置**: ScriptableObject

## 📖 代码规范

- **类名**: PascalCase (如: `BattleManager`)
- **方法名**: PascalCase (如: `StartBattle()`)
- **变量名**: camelCase (如: `currentGold`)
- **私有变量**: 下划线前缀 (如: `_isBattleActive`)
- **常量**: UPPER_CASE (如: `MAX_CHESS_COUNT`)

## 🔧 下一步开发建议

1. **完善棋子AI系统**
   - 实现移动逻辑
   - 实现攻击逻辑
   - 实现技能释放逻辑

2. **实现技能系统**
   - 定义技能接口
   - 实现主动技能
   - 实现被动技能

3. **开发UI系统**
   - 战斗界面
   - 商店界面
   - 棋子信息面板

4. **实现羁绊系统**
   - 种族羁绊
   - 职业羁绊
   - 羁绊效果计算

## 📞 注意事项

- 所有Manager类都使用单例模式
- 使用事件系统进行模块间通信，避免直接引用
- 棋子数据使用ScriptableObject配置，便于调整
- 注意性能优化，使用对象池管理棋子

## 🎯 开发优先级

### P0（必须实现）
- ✅ 核心系统框架
- ⏳ 棋子AI系统
- ⏳ 战斗系统完整实现
- ⏳ 基础UI

### P1（重要功能）
- ⏳ 技能系统
- ⏳ 装备系统
- ⏳ 羁绊系统

### P2（优化功能）
- ⏳ 特效系统
- ⏳ 音效系统
- ⏳ 性能优化

---

**祝开发顺利！** 🎮

