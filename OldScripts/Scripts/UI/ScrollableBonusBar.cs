using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 可滚动的羁绊栏控制器
/// </summary>
public class ScrollableBonusBar : MonoBehaviour
{
    [Header("UI组件")]
    public GameObject bonusContainer; //羁绊容器
    public GameObject bonusUIPrefab; //羁绊UI预制件
    public ScrollRect scrollRect; //滚动视图
    
    [Header("设置")]
    public int maxVisibleBonuses = 6; //最大可见羁绊数量
    public float scrollSpeed = 10f; //滚动速度
    
    private List<GameObject> bonusUIList = new List<GameObject>(); //所有羁绊UI列表
    private List<KeyValuePair<ChessType, int>> activeBonuses = new List<KeyValuePair<ChessType, int>>(); //激活的羁绊列表
    private int currentStartIndex = 0; //当前显示的起始索引
    
    public GamePlayController gamePlayController;

    public GameData gameData;

    public Sprite bonusFrame;

    [Header("羁绊详情面板")]
    public BonusTooltipUI bonusTooltipUI;

    private RectTransform scrollRectTransform; //滚动区域的RectTransform
    private Camera uiCamera; //UI相机（用于坐标转换）
    void Start()
    {
        gamePlayController = FindObjectOfType<GamePlayController>();
        
        //初始化滚动视图
        if (scrollRect == null)
        {
            scrollRect = bonusContainer.GetComponent<ScrollRect>();
        }
        
        //创建羁绊UI预制件
        CreateBonusUIPrefabs();

        //获取滚动区域的RectTransform
        scrollRectTransform = scrollRect.GetComponent<RectTransform>();

        //获取UI相机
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
        if (scrollInput != 0 && activeBonuses.Count > maxVisibleBonuses)
        {
            HandleScrollInput(scrollInput);
        }
    }
    
