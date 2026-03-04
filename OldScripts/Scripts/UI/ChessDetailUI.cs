using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Diagnostics;

/// <summary>
/// 棋子详情界面控制器
/// </summary>
public class ChessDetailUI : MonoBehaviour
{
    [Header("UI面板")]
    public GameObject detailPanel;
    public GameObject debuffPanel;
    public GameObject debuffContainer; //Debuff容器
    public GameObject debuffPrefab;  //DebuffUI预制件

    public DebuffUI debuffUI;
    public Image info;

    public Sprite _void;

    [Header("基本信息")]
    public TextMeshProUGUI ChessNameText;
    public TextMeshProUGUI ChessLevelText;
    public TextMeshProUGUI ChessCostText;
    public TextMeshProUGUI ChessCareer;
    public TextMeshProUGUI ChessPosition;
    public TextMeshProUGUI battlesTime;
    public TextMeshProUGUI survivedTime;
    public Image ChessIcon;

    [Header("属性信息")]
    public TextMeshProUGUI teamText;
    public Slider healthSlider; // 血条组件
    public TextMeshProUGUI healthValueText; // 血条上的数值文本
    public HealthBarUI healthBarUI; // 血条UI管理器
    public Slider manaSlider; // 法力组件
    public TextMeshProUGUI manaValueText; // 法力上的数值文本
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI spellPowerText;
    public TextMeshProUGUI defenseText;
    public TextMeshProUGUI attackSpeedText;
    public TextMeshProUGUI moveSpeedText;
    public TextMeshProUGUI attackRangeText;
    public TextMeshProUGUI criticalChanceText;
    public TextMeshProUGUI criticalDamageText;
    public TextMeshProUGUI stealHPText;
    public TextMeshProUGUI damageIncreaseText;
    public TextMeshProUGUI reductionText;

    [Header("羁绊信息")]
    public TextMeshProUGUI type1NameText;
    public Image type1IconImage;
    public TextMeshProUGUI type2NameText;
    public Image type2IconImage;
    public TextMeshProUGUI type3NameText;
    public Image type3IconImage;

    [Header("技能信息")]
    public TextMeshProUGUI skillDescriptionText;

    [Header("装备信息")]
    public GameObject equip1;
    public GameObject equip2;
    public GameObject equip3;
    public GameObject space_saving_equip;

    public GameObject equipmentPrefab;
    public EquipmentUI equipmentUI;

    [Header("控制按钮")]
    public Button closeButton;
    public Button backgroundButton;

    [Header("羁绊详情浮动窗口")]
    public BonusTooltipUI bonusTooltipPanel;

    private ChessController currentChess;
    private ChessType currentHoveredType;

    public List<GameObject> Debuffs;

