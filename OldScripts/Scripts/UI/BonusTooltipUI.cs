using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

/// <summary>
/// 羁绊详情浮动窗口控制器
/// </summary>
public class BonusTooltipUI : MonoBehaviour
{
    [Header("浮动窗口组件")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI levelsText;
    public Image iconImage;
    public GameObject membersContainer; // 羁绊成员容器
    public GameObject membersUIPrefab; // 羁绊成员UI预制件

    public GameObject debuffBankPanel;
    public List<GameObject> Debuffs;

    public GameData gameData;
    public GamePlayController controller;

    private bool isVisible = false;
    private ChessType currentChessType;

    private List<Chess> members = new List<Chess>();
    private List<KeyValuePair<Chess, bool>> existMembers = new List<KeyValuePair<Chess, bool>>();
    
    void Start()
    {
        //初始化时隐藏浮动窗口
        if (tooltipPanel != null)
        {
            HideTooltip();
        }
    }
    
    void Update()
    {

    }
    
    /// <summary>
    /// 显示羁绊详情浮动窗口
    /// </summary>
    /// <param name="ChessType">羁绊类型</param>
    public void ShowTooltip(ChessType ChessType)
    {
        if (tooltipPanel == null || ChessType == null)
        {
            return;
        }
        
        currentChessType = ChessType;
        
        // 更新内容
        UpdateContent(ChessType);
        
        // 显示浮动窗口
        tooltipPanel.SetActive(true);
        isVisible = true;
        
    }
    
    /// <summary>
    /// 隐藏羁绊详情浮动窗口
    /// </summary>
    public void HideTooltip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }

        if (debuffBankPanel != null)
        {
            debuffBankPanel.SetActive(false);
        }

