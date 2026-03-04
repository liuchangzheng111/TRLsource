using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 装备管理器 - 管理全局装备系统（单例）
/// </summary>
public class EquipmentManager : MonoBehaviour
{
    private static EquipmentManager _instance;
    public static EquipmentManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EquipmentManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("EquipmentManager");
                    _instance = go.AddComponent<EquipmentManager>();
                }
            }
            return _instance;
        }
    }
    
    [Header("装备库引用")]
    [SerializeField] private EquipmentLibrary _equipmentLibrary;

    [Header("装备背包UI引用")]
    [SerializeField] private EquipmentInventoryUI _equipmentInventoryUI;

    [Header("品质边框（可选）")]
    [SerializeField] private Sprite _normalFrame;
    [SerializeField] private Sprite _highEndFrame;
    [SerializeField] private Sprite _superFrame;
    [SerializeField] private Sprite _functionalFrame;
    [SerializeField] private Sprite _specialFrame;

    // 全局装备列表（用于掉落、商店等）
    private List<EquipmentData> _availableEquipments = new List<EquipmentData>();

    public EquipmentInventoryUI EquipmentInventoryUI => _equipmentInventoryUI;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeEquipmentSystem();
    }
    
    private void Start()
    {
        // 确保装备库已初始化
        if (_equipmentLibrary == null)
        {
            _equipmentLibrary = FindObjectOfType<EquipmentLibrary>();
        }
    }
    
    /// <summary>
    /// 初始化装备系统
    /// </summary>
    private void InitializeEquipmentSystem()
    {
        _availableEquipments.Clear();
        
        // 订阅相关事件
        if (EventSystem.Instance != null)
        {
            // 订阅事件
            SubscribeToEvents();
            
        }
    }
    
    private void OnDestroy()
    {
        if (EventSystem.Instance != null)
        {
            UnsubscribeFromEvents();
        }
    }

    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Subscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
            EventSystem.Instance.Subscribe(GameEventType.EquipmentUnequipped, OnEquipmentChanged);
            EventSystem.Instance.Subscribe(GameEventType.ChessPieceReset, OnChessPieceReset);
        }
    }

    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
            EventSystem.Instance.Unsubscribe(GameEventType.EquipmentUnequipped, OnEquipmentChanged);
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceReset, OnChessPieceReset);
        }
    }

    /// <summary>
    /// 装备变化事件回调
    /// </summary>
    private void OnEquipmentChanged(object data)
    {
        // 可以在这里更新装备列表（如果需要）
        // UpdateEquipmentList();
    }

    /// <summary>
    /// 设置可用装备列表
    /// </summary>
    public void SetAvailableEquipment(List<EquipmentData> equipmentList)
    {
        _availableEquipments = equipmentList ?? new List<EquipmentData>();

        _equipmentInventoryUI.UpdateVisibleEquipment();
    }

    /// <summary>
    /// 添加装备到列表
    /// </summary>
    public bool AddEquipment(EquipmentData equipment)
    {
        if (equipment == null) return false;

        _availableEquipments.Add(equipment);

        _equipmentInventoryUI.AddEquipment(equipment);

        return true;
    }

    /// <summary>
    /// 从列表移除装备
    /// </summary>
    public bool RemoveEquipment(EquipmentData equipment)
    {
        if (_availableEquipments.Remove(equipment))
        {
            _equipmentInventoryUI.UpdateVisibleEquipment();

            return true;
        }
        return false;
    }

    /// <summary>
    /// 获取当前装备数量
    /// </summary>
    public int GetEquipmentCount()
    {
        return _availableEquipments.Count;
    }

    /// <summary>
    /// 棋子重置事件回调
    /// </summary>
    private void OnChessPieceReset(object data)
    {
        if (data is ChessPiece chessPiece)
        {
            // 棋子重置时，重新应用装备效果
            var equipmentComponent = chessPiece.GetComponent<EquipmentComponent>();
            if (equipmentComponent != null)
            {
                equipmentComponent.ReapplyAllEffects();
            }
        }
    }
    
    /// <summary>
    /// 为棋子装备物品
    /// </summary>
    /// <param name="chessPiece">目标棋子</param>
    /// <param name="equipmentData">装备数据</param>
    /// <returns>是否成功装备</returns>
    public bool EquipToChess(ChessPiece chessPiece, EquipmentData equipmentData)
    {
        if (chessPiece == null || equipmentData == null)
        {
            Debug.LogWarning("ChessPiece or EquipmentData is null!");
            return false;
        }
        
        var equipmentComponent = chessPiece.GetComponent<EquipmentComponent>();
        if (equipmentComponent == null)
        {
            Debug.LogWarning($"ChessPiece {chessPiece.name} does not have EquipmentComponent!");
            return false;
        }
        
        return equipmentComponent.TryEquip(equipmentData);
    }
    
    /// <summary>
    /// 从棋子卸下装备
    /// </summary>
    /// <param name="chessPiece">目标棋子</param>
    /// <param name="equipmentData">装备数据</param>
    /// <returns>是否成功卸下</returns>
    public bool UnequipFromChess(ChessPiece chessPiece, EquipmentData equipmentData)
    {
        if (chessPiece == null || equipmentData == null)
        {
            return false;
        }
        
        var equipmentComponent = chessPiece.GetComponent<EquipmentComponent>();
        if (equipmentComponent == null)
        {
            return false;
        }
        
        return equipmentComponent.Unequip(equipmentData);
    }
    
    /// <summary>
    /// 获取装备库
    /// </summary>
    public EquipmentLibrary GetEquipmentLibrary()
    {
        return _equipmentLibrary;
    }
    
    /// <summary>
    /// 设置装备库
    /// </summary>
    public void SetEquipmentLibrary(EquipmentLibrary library)
    {
        _equipmentLibrary = library;
    }

    /// <summary>
    /// 更新单个装备UI
    /// </summary>
    public void UpdateEquipmentUI(GameObject equipmentUI, EquipmentData equipment)
    {
        if (equipmentUI == null || equipment == null) return;

        // 更新图标
        Transform iconTransform = equipmentUI.transform.Find("Icon");
        if (iconTransform == null)
        {
            iconTransform = equipmentUI.transform.Find("icon");
        }
        if (iconTransform != null)
        {
            Image iconImage = iconTransform.GetComponent<Image>();
            if (iconImage != null && equipment.icon != null)
            {
                iconImage.sprite = equipment.icon;
            }
        }

        // 更新背景（品质边框）
        Transform backgroundTransform = equipmentUI.transform.Find("Background");
        if (backgroundTransform == null)
        {
            backgroundTransform = equipmentUI.transform.Find("background");
        }
        if (backgroundTransform != null)
        {
            Image bgImage = backgroundTransform.GetComponent<Image>();
            if (bgImage != null)
            {
                bgImage.sprite = GetQualityFrame(equipment.quality);
            }
        }
    }

    /// <summary>
    /// 获取品质边框
    /// </summary>
    private Sprite GetQualityFrame(EquipmentQuality quality)
    {
        switch (quality)
        {
            case EquipmentQuality.Normal:
                return _normalFrame;
            case EquipmentQuality.HighEnd:
                return _highEndFrame;
            case EquipmentQuality.Super:
                return _superFrame;
            case EquipmentQuality.Functional:
                return _functionalFrame;
            case EquipmentQuality.Special:
                return _specialFrame;
            default:
                return null;
        }
    }

    /// <summary>
    /// 配置拖拽组件
    /// </summary>
    public void SetupDraggableItem(GameObject equipmentUI, EquipmentData equipment, GameObject parentUI)
    {
        EquipmentDraggableItem draggable = equipmentUI.GetComponent<EquipmentDraggableItem>();
        if (draggable == null)
        {
            draggable = equipmentUI.AddComponent<EquipmentDraggableItem>();
        }

        if (draggable != null)
        {
            draggable.equipmentData = equipment;
            draggable.parentUI = parentUI;
        }
    }

    /// <summary>
    /// 配置Tooltip触发器
    /// </summary>
    public void SetupTooltipTrigger(GameObject equipmentUI, EquipmentData equipment, EquipmentDetailUI _equipmentDetailUI)
    {
        EquipmentIconTrigger trigger = equipmentUI.GetComponent<EquipmentIconTrigger>();
        if (trigger == null)
        {
            trigger = equipmentUI.AddComponent<EquipmentIconTrigger>();
        }

        if (trigger != null && _equipmentDetailUI != null)
        {
            trigger.equipmentData = equipment;
            trigger.equipmentDetailUI = _equipmentDetailUI;
            trigger.isTrigger = true;
        }
    }
}
