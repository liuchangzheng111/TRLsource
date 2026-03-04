# EquipmentTestGenerator 使用说明

## 功能概述

`EquipmentTestGenerator` 是一个测试工具类，用于在游戏开始时自动生成不同品质的随机装备，方便在游戏场景中进行装备系统的测试。

## 使用方法

### 1. 在Unity场景中设置

1. **创建GameObject**：
   - 在场景中创建一个GameObject，命名为 "EquipmentTestGenerator"
   - 添加 `EquipmentTestGenerator` 组件

2. **配置参数**：
   - **Generate On Start**: 是否在游戏开始时自动生成装备（默认：true）
   - **Normal Count**: 普通装备生成数量（默认：5）
   - **High End Count**: 高端装备生成数量（默认：3）
   - **Super Count**: 超级装备生成数量（默认：2）
   - **Functional Count**: 功能性装备生成数量（默认：1）
   - **Special Count**: 特殊装备生成数量（默认：1）
   - **Equipment Library**: 装备库引用（如果为空，会自动查找）
   - **Equipment Inventory UI**: 装备背包UI引用（如果为空，会自动查找）
   - **Log Generation Info**: 是否在控制台输出生成信息（默认：true）

### 2. 自动生成

如果 `Generate On Start` 为 true，游戏开始时会自动：
1. 从 `EquipmentLibrary` 中获取各品质的装备
2. 随机选择指定数量的装备
3. 添加到 `EquipmentInventoryUI` 中

### 3. 手动调用

也可以通过代码手动调用：

```csharp
EquipmentTestGenerator generator = FindObjectOfType<EquipmentTestGenerator>();

// 生成测试装备
generator.GenerateTestEquipments();

// 重新生成（清空后重新生成）
generator.RegenerateTestEquipments();

// 生成单个随机装备
EquipmentData randomEquipment = generator.GenerateRandomEquipment();

// 手动添加装备到背包
generator.AddEquipmentToInventory(equipmentData);

// 查看统计信息
generator.LogEquipmentStatistics();
```

## 装备品质

生成的装备包括以下品质：

- **Normal (普通装备)**: 基础装备，数量最多
- **HighEnd (高端装备)**: 中等品质装备
- **Super (超级装备)**: 高品质装备
- **Functional (功能性装备)**: 特殊功能装备（如拆卸器）
- **Special (特殊装备)**: 不占槽位的特殊装备

## 注意事项

1. **EquipmentLibrary 必须存在**：
   - 场景中必须有 `EquipmentLibrary` 组件
   - 装备库中必须配置了对应品质的装备数据
   - 如果某个品质没有装备，会跳过该品质的生成

2. **EquipmentInventoryUI 可选**：
   - 如果没有找到 `EquipmentInventoryUI`，装备仍然会生成，但不会添加到背包
   - 可以通过代码手动添加到背包

3. **装备数量限制**：
   - 装备背包最多20个装备
   - 如果生成的装备超过限制，会停止添加并输出警告

4. **重复装备**：
   - 如果需要的数量超过可用装备数量，会重复选择装备
   - 例如：需要5个普通装备，但只有3个，会重复选择

## 示例配置

### 基础测试配置
```
Normal Count: 5
High End Count: 3
Super Count: 2
Functional Count: 1
Special Count: 1
总计: 12个装备
```

### 大量测试配置
```
Normal Count: 10
High End Count: 5
Super Count: 3
Functional Count: 2
Special Count: 2
总计: 22个装备（会受背包限制）
```

### 最小测试配置
```
Normal Count: 2
High End Count: 1
Super Count: 1
Functional Count: 0
Special Count: 0
总计: 4个装备
```

## 调试功能

### 控制台输出

如果 `Log Generation Info` 为 true，会在控制台输出：
- 每个生成的装备名称和品质
- 生成的总数量
- 添加到背包的装备信息
- 警告和错误信息

### 统计信息

调用 `LogEquipmentStatistics()` 可以查看：
- 当前装备数量
- 最大装备数量
- 是否可以添加更多装备

## 代码示例

### 在GameManager中集成

```csharp
public class GameManager : MonoBehaviour
{
    [SerializeField] private EquipmentTestGenerator _equipmentTestGenerator;
    
    private void Start()
    {
        // 如果测试生成器存在，生成测试装备
        if (_equipmentTestGenerator != null)
        {
            _equipmentTestGenerator.GenerateTestEquipments();
        }
    }
}
```

### 运行时重新生成

```csharp
// 在运行时按R键重新生成装备
void Update()
{
    if (Input.GetKeyDown(KeyCode.R))
    {
        EquipmentTestGenerator generator = FindObjectOfType<EquipmentTestGenerator>();
        if (generator != null)
        {
            generator.RegenerateTestEquipments();
        }
    }
}
```

## 故障排除

### 问题：没有生成装备

**可能原因**：
1. `EquipmentLibrary` 不存在或未配置
2. 装备库中没有对应品质的装备
3. `Generate On Start` 设置为 false

**解决方法**：
1. 检查场景中是否有 `EquipmentLibrary` 组件
2. 检查装备库是否配置了装备数据
3. 确保 `Generate On Start` 为 true 或手动调用 `GenerateTestEquipments()`

### 问题：装备没有添加到背包

**可能原因**：
1. `EquipmentInventoryUI` 不存在
2. 背包已满（超过20个）

**解决方法**：
1. 检查场景中是否有 `EquipmentInventoryUI` 组件
2. 减少生成数量或清空背包

### 问题：某些品质的装备没有生成

**可能原因**：
1. 装备库中没有该品质的装备数据

**解决方法**：
1. 在 `EquipmentLibrary` 中配置对应品质的装备
2. 检查控制台是否有警告信息

## 总结

`EquipmentTestGenerator` 是一个便捷的测试工具，可以快速生成测试装备，方便进行装备系统的测试和调试。只需要在场景中添加组件并配置参数，就可以自动生成测试装备。
