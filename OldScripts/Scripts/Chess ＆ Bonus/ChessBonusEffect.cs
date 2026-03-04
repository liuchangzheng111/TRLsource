using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static UnityEditor.Progress;

/// <summary>
/// 羁绊效果管理
/// </summary>
[System.Serializable]
public class ChessBonusEffect : MonoBehaviour
{
    //羁绊数据
    public GameData gameData;

    //游戏控制器
    public GamePlayController playController;

    //羁绊成员
    private List<ChessController> BonusMembers = new List<ChessController>();

    //场上全体我方棋子
    private List<ChessController> AllOwnChesss = new List<ChessController>();

    //场上全体敌方棋子
    private List<ChessController> AllEnemyChesss = new List<ChessController>();

    //职业成员
    private List<ChessController> CareerMembers = new List<ChessController>();

    //羁绊层级
    private int[] Levels;

    //当前激活的羁绊层级
    private int currentLevel = 0;

    #region 羁绊效果相关变量

    //派对
    [HideInInspector]
    public int partyValue = 1;
    private bool partyThrownThisRound = false; //标记本轮是否已开派对

    public GameObject BlizzardTrigger;

    #endregion

    private void Start()
    {
        BlizzardTrigger.SetActive(false);

        //随机6个Debuff的诅咒库服务于诅咒羁绊
        SetDebuffBank();
    }


    #region 获取

    /// <summary>
    /// 获取所有我方棋子
    /// </summary>
    /// <param name="teamID"></param>
    public void GetAllOwnChesss(int teamID)
    {
        //我方
        if (teamID == 0)
        {
            AllOwnChesss = playController.GetAllChesssOnOwn();
        }

        //敌方
        else if (teamID == 1)
        {
            AllOwnChesss = playController.aIopponent.GetAllChesssOnOwn();
        }
    }

    /// <summary>
    /// 获取所有敌方棋子
    /// </summary>
    /// <param name="teamID"></param>
    public void GetAllEnemyChesss(int teamID)
    {
        //我方的敌方
        if (teamID == 0)
        {
            AllEnemyChesss = playController.aIopponent.GetAllChesssOnOwn();
        }

        //敌方的敌方（即我方）
        else if (teamID == 1)
        {
            AllEnemyChesss = playController.GetAllChesssOnOwn();
        }
    }

    /// <summary>
    /// 获取所有上场的羁绊成员
    /// </summary>
    /// <param name="teamID"></param>
    /// <param name="ChessType"></param>
    public void GetBonusMembers(int teamID, ChessType ChessType)
    {
        //我方
        if (teamID == 0)
        {
            BonusMembers = playController.GetChesssByBonus(ChessType.ChessBonus.ChessBonusType);
        }

        //敌方
        else if (teamID == 1)
        {
            BonusMembers = playController.aIopponent.GetChesssByBonus(ChessType.ChessBonus.ChessBonusType);
        }
    }

    /// <summary>
    /// 获取所有上场的职业棋子
    /// </summary>
    /// <param name="teamID"></param>
    /// <param name="career"></param>
    public void GetCareerMembers(int teamID, Career career)
    {
        //我方
        if (teamID == 0)
        {
            CareerMembers = playController.GetChesssByCareer(career);
        }

        //敌方
        else if (teamID == 1)
        {
            CareerMembers = playController.aIopponent.GetChesssByCareer(career);
        }
    }

    /// <summary>
    /// 获取羁绊的层级数组
    /// </summary>
    /// <param name="ChessType"></param>
    public void GetLevels(ChessType ChessType)
    {
        Levels = ChessType.ChessBonus.ChessEnable;
    }

    /// <summary>
    /// 获取当前激活的羁绊层数
    /// </summary>
    /// <param name="teamID"></param>
    /// <param name="ChessType"></param>
    public void GetCurrentLevel(int teamID, ChessType ChessType)
    {
        //我方
        if (teamID == 0)
        {
            currentLevel = playController.ChessTypeCount[ChessType];
        }

        //敌方
        else if (teamID == 1)
        {
            currentLevel = playController.aIopponent.ChessTypeCount_Enemy[ChessType];
        }
    }

    #endregion



    #region 羁绊效果于开战前