    void Start()
    {
        //初始化时隐藏详情面板
        if (detailPanel != null)
        {
            detailPanel.SetActive(false);
        }

        //初始化时隐藏羁绊详情窗口
        if (bonusTooltipPanel != null)
        {
            bonusTooltipPanel.HideTooltip();
        }

        //设置关闭按钮事件
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseDetailPanel);
        }

        //设置背景按钮事件（点击空白区域关闭）
        if (backgroundButton != null)
        {
            backgroundButton.onClick.AddListener(CloseDetailPanel);
        }
    }

    void Update()
    {
        //检测ESC键关闭详情界面
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (detailPanel != null && detailPanel.activeSelf)
            {
                CloseDetailPanel();
            }
        }

        //时刻更新属性信息
        UpdateStatsInfo();



        //时刻更新Debuff信息
        UpdateDebuffUI();
    }

    /// <summary>
    /// 显示棋子详情
    /// </summary>
    /// <param name="ChessController">棋子控制器</param>
    public void ShowChessDetail(ChessController ChessController)
    {
        if (detailPanel == null || ChessController == null)
        {
            return;
        }

        currentChess = ChessController;

        //显示详情面板
        detailPanel.SetActive(true);

        //更新所有信息
        UpdateBasicInfo();
        UpdateTypeInfo();
        UpdateSkillInfo();
        UpdateEquipments();
    }

    /// <summary>
    /// 隐藏棋子详情
    /// </summary>
    public void HideChessDetail()
    {
        if (detailPanel != null)
        {
            detailPanel.SetActive(false);
        }
        currentChess = null;
    }

    /// <summary>
    /// 更新基本信息
    /// </summary>
    private void UpdateBasicInfo()
    {
        if (currentChess == null || currentChess.Chess == null)
            return;

        Chess Chess = currentChess.Chess;

        if (currentChess.teamID == 0)
        {
            teamText.text = "我方";
            teamText.color = Color.green;

            battlesTime.text = $"参战: {currentChess.battlesParticipated} 场";
            survivedTime.text = $"存活: {currentChess.battlesSurvived} 场";
        }
        else
        {
            teamText.text = "敌方";
            teamText.color = Color.red;

            battlesTime.text = "";
            survivedTime.text = "";
        }

        if (ChessNameText != null)
            ChessNameText.text = Chess.uiname;

        if (ChessLevelText != null)
            ChessLevelText.text = currentChess.level + "星";

        if (ChessCostText != null)
            ChessCostText.text = Chess.cost.ToString();

        if (ChessIcon != null && Chess.icon != null)
            ChessIcon.sprite = Chess.icon;

        if (ChessCareer != null)
        {
            switch (Chess.career)
            {

                case Career.Warrior:
                    ChessCareer.text = "战士"; break;
                case Career.Mage:
                    ChessCareer.text = "法师"; break;
                case Career.Shooter:
                    ChessCareer.text = "射手"; break;
                case Career.Summoner:
                    ChessCareer.text = "召唤师"; break;
                default: ChessCareer.text = "战士"; break;
            }
        }

        if (ChessPosition != null)
        {
            switch (Chess.position)
            {
                case Position.Front:
                    ChessPosition.text = "前排"; break;
                case Position.Back:
                    ChessPosition.text = "后排"; break;
                case Position.General:
                    ChessPosition.text = "综合"; break;
                default: ChessPosition.text = "综合"; break;
            }
        }

        switch (Chess.cost)
        {
            case 1: info.color = new Color32(255, 255, 255, 40); break;
            case 2: info.color = new Color32(100, 255, 100, 40); break;
            case 3: info.color = new Color32(0, 171, 255, 40); break;
            case 4: info.color = new Color32(200, 0, 255, 40); break;
            case 5: info.color = new Color32(255, 175, 0, 40); break;
            case 7: info.color = new Color32(255, 0, 0, 40); break;
            default: info.color = new Color32(255, 255, 255, 0); break;
        }
    }

    /// <summary>
    /// 更新属性信息
    /// </summary>
    private void UpdateStatsInfo()
    {
        if (currentChess == null)
            return;

        //更新血条与护盾显示
        if (healthBarUI != null)
        {
            healthBarUI.UpdateHealthBar(currentChess.currentHealth, currentChess.maxHealth, currentChess.ChessShield);
        }

        if(manaSlider != null)
        {
            manaSlider.value = (float)currentChess.manaSystem.currentMana / currentChess.manaSystem.maxMana;

            manaValueText.text = currentChess.manaSystem.currentMana.ToString() + " / " + currentChess.manaSystem.maxMana.ToString();
        }

        if (damageText != null)
            damageText.text = currentChess.currentDamage.ToString("F0");

        if (spellPowerText != null)
            spellPowerText.text = currentChess.spellPower.ToString("F0");

        if (defenseText != null)
            defenseText.text = currentChess.defense.ToString("F0");

        if (attackSpeedText != null)
            attackSpeedText.text = currentChess.attackSpeed.ToString("F2");

        if (moveSpeedText != null)
            moveSpeedText.text = currentChess.moveSpeed.ToString("F2");

        if (attackRangeText != null)
            attackRangeText.text = currentChess.attackRange.ToString("F1");

        if (criticalChanceText != null)
            criticalChanceText.text = (currentChess.criticalChance * 100).ToString("F0") + "%";

        if (criticalDamageText != null)
            criticalDamageText.text = (currentChess.criticalDamage * 100).ToString("F0") + "%";

        if (stealHPText != null)
            stealHPText.text = (currentChess.stealHP * 100).ToString("F1") + "%";

        if (damageIncreaseText != null)
            damageIncreaseText.text = (currentChess.damageIncrease * 100).ToString("F1") + "%";

        if (reductionText != null)
            reductionText.text = (currentChess.reduction * 100).ToString("F1") + "%";
    }

    /// <summary>
    /// 更新羁绊信息
    /// </summary>
    private void UpdateTypeInfo()
    {
        if (currentChess == null || currentChess.Chess == null)
            return;

        Chess Chess = currentChess.Chess;

        //更新第一个羁绊类型
        if (Chess.type1 != null)
        {
            if (type1NameText != null)
                type1NameText.text = Chess.type1.displayName;
            if (type1IconImage != null && Chess.type1.icon != null)
            {
                type1IconImage.enabled = true;
                type1IconImage.sprite = Chess.type1.icon;
            }
        }
        else
        {
            if (type1NameText != null)
                type1NameText.text = "";
            type1IconImage.enabled = false;
        }

        //更新第二个羁绊类型
        if (Chess.type2 != null)
        {
            if (type2NameText != null)
                type2NameText.text = Chess.type2.displayName;
            if (type2IconImage != null && Chess.type2.icon != null)
            {
                type2IconImage.enabled = true;
                type2IconImage.sprite = Chess.type2.icon;
            }
        }
        else
        {
            if (type2NameText != null)
                type2NameText.text = "";
            type2IconImage.enabled = false;
        }

        //更新第三个羁绊类型
        if (Chess.type3 != null)
        {
            if (type3NameText != null)
                type3NameText.text = Chess.type3.displayName;
            if (type3IconImage != null && Chess.type3.icon != null)
            {
                type3IconImage.enabled = true;
                type3IconImage.sprite = Chess.type3.icon;
            }
        }
        else
        {
            if (type3NameText != null)
                type3NameText.text = "";
            type3IconImage.enabled = false;
        }
    }

    /// <summary>
    /// 更新技能信息
    /// </summary>
    /// TODO
    private void UpdateSkillInfo()
    {
        if (currentChess == null || currentChess.Chess == null || skillDescriptionText == null)
            return;

        Chess Chess = currentChess.Chess;

        //根据职业设置技能描述
        string skillDescription = "";

        switch (Chess.career)
        {
            case Career.Warrior:
                skillDescription = "战士技能：近战物理攻击，高生命值和防御";
                break;
            case Career.Mage:
                skillDescription = "法师技能：远程魔法攻击，高魔法伤害";
                break;
            case Career.Shooter:
                skillDescription = "射手技能：远程物理攻击，高攻击速度";
                break;
            case Career.Summoner:
                skillDescription = "召唤师技能：召唤物协助战斗";
                break;
            default:
                skillDescription = "基础攻击技能";
                break;
        }

        skillDescriptionText.text = skillDescription;
    }

    /// <summary>
    /// 更新装备信息
    /// </summary>
    public void UpdateEquipments()
    {
        if (currentChess == null) return;

        //准备装备槽容器
        Transform[] slots = { equip1.transform, equip2.transform, equip3.transform };
        List<Equipment> equippedItems = currentChess.equipmentManager.equippedItems;
        int count = Mathf.Min(equippedItems.Count, slots.Length); // 防止装备超过槽位数

        //清空所有装备槽
        foreach (Transform slot in slots)
        {
            GamePlayController.RemoveAllChildren(slot.gameObject);
        }

        //为每个装备创建UI
        for (int i = 0; i < count; i++)
        {
            GameObject slotObj = slots[i].gameObject;
            Equipment equipment = equippedItems[i];

            //实例化装备UI
            GameObject equippedUI = Instantiate(equipmentPrefab, slotObj.transform);
            Destroy(equippedUI.GetComponentInChildren<DraggableItem>());

            //更新UI显示
            equipmentUI.UpdateEquipmentUI(equippedUI, equipment);

            //配置触发器
            EquipmentIconTrigger trigger = equippedUI.GetComponent<EquipmentIconTrigger>();
            if (trigger != null)
            {
                trigger.equipment = equipment;
                trigger.equipmentDetailUI = equipmentUI.equipmentDetailUI;
                trigger.isTrigger = true;
            }
        }

        if (currentChess.equipmentManager.Space_savingEquipments.Count > 0)
        {
            space_saving_equip.SetActive(true);

            //实例化装备UI
            GameObject space_savingEquippedUI = Instantiate(equipmentPrefab, space_saving_equip.transform);
            Destroy(space_savingEquippedUI.GetComponentInChildren<DraggableItem>());

            //更新UI显示
            equipmentUI.UpdateEquipmentUI(space_savingEquippedUI, currentChess.equipmentManager.Space_savingEquipments[0]);

            //配置触发器
            EquipmentIconTrigger space_savingTrigger = space_savingEquippedUI.GetComponent<EquipmentIconTrigger>();
            if (space_savingTrigger != null)
            {
                space_savingTrigger.equipment = currentChess.equipmentManager.Space_savingEquipments[0];
                space_savingTrigger.equipmentDetailUI = equipmentUI.equipmentDetailUI;
                space_savingTrigger.isTrigger = true;
            }
        }
        else
        {
            space_saving_equip.SetActive(false);
        }
    }

    /// <summary>
    /// 关闭详情面板
    /// </summary>
    public void CloseDetailPanel()
    {
        HideChessDetail();
    }

    /// <summary>
    /// 更新Debuff信息
    /// </summary>
    public void UpdateDebuffUI()
    {
        if (currentChess == null || currentChess.debuffController == null)
        {
            debuffPanel.SetActive(false);
            return;
        }

        Dictionary<string, DebuffType> activeDebuffs = currentChess.debuffController.activeDebuffs;
        bool hasDebuffs = activeDebuffs.Count > 0;

        debuffPanel.SetActive(hasDebuffs);

        if (!hasDebuffs) return;

        int count = 0;
        foreach (var debuffEntry in activeDebuffs)
        {
            Debuffs[count].GetComponent<Image>().sprite = debuffEntry.Value.debuff.icon;

            DebuffIconTrigger trigger = Debuffs[count].GetComponent<DebuffIconTrigger>();

            trigger.debuffUI = debuffUI;
            trigger.debuff = debuffEntry.Value;
            trigger.isTrigger = true;

            count++;
        }

        if (count < Debuffs.Count)
        {
            for (; count < Debuffs.Count; count++)
            {
                Debuffs[count].GetComponent<Image>().sprite = _void;

                DebuffIconTrigger trigger = Debuffs[count].GetComponent<DebuffIconTrigger>();

                trigger.isTrigger = false;
            }
        }
    }
}