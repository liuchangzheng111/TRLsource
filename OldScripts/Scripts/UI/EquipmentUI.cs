using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 装备槽UI
/// </summary>
public class EquipmentUI : MonoBehaviour
{
    [Header("UI组件")]
    public GameObject equipmentContainer; //装备容器
    public GameObject equipmentPrefab; //装备UI预制件
    public ScrollRect scrollRect; //滚动视图

    [Header("设置")]
    public int maxVisibleEquipment = 8; //最大可见装备数量
    public float scrollSpeed = 10f; //滚动速度

    private List<GameObject> equipmentUIList = new List<GameObject>(); //装备槽中的UI列表显示的装备

    private List<Equipment> activeEquipment = new List<Equipment>();//装备槽中所有装备

    private int currentStartIndex = 0; //当前显示的起始索引

    public GamePlayController gamePlayController;

    public EquipmentLibrary equipmentLibrary;

    public GameData gameData;

    public Sprite Normal;
    public Sprite High_end;
    public Sprite Super;
    public Sprite Functional;
    public Sprite Rests;

    public EquipmentDetailUI equipmentDetailUI;

    private RectTransform scrollRectTransform; //滚动区域的RectTransform
    private Camera uiCamera; //UI相机（用于坐标转换）

    void Start()
    {

        //初始化滚动视图
        if (scrollRect == null)
        {
            scrollRect = equipmentContainer.GetComponent<ScrollRect>();
        }

        //创建装备UI预制件
        CreateEquipmentUIPrefabs();

        //随机生成装备（TEST）
        RandomEquipment(); UpdateEquipment();

        //获取滚动区域的RectTransform（通常是ScrollRect的RectTransform）
        scrollRectTransform = scrollRect.GetComponent<RectTransform>();

        //获取UI相机（如果Canvas是Screen Space-Overlay模式，可传null）
        Canvas canvas = scrollRect.GetComponentInParent<Canvas>();
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = null;
        }
        else
        {
            uiCamera = canvas.worldCamera;
        }
    }

    void Update()
    {
        //检测鼠标滚轮输入
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput != 0 && activeEquipment.Count > maxVisibleEquipment)
        {
            HandleScrollInput(scrollInput);
        }
    }

    /// <summary>
    /// 创建装备UI预制件
    /// </summary>
    private void CreateEquipmentUIPrefabs()
    {
        //清除现有的UI
        foreach (Transform child in equipmentContainer.transform)
        {
            Destroy(child.gameObject);
        }

        equipmentUIList.Clear();

        //创建最大数量的UI预制件
        for (int i = 0; i < maxVisibleEquipment; i++)
        {
            GameObject equipmentUI = Instantiate(equipmentPrefab, equipmentContainer.transform);
            equipmentUI.SetActive(false);
            equipmentUIList.Add(equipmentUI);
        }
    }

    /// <summary>
    /// 处理滚轮输入
    /// </summary>
    /// <param name="scrollInput">滚轮输入值</param>
    private void HandleScrollInput(float scrollInput)
    {
        //检查鼠标是否在当前滚动区域内
        if (!IsMouseOverScrollArea())
        {
            return; //不在区域内，不处理滚动
        }

        if (scrollInput > 0) //向上滚动
        {
            if (currentStartIndex > 0)
            {
                currentStartIndex--;
                UpdateVisibleEquipment();
            }
        }
        else if (scrollInput < 0) //向下滚动
        {
            if (currentStartIndex + maxVisibleEquipment < activeEquipment.Count)
            {
                currentStartIndex++;
                UpdateVisibleEquipment();
            }
        }
    }

    /// <summary>
    /// 判断鼠标是否在当前滚动区域内
    /// </summary>
    private bool IsMouseOverScrollArea()
    {
        //将鼠标屏幕坐标转换为滚动区域的本地坐标，判断是否在区域内
        return RectTransformUtility.RectangleContainsScreenPoint(
            scrollRectTransform,
            Input.mousePosition,
            uiCamera
        );
    }

    //添加状态标志
    [HideInInspector]
    public bool isUpdating = false;

    /// <summary>
    /// 更新装备显示
    /// </summary>
    public void UpdateEquipment()
    {
        //设置更新标志
        isUpdating = true;

        activeEquipment.Clear();

        if (EquipmentManager.equipmentList != null)
        {
            var otherBonuses = EquipmentManager.equipmentList
                .OrderByDescending(b => b.id)
                .ToList();

            activeEquipment.AddRange(otherBonuses);
        }

        currentStartIndex = 0;
        UpdateVisibleEquipment();

        //重置更新标志
        isUpdating = false;
    }

    /// <summary>
    /// 更新可见的装备
    /// </summary>
    public void UpdateVisibleEquipment()
    {
        //隐藏所有装备UI
        foreach (GameObject equipmentUI in equipmentUIList)
        {
            equipmentUI.SetActive(false);
        }

        //显示当前可见的装备
        for (int i = 0; i < maxVisibleEquipment && i + currentStartIndex < activeEquipment.Count; i++)
        {
            int equipmentIndex = i + currentStartIndex;
            Equipment equipment = activeEquipment[equipmentIndex];

            GameObject equipmentUI = equipmentUIList[i];
            equipmentUI.SetActive(true);

            //更新装备信息
            UpdateEquipmentUI(equipmentUI, equipment);

            //关键：确保UI的兄弟索引与数据索引一致（影响布局排序）
            equipmentUI.transform.SetSiblingIndex(i);

            //设置EquipmentIconTrigger的装备数据
            EquipmentIconTrigger trigger = equipmentUI.GetComponent<EquipmentIconTrigger>();

            if (trigger != null)
            {
                trigger.equipment = equipment;
                trigger.equipmentDetailUI = equipmentDetailUI;
                trigger.isTrigger = true;
            }
        }
    }

    /// <summary>
    /// 更新单个装备UI
    /// </summary>
    /// <param name="equipmentUI"></param>
    /// <param name="equipmentType"></param>
    public void UpdateEquipmentUI(GameObject equipmentUI, Equipment equipmentType)
    {
        if (equipmentUI == null) { return; }

        //更新图标
        Transform iconTransform = equipmentUI.transform.Find("Icon");
        if (iconTransform != null)
        {
            iconTransform.GetComponent<Image>().sprite = equipmentType.icon;
        }

        //更新背景
        Transform backgroundTransform = equipmentUI.transform.Find("Background");
        if (backgroundTransform != null)
        {
            Image bgImage = backgroundTransform.GetComponent<Image>();

            switch (equipmentType.id)
            {
                case 1:
                    bgImage.sprite = Normal;
                    break;
                case 2:
                    bgImage.sprite = High_end;
                    break;
                case 3:
                    bgImage.sprite = Super;
                    break;
                case 4:
                    bgImage.sprite = Functional;
                    break;
                case 5:
                    bgImage.sprite = Rests;
                    break;
                default:
                    bgImage.sprite = null;
                    break;
            }
        }
    }

    /// <summary>
    /// 获取当前显示的装备数量
    /// </summary>
    /// <returns>当前显示的装备数量</returns>
    public int GetVisibleBonusCount()
    {
        return Mathf.Min(maxVisibleEquipment, activeEquipment.Count - currentStartIndex);
    }

    /// <summary>
    /// 获取总装备数量
    /// </summary>
    /// <returns>总装备数量</returns>
    public int GetTotalBonusCount()
    {
        return activeEquipment.Count;
    }

    /// <summary>
    /// 检查是否可以向上滚动
    /// </summary>
    /// <returns>是否可以向上滚动</returns>
    public bool CanScrollUp()
    {
        return currentStartIndex > 0;
    }

    /// <summary>
    /// 检查是否可以向下滚动
    /// </summary>
    /// <returns>是否可以向下滚动</returns>
    public bool CanScrollDown()
    {
        return currentStartIndex + maxVisibleEquipment < activeEquipment.Count;
    }

    ///TEST
    ///
    private void RandomEquipment()
    {
        System.Random random = new System.Random();

        int count1 = random.Next(1, 6); 
        int count2 = random.Next(1, 6); 
        int count3 = random.Next(1, 6); 

        List<Equipment> numbers_normal = new List<Equipment>();
        List<Equipment> numbers_high_end = new List<Equipment>();
        List<Equipment> numbers_super = new List<Equipment>();

        for (int i = 0; i < count1; i++)
        {
            int number = random.Next(0, 25); 
            numbers_normal.Add(equipmentLibrary.normalEquipmentLibrary[number]);
        }
        for (int i = 0; i < count2; i++)
        {
            int number = random.Next(0, 25); 
            numbers_high_end.Add(equipmentLibrary.high_endEquipmentLibrary[number]);
        }
        for (int i = 0; i < count3; i++)
        {
            int number = random.Next(0, 20); 
            numbers_super.Add(equipmentLibrary.superEquipmentLibrary[number]);
        }

        EquipmentManager.equipmentList.AddRange(numbers_normal);
        EquipmentManager.equipmentList.AddRange(numbers_high_end);
        EquipmentManager.equipmentList.AddRange(numbers_super);

        EquipmentManager.equipmentList.AddRange(equipmentLibrary.functionalEquipmentLibrary);
    }
}