    /// <summary>
    /// 计算羁绊加成于开战前
    /// </summary>
    /// <param name="ChessType"></param>
    /// <param name="teamID"></param>
    public void ApplyBonusEffect_Stat(ChessType ChessType, int teamID)
    {
        GetAllOwnChesss(teamID);

        GetBonusMembers(teamID, ChessType);

        GetLevels(ChessType);

        GetCurrentLevel(teamID, ChessType);

        switch (ChessType.ChessBonus.ChessBonusType)
        {
            case ChessBonusType.armourer:
                Armourer_Start(ChessType);
                break;

            case ChessBonusType.assassinate:
                Assassinate_Start(ChessType);
                break;

            case ChessBonusType.blizzard:

                break;

            case ChessBonusType.bloodmoon:
                BloodmoonEffect_Start(ChessType);
                break;

            case ChessBonusType.Bloodthirsty:

                break;

            case ChessBonusType.Career:

                break;

            case ChessBonusType.curse:

                break;

            case ChessBonusType.desert:

                break;

            case ChessBonusType.Frost_Moon:

                break;


            case ChessBonusType.jungle:
                JungleEffect_Start(ChessType);
                break;

            case ChessBonusType.mage:
                GetCareerMembers(teamID, Career.Mage);
                MageEffect_Start(ChessType);
                break;

            case ChessBonusType.localLegend:
                localLegend_Start(ChessType);
                break;

            case ChessBonusType.moon:

                break;

            case ChessBonusType.newcomer_package:

                break;

            case ChessBonusType.Nature_Wrath:

                break;

            case ChessBonusType.pain:

                break;

            case ChessBonusType.party:

                break;

            case ChessBonusType.psychic:
                PsychicEffect_Start(ChessType);
                break;

            case ChessBonusType.shooter:
                GetCareerMembers(teamID, Career.Shooter);
                ShooterEffect_Start(ChessType);
                break;

            case ChessBonusType.slime:
                SlimeEffect_Start(ChessType);
                break;

            case ChessBonusType.speed:
                SpeedEffect_Start(ChessType);
                break;

            case ChessBonusType.summoner:

                break;

            case ChessBonusType.Sand_Tornado:

                break;

            case ChessBonusType.tank:
                TankEffect_Start(ChessType);
                break;

            case ChessBonusType.warrior:
                GetCareerMembers(teamID, Career.Warrior);
                WarriorEffect_Start(ChessType);
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 灵能
    /// </summary>
    /// <param name="ChessType"></param>
    private void PsychicEffect_Start(ChessType ChessType)
    {
        ChessController CursedSkull = playController.GetChessControllerByName("Cursed Skull");
        ChessController IceElemental = playController.GetChessControllerByName("Ice Elemental");
        ChessController Wraith = playController.GetChessControllerByName("Wraith");
        ChessController Mummy = playController.GetChessControllerByName("Mummy");
        ChessController PresentMimic = playController.GetChessControllerByName("Present Mimic");
        ChessController Paladin = playController.GetChessControllerByName("Paladin");
        ChessController AngryNimbus = playController.GetChessControllerByName("Angry Nimbus");

        float spellPower = 0;
        float attackSpeed = 0;
        float damage = 0;
        float health = 0;
        float stealHp = 0;
        float reduction = 0;
        float defense = 0;

        bool boolspellPower = false;
        bool boolattackSpeed = false;
        bool booldamage = false;
        bool boolhealth = false;
        bool boolstealHp = false;
        bool boolreduction = false;
        bool booldefense = false;

        if (CursedSkull != null)
        {
            spellPower = 8f;
            boolspellPower = true;
        }
        if (IceElemental != null)
        {
            health = 50f;
            boolhealth = true;
        }
        if (Wraith != null)
        {
            stealHp = 0.05f;
            boolstealHp = true;
        }
        if (Mummy != null)
        {
            damage = 8f;
            booldamage = true;
        }
        if (PresentMimic != null)
        {
            reduction = 0.02f;
            boolreduction = true;
        }
        if (Paladin != null)
        {
            defense = 8f;
            booldefense = true;
        }
        if (AngryNimbus != null)
        {
            attackSpeed = 0.05f;
            boolattackSpeed = true;
        }

        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            if (boolspellPower)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.SpellPower, spellPower, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.SpellPower, spellPower, 60);
            }
            if (booldamage)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, damage, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Damage, damage, 60);
            }
            if (booldefense)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, defense, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, defense, 60);
            }
            if (boolhealth)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, health, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Health, health, 60);
            }
            if (boolstealHp)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, stealHp, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, stealHp, 60);
            }
            if (boolattackSpeed)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, attackSpeed, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, attackSpeed, 60);
            }
            if (boolreduction)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, reduction, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Reduction, reduction, 60);
            }

        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            if (boolspellPower)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.SpellPower, spellPower * 1.1f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.SpellPower, spellPower * 1.1f, 60);
            }
            if (booldamage)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, damage * 1.1f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Damage, damage * 1.1f, 60);
            }
            if (booldefense)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, defense * 1.1f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, defense * 1.1f, 60);
            }
            if (boolhealth)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, health * 1.1f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Health, health * 1.1f, 60);
            }
            if (boolstealHp)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, stealHp * 1.1f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, stealHp * 1.1f, 60);
            }
            if (boolattackSpeed)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, attackSpeed * 1.1f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, attackSpeed * 1.1f, 60);
            }
            if (boolreduction)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, reduction * 1.1f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Reduction, reduction * 1.1f, 60);
            }
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            if (boolspellPower)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.SpellPower, spellPower * 1.3f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.SpellPower, spellPower * 1.3f, 60);
            }
            if (booldamage)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, damage * 1.3f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Damage, damage * 1.3f, 60);
            }
            if (booldefense)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, defense * 1.3f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, defense * 1.3f, 60);
            }
            if (boolhealth)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, health * 1.3f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Health, health * 1.3f, 60);
            }
            if (boolstealHp)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, stealHp * 1.3f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, stealHp * 1.3f, 60);
            }
            if (boolattackSpeed)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, attackSpeed * 1.3f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, attackSpeed * 1.3f, 60);
            }
            if (boolreduction)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, reduction * 1.3f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Reduction, reduction * 1.3f, 60);
            }
        }
        if (currentLevel >= Levels[3] && currentLevel < Levels[4])
        {
            if (boolspellPower)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.SpellPower, spellPower * 1.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.SpellPower, spellPower * 1.5f, 60);
            }
            if (booldamage)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, damage * 1.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Damage, damage * 1.5f, 60);
            }
            if (booldefense)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, defense * 1.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, defense * 1.5f, 60);
            }
            if (boolhealth)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, health * 1.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Health, health * 1.5f, 60);
            }
            if (boolstealHp)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, stealHp * 1.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, stealHp * 1.5f, 60);
            }
            if (boolattackSpeed)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, attackSpeed * 1.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, attackSpeed * 1.5f, 60);
            }
            if (boolreduction)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, reduction * 1.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Reduction, reduction * 1.5f, 60);
            }
        }
        if (currentLevel >= Levels[4] && currentLevel < Levels[5])
        {
            if (boolspellPower)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.SpellPower, spellPower * 1.75f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.SpellPower, spellPower * 1.75f, 60);
            }
            if (booldamage)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, damage * 1.75f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Damage, damage * 1.75f, 60);
            }
            if (booldefense)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, defense * 1.75f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, defense * 1.75f, 60);
            }
            if (boolhealth)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, health * 1.75f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Health, health * 1.75f, 60);
            }
            if (boolstealHp)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, stealHp * 1.75f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, stealHp * 1.75f, 60);
            }
            if (boolattackSpeed)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, attackSpeed * 1.75f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, attackSpeed * 1.75f, 60);
            }
            if (boolreduction)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, reduction * 1.75f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Reduction, reduction * 1.75f, 60);
            }
        }
        if (currentLevel >= Levels[5] && currentLevel < Levels[6])
        {
            if (boolspellPower)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.SpellPower, spellPower * 2f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.SpellPower, spellPower * 2f, 60);
            }
            if (booldamage)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, damage * 2f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Damage, damage * 2f, 60);
            }
            if (booldefense)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, defense * 2f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, defense * 2f, 60);
            }
            if (boolhealth)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, health * 2f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Health, health * 2f, 60);
            }
            if (boolstealHp)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, stealHp * 2f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, stealHp * 2f, 60);
            }
            if (boolattackSpeed)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, attackSpeed * 2f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, attackSpeed * 2f, 60);
            }
            if (boolreduction)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, reduction * 2f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Reduction, reduction * 2f, 60);
            }
        }
        if (currentLevel >= Levels[6])
        {
            if (boolspellPower)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.SpellPower, spellPower * 2.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.SpellPower, spellPower * 2.5f, 60);
            }
            if (booldamage)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, damage * 2.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Damage, damage * 2.5f, 60);
            }
            if (booldefense)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, defense * 2.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, defense * 2.5f, 60);
            }
            if (boolhealth)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, health * 2.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Health, health * 2.5f, 60);
            }
            if (boolstealHp)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, stealHp * 2.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, stealHp * 2.5f, 60);
            }
            if (boolattackSpeed)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, attackSpeed * 2.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, attackSpeed * 2.5f, 60);
            }
            if (boolreduction)
            {
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, reduction * 2.5f, 60);
                AddAdditiveModifiersToChesss(BonusMembers, StatType.Reduction, reduction * 2.5f, 60);
            }
        }
    }

    /// <summary>
    /// 血月
    /// </summary>
    private void BloodmoonEffect_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, 0.05f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, 0.05f, 60);
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, 0.1f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, 0.1f, 60);
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, 0.15f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, 0.15f, 60);
        }
        if (currentLevel >= Levels[3])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.StealHP, 0.25f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.StealHP, 0.25f, 60);

            foreach (var item in BonusMembers)
            {
                item.realDamage = item.recoveryFromSteal * 0.5f;
            }
        }
    }

    /// <summary>
    /// 战士
    /// </summary>
    /// <param name="ChessBonus"></param>
    private void WarriorEffect_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.StealHP, 0.05f, 60);
            AddShieldToChesss(CareerMembers, 100f, 15f, "战士");
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.StealHP, 0.1f, 60);
            AddShieldToChesss(CareerMembers, 200f, 15f, "战士");
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.StealHP, 0.2f, 60);
            AddShieldToChesss(CareerMembers, 500f, 15f, "战士");
        }
        if (currentLevel >= Levels[3])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.StealHP, 0.4f, 60);
            AddShieldToChesss(CareerMembers, 1000f, 15f, "战士");
        }
    }

    /// <summary>
    /// 肉盾
    /// </summary>
    /// <param name="ChessType"></param>
    private void TankEffect_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, 50f, 60);
            AddMultiplicativeModifiersToChesss(BonusMembers, StatType.Health, 0.05f, 60);
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, 200f, 60);
            AddMultiplicativeModifiersToChesss(BonusMembers, StatType.Health, 0.1f, 60);
        }
        if (currentLevel >= Levels[2])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Health, 400f, 60);
            AddMultiplicativeModifiersToChesss(BonusMembers, StatType.Health, 0.2f, 60);
        }
    }

    /// <summary>
    /// 射手
    /// </summary>
    /// <param name="ChessType"></param>
    private void ShooterEffect_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.AttackSpeed, 0.1f, 60);
            AddAdditiveModifiersToChesss(CareerMembers, StatType.Damage, 15f, 60);
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.AttackSpeed, 0.25f, 60);
            AddAdditiveModifiersToChesss(CareerMembers, StatType.Damage, 25f, 60);
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.AttackSpeed, 0.6f, 60);
            AddAdditiveModifiersToChesss(CareerMembers, StatType.Damage, 40f, 60);
        }
        if (currentLevel >= Levels[3])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 1f, 60);
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Damage, 80f, 60);
        }
    }

    /// <summary>
    /// 速度
    /// </summary>
    /// <param name="ChessType"></param>
    private void SpeedEffect_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 0.15f, 60);
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.MoveSpeed, 0.10f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, 0.3f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.MoveSpeed, 0.2f, 60);
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 0.25f, 60);
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.MoveSpeed, 0.15f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, 0.5f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.MoveSpeed, 0.3f, 60);
        }
        if (currentLevel >= Levels[2])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 0.4f, 60);
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.MoveSpeed, 0.2f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.AttackSpeed, 0.8f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.MoveSpeed, 0.4f, 60);
        }
    }

    /// <summary>
    /// 史莱姆
    /// </summary>
    /// <param name="ChessType"></param>
    private void SlimeEffect_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            foreach (var item in BonusMembers)
            {
                item.statsManager.AddModifier(StatType.Damage, new MultiplicativeModifier(item.battlesParticipated * 0.01f, 60f));
                item.statsManager.AddModifier(StatType.SpellPower, new MultiplicativeModifier(item.battlesParticipated * 0.01f, 60f));
                item.statsManager.AddModifier(StatType.Health, new MultiplicativeModifier(item.battlesSurvived * 0.01f, 60f));
            }
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            foreach (var item in BonusMembers)
            {
                item.statsManager.AddModifier(StatType.Damage, new MultiplicativeModifier(item.battlesParticipated * 0.01f, 60f));
                item.statsManager.AddModifier(StatType.SpellPower, new MultiplicativeModifier(item.battlesParticipated * 0.01f, 60f));
                item.statsManager.AddModifier(StatType.Health, new MultiplicativeModifier(item.battlesSurvived * 0.015f, 60f));
            }
        }
        if (currentLevel >= Levels[2])
        {
            foreach (var item in BonusMembers)
            {
                item.statsManager.AddModifier(StatType.Damage, new MultiplicativeModifier(item.battlesParticipated * 0.02f, 60f));
                item.statsManager.AddModifier(StatType.SpellPower, new MultiplicativeModifier(item.battlesParticipated * 0.02f, 60f));
                item.statsManager.AddModifier(StatType.Health, new MultiplicativeModifier(item.battlesSurvived * 0.03f, 60f));
            }
        }
    }

    /// <summary>
    /// 法师
    /// </summary>
    /// <param name="ChessType"></param>
    private void MageEffect_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.SpellPower, 10f, 60);
            AddMultiplicativeModifiersToChesss(BonusMembers, StatType.SpellPower, -0.2f, 60);

            foreach (var item in CareerMembers)
            {
                item.manaSystem.manaRegenRate += 2;
            }
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.SpellPower, 20f, 60);
            AddMultiplicativeModifiersToChesss(BonusMembers, StatType.SpellPower, 0f, 60);

            foreach (var item in CareerMembers)
            {
                item.manaSystem.manaRegenRate += 4;
            }
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.SpellPower, 40f, 60);
            AddMultiplicativeModifiersToChesss(BonusMembers, StatType.SpellPower, 0.1f, 60);

            foreach (var item in CareerMembers)
            {
                item.manaSystem.manaRegenRate += 6;
            }
        }
        if (currentLevel >= Levels[3])
        {
            AddAdditiveModifiersToChesss(CareerMembers, StatType.SpellPower, 75f, 60);
            AddMultiplicativeModifiersToChesss(BonusMembers, StatType.SpellPower, 0.2f, 60);

            foreach (var item in CareerMembers)
            {
                item.manaSystem.manaRegenRate += 10;
            }
        }
    }

    /// <summary>
    /// 密林
    /// </summary>
    /// <param name="ChessType"></param>
    private void JungleEffect_Start(ChessType ChessType)
    {
        Equipment equipment = gameData.equipmentLibrary.GetEquipmentByName("自然之力");

        if (currentLevel < Levels[0])
        {
            playController.RemoveAllEquipmentByName("自然之力");
        }
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            //如果为降级
            if (EquipmentManager.AllEquipments.Where(n => n.uiname == "自然之力").Count() > 1)
            {
                playController.RemoveAllEquipmentByName("自然之力");
            }

            for (int i = 1; i > EquipmentManager.AllEquipments.Where(n => n.uiname == "自然之力").Count(); i--)
            {
                EquipmentManager.AllEquipments.Add(equipment);
                EquipmentManager.equipmentList.Add(equipment);
            }
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            //如果为降级
            if (EquipmentManager.AllEquipments.Where(n => n.uiname == "自然之力").Count() > 2)
            {
                playController.RemoveAllEquipmentByName("自然之力");
            }

            for (int i = 2; i > EquipmentManager.AllEquipments.Where(n => n.uiname == "自然之力").Count(); i--)
            {
                EquipmentManager.AllEquipments.Add(equipment);
                EquipmentManager.equipmentList.Add(equipment);
            }
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            for (int i = 3; i > EquipmentManager.AllEquipments.Where(n => n.uiname == "自然之力").Count(); i--)
            {
                EquipmentManager.AllEquipments.Add(equipment);
                EquipmentManager.equipmentList.Add(equipment);
            }
        }
        if (currentLevel >= Levels[3])
        {
            playController.RemoveAllEquipmentByName("自然之力");

            foreach (var item in BonusMembers)
            {
                item.equipmentManager.Space_savingEquipments.Add(equipment);
            }
        }
    }

    /// <summary>
    /// 暗杀
    /// </summary>
    /// <param name="ChessType"></param>
    private void Assassinate_Start(ChessType ChessType)
    {
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(BonusMembers, StatType.CriticalChance, 0.1f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.CriticalDamage, 0.2f, 60);
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(BonusMembers, StatType.CriticalChance, 0.3f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.CriticalDamage, 0.4f, 60);
        }
        if (currentLevel >= Levels[2])
        {
            AddAdditiveModifiersToChesss(BonusMembers, StatType.CriticalChance, 0.5f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.CriticalDamage, 0.6f, 60);
        }
    }

    /// <summary>
    /// 盔甲师
    /// </summary>
    /// <param name="ChessType"></param>
    private void Armourer_Start(ChessType ChessType)
    {
        List<ChessController> ChessWithEquipments = playController.GetAllChesssOnOwnWithEquipment();

        int equipmentsNum = EquipmentManager.AllEquipments.Count;

        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, 10f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, 10f, 60);
            AddAdditiveModifiersToChesss(ChessWithEquipments, StatType.DamageIncrease, 0.01f * equipmentsNum, 60);
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, 20f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, 20f, 60);
            AddAdditiveModifiersToChesss(ChessWithEquipments, StatType.DamageIncrease, 0.01f * equipmentsNum, 60);
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, 50f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, 50f, 60);
            AddAdditiveModifiersToChesss(ChessWithEquipments, StatType.DamageIncrease, 0.01f * equipmentsNum, 60);
        }
        if (currentLevel >= Levels[3])
        {
            AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Defense, 100f, 60);
            AddAdditiveModifiersToChesss(BonusMembers, StatType.Defense, 100f, 60);
            AddAdditiveModifiersToChesss(ChessWithEquipments, StatType.DamageIncrease, 0.01f * equipmentsNum, 60);
        }
    }

    /// <summary>
    /// 地方传奇
    /// </summary>
    /// <param name=""></param>
    private void localLegend_Start(ChessType ChessType)
    {
        float baseDamageBoost = 0f;    //后两排：伤害提升（基础值）
        float baseDamageReduction = 0f;//前两排：伤害减免（基础值）

        //根据当前羁绊等级（currentLevel）确定基础数值
        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            baseDamageBoost = 0.05f;
            baseDamageReduction = 0.05f;
        }
        else if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            baseDamageBoost = 0.15f;
            baseDamageReduction = 0.1f;
        }
        else if (currentLevel >= Levels[2])
        {
            baseDamageBoost = 0.3f;
            baseDamageReduction = 0.15f;
        }
        else
        {
            return;
        }

        List<ChessController> frontRows = new List<ChessController>();//前两排（伤害减免）
        frontRows.AddRange(playController.GetRowChesssOnOwn(2));
        frontRows.AddRange(playController.GetRowChesssOnOwn(3));

        List<ChessController> backRows = new List<ChessController>(); //后两排（伤害提升）
        backRows.AddRange(playController.GetRowChesssOnOwn(0));
        backRows.AddRange(playController.GetRowChesssOnOwn(1));

        foreach (ChessController controller in frontRows)
        {
            if (controller.isBonusMember("地方传奇"))
            {
                controller.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(baseDamageReduction * 2, 60f, 0, "地方传奇"));
            }
            else
            {
                controller.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(baseDamageReduction, 60f, 0, "地方传奇"));
            }
        }

        foreach (ChessController controller in backRows)
        {
            if (controller.isBonusMember("地方传奇"))
            {
                controller.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(baseDamageBoost * 2, 60f, 0, "地方传奇"));
            }
            else
            {
                controller.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(baseDamageBoost, 60f, 0, "地方传奇"));
            }
        }
    }

    #region 派对羁绊（核心逻辑由GamePlayController管理）

    /// <summary>
    /// 战斗结束后更新派对值
    /// </summary>
    /// <param name="isWin">是否胜利</param>
    /// <param name="partyBonusLevel">当前派对羁绊等级</param>
    public void UpdatePartyAfterBattle(bool isWin, int partyBonusLevel)
    {
        partyThrownThisRound = false; // 重置开派对标记

        if (partyBonusLevel >= 2)
        {
            // 9级效果：无论输赢都开派对和积攒40点
            if (partyBonusLevel >= 9)
            {
                ThrowParty(partyValue); // 开派对
                partyValue += 40; // 积攒40点
                partyThrownThisRound = true;
                return;
            }

            if (isWin)
            {
                // 胜利：开派对并重置为1
                ThrowParty(partyValue);
                partyValue = 1;
                partyThrownThisRound = true;
            }
            else
            {
                //失败：根据羁绊等级积攒x点
                if (partyBonusLevel >= 2 && partyBonusLevel < 4)
                {
                    partyValue += 2;
                }
                if (partyBonusLevel >= 4 && partyBonusLevel < 6)
                {
                    partyValue += 4;
                }
                if (partyBonusLevel >= 6 && partyBonusLevel < 9)
                {
                    partyValue += 6;
                }
            }
        }
    }

    /// <summary>
    /// 开派对，发放奖励
    /// </summary>
    /// <param name="partyPoints">派对点数</param>
    private void ThrowParty(int partyPoints)
    {
        //TODO:
    }

    #endregion



    #endregion

    #region 羁绊效果于开战后

    //狂沙羁绊沙尘暴触发变量
    private bool isTriggered_Desert = false;

    //记录暴雪羁绊成员释放技能的次数
    [HideInInspector]
    public int blizzardSkillTime = 0;

    //诅咒羁绊成员时间触发变量
    private float timeTrigger = 5f;

    /// <summary>
    /// 计算羁绊加成于开战后
    /// </summary>
    /// <param name="ChessType"></param>
    /// <param name="ChessController"></param>
    /// <param name="teamID"></param>
    public void ApplyBonusEffect_Battle(ChessType ChessType, int teamID)
    {
        GetAllOwnChesss(teamID);

        GetAllEnemyChesss(teamID);

        GetBonusMembers(teamID, ChessType);

        GetLevels(ChessType);

        GetCurrentLevel(teamID, ChessType);

        switch (ChessType.ChessBonus.ChessBonusType)
        {
            case ChessBonusType.armourer:

                break;
            case ChessBonusType.assassinate:

                break;
            case ChessBonusType.blizzard:
                BlizzardEffect_Battle(ChessType);
                break;
            case ChessBonusType.bloodmoon:

                break;
            case ChessBonusType.Bloodthirsty:

                break;
            case ChessBonusType.Career:

                break;
            case ChessBonusType.curse:
                CurseEffect_Battle(ChessType);
                break;
            case ChessBonusType.desert:
                DesertEffect_Battle(ChessType);
                break;
            case ChessBonusType.Frost_Moon:

                break;
            case ChessBonusType.jungle:

                break;
            case ChessBonusType.mage:

                break;
            case ChessBonusType.localLegend:

                break;
            case ChessBonusType.moon:

                break;
            case ChessBonusType.newcomer_package:

                break;
            case ChessBonusType.Nature_Wrath:

                break;
            case ChessBonusType.pain:

                break;
            case ChessBonusType.party:

                break;
            case ChessBonusType.psychic:

                break;
            case ChessBonusType.shooter:

                break;
            case ChessBonusType.slime:

                break;
            case ChessBonusType.speed:

                break;
            case ChessBonusType.summoner:

                break;
            case ChessBonusType.Sand_Tornado:

                break;
            case ChessBonusType.tank:

                break;
            case ChessBonusType.warrior:

                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 战斗结束后重置相关变量
    /// </summary>
    public void ResetBonusEffect_Battle()
    {
        isTriggered_Desert = false;

        blizzardSkillTime = 0;

        timeTrigger = 5f;

        BlizzardTrigger.SetActive(false);
    }

    /// <summary>
    /// 狂沙
    /// </summary>
    /// <param name="ChessType"></param>
    private void DesertEffect_Battle(ChessType ChessType)
    {
        float timeTrigger = 8f;

        if (currentLevel >= Levels[0] && currentLevel < Levels[1])
        {
            if (!isTriggered_Desert && playController.battleTime >= timeTrigger)
            {
                //施加诅咒1
                AddDebuffToChesss(AllEnemyChesss, "诅咒1");

                //属性提升
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.DamageIncrease, 0.1f, 4f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 0.1f, 4f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, 0.05f, 4f);

                isTriggered_Desert = true;
            }
        }
        if (currentLevel >= Levels[1] && currentLevel < Levels[2])
        {
            if (!isTriggered_Desert && playController.battleTime >= timeTrigger)
            {
                //施加诅咒1
                AddDebuffToChesss(AllEnemyChesss, "诅咒1");

                //属性提升
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.DamageIncrease, 0.15f, 4f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 0.2f, 4f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, 0.1f, 4f);

                isTriggered_Desert = true;
            }
        }
        if (currentLevel >= Levels[2] && currentLevel < Levels[3])
        {
            if (!isTriggered_Desert && playController.battleTime >= timeTrigger)
            {
                //施加诅咒1
                AddDebuffToChesss(AllEnemyChesss, "诅咒1");

                //属性提升
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.DamageIncrease, 0.2f, 4f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 0.3f, 4f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, 0.15f, 4f);

                timeTrigger += 8f;
            }
        }
        if (currentLevel >= Levels[3])
        {
            timeTrigger = 6f;

            if (!isTriggered_Desert && playController.battleTime >= timeTrigger)
            {
                //施加诅咒1
                AddDebuffToChesss(AllEnemyChesss, "诅咒3");

                //属性提升
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.DamageIncrease, 0.5f, 6f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.AttackSpeed, 1f, 6f);
                AddAdditiveModifiersToChesss(AllOwnChesss, StatType.Reduction, 0.4f, 6f);

                timeTrigger += 6f;
            }
        }
    }

    /// <summary>
    /// 暴雪
    /// </summary>
    /// <param name=""></param>
    private void BlizzardEffect_Battle(ChessType ChessType)
    {
        BlizzardTrigger.SetActive(true);

        //相关数据
        float currentRadius = 0f;
        float currentDamage = 0f;
        float currentDamageBoost = 0f;
        float currentDefense = 0f;
        float currentDuration = 0f;
        int currentChillDebuffLevel = 1;

        float blizzardDamageMultiplier = ((float)(playController.battleCount / 5)) * 1.2f;

        bool isAll = false;

        if (blizzardSkillTime >= 6)
        {
            blizzardSkillTime = 0;

            if (currentLevel >= Levels[0] && currentLevel < Levels[1])
            {
                currentRadius = 3f;
                currentDamage = 200f * blizzardDamageMultiplier;
                currentDamageBoost = 0.05f;
                currentDefense = 10f;
                currentDuration = 2f;
                currentChillDebuffLevel = 1;
            }
            if (currentLevel >= Levels[1] && currentLevel < Levels[2])
            {
                currentRadius = 6f;
                currentDamage = 400f * blizzardDamageMultiplier;
                currentDamageBoost = 0.10f;
                currentDefense = 15f;
                currentDuration = 3f;
                currentChillDebuffLevel = 1;
            }
            if (currentLevel >= Levels[2] && currentLevel < Levels[3])
            {
                currentRadius = 9f;
                currentDamage = 600f * blizzardDamageMultiplier;
                currentDamageBoost = 0.15f;
                currentDefense = 20f;
                currentDuration = 4f;
                currentChillDebuffLevel = 2;
            }
            if (currentLevel >= Levels[3])
            {
                currentRadius = 0f;
                currentDamage = 1000f * blizzardDamageMultiplier;
                currentDamageBoost = 0.30f;
                currentDefense = 40f;
                currentDuration = 5f;
                currentChillDebuffLevel = 3;

                isAll = true;
            }

            //暴风雪区域内的棋子
            List<ChessController> blizzardEnemies = new List<ChessController>();
            List<ChessController> blizzardOwn = new List<ChessController>();

            //未10层
            if (!isAll)
            {

                Collider[] colliders = Physics.OverlapSphere(BlizzardTrigger.transform.position, currentRadius, LayerMask.NameToLayer("Chess"));

                //分类棋子
                foreach (Collider col in colliders)
                {
                    ChessController Chess = col.GetComponent<ChessController>();
                    if (Chess != null && !Chess.isDead)
                    {
                        //敌人
                        if (Chess.teamID == ChessController.TEAMID_AI && !Chess.isInvulnerable)
                        {
                            blizzardEnemies.Add(Chess);
                        }
                        //友方羁绊成员
                        else if (BonusMembers.Contains(Chess))
                        {
                            blizzardOwn.Add(Chess);
                        }
                    }
                }
            }

            //已10层
            else
            {
                blizzardEnemies = AllEnemyChesss.Where(n => !n.isDead && !n.isInvulnerable).ToList();
                blizzardOwn = BonusMembers;
            }

            //1.对敌人造成伤害并施加寒冷减益
            foreach (ChessController enemy in blizzardEnemies)
            {
                enemy.OnGotHit(currentDamage, false, DamageType.Magical, 0f);
                enemy.debuffController.AddDebuff($"寒冷{currentChillDebuffLevel}", enemy);
            }

            //2.对羁绊成员添加伤害提升和防御
            foreach (ChessController ally in blizzardOwn)
            {
                ally.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(currentDamageBoost, currentDuration));
                ally.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(currentDefense, currentDuration));
            }
        }
    }

    /// <summary>
    /// 诅咒
    /// </summary>
    /// <param name="ChessType"></param>
    private void CurseEffect_Battle(ChessType ChessType)
    {
        List<int> numbers = Enumerable.Range(0, 5).ToList(); //创建0-5的列表

        if (playController.battleTime >= timeTrigger && !playController.IsAllChessDead())
        {
            //按敌人当前生命值降序排序
            List<ChessController> Enemys = AllEnemyChesss.Where(n => !n.isDead && !n.isInvulnerable).OrderByDescending(n => n.currentHealth).ToList();

            if (currentLevel >= Levels[0] && currentLevel < Levels[1])
            {
                //随机1个debuff
                List<int> selected = GetRandomNumbers(numbers, 1);

                //1名敌人
                Enemys[0].debuffController.AddDebuff(debuffsBank[selected[0]] + "1", Enemys[0]);
            }
            if (currentLevel >= Levels[1] && currentLevel < Levels[2])
            {
                //随机1个debuff
                List<int> selected = GetRandomNumbers(numbers, 1);

                //2名敌人
                Enemys[0].debuffController.AddDebuff(debuffsBank[selected[0]] + "1", Enemys[0]);
                Enemys[1].debuffController.AddDebuff(debuffsBank[selected[0]] + "1", Enemys[1]);
            }
            if (currentLevel >= Levels[2] && currentLevel < Levels[3])
            {
                //随机2个debuff
                List<int> selected = GetRandomNumbers(numbers, 2);

                //2名敌人
                Enemys[0].debuffController.AddDebuff(debuffsBank[selected[0]] + "2", Enemys[0]);
                Enemys[0].debuffController.AddDebuff(debuffsBank[selected[1]] + "2", Enemys[0]);

                Enemys[1].debuffController.AddDebuff(debuffsBank[selected[0]] + "2", Enemys[1]);
                Enemys[1].debuffController.AddDebuff(debuffsBank[selected[1]] + "2", Enemys[1]);

            }
            if (currentLevel >= Levels[3])
            {
                //随机2个debuff
                List<int> selected = GetRandomNumbers(numbers, 2);

                //2名敌人
                Enemys[0].debuffController.AddDebuff(debuffsBank[selected[0]] + "3", Enemys[0]);
                Enemys[0].debuffController.AddDebuff(debuffsBank[selected[1]] + "3", Enemys[0]);

                Enemys[1].debuffController.AddDebuff(debuffsBank[selected[0]] + "3", Enemys[1]);
                Enemys[1].debuffController.AddDebuff(debuffsBank[selected[1]] + "3", Enemys[1]);
            }

            timeTrigger += 5;
        }
    }

    #endregion

    #region 羁绊效果于攻击后

    /// <summary>
    /// 计算羁绊加成于攻击后
    /// </summary>
    /// <param name="ChessType"></param>
    /// <param name="ChessController"></param>
    /// <param name="teamID"></param>
    public void ApplyBonusEffect_Attack(ChessType ChessType, ChessController ChessController, int teamID)
    {
        GetAllOwnChesss(teamID);

        GetBonusMembers(teamID, ChessType);

        GetLevels(ChessType);

        GetCurrentLevel(teamID, ChessType);

        switch (ChessType.ChessBonus.ChessBonusType)
        {
            case ChessBonusType.armourer:

                break;
            case ChessBonusType.assassinate:

                break;
            case ChessBonusType.blizzard:

                break;
            case ChessBonusType.bloodmoon:
                BloodmoonEffect_Attack(ChessType, ChessController);
                break;
            case ChessBonusType.Bloodthirsty:

                break;
            case ChessBonusType.Career:

                break;
            case ChessBonusType.curse:

                break;
            case ChessBonusType.desert:

                break;
            case ChessBonusType.Frost_Moon:

                break;
            case ChessBonusType.jungle:

                break;
            case ChessBonusType.mage:

                break;
            case ChessBonusType.localLegend:

                break;
            case ChessBonusType.moon:

                break;
            case ChessBonusType.newcomer_package:

                break;
            case ChessBonusType.Nature_Wrath:

                break;
            case ChessBonusType.pain:

                break;
            case ChessBonusType.party:

                break;
            case ChessBonusType.psychic:

                break;
            case ChessBonusType.shooter:

                break;
            case ChessBonusType.slime:

                break;
            case ChessBonusType.speed:

                break;
            case ChessBonusType.summoner:

                break;
            case ChessBonusType.Sand_Tornado:

                break;
            case ChessBonusType.tank:

                break;
            case ChessBonusType.warrior:

                break;
            default:
                break;
        }
    }

    /// <summary>
    /// 血月的攻击
    /// </summary>
    /// <param name="ChessType"></param>
    /// <param name="ChessController"></param>
    public void BloodmoonEffect_Attack(ChessType ChessType, ChessController ChessController)
    {
        if (ChessController.target != null)
        {
            //获取目标棋子控制器
            ChessController targetChessControllers = ChessController.target.GetComponent<ChessController>();

            if (targetChessControllers != null && !targetChessControllers.isDead && !targetChessControllers.isInvulnerable)
            {
                if (currentLevel >= Levels[0] && currentLevel < Levels[1])
                {
                    targetChessControllers.debuffController.AddDebuff("流血1", targetChessControllers);
                }
                if (currentLevel >= Levels[1] && currentLevel < Levels[2])
                {
                    targetChessControllers.debuffController.AddDebuff("流血2", targetChessControllers);
                }
                if (currentLevel >= Levels[2] && currentLevel < Levels[3])
                {
                    targetChessControllers.debuffController.AddDebuff("流血3", targetChessControllers);
                }
                if (currentLevel >= Levels[3])
                {
                    targetChessControllers.debuffController.AddDebuff("流血3", targetChessControllers);
                }
            }
        }
    }



    #endregion

    #region 辅助函数

    /// <summary>
    /// 给List里的所有棋子添加加法属性修改器
    /// </summary>
    /// <param name="Chesss"></param>
    /// <param name="statType"></param>
    /// <param name="value"></param>
    /// <param name="duration"></param>
    private void AddAdditiveModifiersToChesss(List<ChessController> Chesss, StatType statType, float value, float duration)
    {
        if (Chesss == null) return;

        foreach (var kvp in Chesss)
        {
            if (kvp != null && kvp.statsManager != null)
            {
                kvp.statsManager.AddModifier(statType, new AdditiveModifier(value, duration));
            }
        }
    }

    /// <summary>
    /// 给List里的所有棋子添加乘法属性修改器
    /// </summary>
    /// <param name="Chesss"></param>
    /// <param name="statType"></param>
    /// <param name="value"></param>
    /// <param name="duration"></param>
    private void AddMultiplicativeModifiersToChesss(List<ChessController> Chesss, StatType statType, float value, float duration)
    {
        if (Chesss == null) return;

        foreach (var kvp in Chesss)
        {
            if (kvp != null && kvp.statsManager != null)
            {
                kvp.statsManager.AddModifier(statType, new MultiplicativeModifier(value, duration));
            }
        }
    }

    /// <summary>
    /// 给List里的所有棋子添加护盾
    /// </summary>
    /// <param name="Chesss"></param>
    /// <param name="ShieldValue"></param>
    /// <param name="duration"></param>
    private void AddShieldToChesss(List<ChessController> Chesss, float ShieldValue, float duration, string source)
    {
        if (Chesss == null) return;

        foreach (var kvp in Chesss)
        {
            if (kvp != null && kvp.ChessShield != null)
            {
                kvp.ChessShield.AddShield(source, ShieldValue, duration);
            }
        }
    }

    /// <summary>
    /// 给List里的所有棋子添加Debuff
    /// </summary>
    /// <param name="Chesss"></param>
    /// <param name="ShieldValue"></param>
    /// <param name="duration"></param>
    private void AddDebuffToChesss(List<ChessController> Chesss, string debuffName)
    {
        if (Chesss == null) return;

        foreach (var kvp in Chesss)
        {
            if (kvp != null && kvp.debuffController != null)
            {
                kvp.debuffController.AddDebuff(debuffName, kvp);
            }
        }
    }

    /// <summary>
    /// 诅咒羁绊的诅咒库
    /// </summary>
    [HideInInspector]
    public List<string> debuffsBank = new List<string>();

    /// <summary>
    /// 设置诅咒库
    /// </summary>
    public void SetDebuffBank()
    {
        List<int> numbers = Enumerable.Range(0, 9).ToList(); // 创建0-9的列表
        List<int> selected = GetRandomNumbers(numbers, 6);

        List<string> debuffs = new List<string> { "流血", "中毒", "黑暗", "诅咒", "虚弱", "碎甲", "寒冷", "恶臭", "眩晕", "带电" };

        foreach (int number in selected)
        {
            debuffsBank.Add(debuffs[number]);
        }
    }

    /// <summary>
    /// 在表中生成随机新表
    /// </summary>
    /// <param name="source"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    public static List<int> GetRandomNumbers(List<int> source, int count)
    {
        System.Random rng = new System.Random();
        List<int> result = new List<int>(count);

        for (int i = 0; i < count; i++)
        {
            int index = rng.Next(i, source.Count); // 从剩余元素中随机选索引
            result.Add(source[index]);             // 添加选中的数字
            source[index] = source[i];            // 交换元素位置（高效去重）
        }
        return result;
    }

    /// <summary>
    /// 获取特定羁绊的激活层数
    /// </summary>
    /// <param name="teamID"></param>
    /// <param name="ChessType"></param>
    /// <returns></returns>
    public int GetBonusLevel(int teamID, ChessType ChessType)
    {
        //我方
        if (teamID == 0)
        {
            return playController.ChessTypeCount[ChessType];
        }

        //敌方
        else if (teamID == 1)
        {
            return playController.aIopponent.ChessTypeCount_Enemy[ChessType];
        }

        return -1;
    }

    /// <summary>
    /// 获取特定羁绊的层级数组
    /// </summary>
    /// <param name="ChessType"></param>
    public int[] GetBonusLevels(ChessType ChessType)
    {
        return ChessType.ChessBonus.ChessEnable;
    }

    #endregion
}
