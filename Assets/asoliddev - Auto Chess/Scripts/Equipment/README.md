# 装备系统基础框架

## 📋 概述

装备系统基础框架已完成，提供了完整的装备管理功能，包括装备数据配置、装备组件、装备管理器和装备库。

## 🏗️ 架构设计

### 核心类结构

```
Equipment/
├── EquipmentQuality.cs          # 装备品质枚举
├── EquipmentData.cs             # 装备数据配置（ScriptableObject）
├── IEquipmentEffect.cs          # 装备效果接口
├── EquipmentComponent.cs        # 装备组件（挂载到ChessPiece）
├── EquipmentManager.cs          # 装备管理器（单例）
├── EquipmentLibrary.cs          # 装备库
├── README.md                    # 本文件
└── 装备系统使用说明.md          # 详细使用文档
```

### 设计原则

1. **组件化设计**: 使用`EquipmentComponent`管理每个棋子的装备
2. **事件驱动**: 通过`EventSystem`解耦模块通信
3. **数据配置**: 使用`ScriptableObject`配置装备数据
4. **单例模式**: `EquipmentManager`使用单例模式
5. **接口扩展**: 通过`IEquipmentEffect`接口支持自定义效果

## 📦 已实现功能

### ✅ 基础功能

1. **装备数据配置** (`EquipmentData.cs`)
   - ScriptableObject资源
   - 支持15+种属性加成
   - 支持品质、唯一性、槽位配置

2. **装备组件** (`EquipmentComponent.cs`)
   - 管理最多3个常规装备槽位
   - 管理不占槽位的特殊装备
   - 自动应用/移除属性加成
   - 与`ChessStats`完全集成

3. **装备管理器** (`EquipmentManager.cs`)
   - 单例模式
   - 提供装备/卸下接口
   - 监听棋子重置事件

4. **装备库** (`EquipmentLibrary.cs`)
   - 按品质组织装备
   - 支持按名称、图标查询
   - 支持获取同品质随机装备

5. **事件系统集成**
   - `EquipmentEquipped`事件
   - `EquipmentUnequipped`事件
   - 与现有`EventSystem`完全兼容

6. **ChessPiece集成**
   - 自动添加`EquipmentComponent`
   - 棋子重置时自动重新应用装备效果
   - 提供便捷的访问接口

## 🎯 核心特性

### 1. 装备槽位系统

- **常规装备**: 每个棋子最多3个槽位
- **特殊装备**: 不占槽位，数量无限制（受唯一性限制）

### 2. 属性加成系统

装备自动提供以下属性加成：
- 生命值、攻击力、法强
- 护甲、魔抗、伤害减免
- 攻击速度、移动速度、攻击范围
- 暴击几率、暴击倍率、伤害增幅
- 法力值相关属性
- 吸血倍率

### 3. 装备品质系统

- Normal (1): 普通装备
- HighEnd (2): 高端装备
- Super (3): 超级装备
- Functional (4): 功能性装备
- Special (5): 特殊装备

### 4. 唯一性检查

- 支持标记装备为唯一
- 同一棋子不能装备多个相同唯一装备

## 📝 使用示例

### 创建装备数据

```csharp
// 在Unity编辑器中：
// 右键 → Create → AutoChess → Equipment Data
// 配置装备属性
```

### 装备物品

```csharp
// 获取装备
EquipmentData equipment = EquipmentLibrary.Instance.GetEquipmentByName("金属带扣");

// 装备到棋子
EquipmentManager.Instance.EquipToChess(chessPiece, equipment);
```

### 查询装备

```csharp
var equipmentComponent = chessPiece.EquipmentComponent;
bool isEquipped = equipmentComponent.IsEquipped(equipment);
int count = equipmentComponent.EquippedCount;
```

## 🔄 与现有系统集成

### ChessPiece

- ✅ 自动包含`EquipmentComponent`
- ✅ 棋子重置时自动重新应用装备效果
- ✅ 提供`EquipmentComponent`属性访问

### ChessStats

- ✅ 装备效果直接应用到`ChessStats`
- ✅ 属性实时更新
- ✅ 自动限制属性值范围

### EventSystem

- ✅ 装备装备/卸下时发布事件
- ✅ 与现有事件系统完全兼容

## 🚀 后续开发计划

### 待实现功能

1. **特殊效果系统**
   - [ ] 通过反射加载效果脚本
   - [ ] 实现`IEquipmentEffect`接口的具体效果类
   - [ ] 支持动态效果应用/移除

2. **装备合成系统**
   - [ ] 装备合成规则配置
   - [ ] 合成UI和逻辑

3. **装备掉落系统**
   - [ ] 战斗掉落装备
   - [ ] 掉落概率配置

4. **UI系统**
   - [ ] 装备显示UI
   - [ ] 装备拖拽系统
   - [ ] 装备详情面板

5. **性能优化**
   - [ ] 装备效果缓存
   - [ ] 批量更新优化

## 📚 文档

- [装备系统使用说明.md](./装备系统使用说明.md) - 详细使用文档
- [README.md](./README.md) - 本文件

## ⚠️ 注意事项

1. **装备库配置**: 需要在场景中创建`EquipmentLibrary`并配置装备数组
2. **事件订阅**: 记得在`OnDestroy`中取消订阅事件
3. **属性限制**: 系统会自动限制属性值范围（如伤害减免在0-1之间）
4. **唯一性**: 唯一装备不能重复装备

## 🎉 总结

装备系统基础框架已完成，提供了：
- ✅ 完整的装备数据配置系统
- ✅ 灵活的装备组件管理
- ✅ 便捷的装备管理器接口
- ✅ 完善的装备库查询功能
- ✅ 与现有系统的无缝集成

系统设计具有良好的扩展性，可以方便地添加新功能和自定义效果。
