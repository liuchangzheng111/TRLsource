using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 装备库 - 管理所有装备资源
/// </summary>
public class EquipmentLibrary : MonoBehaviour
{
    [Header("装备资源数组")]
    [SerializeField] private EquipmentData[] normalEquipments;
    [SerializeField] private EquipmentData[] highEndEquipments;
    [SerializeField] private EquipmentData[] superEquipments;
    [SerializeField] private EquipmentData[] functionalEquipments;
    [SerializeField] private EquipmentData[] specialEquipments;
    
    // 装备字典（按名称索引）
    private Dictionary<string, EquipmentData> _equipmentDict = new Dictionary<string, EquipmentData>();
    
    // 按品质分组的装备列表
    private Dictionary<EquipmentQuality, List<EquipmentData>> _equipmentsByQuality = 
        new Dictionary<EquipmentQuality, List<EquipmentData>>();
    
    private void Awake()
    {
        InitializeLibrary();
    }
    
    /// <summary>
    /// 初始化装备库
    /// </summary>
    private void InitializeLibrary()
    {
        _equipmentDict.Clear();
        _equipmentsByQuality.Clear();
        
        // 初始化各品质列表
        foreach (EquipmentQuality quality in System.Enum.GetValues(typeof(EquipmentQuality)))
        {
            _equipmentsByQuality[quality] = new List<EquipmentData>();
        }
        
        // 加载普通装备
        if (normalEquipments != null)
        {
            foreach (var equipment in normalEquipments)
            {
                if (equipment != null)
                {
                    AddEquipment(equipment);
                }
            }
        }
        
        // 加载高端装备
        if (highEndEquipments != null)
        {
            foreach (var equipment in highEndEquipments)
            {
                if (equipment != null)
                {
                    AddEquipment(equipment);
                }
            }
        }
        
        // 加载超级装备
        if (superEquipments != null)
        {
            foreach (var equipment in superEquipments)
            {
                if (equipment != null)
                {
                    AddEquipment(equipment);
                }
            }
        }
        
        // 加载功能性装备
        if (functionalEquipments != null)
        {
            foreach (var equipment in functionalEquipments)
            {
                if (equipment != null)
                {
                    AddEquipment(equipment);
                }
            }
        }
        
        // 加载特殊装备
        if (specialEquipments != null)
        {
            foreach (var equipment in specialEquipments)
            {
                if (equipment != null)
                {
                    AddEquipment(equipment);
                }
            }
        }
    }
    
    /// <summary>
    /// 添加装备到库中
    /// </summary>
    private void AddEquipment(EquipmentData equipment)
    {
        if (equipment == null) return;
        
        // 添加到字典
        if (!string.IsNullOrEmpty(equipment.equipmentName))
        {
            _equipmentDict[equipment.equipmentName] = equipment;
        }
        
        // 添加到品质列表
        if (_equipmentsByQuality.ContainsKey(equipment.quality))
        {
            _equipmentsByQuality[equipment.quality].Add(equipment);
        }
    }
    
    /// <summary>
    /// 根据名称获取装备
    /// </summary>
    public EquipmentData GetEquipmentByName(string name)
    {
        if (_equipmentDict.ContainsKey(name))
        {
            return _equipmentDict[name];
        }
        return null;
    }
    
    /// <summary>
    /// 根据图标获取装备
    /// </summary>
    public EquipmentData GetEquipmentByIcon(Sprite icon)
    {
        if (icon == null) return null;
        
        foreach (var equipment in _equipmentDict.Values)
        {
            if (equipment.icon == icon)
            {
                return equipment;
            }
        }
        return null;
    }
    
    /// <summary>
    /// 获取指定品质的所有装备
    /// </summary>
    public List<EquipmentData> GetEquipmentsByQuality(EquipmentQuality quality)
    {
        if (_equipmentsByQuality.ContainsKey(quality))
        {
            return new List<EquipmentData>(_equipmentsByQuality[quality]);
        }
        return new List<EquipmentData>();
    }
    
    /// <summary>
    /// 获取同品质的随机装备
    /// </summary>
    public EquipmentData GetRandomEquipmentInSameQuality(EquipmentData referenceEquipment)
    {
        if (referenceEquipment == null) return null;
        
        var equipments = GetEquipmentsByQuality(referenceEquipment.quality);
        if (equipments.Count == 0) return null;
        
        int randomIndex = Random.Range(0, equipments.Count);
        return equipments[randomIndex];
    }
    
    /// <summary>
    /// 获取所有装备
    /// </summary>
    public List<EquipmentData> GetAllEquipments()
    {
        return new List<EquipmentData>(_equipmentDict.Values);
    }
    
    /// <summary>
    /// 检查装备是否存在
    /// </summary>
    public bool HasEquipment(string name)
    {
        return _equipmentDict.ContainsKey(name);
    }
}