        isVisible = false;
        currentChessType = null;
        members.Clear();
        existMembers.Clear();
    }
    
    /// <summary>
    /// 更新浮动窗口内容
    /// </summary>
    /// <param name="ChessType">羁绊类型</param>
    private void UpdateContent(ChessType ChessType)
    {
        if (ChessType == null) return;

        //获取羁绊成员
        GetBonusMembers(ChessType);

        //获取场上的羁绊成员
        isExist(ChessType);

        //更新标题
        if (titleText != null)
        {
            titleText.text = ChessType.displayName;
        }
        
        //更新描述
        if (descriptionText != null)
        {
            descriptionText.text = GetBonusDescription(ChessType.ChessBonus);
        }
        
        //更新等级信息
        if (levelsText != null)
        {
            levelsText.text = GetBonusLevelsText(ChessType.ChessBonus);
        }
        
        //更新图标
        if (iconImage != null)
        {
            iconImage.sprite = ChessType.icon;
        }

        //更新羁绊成员图像
        if (membersContainer != null && members.Count != 0)
        {
            //清除现有的UI
            foreach (Transform child in membersContainer.transform)
            {
                Destroy(child.gameObject);
            }

            foreach (var item in existMembers)
            {
                GameObject membersUI = Instantiate(membersUIPrefab, membersContainer.transform);

                Transform ChessIcon = membersUI.transform.Find("Image");

                byte alpha = 0;

                if (ChessIcon != null)
                {
                    Image image = ChessIcon.GetComponent<Image>();
                    image.sprite = item.Key.icon;

                    if (item.Value)
                    {
                        image.color = new Color32(255, 255, 255, 255);

                        alpha = 120;
                    }

                    else
                    {
                        image.color = new Color32(255, 255, 255, 130);

                        alpha = 50;
                    }
                }

                Transform costIcon = membersUI.transform.Find("cost");

                if (costIcon != null)
                {
                    Image image = costIcon.GetComponent<Image>();

                    switch (item.Key.cost)
                    {
                        case 1:
                            image.color = new Color32(255, 255, 255, alpha);
                            break;
                        case 2:
                            image.color = new Color32(98, 229, 101, alpha);
                            break;
                        case 3:
                            image.color = new Color32(98, 147, 229, alpha);
                            break;
                        case 4:
                            image.color = new Color32(179, 98, 229, alpha);
                            break;
                        case 5:
                            image.color = new Color32(229, 176, 98, alpha);
                            break;
                        case 7:
                            image.color = new Color32(229, 99, 98, alpha);
                            break;
                        default:
                            image.color = new Color32(255, 255, 255, alpha);
                            break;
                    }
                }
            }
        }

        //更新诅咒库（如果有）
        if(ChessType.displayName == "诅咒")
        {
            debuffBankPanel.SetActive(true);

            int count = 0;
            foreach(var item in controller.ChessBonusEffect.debuffsBank)
            {
                Debuffs[count].GetComponent<Image>().sprite = gameData.debuffLibrary.Library[item + "1"].icon;

                count++;
            }
        }
    }

    /// <summary>
    /// 获取在场上的羁绊成员
    /// </summary>
    /// <param name="ChessType"></param>
    private void isExist(ChessType ChessType)
    {
        //获取场上所有属于这个羁绊的棋子
        List<ChessController> Chesss = controller.GetChesssByBonus(ChessType.ChessBonus.ChessBonusType);

        foreach (var item in members)
        {
            KeyValuePair<Chess, bool> keyValuePair = new KeyValuePair<Chess, bool>(item, Chesss.Exists(n => n.Chess.uiname == item.uiname));

            //上场的羁绊成员初始化
            existMembers.Add(keyValuePair);
        }
    }

    /// <summary>
    /// 获取羁绊成员（按费用从小到大排序）
    /// </summary>
    /// <param name="ChessType"></param>
    private void GetBonusMembers(ChessType ChessType)
    {
        members = gameData.ChesssArray.Where(c => isMember(c, ChessType)).OrderBy(c => c.cost).ToList();
    }

    /// <summary>
    /// 是否是羁绊成员
    /// </summary>
    /// <param name="Chess"></param>
    /// <param name="ChessType"></param>
    /// <returns></returns>
    private bool isMember(Chess Chess, ChessType ChessType)
    {
        if(Chess.type1 != null && Chess.type1 == ChessType)
        {
            return true;
        }
        if (Chess.type2 != null && Chess.type2 == ChessType)
        {
            return true;
        }
        if (Chess.type3 != null && Chess.type3 == ChessType)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 获取羁绊描述
    /// </summary>
    /// <param name="bonus">羁绊数据</param>
    /// <returns>羁绊描述</returns>
    private string GetBonusDescription(ChessBonus bonus)
    {
        if (bonus == null || bonus.ChessEnable == null) return "";

        string description = "";
        
        switch (bonus.ChessBonusType)
        {
            case ChessBonusType.armourer:
                description = "为所有棋子提供防御，羁绊成员双倍加成\r\n玩家每拥有一件装备，携带装备的棋子伤害就提高1%";
                break;
            case ChessBonusType.assassinate:
                description = "固有能力：当未被敌人选中为目标时，伤害提升40%\r\n获得暴击率与暴击伤害加成";
                break;
            case ChessBonusType.blizzard:
                description = "羁绊成员每释放6次技能后，在\r\n棋盘中心生成暴风雪造成魔法\r\n伤害并给予寒冷减益，范围半径为x格，伤害为y，同时在暴风雪区域的\r\n羁绊成员获得伤害提升";
                break;
            case ChessBonusType.bloodmoon:
                description = "固有能力：免疫流血\r\n场上的棋子获得吸血，羁绊成员还会给敌人造成流血，并获得双倍加成";
                break;
            case ChessBonusType.curse:
                description = "拥有一个含6个不同种类debuff的诅咒库，每局诅咒库中的debuff不同，\r\n每5秒对血量最多的x名敌人造成随机y个debuff诅咒，";
                break;
            case ChessBonusType.desert:
                description = "战斗8秒后生成全屏沙尘暴，对敌方所有棋子造成诅咒1，同时羁绊成员获得属性加成";
                break;
            case ChessBonusType.jungle:
                description = "将自然之力装备到羁绊成员身上（不占装备栏）获取属性提升，同时给与\r\n邻格的队友一半属性的提升（可叠加），自然之力放到备战席即可拆卸";
                break;
            case ChessBonusType.mage:
                description = "为所有魔法类棋子提供额外回蓝和\r\n法强，同时在此基础上羁绊成员可以双重施法，但法强被修正";
                break;
            case ChessBonusType.localLegend:
                description = "前两排棋子们获得伤害减免，后两排棋子们获得伤害提升，羁绊成员获得双倍";
                break;
            case ChessBonusType.moon:
                description = "月亮赐予力量，全体棋子获得加成，每种月亮棋子提供独特加成";
                break;
            case ChessBonusType.pain:
                description = "获得一个痛苦槽，计算从开局起全体棋子\r\n（包括敌方）所受伤害总量（包括溢出\r\n伤害），玩家可以选择在什么时候释放\r\n痛苦，造成伤害，由场上所有存活棋子平摊，其中仅自己的痛苦羁绊成员免疫此伤害";
                break;
            case ChessBonusType.party:
                description = "初始派对值为1，在输掉对局后，\r\n积攒x点派对值，胜利后根据积攒的派对值开派对获得奖励，同时派对值还原为1";
                break;
            case ChessBonusType.psychic:
                description = "诅咒骷髅头：8法强\r\n愤怒雨云怪：5%攻速\r\n冰雪精：50生命值\r\n幻灵：5%吸血\r\n木乃伊：8攻击力\r\n礼物宝箱怪：2%减伤\r\n圣骑士：8防御\r\n纹章：5%暴击率和10%暴击伤害";
                break;
            case ChessBonusType.shooter:
                description = "为所有射手类提供\r\n攻速和攻击力加成";
                break;
            case ChessBonusType.slime:
                description = "史莱姆上场的时间越久，存活次数越\r\n多，属性越高（从游戏开局起开始计算）：\r\n上每一场：双攻提高x%；\r\n存活每一次：生命值提高y%；\r\n";
                break;
            case ChessBonusType.speed:
                description = "所有棋子攻速和移速获得提高，\r\n羁绊棋子获得三倍加成";
                break;
            case ChessBonusType.summoner:
                description = "为所有召唤类棋子提供额外x个召唤栏\r\n召唤一个星辰守卫为你而战，随层级和羁绊成员星级总数增强";
                break;
            case ChessBonusType.tank:
                description = "为所有棋子提供生命值加成，羁绊\r\n成员在此基础上额外获得百分比加成";
                break;
            case ChessBonusType.warrior:
                description = "为所有战士类棋子提供吸血和开局护盾加成，护盾持续15秒";
                break;
            case ChessBonusType.Bloodthirsty:
                description = "全体棋子（包括敌方）血量升高或降低时，为其提供加成";
                break;
            case ChessBonusType.Nature_Wrath:
                description = "召唤小蜜蜂进行战斗";
                break;
            case ChessBonusType.Career:
                description = "可以从4个效果中选取1种，对应不同模式";
                break;
            case ChessBonusType.Frost_Moon:
                description = "吸收霜月之力，对附近敌人造成凌冽效果";
                break;
            case ChessBonusType.Sand_Tornado:
                description = "召唤沙龙卷，对途径的棋子造成眩晕和伤害";
                break;
            default:
                description = "未知羁绊效果";
                break;
        }
        
        return description;
    }
    
    /// <summary>
    /// 获取羁绊等级文本
    /// </summary>
    /// <param name="bonus">羁绊数据</param>
    /// <returns>等级文本</returns>
    private string GetBonusLevelsText(ChessBonus bonus)
    {
        if (bonus == null || bonus.ChessEnable == null) return "";
        
        string levelsText = "";

        string description = "";

        switch (bonus.ChessBonusType)
        {
            case ChessBonusType.armourer:
                description = "2：10防御\r\n4：20防御\r\n6：50防御\r\n8：100防御";
                break;
            case ChessBonusType.assassinate:
                description = "2：10%暴击率与20%暴击伤害\r\n4：30%暴击率与40%暴击伤害\r\n6：50%暴击率与60%暴击伤害";
                break;
            case ChessBonusType.blizzard:
                description = "2：x=1，y=200，伤害提升5%，防御提高10，持续2秒，寒冷减益1\r\n5：x=2，y=400，伤害提升10%，防御提高15，持续3秒，寒冷减益1\r\n8：x=3，y=600，伤害提升15%，防御提高20，持续4秒，寒冷减益2\r\n10：x=5，y=1000，伤害提升30%，防御提高40，持续5秒，寒冷减益3\r\n另外，每5次玩家对战后暴风雪的伤害提升20%";
                break;
            case ChessBonusType.bloodmoon:
                description = "2：5%吸血，流血1\r\n4：10%吸血，流血2\r\n6：15%吸血，流血3\r\n8：25%吸血，羁绊成员从吸血获得的生命值转为真实伤害附加在羁绊成员的攻击中";
                break;
            case ChessBonusType.curse:
                description = "2：x=1，y=1，debuff 1级\r\n4：x=2，y=1，debuff 1级\r\n6：x=2，y=2，debuff 2级\r\n8：x=2，y=2，debuff 3级";
                break;
            case ChessBonusType.desert:
                description = "3：伤害提升10%，攻速提升10%，减伤提升5%，持续4秒\r\n5：伤害提升15%，攻速提升20%，减伤提升10%，持续4秒\r\n7：伤害提升20%，攻速提升30%，减伤提升15%，持续4秒，每8秒生成沙尘暴\r\n10：从战斗开始每6秒生成沙尘暴，造成诅咒3\r\n伤害提升50%，攻速提升100%，减伤提升40%，持续6秒";
                break;
            case ChessBonusType.jungle:
                description = "3：一个自然之力，双攻增加10，生命值提高10%\r\n6：两个自然之力，双攻增加20，生命值提高15%\r\n8：三个自然之力，双攻增加30，生命值提高20%\r\n10：全员自动拥有自然之力，双攻增加50，生命值提高40%";
                break;
            case ChessBonusType.mage:
                description = "3：法强修正为原来的80%，10法强，额外2回蓝\r\n5：法强修正为原来的100%，20法强，额外4回蓝\r\n7：法强修正为原来的110%，40法强，额外6回蓝\r\n9：法强修正为原来的120%，75法强，额外10回蓝";
                break;
            case ChessBonusType.localLegend:
                description = "2：伤害提升5%，5%伤害减免\r\n3：伤害提升15%，10%伤害减免\r\n4：伤害提升30%，15%伤害减免";
                break;
            case ChessBonusType.moon:
                description = "4：伤害提升15%，10%攻速，150生命值，10双攻，10防御，5%减伤，10%吸血\r\n日耀：随机在敌方棋子落下大火球，造成250伤害，2秒一次\r\n星云：己方棋子每造成500伤害时，获得3种随机增益，可叠加3次，持续6秒\r\n（1）吸血10%（2）伤害提升5%（3）额外回蓝2\r\n星旋：所有棋子可以叠加攻速，每次攻击（不包括技能）叠加5%攻速\r\n星辰：每5秒随机召唤一个已死亡的棋子为你而战，属性为白板属性且生命值只有一半，若无死亡棋子则获得1金";
                break;
            case ChessBonusType.pain:
                description = "2：20%转化伤害\r\n4：40%转化伤害\r\n6：80%转化伤害";
                break;
            case ChessBonusType.party:
                description = "2：x=2\r\n4：x=4\r\n6：x=6\r\n9：无论输赢，每场都可以开派对和积攒40点派对值且不消耗派对值";
                break;
            case ChessBonusType.psychic:
                description = "2：100%\r\n3：110%\r\n4：130%\r\n5：150%\r\n6：175%\r\n7：200%\r\n8：250%";
                break;
            case ChessBonusType.shooter:
                description = "2：10%攻速，15攻击力\r\n5：25%攻速，25攻击力\r\n7：60%攻速，40攻击力\r\n9：全体棋子均能获得加成，100%攻速，80攻击力";
                break;
            case ChessBonusType.slime:
                description = "3：x=1，y=1；\r\n5：x=1，y=1.5;\r\n8：x=2，y=3；";
                break;
            case ChessBonusType.speed:
                description = "2：15%攻速，10%移速\r\n4：25%攻速，15%移速\r\n6：40%攻速，20%移速";
                break;
            case ChessBonusType.summoner:
                description = "2：x=1，1星星辰守卫\r\n4：x=2，2星星辰守卫\r\n7：x=4，3星星辰守卫\r\n全体星级每次提升：生命值、双攻、防御均提高1%；";
                break;
            case ChessBonusType.tank:
                description = "2：50生命值，5%额外加成\r\n4：200生命值，10%额外加成\r\n6：400生命值，20%额外加成";
                break;
            case ChessBonusType.warrior:
                description = "2：5%吸血，100护盾\r\n4：10%吸血，200护盾\r\n6：20%吸血，500护盾\r\n8：40%吸血，1000护盾";
                break;
            case ChessBonusType.Bloodthirsty:
                description = "吸血2%，双攻5，攻速5%，防御3，持续4秒";
                break;
            case ChessBonusType.Nature_Wrath:
                description = "1星：3个\r\n2星：5个\r\n3星：开局就无限召唤皇家黄蜂（超高属性）直至战斗结束";
                break;
            case ChessBonusType.Career:
                description = "战士：加速冲撞\r\n射手：发射饿鬼\r\n法师：发射激光\r\n召唤师：召唤血蛭";
                break;
            case ChessBonusType.Frost_Moon:
                description = "凌冽：敌人的伤害下降40%，不可移动，攻速下降50%，持续3秒";
                break;
            case ChessBonusType.Sand_Tornado:
                description = "1星：2个沙龙卷\r\n2星：3个沙龙卷\r\n3星：20个沙龙卷";
                break;
            default:
                description = "未知羁绊效果";
                break;
        }

        levelsText = description;

        return levelsText;
    }
    
    /// <summary>
    /// 检查浮动窗口是否可见
    /// </summary>
    /// <returns>是否可见</returns>
    public bool IsVisible()
    {
        return isVisible;
    }
    
    /// <summary>
    /// 获取当前显示的羁绊类型
    /// </summary>
    /// <returns>当前羁绊类型</returns>
    public ChessType GetCurrentChessType()
    {
        return currentChessType;
    }
} 