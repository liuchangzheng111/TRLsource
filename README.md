# "泰拉"自走棋游戏项目

<div align="center">
![Unity Version](https://img.shields.io/badge/Unity-2021.3%20LTS-blue.svg)
![C#](https://img.shields.io/badge/C%23-8.0-orange.svg)

一个使用Unity和C#开发的类云顶之弈自走棋游戏项目

[功能特性](#-功能特性) • [快速开始](#-快速开始) • [项目结构](#-项目结构) • [开发文档](#-开发文档)

</div>

---

## 📖 项目简介

这是一个不完整的自走棋游戏项目，大概只开发了百分之二三十的样子吧。采用Unity引擎开发，包含完整的战斗系统、经济系统、羁绊系统、装备系统等核心架构，但具体实现还有很大部分未完成。项目采用组件化、事件驱动的架构设计，代码结构还算清晰吧。

### 核心特性

- 🎮 **完整的自走棋玩法** - 准备阶段、战斗阶段、结算阶段的完整游戏循环
- ⚔️ **战斗系统** - 自动战斗、伤害计算、技能系统
- 💰 **经济系统** - 金币管理、商店刷新、棋子购买/出售、利息系统
- 🔗 **羁绊系统** - 多种羁绊类型、激活机制、效果应用
- 🛡️ **装备系统** - 即泰拉里的饰品，装备配置、效果应用
- 🎯 **Debuff系统** - 完整的Debuff应用、免疫、效果系统（未完成）
- 🎨 **UI系统** - 只有游戏中的完整的用户界面、棋子详情、羁绊显示

---

## ✨ 功能特性

### 已实现功能

- ✅ **核心系统**
  - 事件驱动架构（EventSystem）
  - 游戏状态管理（GameManager）
  - 单例模式管理器系统

- ✅ **棋子系统**
  - 棋子数据配置（ScriptableObject）
  - 棋子属性系统（ChessStats）
  - 生命值系统（HealthSystem）
  - 攻击组件（AttackComponent）
  - 战斗AI（CombatAI）

- ✅ **战斗系统**
  - 战斗管理器（BattleManager）
  - 战场网格系统（BattleField）
  - 战斗计时器
  - 战斗结果判定

- ✅ **经济系统**
  - 金币管理（EconomyManager）
  - 商店系统（ShopUIManager）
  - 棋子购买/出售
  - 利息计算

- ✅ **羁绊系统**
  - 羁绊类型配置（ChessChainType）
  - 羁绊管理器（ChainManager）
  - 羁绊计数与激活
  - 羁绊UI显示（ScrollableChainBar）

- ✅ **装备系统**
  - 装备数据配置（EquipmentData）
  - 装备组件（EquipmentComponent）
  - 装备管理器（EquipmentManager）
  - 装备UI（EquipmentInventoryUI）

- ✅ **UI系统**
  - 游戏主界面（GameUIManager）
  - 棋子详情UI（ChessDetailUI）
  - 商店UI（ShopUIManager）
  - 羁绊栏UI（ScrollableChainBar）
  - 装备栏UI（EquipmentInventoryUI）

### 开发中功能

- 🚧 **Debuff系统**
  - Debuff数据配置
  - Debuff组件
  - 免疫系统
  - Debuff效果系统
- 🚧 **技能系统**
  - 主动技能
  - 被动技能
  - 技能效果

---

## 🚀 快速开始

### 环境要求

- **Unity**: 2021.3 LTS 或更高版本
- **.NET Framework**: 4.x
- **操作系统**: Windows 10/11, macOS, Linux

### 安装步骤

1. **克隆仓库**
   ```bash
   git clone https://github.com/your-username/TRL.git
   cd TRL
   ```

2. **项目说明**
   
   - 本仓库包含Assets、ProjectSettings、UserSettings、Packages等核心库，可自行进行替换
   - 特别说明：OldScripts为项目初期代码，由于代码粗糙自己都看不下去了，遂借助AI coding（主要为cursor）进行重构，但其实旧代码的功能更加齐全，羁绊、debuff效果也都已实现（但相关数据也为初期版本）

### 项目配置

1. **创建自定义棋子数据**
   - 在Unity编辑器中右键点击 `Assets` → `Create` → `AutoChess` → `Chess Data`
   - 配置棋子属性（生命值、攻击力、防御等）
   - 设置羁绊类型

2. **创建自定义装备数据**
   - 右键点击 `Assets` → `Create` → `AutoChess` → `Equipment Data`
   - 配置装备属性加成

3. **创建自定义羁绊类型**
   - 右键点击 `Assets` → `Create` → `AutoChess` → `Chess Chain Type`
   - 配置羁绊激活条件和效果

---

## 📁 目前的项目结构

```
TRL/
├── Assets/
│   └── asoliddev - Auto Chess/
│       ├── Scripts/
│       │   ├── Core/                    # 核心系统
│       │   │   ├── GameManager.cs       # 游戏管理器
│       │   │   ├── EventSystem.cs       # 事件系统
│       │   │   └── InputController.cs   # 输入控制
│       │   │
│       │   ├── Chess/                   # 棋子系统
│       │   │   ├── ChessPiece.cs        # 棋子主类
│       │   │   ├── ChessData.cs         # 棋子数据
│       │   │   ├── ChessStats.cs        # 棋子属性
│       │   │   └── HealthComponent.cs   # 生命值组件
│       │   │
│       │   ├── Battle/                  # 战斗系统
│       │   │   ├── BattleManager.cs     # 战斗管理器
│       │   │   ├── BattleField.cs       # 战场网格
│       │   │   └── CombatAI.cs          # 战斗AI
│       │   │
│       │   ├── Economy/                 # 经济系统
│       │   │   ├── EconomyManager.cs    # 经济管理器
│       │   │   └── ShopUIManager.cs     # 商店UI管理器
│       │   │
│       │   ├── Chain/                   # 羁绊系统
│       │   │   ├── ChainManager.cs      # 羁绊管理器
│       │   │   ├── ChessChainType.cs    # 羁绊类型
│       │   │   └── ChessChain.cs        # 羁绊配置
│       │   │
│       │   ├── Equipment/               # 装备系统
│       │   │   ├── EquipmentManager.cs  # 装备管理器
│       │   │   ├── EquipmentComponent.cs # 装备组件
│       │   │   └── EquipmentData.cs     # 装备数据
│       │   │
│       │   ├── Debuff/                  # Debuff系统（开发中）
│       │   │   ├── DebuffComponent.cs   # Debuff组件
│       │   │   ├── DebuffData.cs        # Debuff数据
│       │   │   └── ImmunitySystem.cs    # 免疫系统
│       │   │
│       │   └── UI/                      # UI系统
│       │       ├── GameUIManager.cs     # 游戏UI管理器
│       │       ├── ChessDetailUI.cs     # 棋子详情UI
│       │       ├── ScrollableChainBar.cs # 羁绊栏UI
│       │       └── EquipmentInventoryUI.cs # 装备栏UI
│       │
│       ├── Prefabs/                     # 预制体
│       ├── Scenes/                       # 场景文件
│       └── Resources/                   # 资源文件
│
├── Packages/                            # Unity包管理
├── ProjectSettings/                     # 项目设置
└── README.md                           # 本文件
```

---

## 🏗️ 架构设计

### 设计模式

- **单例模式** - 所有Manager类使用单例模式
- **组件化设计** - 棋子使用组件系统（Component-based）
- **事件驱动** - 模块间通过EventSystem通信
- **数据驱动** - 使用ScriptableObject配置数据

### 核心系统举例

#### 事件系统（EventSystem）
```csharp
// 发布事件
EventSystem.Instance.Publish(GameEventType.ChessPieceDeath, chessPiece);

// 订阅事件
EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeath, OnChessDeath);
```

#### 游戏管理器（GameManager）
- 管理游戏状态（准备、战斗、结算）
- 控制游戏流程
- 管理回合系统

#### 战斗管理器（BattleManager）
- 管理战斗流程
- 跟踪战斗中的棋子
- 判定战斗结果
- 战斗计时器

---

## 📚 开发文档

### 系统文档

- [羁绊系统使用说明](./Assets/asoliddev%20-%20Auto%20Chess/Scripts/Chess/羁绊系统使用说明.md)
- [Debuff系统开发架构设计书](./Assets/asoliddev%20-%20Auto%20Chess/Scripts/Debuff/Debuff系统开发架构设计书.md)

### 代码规范

- **类名**: PascalCase (如: `BattleManager`)
- **方法名**: PascalCase (如: `StartBattle()`)
- **变量名**: camelCase (如: `currentGold`)
- **私有变量**: 下划线前缀 (如: `_isBattleActive`)
- **常量**: UPPER_CASE (如: `MAX_CHESS_COUNT`)

### 开发规范

- 遵循SOLID原则
- 使用接口和抽象类提高可扩展性
- 添加必要的注释和文档
- 使用事件系统解耦模块

---

## 🎮 游戏玩法（仍未完善）

### 基本流程

1. **准备阶段**
   - 购买棋子
   - 部署棋子到战场
   - 配置装备
   - 查看羁绊效果

2. **战斗阶段**
   - 自动战斗
   - 观看战斗过程
   - 查看战斗计时

3. **结算阶段**
   - 查看战斗结果
   - 获得奖励
   - 进入下一回合

### 核心机制

- **羁绊系统**: 相同羁绊类型的棋子会激活羁绊效果
- **装备系统**: 为棋子装备物品提升属性
- **经济系统**: 管理金币，购买棋子，获得利息
- **战斗系统**: 自动战斗，AI控制棋子行为

---

## 🤝 项目贡献

欢迎贡献代码！

虽然这个项目只是我的一时灵感，也是我第一次用unity做一个游戏项目，算是一次很有价值的探索吧。但毕竟我的能力有限，所以如果你对此项目感兴趣，可以尽情拉取和修改。

### 贡献规范

- 请随意贡献，不受任何约束

---

## 📝 更新日志

### v1.0 (即旧代码，已废弃)

### v1.1 (开发中，但估计之后进度会非常慢甚至停滞)
- ✅ 核心系统框架
- ✅ 棋子系统
- ✅ 战斗系统
- ✅ 经济系统
- ✅ 羁绊系统
- ✅ 装备系统
- ✅ UI系统
- 🚧 Debuff系统（开发中）

---

## 👥 作者

- **开发者** - [liuchangzheng111](https://github.com/liuchangzheng111)

---

## 🙏 致谢

- Unity Technologies - 提供优秀的游戏引擎
- 参考了云顶之弈等自走棋游戏的玩法设计
- 感谢所有贡献者的支持

---

## 📧 联系方式

如有问题或建议，请通过以下方式联系：

- 提交 Issue: [GitHub Issues](https://github.com/liuchangzheng111/TRL/issues)
- 邮箱: czliu6451@gmail.com

---

<div align="center">

**如果这个项目对你有帮助，请给一个 ⭐ Star！**

Made with ❤️ using Unity

</div>