    /// <summary>
    /// 创建羁绊UI预制件
    /// </summary>
    private void CreateBonusUIPrefabs()
    {
        //清除现有的UI
        foreach (Transform child in bonusContainer.transform)
        {
            Destroy(child.gameObject);
        }
        bonusUIList.Clear();
        
        //创建最大数量的UI预制件
        for (int i = 0; i < maxVisibleBonuses; i++)
        {
            GameObject bonusUI = Instantiate(bonusUIPrefab, bonusContainer.transform);
            bonusUI.SetActive(false);
            bonusUIList.Add(bonusUI);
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
                UpdateVisibleBonuses();
            }
        }
        else if (scrollInput < 0) //向下滚动
        {
            if (currentStartIndex + maxVisibleBonuses < activeBonuses.Count)
            {
                currentStartIndex++;
                UpdateVisibleBonuses();
            }
        }
    }

    /// <summary>
    /// 判断鼠标是否在当前滚动区域内
    /// </summary>
    private bool IsMouseOverScrollArea()
    {
        return RectTransformUtility.RectangleContainsScreenPoint(
            scrollRectTransform,
            Input.mousePosition,
            uiCamera
        );
    }

    /// <summary>
    /// 更新羁绊显示
    /// </summary>
    public void UpdateBonuses()
    {
        activeBonuses.Clear();

        //获取激活的羁绊
        if (gamePlayController.ChessTypeCount != null)
        {
            //定义特殊羁绊及其显示顺序
            var specialBonusOrder = new List<ChessBonusType>
        {
            ChessBonusType.Bloodthirsty,
            ChessBonusType.Nature_Wrath,
            ChessBonusType.Career,
            ChessBonusType.Frost_Moon,
            ChessBonusType.Sand_Tornado
        };

            //创建特殊羁绊列表（按指定顺序）
            var specialBonuses = new List<KeyValuePair<ChessType, int>>();

            //按顺序添加特殊羁绊
            foreach (var bonusType in specialBonusOrder)
            {
                var bonus = gamePlayController.ChessTypeCount
                    .FirstOrDefault(b => b.Key.ChessBonus.ChessBonusType == bonusType);

                //检查是否有效羁绊
                if (!bonus.Equals(default(KeyValuePair<ChessType, int>)) && bonus.Value > 0)
                {
                    specialBonuses.Add(bonus);
                }
            }

            //添加特殊羁绊到主列表
            activeBonuses.AddRange(specialBonuses);

            //添加其他羁绊（按数量降序排序）
            var otherBonuses = gamePlayController.ChessTypeCount
                .Where(b => !specialBonusOrder.Contains(b.Key.ChessBonus.ChessBonusType))
                .OrderByDescending(b => b.Value)
                .ToList();

            activeBonuses.AddRange(otherBonuses);
        }

        //重置起始索引
        currentStartIndex = 0;
        
        //更新可见羁绊
        UpdateVisibleBonuses();
    }
    
    /// <summary>
    /// 更新可见的羁绊
    /// </summary>
    private void UpdateVisibleBonuses()
    {
        //隐藏所有羁绊UI
        foreach (GameObject bonusUI in bonusUIList)
        {
            bonusUI.SetActive(false);
        }
        
        //显示当前可见的羁绊
        for (int i = 0; i < maxVisibleBonuses && i + currentStartIndex < activeBonuses.Count; i++)
        {
            int bonusIndex = i + currentStartIndex;
            KeyValuePair<ChessType, int> bonus = activeBonuses[bonusIndex];
            
            GameObject bonusUI = bonusUIList[i];
            bonusUI.SetActive(true);
            
            //更新羁绊信息
            UpdateBonusUI(bonusUI, bonus.Key, bonus.Value);

            //添加鼠标悬停事件
            AddHoverEvents(bonusUI, bonus.Key);
        }
    }
    
    /// <summary>
    /// 更新单个羁绊UI
    /// </summary>
    /// <param name="bonusUI">羁绊UI对象</param>
    /// <param name="ChessType">羁绊类型</param>
    /// <param name="count">羁绊数量</param>
    private void UpdateBonusUI(GameObject bonusUI, ChessType ChessType, int count)
    {
        if (bonusUI == null) {return ; }

        //更新羁绊UI背景颜色
        UpdateBonusUIBackgroundColor(bonusUI, ChessType);

        //更新图标
        Transform iconTransform = bonusUI.transform.Find("icon");
        if (iconTransform != null)
        {
            iconTransform.GetComponent<Image>().sprite = ChessType.icon;
        }
        
        //更新名称
        Transform nameTransform = bonusUI.transform.Find("name");
        if (nameTransform != null)
        {
            nameTransform.GetComponent<TextMeshProUGUI>().text = ChessType.displayName;
        }
        
        //更新数量
        Transform countTransform = bonusUI.transform.Find("count");
        if (countTransform != null)
        {
            countTransform.GetComponent<TextMeshProUGUI>().text = count.ToString();
        }
        
        //更新等级
        Transform levelTransform = bonusUI.transform.Find("level");
        if (levelTransform != null)
        {
            ChessBonus bonusData = ChessType.ChessBonus;

            int currentLevel = count;

            string levelText = "";


            for (int j = 0; j < bonusData.ChessLevel; j++)
            {
                if (currentLevel < bonusData.ChessEnable[j])
                {
                    //当前层级比激活所需最低层级还低
                    if (j == 0)
                    {
                        levelText += bonusData.ChessEnable[j].ToString();

                        if (j < bonusData.ChessLevel - 1)
                            levelText += "/";
                    }

                    //大于等于某个激活等级（但不是最高级）
                    else
                    {
                        if(currentLevel >= bonusData.ChessEnable[j - 1])
                        {
                            levelText = levelText.Remove(levelText.Length - 2, 2);

                            levelText += ($"<color=green>{bonusData.ChessEnable[j - 1]}</color>" + "/");

                            levelText += bonusData.ChessEnable[j].ToString();

                            if (j < bonusData.ChessLevel - 1)
                                levelText += "/";
                        }
                        else
                        {
                            levelText += bonusData.ChessEnable[j].ToString();

                            if (j < bonusData.ChessLevel - 1)
                                levelText += "/";
                        }
                    }
                }
                else
                {
                    //当前层级大于最后一层羁绊层级
                    if (currentLevel >= bonusData.ChessEnable[j] && j == bonusData.ChessLevel)
                    {
                        levelText += $"<color=green>{bonusData.ChessEnable[j]}</color>";
                    }

                    levelText += bonusData.ChessEnable[j].ToString();

                    if (j < bonusData.ChessLevel - 1)
                        levelText += "/";
                }
            }

            levelTransform.GetComponent<TextMeshProUGUI>().text = levelText;
        }
    }

    /// <summary>
    /// 更新羁绊UI背景颜色
    /// </summary>
    /// <param name="bonusUI"></param>
    /// <param name="ChessType"></param>
    private void UpdateBonusUIBackgroundColor(GameObject bonusUI, ChessType ChessType)
    {
        Image image = bonusUI.GetComponent<Image>();

        Color backgroundColor = new Color32(79, 107, 120, 150);

        switch (ChessType.ChessBonus.ChessBonusType)
        {
            case ChessBonusType.armourer:
                backgroundColor = new Color32(152, 54, 87, 150);
                image.sprite = null;
                break;
            case ChessBonusType.assassinate:
                backgroundColor = new Color32(153, 0, 255, 150);
                image.sprite = null;
                break;
            case ChessBonusType.blizzard:
                backgroundColor = new Color32(225, 246, 255, 150);
                image.sprite = null;
                break;
            case ChessBonusType.bloodmoon:
                backgroundColor = new Color32(255, 0, 0, 150);
                image.sprite = null;
                break;
            case ChessBonusType.curse:
                backgroundColor = new Color32(0, 0, 0, 150);
                image.sprite = null;
                break;
            case ChessBonusType.desert:
                backgroundColor = new Color32(255, 211, 134, 150);
                image.sprite = null;
                break;
            case ChessBonusType.jungle:
                backgroundColor = new Color32(154, 208, 81, 150);
                image.sprite = null;
                break;
            case ChessBonusType.mage:
                backgroundColor = new Color32(0, 0, 255, 150);
                image.sprite = null;
                break;
            case ChessBonusType.localLegend:
                backgroundColor = new Color32(150, 170, 120, 150);
                image.sprite = null;
                break;
            case ChessBonusType.moon:
                backgroundColor = new Color32(127, 236, 212, 150);
                image.sprite = null;
                break;
            case ChessBonusType.pain:
                backgroundColor = new Color32(216, 222, 231, 150);
                image.sprite = null;
                break;
            case ChessBonusType.party:
                backgroundColor = new Color32(255, 129, 255, 150);
                image.sprite = null;
                break;
            case ChessBonusType.psychic:
                backgroundColor = new Color32(149, 223, 255, 150);
                image.sprite = null;
                break;
            case ChessBonusType.shooter:
                backgroundColor = new Color32(115, 130, 53, 150);
                image.sprite = null;
                break;
            case ChessBonusType.slime:
                backgroundColor = new Color32(0, 153, 255, 150);
                image.sprite = null;
                break;
            case ChessBonusType.speed:
                backgroundColor = new Color32(196, 169, 176, 150);
                image.sprite = null;
                break;
            case ChessBonusType.summoner:
                backgroundColor = new Color32(130, 206, 255, 150);
                image.sprite = null;
                break;
            case ChessBonusType.tank:
                backgroundColor = new Color32(103, 72, 56, 150);
                image.sprite = null;
                break;
            case ChessBonusType.warrior:
                backgroundColor = new Color32(255, 159, 0, 150);
                image.sprite = null;
                break;
            case ChessBonusType.Bloodthirsty:
                backgroundColor = new Color32(255, 255, 255, 150);
                image.sprite = bonusFrame;
                break;
            case ChessBonusType.Nature_Wrath:
                backgroundColor = new Color32(255, 255, 255, 150);
                image.sprite = bonusFrame;
                break;
            case ChessBonusType.Career:
                backgroundColor = new Color32(255, 255, 255, 150);
                image.sprite = bonusFrame;
                break;
            case ChessBonusType.Frost_Moon:
                backgroundColor = new Color32(255, 255, 255, 150);
                image.sprite = bonusFrame;
                break;
            case ChessBonusType.Sand_Tornado:
                backgroundColor = new Color32(255, 255, 255, 150);
                image.sprite = bonusFrame;
                break;
            default:
                backgroundColor = new Color32(79, 107, 120, 150);
                break;
        }

        image.color = backgroundColor;

    }

    /// <summary>
    /// 添加鼠标悬停事件
    /// </summary>
    /// <param name="bonusUI">羁绊UI对象</param>
    /// <param name="ChessType">羁绊类型</param>
    private void AddHoverEvents(GameObject bonusUI, ChessType ChessType)
    {
        //获取或添加 BonusIconTrigger 组件
        BonusIconTrigger trigger = bonusUI.GetComponent<BonusIconTrigger>();
        if (trigger == null)
        {
            trigger = bonusUI.AddComponent<BonusIconTrigger>();
            trigger.gamedata = gameData;
            trigger.bonusTooltipUI = bonusTooltipUI;
        }

        //只设置一次不变的引用
        Transform nameTransform = bonusUI.transform.Find("name");
        if (nameTransform != null)
        {
            trigger.textMeshPro = nameTransform.GetComponent<TextMeshProUGUI>();
        }

        //更新每次需要变化的数据
        trigger.ChessType = ChessType;

    }
    
    /// <summary>
    /// 获取当前显示的羁绊数量
    /// </summary>
    /// <returns>当前显示的羁绊数量</returns>
    public int GetVisibleBonusCount()
    {
        return Mathf.Min(maxVisibleBonuses, activeBonuses.Count - currentStartIndex);
    }
    
    /// <summary>
    /// 获取总羁绊数量
    /// </summary>
    /// <returns>总羁绊数量</returns>
    public int GetTotalBonusCount()
    {
        return activeBonuses.Count;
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
        return currentStartIndex + maxVisibleBonuses < activeBonuses.Count;
    }
} 