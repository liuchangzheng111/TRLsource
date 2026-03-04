using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 装备测试生成器 - 在游戏开始时生成测试装备
/// </summary>
public class EquipmentTestGenerator : MonoBehaviour
{
    private static EquipmentTestGenerator _instance;
    public static EquipmentTestGenerator Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EquipmentTestGenerator>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("EquipmentTestGenerator");
                    _instance = go.AddComponent<EquipmentTestGenerator>();
                }
            }
            return _instance;
        }
    }


    [Header("测试设置")]
    [Tooltip("是否在游戏开始时自动生成测试装备")]
    [SerializeField] public bool _generateOnStart = true;
    
    [Tooltip("生成的装备数量配置")]
    [SerializeField] private int _normalCount = 5;      // 普通装备数量
    [SerializeField] private int _highEndCount = 3;     // 高端装备数量
    [SerializeField] private int _superCount = 2;        // 超级装备数量
    [SerializeField] private int _functionalCount = 1;   // 功能性装备数量
    [SerializeField] private int _specialCount = 1;      // 特殊装备数量
    
    [Header("引用")]
    [Tooltip("装备库引用（如果为空，会自动查找）")]
    [SerializeField] private EquipmentLibrary _equipmentLibrary;   
    
    [Header("调试")]
    [Tooltip("是否在控制台输出生成信息")]
    [SerializeField] private bool _logGenerationInfo = true;

    private EquipmentInventoryUI _inventoryUI;

    private void Start()
    {

    }
    
    /// <summary>
    /// 生成测试装备
    /// </summary>
    public void GenerateTestEquipments()
    {
        // 获取装备库
        if (_equipmentLibrary == null)
        {
            _equipmentLibrary = FindObjectOfType<EquipmentLibrary>();
            if (_equipmentLibrary == null)
            {
                _equipmentLibrary = EquipmentManager.Instance?.GetEquipmentLibrary();
            }
        }
        
        if (_equipmentLibrary == null)
        {
            Debug.LogError("EquipmentTestGenerator: EquipmentLibrary not found! Cannot generate test equipments.");
            return;
        }
        
        // 获取装备背包UI
        if (_inventoryUI == null)
        {
            _inventoryUI = EquipmentManager.Instance.EquipmentInventoryUI;
        }
        
        if (_inventoryUI == null)
        {
            Debug.LogWarning("EquipmentTestGenerator: EquipmentInventoryUI not found! Test equipments will be generated but not added to inventory.");
        }
        
        List<EquipmentData> generatedEquipments = new List<EquipmentData>();
        
        // 生成普通装备
        GenerateEquipmentsByQuality(EquipmentQuality.Normal, _normalCount, generatedEquipments);
        
        // 生成高端装备
        GenerateEquipmentsByQuality(EquipmentQuality.HighEnd, _highEndCount, generatedEquipments);
        
        // 生成超级装备
        GenerateEquipmentsByQuality(EquipmentQuality.Super, _superCount, generatedEquipments);
        
        // 生成功能性装备
        GenerateEquipmentsByQuality(EquipmentQuality.Functional, _functionalCount, generatedEquipments);
        
        // 生成特殊装备
        GenerateEquipmentsByQuality(EquipmentQuality.Special, _specialCount, generatedEquipments);
        
        // 添加到装备背包UI
        if (_inventoryUI != null)
        {
            // 获取当前装备列表
            List<EquipmentData> currentEquipments = new List<EquipmentData>();
            
            // 添加新生成的装备
            foreach (var equipment in generatedEquipments)
            {
                if (_inventoryUI.CanAddEquipment())
                {
                    if (_inventoryUI.AddEquipment(equipment))
                    {
                        if (_logGenerationInfo)
                        {
                            Debug.Log($"EquipmentTestGenerator: Added {equipment.equipmentName} ({equipment.quality}) to inventory.");
                        }
                    }
                }
                else
                {
                    Debug.LogWarning($"EquipmentTestGenerator: Inventory is full! Cannot add {equipment.equipmentName}.");
                    break;
                }
            }
        }
        
        if (_logGenerationInfo)
        {
            Debug.Log($"EquipmentTestGenerator: Generated {generatedEquipments.Count} test equipments.");
        }
    }
    
    /// <summary>
    /// 根据品质生成指定数量的装备
    /// </summary>
    private void GenerateEquipmentsByQuality(EquipmentQuality quality, int count, List<EquipmentData> resultList)
    {
        if (count <= 0) return;
        
        // 获取该品质的所有装备
        List<EquipmentData> equipments = _equipmentLibrary.GetEquipmentsByQuality(quality);
        
        if (equipments == null || equipments.Count == 0)
        {
            Debug.LogWarning($"EquipmentTestGenerator: No equipments found for quality {quality}. Skipping generation.");
            return;
        }
        
        // 随机选择装备
        for (int i = 0; i < count && i < equipments.Count; i++)
        {
            int randomIndex = Random.Range(0, equipments.Count);
            EquipmentData selectedEquipment = equipments[randomIndex];
            
            if (selectedEquipment != null)
            {
                resultList.Add(selectedEquipment);
                
                if (_logGenerationInfo)
                {
                    Debug.Log($"EquipmentTestGenerator: Selected {selectedEquipment.equipmentName} ({quality})");
                }
            }
        }
        
        // 如果需要的数量超过可用装备数量，重复选择
        if (count > equipments.Count)
        {
            int remaining = count - equipments.Count;
            for (int i = 0; i < remaining; i++)
            {
                int randomIndex = Random.Range(0, equipments.Count);
                EquipmentData selectedEquipment = equipments[randomIndex];
                
                if (selectedEquipment != null)
                {
                    resultList.Add(selectedEquipment);
                    
                    if (_logGenerationInfo)
                    {
                        Debug.Log($"EquipmentTestGenerator: Selected duplicate {selectedEquipment.equipmentName} ({quality})");
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// 生成单个随机品质的装备
    /// </summary>
    public EquipmentData GenerateRandomEquipment()
    {
        if (_equipmentLibrary == null)
        {
            _equipmentLibrary = FindObjectOfType<EquipmentLibrary>();
        }
        
        if (_equipmentLibrary == null)
        {
            Debug.LogError("EquipmentTestGenerator: EquipmentLibrary not found!");
            return null;
        }
        
        // 随机选择品质
        EquipmentQuality[] qualities = (EquipmentQuality[])System.Enum.GetValues(typeof(EquipmentQuality));
        EquipmentQuality randomQuality = qualities[Random.Range(0, qualities.Length)];
        
        // 获取该品质的装备
        List<EquipmentData> equipments = _equipmentLibrary.GetEquipmentsByQuality(randomQuality);
        
        if (equipments == null || equipments.Count == 0)
        {
            Debug.LogWarning($"EquipmentTestGenerator: No equipments found for quality {randomQuality}.");
            return null;
        }
        
        // 随机选择一个
        int randomIndex = Random.Range(0, equipments.Count);
        EquipmentData selectedEquipment = equipments[randomIndex];
        
        if (_logGenerationInfo)
        {
            Debug.Log($"EquipmentTestGenerator: Generated random equipment {selectedEquipment.equipmentName} ({randomQuality})");
        }
        
        return selectedEquipment;
    }
    
    /// <summary>
    /// 清空装备背包并重新生成
    /// </summary>
    public void RegenerateTestEquipments()
    {
        if (_inventoryUI != null)
        {
            _inventoryUI.ClearAllEquipment();
        }
        
        GenerateTestEquipments();
    }
    
    /// <summary>
    /// 手动添加指定装备到背包
    /// </summary>
    public bool AddEquipmentToInventory(EquipmentData equipment)
    {
        if (equipment == null)
        {
            Debug.LogWarning("EquipmentTestGenerator: Cannot add null equipment.");
            return false;
        }
        
        if (_inventoryUI == null)
        {
            _inventoryUI = FindObjectOfType<EquipmentInventoryUI>();
        }
        
        if (_inventoryUI == null)
        {
            Debug.LogError("EquipmentTestGenerator: EquipmentInventoryUI not found!");
            return false;
        }
        
        bool success = _inventoryUI.AddEquipment(equipment);
        
        if (success && _logGenerationInfo)
        {
            Debug.Log($"EquipmentTestGenerator: Added {equipment.equipmentName} to inventory.");
        }
        
        return success;
    }
    
}
