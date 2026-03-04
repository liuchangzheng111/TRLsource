using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 装备背包UI - 显示可用的装备列表，支持拖拽装备到棋子
/// </summary>
public class EquipmentInventoryUI : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private GameObject _equipmentContainer; // 装备容器（需要添加GridLayoutGroup组件）
    [SerializeField] private GameObject _equipmentUIPrefab; // 装备UI预制件
    
    [Header("设置")]
    [Tooltip("最大装备数量")]
    [SerializeField] private int _maxEquipmentUIToShow = 20;
    
    [Header("Grid Layout设置")]
    [Tooltip("GridLayoutGroup组件（如果为空，会自动添加）")]
    [SerializeField] private GridLayoutGroup _gridLayoutGroup;
    
    [Header("Tooltip引用")]
    [SerializeField] private EquipmentDetailUI _equipmentDetailUI;
    
    // 装备背包的背包预制件列表
    private List<GameObject> _equipmentUIList = new List<GameObject>();

    private List<EquipmentData> _equipmentList = new List<EquipmentData>();


    public int MaxEquipmentUIToShow => _maxEquipmentUIToShow;

    private void Start()
    {
        // 初始化GridLayoutGroup
        InitializeGridLayout();
    }
    
    /// <summary>
    /// 初始化GridLayoutGroup
    /// </summary>
    private void InitializeGridLayout()
    {
        if (_equipmentContainer == null)
        {
            Debug.LogError("EquipmentInventoryUI: Equipment Container is not assigned!");
            return;
        }
        
        // 获取或添加GridLayoutGroup组件
        if (_gridLayoutGroup == null)
        {
            _gridLayoutGroup = _equipmentContainer.GetComponent<GridLayoutGroup>();
            if (_gridLayoutGroup == null)
            {
                _gridLayoutGroup = _equipmentContainer.AddComponent<GridLayoutGroup>();
            }
        }

        // 清除现有的UI（如果有）
        if (_equipmentContainer != null)
        {
            foreach (Transform child in _equipmentContainer.transform)
            {
                Destroy(child.gameObject);
            }
        }

        _equipmentUIList.Clear();

        // 配置GridLayoutGroup（可以根据需求调整）
        if (_gridLayoutGroup != null)
        {

        }
    }

    /// <summary>
    /// 添加装备到背包列表
    /// </summary>
    public bool AddEquipment(EquipmentData equipment)
    {
        if (equipment == null) return false;

        if (_equipmentUIList.Count >= _maxEquipmentUIToShow)
        {
            return false;
        }

        _equipmentList.Add(equipment);
        UpdateVisibleEquipment();

        return true;
    }

    /// <summary>
    /// 从背包列表移除装备
    /// </summary>
    public bool RemoveEquipment(EquipmentData equipment)
    {
        if (_equipmentList.Remove(equipment))
        {
            UpdateVisibleEquipment();
            return true;
        }
        return false;
    }

    /// <summary>
    /// 排序装备（按品质优先级：特殊 > 功能 > 超级 > 高级 > 普通）
    /// </summary>
    private void SortEquipments()
    {
        _equipmentList.Sort((a, b) =>
        {
            // 获取品质优先级（数字越小优先级越高）
            int priorityA = GetQualityPriority(a.quality);
            int priorityB = GetQualityPriority(b.quality);

            // 先按品质优先级排序
            int qualityCompare = priorityA.CompareTo(priorityB);
            if (qualityCompare != 0)
            {
                return qualityCompare;
            }

            // 同品质按名称排序（可选）
            return string.Compare(a.equipmentName, b.equipmentName, System.StringComparison.Ordinal);
        });
    }

    /// <summary>
    /// 获取品质优先级（数字越小优先级越高）
    /// </summary>
    private int GetQualityPriority(EquipmentQuality quality)
    {
        switch (quality)
        {
            case EquipmentQuality.Special: return 1;  // 特殊装备 - 最高优先级
            case EquipmentQuality.Functional: return 2;  // 功能装备
            case EquipmentQuality.Super: return 3;  // 超级装备
            case EquipmentQuality.HighEnd: return 4;  // 高级装备
            case EquipmentQuality.Normal: return 5;  // 普通装备 - 最低优先级
            default: return 99;
        }
    }

    /// <summary>
    /// 更新可见装备显示
    /// </summary>
    public void UpdateVisibleEquipment()
    {
        // 排序装备
        SortEquipments();
        
        if (_equipmentContainer == null) return;
        
        // 清除所有现有装备UI
        foreach (GameObject equipmentUI in _equipmentUIList)
        {
            if (equipmentUI != null)
            {
                Destroy(equipmentUI);
            }
        }
        _equipmentUIList.Clear();

        // 创建并显示所有装备（最多_maxEquipmentUIToShow个）
        int displayCount = Mathf.Min(_equipmentList.Count, _maxEquipmentUIToShow);
        
        for (int i = 0; i < displayCount; i++)
        {
            EquipmentData equipment = _equipmentList[i];
            
            // 创建装备UI
            GameObject equipmentUI = Instantiate(_equipmentUIPrefab, _equipmentContainer.transform);
            equipmentUI.SetActive(true);
            
            // 更新装备UI
            EquipmentManager.Instance.UpdateEquipmentUI(equipmentUI, equipment);

            // 配置拖拽组件
            EquipmentManager.Instance.SetupDraggableItem(equipmentUI, equipment, _equipmentContainer);

            // 配置Tooltip触发器
            EquipmentManager.Instance.SetupTooltipTrigger(equipmentUI, equipment, _equipmentDetailUI);
            
            _equipmentUIList.Add(equipmentUI);
        }
    }

    /// <summary>
    /// 是否可以添加装备到背包装备栏
    /// </summary>
    /// <returns></returns>
    public bool CanAddEquipment()
    {
        return GetTotalEquipmentCount() <= _maxEquipmentUIToShow;
    }

    /// <summary>
    /// 获取背包装备的总数量
    /// </summary>
    public int GetTotalEquipmentCount()
    {
        return _equipmentList.Count;
    }
    
    /// <summary>
    /// 清空所有装备
    /// </summary>
    public void ClearAllEquipment()
    {
        _equipmentList.Clear();
        UpdateVisibleEquipment();
    }
}
