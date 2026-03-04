using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.PlasticSCM.Editor.WebApi;
using Unity.VisualScripting;
using UnityEditor.Purchasing;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static ChessStatsManager;

/// <summary>
/// 控制单个棋子的移动和战斗
/// </summary>
public class ChessController : MonoBehaviour, IDropHandler
{
    public static int TEAMID_PLAYER = 0;
    public static int TEAMID_AI = 1;


    public GameObject levelupEffectPrefab;
    public GameObject projectileStart;

    [HideInInspector]
    public int gridType = 0;
    [HideInInspector]
    public int gridPositionX = 0;
    [HideInInspector]
    public int gridPositionZ = 0;

    [HideInInspector]
    ///棋子的队伍归属
    public int teamID = 0;

    [HideInInspector]
    public Chess Chess;

    #region 初始属性
    [HideInInspector]
    ///棋子最大生命值
    public float maxHealth = 0;

    [HideInInspector]
    ///棋子当前生命值
    public float currentHealth = 0;

    [HideInInspector]
    ///棋子当前的物理伤害
    public float currentDamage = 50;

    [HideInInspector]
    ///棋子当前的魔法伤害
    public float spellPower = 50;

    [HideInInspector]
    ///棋子当前的攻击范围
    public float attackRange = 1;

    [HideInInspector]
    ///棋子当前的防御
    public float defense = 20;

    [HideInInspector]
    ///棋子当前的减伤
    public float reduction = 0;

    [HideInInspector]
    ///棋子当前的攻击速度
    public float attackSpeed = 1;

    [HideInInspector]
    ///棋子当前的移动速度
    public float moveSpeed = 1;

    [HideInInspector]
    ///棋子当前的暴击率
    public float criticalChance = 0.25F;

    [HideInInspector]
    ///棋子当前的暴击伤害
    public float criticalDamage = 1;

    [HideInInspector]
    ///棋子当前的吸血
    public float stealHP = 0;

    [HideInInspector]
    ///棋子当前的吸血
    public float damageIncrease = 0;

    [HideInInspector]
    ///棋子当前的护盾
    public ChessShield ChessShield = new ChessShield();
    #endregion

    //法力系统引用
    public Mana manaSystem;

    [HideInInspector]
    ///棋子星级
    public int level = 1;

    #region 脚本引用
    private Map map;
    private GamePlayController gamePlayController;
    private AIopponent aIopponent;
    private ChessAnimation ChessAnimation;
    private WorldCanvasController worldCanvasController;
    private InputController inputController;
    private HealthBar healthBar;
    #endregion

    private NavMeshAgent navMeshAgent; //导航网格代理（用于自动寻路）

    private Vector3 gridTargetPosition;

    private bool _isDragged = false;

    [HideInInspector]
    public bool isAttacking = false;

    [HideInInspector]
    public bool isDead = false;

    //复活相关变量
    [HideInInspector]
    public bool hasResurrected = false; //标记是否已复活过
    private float stunTimer = 0f;       //僵直计时器
    [HideInInspector]
    public bool isStunned = false;      //是否处于僵直状态

    private bool isInCombat = false;
    private float combatTimer = 0;

    private List<Effect> effects;

    #region 管理器
    //属性管理器
    [HideInInspector]
    public ChessStatsManager statsManager;

    //Debuff管理器
    [HideInInspector]
    public DebuffController debuffController;

    //羁绊效果管理器
    [HideInInspector]
    public ChessBonusEffect bonusEffect;

    //技能管理器
    [HideInInspector]
    public SkillManager skillManager;

    //装备管理器
    [HideInInspector]
    public EquipmentManager equipmentManager;

    //装备效果管理器
    [HideInInspector]
    public EquipmentEffect equipmentEffect;
    #endregion

    //添加棋子详情UI引用
    private ChessDetailUI detailUI;

    //设置图层检测
    private LayerMask layerMask;

    #region 目标锁定相关
    /// <summary>
    /// 当前锁定此棋子为目标的敌人列表（实时更新）
    /// </summary>
    [HideInInspector]
    public List<ChessController> targetingEnemies = new List<ChessController>();

    /// <summary>
    /// 记录基于锁定者数量的属性加成（用于后续移除旧加成）
    /// </summary>
    private string lockChessModifierSource = "锁定者加成";

    [HideInInspector]
    public bool isInvulnerable = false;      //是否处于不可选中状态
    private float InvulnTimer = 0f;

    #endregion

    #region 战斗统计
    [HideInInspector]
    public int battlesParticipated = 0;

    [HideInInspector]
    public int battlesSurvived = 0;
    #endregion

    #region 击杀统计
    /// <summary>
    /// 完成击杀数（直接杀死敌方单位的次数）
    /// </summary>
    [HideInInspector]
    public int finalKills = 0;

    /// <summary>
    /// 参与击杀数（对敌方单位造成过伤害，最终被友方单位杀死）
    /// </summary>
    [HideInInspector]
    public int assistKills = 0;

    /// <summary>
    /// 记录所有对当前棋子造成过伤害的单位（用于判定参与击杀）
    /// Key：伤害来源单位，Value：造成的总伤害
    /// </summary>
    private Dictionary<ChessController, float> damageSources = new Dictionary<ChessController, float>();

    /// <summary>
    /// 最后一次对当前棋子造成伤害的单位（用于判定完成击杀）
    /// </summary>
    private ChessController lastDamageSource;
    #endregion

    //邻格友军
    [HideInInspector]
    public List<ChessController> adjacentChesss;

    //仇恨值
    [HideInInspector]
    public int enmityValue = 0;

    //召唤栏数量（召唤师专属）
    [HideInInspector]
    public int summonMax;

    void Start()
    {

    }

    /// <summary>
    /// 初始化棋子和其阵容
    /// </summary>
    /// <param name="_Chess"></param>
    /// <param name="_teamID"></param>
    public void Init(Chess _Chess, int _teamID)
    {
        Chess = _Chess;
        teamID = _teamID;

        //获取脚本引用
        map = GameObject.Find("Scripts").GetComponent<Map>();
        aIopponent = GameObject.Find("Scripts").GetComponent<AIopponent>();
        gamePlayController = GameObject.Find("Scripts").GetComponent<GamePlayController>();
        worldCanvasController = GameObject.Find("Scripts").GetComponent<WorldCanvasController>();
        inputController = GameObject.Find("Scripts").GetComponent<InputController>();
        navMeshAgent = this.GetComponent<NavMeshAgent>();
        ChessAnimation = this.GetComponent<ChessAnimation>();

        //获取详情UI引用
        detailUI = FindObjectOfType<ChessDetailUI>();

        //禁用导航代理（初始状态）
        navMeshAgent.enabled = false;

        //初始化属性
        maxHealth = Chess.health;
        currentHealth = Chess.health;
        currentDamage = Chess.damage;
        spellPower = Chess.spellPower;
        attackRange = Chess.attackRange;
        defense = Chess.defense;
        reduction = Chess.reduction;
        attackSpeed = Chess.attackSpeed;
        moveSpeed = Chess.moveSpeed;
        criticalChance = Chess.criticalChance;
        criticalDamage = Chess.criticalDamage;
        stealHP = Chess.stealHP;
        damageIncrease = Chess.damageIncrease;

        //召唤栏
        summonMax = (Chess.career == Career.Summoner ? 1 : -1);

        //添加战场血条UI
        healthBar = worldCanvasController.AddHealthBar(this.gameObject, teamID);

        effects = new List<Effect>();

        //初始化法力值管理器
        manaSystem = new Mana(this);

        //初始化属性管理器
        statsManager = new ChessStatsManager(this);

        //初始化Debuff管理器
        debuffController = new DebuffController(this, gamePlayController);

        //初始化羁绊效果管理器
        bonusEffect = GameObject.Find("Scripts").GetComponent<ChessBonusEffect>();

        //初始化羁绊效果管理器
        skillManager = GameObject.Find("Scripts").GetComponent<SkillManager>();

        //初始化装备管理器
        equipmentManager = new EquipmentManager(this);

        //初始化装备效果管理器
        equipmentEffect = GameObject.Find("Scripts").GetComponent<EquipmentEffect>();

        //生成触发器
        layerMask = LayerMask.NameToLayer("Chess");
        CreateTrigger();

        //获取邻格友军
        adjacentChesss = new List<ChessController>();

        //记录位置
        lastPosition = transform.position;
    }

    #region 状态记录变量
    //记录上一帧是否处于困惑状态
    private bool wasConfused = false;
    //记录上一帧是否处于困惑状态
    private bool wasLoved = false;
    //记录上一帧是否处于耐药状态
    private bool wasSickness = false;
    // 记录上一帧位置用于判断是否移动
    private Vector3 lastPosition;
    #endregion

    void Update()
    {
        //检测鼠标右键点击
        if (Input.GetMouseButtonDown(1)) //右键点击
        {
            CheckRightClick();
        }

        //检查此帧是否为拖拽状态
        if (_isDragged)
        {
            //拖拽逻辑：从鼠标位置发射射线
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            //射线检测距离
            float enter = 100.0f;
            if (map.m_Plane.Raycast(ray, out enter))
            {
                //获取点击点
                Vector3 hitPoint = ray.GetPoint(enter);

                //棋子新位置（Y轴固定为1.0f避免贴地）
                Vector3 p = new Vector3(hitPoint.x, 1.0f, hitPoint.z);

                //平滑移动棋子
                this.transform.position = Vector3.Lerp(this.transform.position, p, 0.1f);
            }
        }
        else
        {
            if (gamePlayController.currentGameStage == GameStage.Preparation)
            {
                //计算距离
                float distance = Vector3.Distance(gridTargetPosition, this.transform.position);

                if (distance > 0.25f)
                {
                    this.transform.position = Vector3.Lerp(this.transform.position, gridTargetPosition, 0.1f);
                }
                else
                {
                    this.transform.position = gridTargetPosition;
                }
            }
        }

        //战斗状态
        if (isInCombat)
        {
            //眩晕debuff
            if (debuffController.activeDebuffs.ContainsKey("眩晕1") || debuffController.activeDebuffs.ContainsKey("眩晕2") || debuffController.activeDebuffs.ContainsKey("眩晕3"))
            {
                if (debuffController.activeDebuffs.ContainsKey("眩晕2") || debuffController.activeDebuffs.ContainsKey("眩晕3"))
                {
                    manaSystem.ClearMana();
                }
            }
            else
            {
                //无目标时，每0.1秒尝试寻找新目标
                if (target == null || target.GetComponent<ChessController>().isDead == true)
                {
                    combatTimer += Time.deltaTime;
                    if (combatTimer > 0.1f)
                    {
                        combatTimer = 0;

                        TryAttackNewTarget();
                    }
                }

                //有目标时的战斗逻辑
                if (target != null)
                {
                    //朝向目标旋转
                    this.transform.LookAt(target.transform, Vector3.up);

                    //目标已死亡时，清除目标并停止移动
                    if (target.GetComponent<ChessController>().isDead == true)
                    {
                        target = null;
                        navMeshAgent.isStopped = true;
                    }
                    else
                    {
                        //当前棋子未处于攻击状态时
                        if (isAttacking == false)
                        {
                            //计算与目标的距离
                            float distance = Vector3.Distance(this.transform.position, target.transform.position);

                            float attackRangeAdjust = attackRange;

                            //黑暗Debuff
                            if (debuffController.activeDebuffs.ContainsKey("黑暗1")) attackRangeAdjust = Mathf.Max(1, Chess.attackRange - 1);
                            else if (debuffController.activeDebuffs.ContainsKey("黑暗2")) attackRangeAdjust = Mathf.Max(1, Chess.attackRange - 6);
                            else if (debuffController.activeDebuffs.ContainsKey("黑暗3")) attackRangeAdjust = 1;

                            //在攻击范围内则攻击，否则移动到可攻击到目标的地方
                            if (distance < attackRangeAdjust)
                            {
                                DoAttack();
                            }
                            else
                            {
                                navMeshAgent.destination = target.transform.position;
                            }
                        }
                    }
                }
            }
        }

        //处理僵直状态
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;

            if (stunTimer <= 0)
            {
                isStunned = false; 
            }
        }

        //处理不可选中状态
        if (isInvulnerable)
        {
            InvulnTimer -= Time.deltaTime;

            if (InvulnTimer <= 0)
            {
                isInvulnerable = false;
            }
        }

        //更新护盾持续时间
        ChessShield.Update(Time.deltaTime);

        //更新所有Debuff的持续时间
        List<string> debuffsToRemove = new List<string>();

        foreach (var kvp in debuffController.activeDebuffs)
        {
            string debuffName = kvp.Key;
            DebuffType debuff = kvp.Value;

            if (debuff.debuff.Duration > 0)
            {
                debuff.remainingTime -= Time.deltaTime;

                if (debuff.remainingTime <= 0)
                {
                    debuffsToRemove.Add(debuffName);
                }
            }
        }

        //移除过期Debuff
        foreach (string debuffName in debuffsToRemove)
        {
            debuffController.RemoveDebuff(debuffName);
        }

        //时刻更新移动速度
        UpdateMoveSpeed();

        //处理一些Debuff效果（中毒、火焰等）
        DebuffHandle();

        //记录状态更新
        UpdateState();

        //处理一些装备效果
        SomeEquipmentEffect();
    }

    #region 拖拽与点击逻辑

    /// <summary>
    /// 装备拖拽到棋子
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrop(PointerEventData eventData)
    {
        GameObject backgroundButton = GameObject.Find("BackgroundButton");

        if (backgroundButton != null)
        {

            Image buttonImage = backgroundButton.GetComponent<Image>();

            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true; //恢复背景关闭按钮的可交互
            }
        }

        if (this.teamID != TEAMID_PLAYER) return;

        DraggableItem draggableItem = eventData.pointerDrag.GetComponent<DraggableItem>();
        if (draggableItem != null)
        {
            Equipment equipment = equipmentManager.equipLibrary.GetEquipmentByImage(draggableItem.icon);

            //尝试装备物品
            if (equipmentManager.TryEquipItem(equipment))
            {
                //可消耗
                //装备成功：从装备列表中移除并销毁UI
                int index = EquipmentManager.equipmentList.IndexOf(equipment);
                if (index != -1)
                {
                    EquipmentManager.equipmentList.RemoveAt(index);
                }

                //更新装备UI
                equipmentManager.equipmentUI.UpdateEquipment();

                //更新棋子的装备UI
                detailUI.UpdateEquipments();

                //更新战场的血条UI
                healthBar.UpdateEquipmentBar();

                //应用装备效果到棋子
                equipmentEffect.ApplyEquipmentEffects(this);
            }
            else
            {
                //装备槽已满，返回原位
                draggableItem.transform.position = draggableItem.GetOriginalPosition();
            }
        }
    }

    /// <summary>
    /// 为棋子生成触发器
    /// </summary>
    private void CreateTrigger()
    {
        SphereCollider trigger = this.AddComponent<SphereCollider>();

        trigger.center = new Vector3(0, 1f, 0);

        trigger.radius = 1f;

        trigger.isTrigger = true;
    }

    /// <summary>
    /// 检测鼠标右键点击
    /// </summary>
    private void CheckRightClick()
    {
        if (IsChessClicked())
        {
            ShowChessDetail();
            return;
        }
    }

    /// <summary>
    /// 显示棋子详情
    /// </summary>
    private void ShowChessDetail()
    {
        detailUI.ShowChessDetail(this);
    }

    /// <summary>
    /// 直接检测棋子是否被点击
    /// </summary>
    /// <returns>是否被点击</returns>
    private bool IsChessClicked()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // 直接检测棋子本体
        if (Physics.Raycast(ray, out hit, 100f, layerMask))
        {
            return hit.collider.gameObject == this.gameObject;
        }

        return false;
    }

    /// <summary>
    /// 用于鼠标拖拽棋子时设置拖拽状态
    /// </summary>
    public bool IsDragged
    {
        get { return _isDragged; }
        set { _isDragged = value; }
    }

    #endregion

    /// <summary>
    /// 战斗结束后重置棋子状态
    /// </summary>
    public void Reset()
    {
        //激活棋子
        this.gameObject.SetActive(true);

        //重置属性（等级影响生命值）
        maxHealth = Chess.health * level;
        currentHealth = Chess.health * level;
        isDead = false;
        isInCombat = false;
        target = null;
        isAttacking = false;

        //重置仇恨
        enmityValue = 0;

        //重置召唤栏数
        summonMax = (Chess.career == Career.Summoner ? 1 : -1);

        //重置位置和旋转
        SetWorldPosition();
        SetWorldRotation();

        //移除所有效果
        foreach (Effect e in effects)
        {
            e.Remove();
        }

        effects = new List<Effect>();

        //移除护盾
        ChessShield.Reset();

        //重置法力值
        manaSystem.ResetMana();

        //移除所有debuff
        debuffController.ClearAllDebuffs();

        //重置装备
        ResetEquipmentEffect();

        //重置击杀统计
        finalKills = 0;
        assistKills = 0;
        damageSources.Clear();
        lastDamageSource = null;

        //重置锁定者列表
        targetingEnemies.Clear();

        //清除所有增益器
        statsManager.ClearModifier();

        //清除复活标记和僵直时间
        hasResurrected = false;
        stunTimer = 0f;
        isStunned = false;

        //重置不可选中状态
        isInvulnerable = false;
        InvulnTimer = 0f;
    }

    /// <summary>
    /// 重置棋子参战和存活状态（游戏重新开始时）
    /// </summary>
    public void ResetStatsCounters()
    {
        battlesParticipated = 0;
        battlesSurvived = 0;
    }

    /// <summary>
    /// 重置装备效果
    /// </summary>
    private void ResetEquipmentEffect()
    {
        //冰龟壳触发器
        FrozenTurtleShellTrigger = true;
        //泰坦手套计时器  
        TitanGloveTime = 1.0f;
        //再生手环计时器  
        BandOfRegenerationTimer = 1.0f;
        //冰龟壳触发器
        FrozenTurtleShellTrigger = true;
        //冰冻护盾计时器  
        FrozenShieldTimer = 3.0f;
        //创造之手计时器  
        HandOfCreation = 1.0f;
        //英雄护盾计时器
        HeroShieldTimer = 1.0f;
        //孢子囊计时器
        SporeSacTimer = 3.0f;
        //闪亮石计时器
        ShinyStoneTimer = 1.0f;
        //星星面纱触发器
        StarVeilTrigger = true;
    }

    #region 设置网格位置逻辑

    /// <summary>
    /// 分配新的网格位置
    /// </summary>
    /// <param name="_gridType"></param>
    /// <param name="_gridPositionX"></param>
    /// <param name="_gridPositionZ"></param>
    public void SetGridPosition(int _gridType, int _gridPositionX, int _gridPositionZ)
    {
        gridType = _gridType;
        gridPositionX = _gridPositionX;
        gridPositionZ = _gridPositionZ;


        //更新目标位置
        gridTargetPosition = GetWorldPosition();
    }

    /// <summary>
    /// 将网格位置转换为世界坐标
    /// </summary>
    /// <returns></returns>
    public Vector3 GetWorldPosition()
    {
        //根据网格类型获取世界坐标
        Vector3 worldPosition = Vector3.zero;

        if (gridType == Map.GRIDTYPE_OWN_INVENTORY)
        {
            worldPosition = map.ownInventoryGridPositions[gridPositionX];
        }
        else if (gridType == Map.GRIDTYPE_HEXA_MAP)
        {
            worldPosition = map.mapGridPositions[gridPositionX, gridPositionZ];

        }

        return worldPosition;
    }

    /// <summary>
    /// 移动到正确的世界位置
    /// </summary>
    public void SetWorldPosition()
    {
        navMeshAgent.enabled = false; //禁用导航代理以直接设置位置

        //获取世界坐标并设置位置
        Vector3 worldPosition = GetWorldPosition();

        this.transform.position = worldPosition;

        gridTargetPosition = worldPosition;
    }

    /// <summary>
    /// 设置正确的旋转方向
    /// </summary>
    public void SetWorldRotation()
    {
        Vector3 rotation = Vector3.zero;

        //玩家队伍和AI队伍旋转方向不同
        if (teamID == 0)
        {
            rotation = new Vector3(0, 200, 0);
        }
        else if (teamID == 1)
        {
            rotation = new Vector3(0, 20, 0);
        }

        this.transform.rotation = Quaternion.Euler(rotation);
    }

    #endregion

    /// <summary>
    /// 升级棋子等级
    /// </summary>
    public void UpgradeLevel()
    {
        level++;

        float newSize = 1;
        maxHealth = Chess.health;
        currentHealth = Chess.health;


        if (level == 2)
        {
            newSize = 1.5f;
            maxHealth = Chess.health * 2;
            currentHealth = Chess.health * 2;
            currentDamage = Chess.damage * 2;

        }

        if (level == 3)
        {
            newSize = 2f;
            maxHealth = Chess.health * 3;
            currentHealth = Chess.health * 3;
            currentDamage = Chess.damage * 3;
        }



        //更新模型大小
        this.transform.localScale = new Vector3(newSize, newSize, newSize);

        //实例化升级特效
        GameObject levelupEffect = Instantiate(levelupEffectPrefab);

        levelupEffect.transform.position = this.transform.position;

        Destroy(levelupEffect, 1.0f);



    }

    #region 战斗过程

    [HideInInspector]
    public GameObject target;

    /// <summary>
    /// 重置当前目标
    /// </summary>
    public void ResetTarget()
    {
        //如果之前有目标，从旧目标的锁定者列表中移除自己
        if (target != null)
        {
            ChessController oldTarget = target.GetComponent<ChessController>();
            if (oldTarget != null && oldTarget.targetingEnemies.Contains(this))
            {
                oldTarget.targetingEnemies.Remove(this);

                //通知旧目标：锁定者数量变化，重新计算加成
                oldTarget.UpdateLockChessStats();
            }
        }

        //清空当前目标
        target = null;
    }

    /// <summary>
    /// 查找世界位置最近的敌方棋子
    /// </summary>
    /// <returns></returns>
    private GameObject FindTarget()
    {
        //优先处理水烛debuff：检查是否有敌方水烛目标需要锁定
        GameObject waterCandleTarget = GetWaterCandleTarget();
        if (waterCandleTarget != null && !waterCandleTarget.GetComponent<ChessController>().isInvulnerable)
        {
            return waterCandleTarget; // 强制锁定水烛目标
        }

        //困惑debuff
        if (debuffController.activeDebuffs.ContainsKey("困惑"))
        {
            GameObject closestTarget = null;
            float bestDistance = 1000; //初始最大距离

            //1.遍历玩家所有棋子（包括友军）
            for (int x = 0; x < Map.hexMapSizeX; x++)
            {
                for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                {
                    //玩家棋子数组中的棋子
                    GameObject targetObj = gamePlayController.gridChesssArray[x, z];
                    if (targetObj != null && targetObj != this.gameObject) //排除自身
                    {
                        ChessController targetChamp = targetObj.GetComponent<ChessController>();
                        if (targetChamp != null && !targetChamp.isDead && targetChamp.isInvulnerable == false)
                        {
                            float distance = Vector3.Distance(transform.position, targetObj.transform.position) - enmityValue;
                            if (distance < bestDistance)
                            {
                                bestDistance = distance;
                                closestTarget = targetObj;
                            }
                        }
                    }
                }
            }

            //2.遍历AI所有棋子（包括敌军）
            for (int x = 0; x < Map.hexMapSizeX; x++)
            {
                for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                {
                    //敌军棋子数组中的棋子
                    GameObject targetObj = aIopponent.gridChesssArray[x, z];
                    if (targetObj != null && targetObj != this.gameObject) //排除自身
                    {
                        ChessController targetChamp = targetObj.GetComponent<ChessController>();
                        if (targetChamp != null && !targetChamp.isDead && targetChamp.isInvulnerable == false)
                        {
                            float distance = Vector3.Distance(transform.position, targetObj.transform.position) - enmityValue;
                            if (distance < bestDistance)
                            {
                                bestDistance = distance;
                                closestTarget = targetObj;
                            }
                        }
                    }
                }
            }

            return closestTarget; // 返回最近的目标（无论友军/敌军）
        }
        //热恋debuff
        else if (debuffController.activeDebuffs.ContainsKey("热恋"))
        {
            GameObject closestEnemy = null;
            float bestDistance = 1000;//初始最大距离

            //玩家队伍：查找玩家的棋子
            if (teamID == TEAMID_PLAYER)
            {

                for (int x = 0; x < Map.hexMapSizeX; x++)
                {
                    for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                    {
                        //玩家棋子数组中的棋子
                        GameObject targetObj = gamePlayController.gridChesssArray[x, z];
                        if (targetObj != null && targetObj != this.gameObject) //排除自身
                        {
                            ChessController ChessController = targetObj.GetComponent<ChessController>();

                            if (ChessController.isDead == false && ChessController.isInvulnerable == false)
                            {
                                float distance = Vector3.Distance(this.transform.position, gamePlayController.gridChesssArray[x, z].transform.position) - enmityValue;

                                //更新最近目标
                                if (distance < bestDistance)
                                {
                                    bestDistance = distance;
                                    closestEnemy = gamePlayController.gridChesssArray[x, z];
                                }
                            }


                        }
                    }
                }
            }
            //敌方队伍：查找敌方的棋子
            else if (teamID == TEAMID_AI)
            {
                for (int x = 0; x < Map.hexMapSizeX; x++)
                {
                    for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                    {
                        //敌军棋子数组中的棋子
                        GameObject targetObj = aIopponent.gridChesssArray[x, z];
                        if (targetObj != null && targetObj != this.gameObject) //排除自身
                        {
                            ChessController ChessController = targetObj.GetComponent<ChessController>();

                            if (ChessController.isDead == false && ChessController.isInvulnerable == false)
                            {
                                float distance = Vector3.Distance(this.transform.position, aIopponent.gridChesssArray[x, z].transform.position) - enmityValue;

                                if (distance < bestDistance)
                                {
                                    bestDistance = distance;
                                    closestEnemy = aIopponent.gridChesssArray[x, z];
                                }
                            }
                        }
                    }
                }
            }

            return closestEnemy;
        }
        //正常寻找敌人
        else
        {
            GameObject closestEnemy = null;
            float bestDistance = 1000;//初始最大距离

            //玩家队伍：查找敌方的棋子
            if (teamID == TEAMID_PLAYER)
            {
                for (int x = 0; x < Map.hexMapSizeX; x++)
                {
                    for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                    {
                        if (aIopponent.gridChesssArray[x, z] != null)
                        {
                            ChessController ChessController = aIopponent.gridChesssArray[x, z].GetComponent<ChessController>();

                            if (ChessController.isDead == false && ChessController.isInvulnerable == false)
                            {
                                float distance = Vector3.Distance(this.transform.position, aIopponent.gridChesssArray[x, z].transform.position) - enmityValue;

                                //更新最近目标
                                if (distance < bestDistance)
                                {
                                    bestDistance = distance;
                                    closestEnemy = aIopponent.gridChesssArray[x, z];
                                }
                            }
                        }
                    }
                }
            }
            //敌方队伍：查找玩家的棋子
            else if (teamID == TEAMID_AI)
            {
                for (int x = 0; x < Map.hexMapSizeX; x++)
                {
                    for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                    {
                        if (gamePlayController.gridChesssArray[x, z] != null)
                        {
                            ChessController ChessController = gamePlayController.gridChesssArray[x, z].GetComponent<ChessController>();

                            if (ChessController.isDead == false && ChessController.isInvulnerable == false)
                            {
                                float distance = Vector3.Distance(this.transform.position, gamePlayController.gridChesssArray[x, z].transform.position) - enmityValue;

                                if (distance < bestDistance)
                                {
                                    bestDistance = distance;
                                    closestEnemy = gamePlayController.gridChesssArray[x, z];
                                }
                            }
                        }
                    }
                }
            }

            return closestEnemy;
        }
    }

    /// <summary>
    /// 查找是否存在需要锁定的敌方水烛目标
    /// </summary>
    /// <returns></returns>
    private GameObject GetWaterCandleTarget()
    {
        List<ChessController> enemyWaterCandleTargets = new List<ChessController>();

        //根据自身阵营获取敌方的水烛目标列表
        if (teamID == TEAMID_AI)
        {
            //敌方阵营：敌方是玩家，查找玩家方的水烛目标
            enemyWaterCandleTargets = gamePlayController.playerWaterCandleTargets
                .Where(t => !t.isDead) //排除已死亡目标
                .ToList();
        }
        else if (teamID == TEAMID_PLAYER)
        {
            //玩家阵营：敌方是玩家对手，查找敌方的水烛目标
            enemyWaterCandleTargets = gamePlayController.aiWaterCandleTargets
                .Where(t => !t.isDead)
                .ToList();
        }

        //若有多个水烛目标，选择最近的一个
        if (enemyWaterCandleTargets.Count > 0)
        {
            return enemyWaterCandleTargets
                .OrderBy(t => Vector3.Distance(transform.position, t.transform.position))
                .First()
                .gameObject;
        }

        return null; //无目标时返回null，使用正常逻辑
    }

    /// <summary>
    /// 尝试寻找新的攻击目标（如果有）
    /// </summary>
    private void TryAttackNewTarget()
    {
        if (isStunned) return; //僵直状态无法寻找目标

        //查找最近的敌人
        GameObject newTarget = FindTarget();

        //如果找到新目标且与旧目标不同
        if (newTarget != null && newTarget != target)
        {
            //从旧目标列表移除自己（通过调用ResetTarget）
            ResetTarget();

            //设置新目标
            target = newTarget;
            navMeshAgent.destination = target.transform.position;
            navMeshAgent.isStopped = false;

            //向新目标的锁定者列表添加自己（仅当是敌方单位时）
            ChessController newTargetChamp = target.GetComponent<ChessController>();
            if (newTargetChamp != null && newTargetChamp.teamID != this.teamID
                && !newTargetChamp.targetingEnemies.Contains(this))
            {
                newTargetChamp.targetingEnemies.Add(this);
                //通知新目标：锁定者数量变化，重新计算加成
                newTargetChamp.UpdateLockChessStats();
            }
        }
    }

    /// <summary>
    /// 游戏阶段切换到战斗时调用
    /// </summary>
    public void OnCombatStart()
    {
        IsDragged = false;

        this.transform.position = gridTargetPosition;

        //获取邻格棋子
        GetAdjacentAllies();

        //应用装备效果到棋子
        equipmentEffect.ApplyEquipmentEffects(this);

        //战斗场地的棋子进入战斗状态
        if (gridType == Map.GRIDTYPE_HEXA_MAP)
        {
            isInCombat = true;

            //增加参与战斗计数
            battlesParticipated++;

            navMeshAgent.enabled = true;

            //飞毯装备效果
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "飞毯") && !isDead)
            {
                //计算敌方相同网格位置：x不变，z转换为敌方区域
                int enemyTargetX = gridPositionX;
                int enemyTargetZ = Map.hexMapSizeZ - 1 - gridPositionZ;

                //校验敌方位置是否有效（避免数组越界）
                if (enemyTargetX >= 0 && enemyTargetX < Map.hexMapSizeX &&
                    enemyTargetZ >= 0 && enemyTargetZ < Map.hexMapSizeZ)
                {
                    //更新棋子的网格位置为敌方相同位置
                    this.gridPositionZ = enemyTargetZ;
                    this.gridPositionX = enemyTargetX;

                    //计算敌方位置的世界坐标
                    Vector3 enemyWorldPos = GetWorldPosition();

                    this.transform.position = enemyWorldPos;
                    this.gridTargetPosition = enemyWorldPos;

                    //同步导航代理位置（防止导航与实际位置不一致）
                    if (navMeshAgent != null && navMeshAgent.enabled)
                    {
                        navMeshAgent.Warp(enemyWorldPos); //导航代理瞬移到新位置
                    }
                }
            }

            TryAttackNewTarget();

        }
    }

    /// <summary>
    /// 战斗结束时调用
    /// </summary>
    public void OnCombatEnd()
    {
        // 如果棋子没有死亡且参与了战斗
        if (!isDead && gridType == Map.GRIDTYPE_HEXA_MAP)
        {
            battlesSurvived++;
        }

        //清除所有增益器
        statsManager.ClearModifier();
    }

    /// <summary>
    /// 根据棋子职业生成伤害类型
    /// </summary>
    /// <param name="Chess"></param>
    /// <returns></returns>
    public DamageType GenerateDamageType(Chess Chess)
    {
        DamageType damageType = new DamageType();
        switch (Chess.career)
        {
            case Career.Warrior:
                damageType = DamageType.Physical; break;
            case Career.Shooter:
                damageType = DamageType.Physical; break;
            case Career.Summoner:
                damageType = DamageType.Magical; break;
            case Career.Mage:
                damageType = DamageType.Magical; break;
        }
        return damageType;
    }

    #region 攻击逻辑

    /// <summary>
    /// 开始攻击敌方棋子
    /// </summary>
    private void DoAttack()
    {
        if (isStunned) return; //僵直状态无法攻击

        isAttacking = true;

        //停止移动
        navMeshAgent.isStopped = true;

        //播放攻击动画
        ChessAnimation.DoAttack(true);


    }

    /// <summary>
    /// 攻击相关（为羁绊效果服务）
    /// </summary>
    [HideInInspector]
    public float recoveryFromSteal = 0;

    [HideInInspector]
    public float realDamage = 0;

    /// <summary>
    /// 攻击动画播放完毕时调用
    /// </summary>
    public void OnAttackAnimationFinished()
    {
        isAttacking = false;

        //诅咒3 debuff
        if (debuffController.activeDebuffs.ContainsKey("诅咒3")) return;

        if (target != null)
        {
            //伤害提高数值调整
            float damageIncreaseAdjust = damageIncrease;

            //狙击镜装备效果
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "狙击镜"))
            {
                damageIncreaseAdjust = damageIncrease + ((int)(Vector3.Distance(transform.position, target.transform.position) / 3)) * 0.04f;
            }

            //暗杀羁绊成员
            if (isBonusMember("暗杀") && targetingEnemies.Count == 0)
            {
                damageIncreaseAdjust = damageIncrease + 0.4f;
            }

            //宝藏磁铁装备效果
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "宝藏磁铁"))
            {
                if (GamePlayController.HasPercentChance(8))
                {
                    gamePlayController.currentGold += 1;
                }
            }

            //回复法力值
            bool isSkillReady = manaSystem.GainMana(manaSystem.manaRegenRate);

            if (isSkillReady)
            {
                //是否双重施法
                if (isBonusMember("法师") && gamePlayController.activeBonusList.Exists(n => n.ChessBonusType == ChessBonusType.mage))
                {
                    //带电debuff
                    if (debuffController.activeDebuffs.ContainsKey("带电1") ||
                        debuffController.activeDebuffs.ContainsKey("带电2") ||
                        debuffController.activeDebuffs.ContainsKey("带电3"))
                    {
                        float multiplier = 0;
                        if (debuffController.activeDebuffs.ContainsKey("带电1")) multiplier = 4f;
                        else if (debuffController.activeDebuffs.ContainsKey("带电2")) multiplier = 8f;
                        else if (debuffController.activeDebuffs.ContainsKey("带电3")) multiplier = 12f;

                        float damage = manaSystem.maxMana * multiplier;
                        OnGotHit(damage, false, DamageType.Magical, 0);
                    }

                    //释放技能
                    skillManager.ReleaseSkill(this);

                    //暴雪羁绊效果
                    if (isBonusMember("暴雪"))
                    {
                        bonusEffect.blizzardSkillTime++;
                    }
                }

                //带电debuff
                if (debuffController.activeDebuffs.ContainsKey("带电1") ||
                    debuffController.activeDebuffs.ContainsKey("带电2") ||
                    debuffController.activeDebuffs.ContainsKey("带电3"))
                {
                    float multiplier = 0;
                    if (debuffController.activeDebuffs.ContainsKey("带电1")) multiplier = 4f;
                    else if (debuffController.activeDebuffs.ContainsKey("带电2")) multiplier = 8f;
                    else if (debuffController.activeDebuffs.ContainsKey("带电3")) multiplier = 12f;

                    float damage = manaSystem.maxMana * multiplier;
                    OnGotHit(damage, false, DamageType.Magical, 0);
                }

                //诅咒1 debuff
                if (!debuffController.activeDebuffs.ContainsKey("诅咒1"))
                {
                    //召唤师技能
                    if (Chess.career == Career.Summoner)
                    {
                        //TODO:
                    }
                    else
                    {
                        //其他职业释放技能
                        skillManager.ReleaseSkill(this);
                    }

                    //暴雪羁绊效果
                    if (isBonusMember("暴雪"))
                    {
                        bonusEffect.blizzardSkillTime++;
                    }
                }
            }
            else
            {
                //普通攻击
                NormalAttack(damageIncreaseAdjust);
            }
        }
    }

    /// <summary>
    /// 普通攻击
    /// </summary>
    public void NormalAttack(float damageIncreaseAdjust)
    {
        //获取目标棋子控制器
        ChessController targetChess = target.GetComponent<ChessController>();

        //基础伤害
        float damage = 0;

        float currentDamageAdjust = currentDamage;
        float spellPowerAdjust = spellPower;

        //虚弱debuff
        if (debuffController.activeDebuffs.ContainsKey("虚弱1"))
        {
            currentDamageAdjust *= 0.9f;
            spellPowerAdjust *= 0.9f;
        }
        else if (debuffController.activeDebuffs.ContainsKey("虚弱2"))
        {
            currentDamageAdjust *= 0.8f;
            spellPowerAdjust *= 0.8f;
        }
        else if (debuffController.activeDebuffs.ContainsKey("虚弱3"))
        {
            currentDamageAdjust *= 0.6f;
            spellPowerAdjust *= 0.6f;
        }


        if (Chess.career == Career.Mage || Chess.career == Career.Summoner)
        {
            damage += 0.1f * currentDamageAdjust + 0.9f * spellPowerAdjust;
        }
        if (Chess.career == Career.Shooter || Chess.career == Career.Warrior)
        {
            damage += 0.9f * currentDamageAdjust + 0.1f * spellPowerAdjust;
        }

        //伤害提升
        float IncreaseDamage = damage * (1 + damageIncreaseAdjust);

        //暴击计算
        float Chance = ((float)UnityEngine.Random.Range(0, 1000000)) / 1000000;

        bool isCritical = false;

        float finalDamage = IncreaseDamage;

        if (Chance < criticalChance)
        {
            finalDamage *= (1 + criticalDamage);
            isCritical = true;
        }

        DamageType damageType = GenerateDamageType(Chess);

        //鲨牙项链效果
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "鲨牙项链"))
        {
            if (targetChess.maxHealth >= 1800f)
            {
                finalDamage *= 1.3f;
            }
        }

        //伤害调整
        finalDamage = FinalDamageAdjust(finalDamage);

        //对棋子造成伤害
        bool isTargetDead = targetChess.OnGotHit(finalDamage, isCritical, damageType, realDamage, this);

        //如果目标没有死亡则实现攻击造成的影响（获得护盾、附加debuff等）
        if (!isTargetDead)
        {
            AfterAttack(targetChess, finalDamage);
        }

        //吸血的数值
        recoveryFromSteal = finalDamage * stealHP;

        RecoverHp(recoveryFromSteal);

        //目标死亡时寻找新目标
        if (isTargetDead)
            TryAttackNewTarget();


        //生成投射物（如果有）
        if (Chess.attackProjectile != null && projectileStart != null)
        {
            GameObject projectile = Instantiate(Chess.attackProjectile);
            projectile.transform.position = projectileStart.transform.position;

            projectile.GetComponent<Projectile>().Init(target);


        }


        //实现羁绊效果（攻击后）
        if (Chess.type1 != null)
            bonusEffect.ApplyBonusEffect_Attack(Chess.type1, this, teamID);
        if (Chess.type2 != null)
            bonusEffect.ApplyBonusEffect_Attack(Chess.type2, this, teamID);
        if (Chess.type3 != null)
            bonusEffect.ApplyBonusEffect_Attack(Chess.type3, this, teamID);
    }

    /// <summary>
    /// 召唤物攻击
    /// </summary>
    public void SummonAttack()
    {
        //诅咒3 debuff
        if (debuffController.activeDebuffs.ContainsKey("诅咒3")) return;


        //TODO:
    }

    /// <summary>
    /// 最终伤害值调整
    /// </summary>
    /// <param name="finalDamage"></param>
    /// <returns></returns>
    private float FinalDamageAdjust(float finalDamage)
    {
        //寒冷Debuff影响
        if (debuffController.activeDebuffs.ContainsKey("寒冷1"))
        {
            finalDamage *= 0.9f;
        }
        else if (debuffController.activeDebuffs.ContainsKey("寒冷2"))
        {
            finalDamage *= 0.7f;
        }
        else if (debuffController.activeDebuffs.ContainsKey("寒冷3"))
        {
            finalDamage *= 0.5f;
        }

        return finalDamage;
    }

    /// <summary>
    /// 攻击后造成的影响
    /// </summary>
    /// <param name="target"></param>
    private void AfterAttack(ChessController target, float finalDamage)
    {
        //岩浆石造成火焰减益
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "岩浆石"))
        {
            target.debuffController.AddDebuff("火焰", target);
        }

        //咒火瓶造成咒火减益
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "咒火瓶"))
        {
            target.debuffController.AddDebuff("咒火", target);
        }

        //灵液瓶造成灵液减益
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "灵液瓶"))
        {
            target.debuffController.AddDebuff("灵液", target);
        }

        //熔火骷髅头玫瑰造成火焰减益
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "熔火骷髅头玫瑰"))
        {
            target.debuffController.AddDebuff("火焰", target);
        }

        //狂战士手套造成碎甲2减益
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "狂战士手套"))
        {
            target.debuffController.AddDebuff("碎甲2", target);
        }

        //烈火手套造成火焰减益
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "烈火手套"))
        {
            target.debuffController.AddDebuff("火焰", target);
        }

        //敌方炫彩斗篷的反伤
        if (target.equipmentManager.equippedItems.Exists(n => n.uiname == "炫彩斗篷"))
        {
            OnGotHit(finalDamage * 0.1f, false, DamageType.Magical, 0);
        }

        //敌方蜜蜂斗篷的反伤
        if (target.equipmentManager.equippedItems.Exists(n => n.uiname == "蜜蜂斗篷"))
        {
            OnGotHit(finalDamage * 0.25f, false, DamageType.Magical, 0);
        }
    }

    /// <summary>
    /// 被攻击时调用（受到伤害）
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="isCritical">是否暴击</param>
    /// <param name="damageType">伤害类型</param>
    /// <param name="realDamage">真实伤害</param>
    /// <param name="source">伤害来源（新增参数：谁造成的伤害）</param>
    public bool OnGotHit(float damage, bool isCritical, DamageType damageType, float realDamage, ChessController source = null)
    {
        //记录伤害来源（若来源存在且不是自身）
        if (source != null && source != this)
        {
            //更新伤害总量（用于后续可能的“伤害占比”判定）
            if (damageSources.ContainsKey(source))
                damageSources[source] += damage + realDamage;
            else
                damageSources[source] = damage + realDamage;
        }

        //混乱之脑效果
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "混乱之脑"))
        {
            //10%几率
            if (GamePlayController.HasPercentChance(10))
            {
                statsManager.RemoveModifiersBySource(StatType.CriticalChance, "混乱之脑");
                statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.25f, 5, 0, "混乱之脑"));

                //Miss文本：TODO


                return false;
            }
        }

        //恐慌项链效果效果
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "恐慌项链"))
        {
            statsManager.RemoveModifiersBySource(StatType.AttackSpeed, "恐慌项链");
            statsManager.RemoveModifiersBySource(StatType.MoveSpeed, "恐慌项链");
            statsManager.RemoveModifiersBySource(StatType.SpellPower, "恐慌项链");
            statsManager.RemoveModifiersBySource(StatType.Damage, "恐慌项链");
            statsManager.AddModifier(StatType.MoveSpeed, new AdditiveModifier(0.2f, 2, 0, "恐慌项链"));
            statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.2f, 2, 0, "恐慌项链"));
            statsManager.AddModifier(StatType.Damage, new AdditiveModifier(10f, 2, 0, "恐慌项链"));
            statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(10f, 2, 0, "恐慌项链"));
        }

        //天界手铐效果
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "天界手铐"))
        {
            manaSystem.AddMana(2);
        }

        //恶臭debuff效果
        if (debuffController.activeDebuffs.ContainsKey("恶臭1")) damage *= 1.2f;
        else if (debuffController.activeDebuffs.ContainsKey("恶臭2")) damage *= 1.5f;
        else if (debuffController.activeDebuffs.ContainsKey("恶臭3")) damage *= 2.0f;

        //计算防御和减伤对伤害值的减少
        float defenseAdjust = defense;

        float reductionAdjust = reduction;

        //碎甲debuff效果
        if (debuffController.activeDebuffs.ContainsKey("碎甲1")) defenseAdjust *= 0.8f;
        else if (debuffController.activeDebuffs.ContainsKey("碎甲2")) defenseAdjust *= 0.5f;
        else if (debuffController.activeDebuffs.ContainsKey("碎甲3")) defenseAdjust *= 0f;

        //虚弱debuff效果
        if (debuffController.activeDebuffs.ContainsKey("虚弱1")) reductionAdjust *= 0.8f;
        else if (debuffController.activeDebuffs.ContainsKey("虚弱2")) reductionAdjust *= 0.5f;
        else if (debuffController.activeDebuffs.ContainsKey("虚弱3")) reductionAdjust *= 0f;

        //灵液debuff效果
        if (debuffController.activeDebuffs.ContainsKey("虚弱1"))
        {
            defenseAdjust = Math.Max(0f, defenseAdjust - 30f);
            reductionAdjust = Math.Max(0f, reductionAdjust - 0.1f);
        }

        float defenseReduction = defenseAdjust / (defenseAdjust + 100f);

        float finalDamage = damage * (1 - defenseReduction) * (1 - reductionAdjust) + realDamage;

        //十字项链效果
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "十字项链"))
        {
            finalDamage = Math.Min(finalDamage, maxHealth * 0.5f);
        }

        //扣除护盾值
        finalDamage = ChessShield.AbsorbDamage(finalDamage);

        //扣除生命值
        currentHealth -= finalDamage;

        //生命值<=0时处理死亡
        if (currentHealth <= 0)
        {
            OnDeath();

            if (source != null && source != this)
            {
                //更新最后一击来源
                lastDamageSource = source;

                //触发击杀统计
                OnKilled();
            }

            //检测是否全部死亡，用于判断胜负
            aIopponent.OnChessDeath();
            gamePlayController.OnChessDeath(this, lastDamageSource);
        }

        //显示伤害数值UI
        worldCanvasController.AddDamageText(this.transform.position + new Vector3(0, 2.5f, 0), finalDamage, damageType, isCritical);

        //实现羁绊效果（受击后）



        return isDead;
    }

    #endregion

    /// <summary>
    /// 棋子死亡时调用
    /// </summary>
    public void OnDeath()
    {
        //神话护身符装备效果
        if (!hasResurrected && equipmentManager.equippedItems.Exists(n => n.uiname == "神话护身符"))
        {
            // 执行复活逻辑
            Resurrect(1f, 3f);
            return; // 阻止正常死亡流程
        }

        this.gameObject.SetActive(false);
        isDead = true;

        //通知所有锁定自己的敌人：立即移除目标（无需等待敌人自己检测）
        foreach (var enemy in targetingEnemies.ToArray()) //用ToArray()避免遍历中修改集合
        {
            if (enemy != null && enemy.target == this.gameObject)
            {
                enemy.ResetTarget(); //触发敌人的目标重置，会自动从列表中移除
            }
        }
        targetingEnemies.Clear(); //清空自身列表

        UpdateLockChessStats(); //立即清除属性加成
    }

    /// <summary>
    /// 复活逻辑
    /// </summary>
    /// <param name="ResurrectRate"></param>
    /// <param name="stunDuration"></param>
    private void Resurrect(float ResurrectRate, float stunDuration = 0)
    {
        hasResurrected = true; //标记已复活，防止再次触发
        isDead = false;

        //恢复部分生命值
        currentHealth = maxHealth * ResurrectRate;

        //重置战斗相关状态
        ResetCombatState();

        //激活僵直状态（如果有）
        if (stunDuration > 0)
        {
            isStunned = true;
            stunTimer = stunDuration;

            //强制停止当前所有动作
            StopAllActions();
        }
    }

    /// <summary>
    /// 重置战斗相关状态(复活用)
    /// </summary>
    private void ResetCombatState()
    {
        //重新选择目标
        ResetTarget();
        isAttacking = false;

        //重置导航状态
        if (navMeshAgent != null)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.ResetPath();
        }

        //重置技能相关
        if (skillManager != null)
        {
            manaSystem.ResetMana(); //重置法力值
        }

        //清除所有debuff
        debuffController.ClearAllDebuffs();

        //清除护盾
        ChessShield.Reset();

        //重置装备相关计时器（避免复活后立即触发装备效果）
        ResetEquipmentEffect();
    }

    /// <summary>
    /// 清除负面状态
    /// </summary>
    private void ClearNegativeStates()
    {
        //清除所有debuff
        debuffController.ClearAllDebuffs();

        //清除僵直
        stunTimer = 0f;
        isStunned = false;
    }

    /// <summary>
    /// 回复生命值
    /// </summary>
    /// <param name="damage"></param>
    public void RecoverHp(float Recovery)
    {
        currentHealth = Math.Min(maxHealth, currentHealth + Recovery * RecoverAdjust());
    }

    /// <summary>
    /// 回复生命值的数值调整
    /// </summary>
    /// <returns></returns>
    private float RecoverAdjust()
    {
        return BleedReductionRate() * ChromaticCloakRecoverRate() * FireReductionRate();
    }

    /// <summary>
    /// 停止当前所有动作（用于僵直状态）
    /// </summary>
    private void StopAllActions()
    {
        //重置目标
        ResetTarget();

        //停止移动
        if (navMeshAgent != null)
        {
            navMeshAgent.isStopped = true;
        }

        //停止攻击
        isAttacking = false;
    }

    /// <summary>
    /// 添加不可选中状态
    /// </summary>
    /// <param name="invulnTimer"></param>
    public void GetInvulnerable(float invulnTimer)
    {
        isInvulnerable = true;
        InvulnTimer = invulnTimer;
    }

    #endregion

    /// <summary>
    /// 为棋子添加效果
    /// </summary>
    public void AddEffect(GameObject effectPrefab, float duration)
    {
        if (effectPrefab == null)
            return;

        //检查效果是否已存在，存在则刷新持续时间
        bool foundEffect = false;
        foreach (Effect e in effects)
        {
            if (effectPrefab == e.effectPrefab)
            {
                e.duration = duration;
                foundEffect = true;
            }
        }

        //不存在则添加新效果
        if (foundEffect == false)
        {
            Effect effect = this.gameObject.AddComponent<Effect>();
            effect.Init(effectPrefab, this.gameObject, duration);
            effects.Add(effect);
        }

    }

    /// <summary>
    /// 效果过期时移除
    /// </summary>
    public void RemoveEffect(Effect effect)
    {
        effects.Remove(effect);
        effect.Remove();
    }

    /// <summary>
    /// 还原基础数值并去除护盾
    /// </summary>
    public void ResetStats()
    {
        Dictionary<StatType, float> stats = statsManager.GetBaseStat();
        foreach (var item in stats)
        {
            switch (item.Key)
            {
                case StatType.Health:
                    maxHealth = item.Value;
                    currentHealth = item.Value;
                    break;
                case StatType.Damage: currentDamage = item.Value; break;
                case StatType.Defense: defense = item.Value; break;
                case StatType.SpellPower: spellPower = item.Value; break;
                case StatType.AttackRange: attackRange = item.Value; break;
                case StatType.Reduction: reduction = item.Value; break;
                case StatType.AttackSpeed: attackSpeed = item.Value; break;
                case StatType.MoveSpeed: moveSpeed = item.Value; break;
                case StatType.CriticalChance: criticalChance = item.Value; break;
                case StatType.CriticalDamage: criticalDamage = item.Value; break;
                case StatType.StealHP: stealHP = item.Value; break;
                case StatType.DamageIncrease: damageIncrease = item.Value; break;
            }
        }

        realDamage = 0;
        recoveryFromSteal = 0;

        ChessShield.Reset();
    }

    /// <summary>
    /// 更新移动速度（应用到导航代理）
    /// </summary>
    public void UpdateMoveSpeed()
    {
        float move = moveSpeed;

        //寒冷Debuff影响
        if (debuffController.activeDebuffs.ContainsKey("寒冷1"))
        {
            move *= 0.9f;
        }
        else if (debuffController.activeDebuffs.ContainsKey("寒冷2"))
        {
            move *= 0.5f;
        }
        else if (debuffController.activeDebuffs.ContainsKey("寒冷3"))
        {
            move *= 0f;
        }

        if (navMeshAgent != null)
        {
            navMeshAgent.speed = move * 3.5f;

            navMeshAgent.acceleration = move * 16f;
        }
    }

    /// <summary>
    /// 更新状态记录
    /// </summary>
    public void UpdateState()
    {
        //检测“困惑”debuff的状态变化（从存在→消失）
        bool isConfusedNow = debuffController.activeDebuffs.ContainsKey("困惑");
        if (wasConfused && !isConfusedNow)
        {
            //困惑debuff消失，立即恢复正常目标逻辑
            TryAttackNewTarget();
        }
        //更新上一帧状态
        wasConfused = isConfusedNow;

        //检测“热恋”debuff的状态变化（从存在→消失）
        bool isLovedNow = debuffController.activeDebuffs.ContainsKey("热恋");
        if (wasLoved && !isLovedNow)
        {
            //热恋debuff消失，立即恢复正常目标逻辑
            TryAttackNewTarget();
        }
        //更新上一帧状态
        wasLoved = isLovedNow;

        //检测“耐药”debuff的状态变化（从存在→消失）
        bool isSicknessNow = debuffController.activeDebuffs.ContainsKey("耐药");
        if (wasSickness && !isSicknessNow)
        {
            //耐药debuff消失，立即恢复正常属性增益
            statsManager.RefreshAllStats();
        }
        //更新上一帧状态
        wasSickness = isSicknessNow;
    }

    #region 功能函数

    /// <summary>
    /// 获取详情页引用
    /// </summary>
    /// <returns></returns>
    public ChessDetailUI GetChessDetailUI()
    {
        return detailUI;
    }

    /// <summary>
    /// 获取游戏管理引用
    /// </summary>
    /// <returns></returns>
    public GamePlayController GetGamePlayController()
    {
        return gamePlayController;
    }

    /// <summary>
    /// 是否为羁绊成员
    /// </summary>
    /// <param name="bonusName"></param>
    /// <returns></returns>
    public bool isBonusMember(string bonusName)
    {
        if ((Chess.type1 != null && Chess.type1.displayName == bonusName) ||
            (Chess.type2 != null && Chess.type2.displayName == bonusName) ||
            (Chess.type3 != null && Chess.type3.displayName == bonusName))
        {
            return true;
        }
        else
            return false;
    }

    /// <summary>
    /// 获取当前棋子邻格的所有友军
    /// </summary>
    /// <returns>邻格友军列表</returns>
    public void GetAdjacentAllies()
    {
        List<ChessController> allies = new List<ChessController>();

        //仅在战斗网格（六边形地图）中有效
        if (gridType != Map.GRIDTYPE_HEXA_MAP)
            return;

        //当前棋子的网格坐标
        int currentX = gridPositionX;
        int currentZ = gridPositionZ;
        int currentTeam = teamID;

        //判断当前行是偶数行（z为偶数）还是奇数行（z为奇数）
        bool isEvenRow = currentZ % 2 == 0;

        //横向六边形网格的邻格偏移量（根据当前行奇偶性区分）
        int[][] adjacentOffsets = isEvenRow
            ? new int[][] //偶数行（z为偶数）的6个邻格
            {
            new[] { 1, 0 },   //右
            new[] { 1, -1 },  //右上
            new[] { 0, -1 },  //左上
            new[] { -1, 0 },  //左
            new[] { 0, 1 },   //左下
            new[] { 1, 1 }    //右下
            }
            : new int[][] //奇数行（z为奇数）的6个邻格
            {
            new[] { 1, 0 },   //右
            new[] { 0, -1 },  //右上
            new[] { -1, -1 }, //左上
            new[] { -1, 0 },  //左
            new[] { -1, 1 },  //左下
            new[] { 0, 1 }    //右下
            };

        //遍历所有邻格偏移
        foreach (var offset in adjacentOffsets)
        {
            int adjX = currentX + offset[0];
            int adjZ = currentZ + offset[1];

            //检查邻格是否在网格范围内（边界校验）
            if (IsValidGridPosition(adjX, adjZ))
            {
                //根据团队获取对应网格的棋子（玩家/AI的棋子存储在不同数组中）
                ChessController adjacentChess = GetChessAtGrid(adjX, adjZ, currentTeam);

                //若邻格有棋子且为友军（同teamID），加入列表
                if (adjacentChess != null && adjacentChess.teamID == currentTeam)
                {
                    allies.Add(adjacentChess);
                }
            }
        }

        adjacentChesss = allies;
    }

    /// <summary>
    /// 检查网格坐标是否在有效范围内（适配横向六边形网格）
    /// </summary>
    private bool IsValidGridPosition(int x, int z)
    {
        //网格X范围：0 <= x < 地图宽度（hexMapSizeX=7）
        bool isXValid = x >= 0 && x < Map.hexMapSizeX;
        //网格Z范围：根据团队区域划分（玩家区域z < 4，AI区域z >=4且<8）
        bool isZValid = teamID == TEAMID_PLAYER
            ? (z >= 0 && z < Map.hexMapSizeZ / 2) // 玩家区域：z 0~3
            : (z >= Map.hexMapSizeZ / 2 && z < Map.hexMapSizeZ); // AI区域：z 4~7

        return isXValid && isZValid;
    }

    /// <summary>
    /// 获取指定网格坐标的棋子（根据团队从对应数组中查找）
    /// </summary>
    private ChessController GetChessAtGrid(int x, int z, int teamID)
    {
        GameObject ChessObj = null;

        // 玩家团队的棋子存储在gamePlayController的gridChesssArray中（z 0~3）
        if (teamID == TEAMID_PLAYER)
        {
            ChessObj = gamePlayController.gridChesssArray[x, z];
        }
        // AI团队的棋子存储在aIopponent的gridChesssArray中（z需转换为本地索引：z-4）
        else if (teamID == TEAMID_AI)
        {
            int localZ = z - Map.hexMapSizeZ / 2; // AI区域z从4开始，本地索引为0~3
            ChessObj = aIopponent.gridChesssArray[x, localZ];
        }

        // 返回棋子的控制器组件（若存在）
        return ChessObj?.GetComponent<ChessController>();
    }
    #endregion

    #region 一些装备效果

    /// <summary>
    /// 炫彩斗篷生命回复比率
    /// </summary>
    /// <returns></returns>
    private float ChromaticCloakRecoverRate()
    {
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "炫彩斗篷"))
        {
            return 1.25f;
        }
        else
        {
            return 1f;
        }
    }

    /// <summary>
    /// 流血Debuff减少比例
    /// </summary>
    private float BleedReductionRate()
    {
        float rate = 1f;

        if (debuffController.activeDebuffs.ContainsKey("流血1"))
        {
            rate = 0.8f;
        }
        if (debuffController.activeDebuffs.ContainsKey("流血2"))
        {
            rate = 0.5f;
        }
        if (debuffController.activeDebuffs.ContainsKey("流血3"))
        {
            rate = 0f;
        }

        return rate;
    }

    /// <summary>
    /// 火焰Debuff减少比例
    /// </summary>
    /// <returns></returns>
    private float FireReductionRate()
    {
        float rate = 1f;

        if (debuffController.activeDebuffs.ContainsKey("火焰"))
        {
            rate = 0.6f;
        }

        return rate;
    }

    #endregion

    #region 计时效果

    //中毒Debuff计时器  
    private float poisonTimer = 1.0f;
    //火焰Debuff计时器  
    private float fireTimer = 1.0f;
    //咒火Debuff计时器  
    private float cursedFlameTimer = 1.0f;

    /// <summary>
    /// 处理一些Debuff效果（中毒、火焰等）
    /// </summary>
    public void DebuffHandle()
    {
        //处理中毒debuff
        if (debuffController.activeDebuffs.ContainsKey("中毒1") ||
            debuffController.activeDebuffs.ContainsKey("中毒2") ||
            debuffController.activeDebuffs.ContainsKey("中毒3"))
        {

            poisonTimer -= Time.deltaTime;

            if (poisonTimer <= 0)
            {
                poisonTimer = 1.0f; //重置计时器为1秒

                float damagePercent = 0;
                if (debuffController.activeDebuffs.ContainsKey("中毒1")) damagePercent = 0.02f;
                else if (debuffController.activeDebuffs.ContainsKey("中毒2")) damagePercent = 0.05f;
                else if (debuffController.activeDebuffs.ContainsKey("中毒3")) damagePercent = 0.10f;

                currentHealth = Math.Max(0, currentHealth - maxHealth * damagePercent);

                //生命值<=0时处理死亡
                if (currentHealth <= 0)
                {
                    OnDeath();

                    aIopponent.OnChessDeath();
                    gamePlayController.OnChessDeath(this, null); // 中毒伤害没有明确的击杀者
                }
            }
        }

        //处理火焰debuff
        if (debuffController.activeDebuffs.ContainsKey("火焰"))
        {
            fireTimer -= Time.deltaTime;

            if (fireTimer <= 0)
            {
                fireTimer = 1.0f; //重置计时器为1秒

                OnGotHit(0, false, DamageType.Real, 50);
            }
        }

        //处理咒火debuff
        if (debuffController.activeDebuffs.ContainsKey("咒火"))
        {
            cursedFlameTimer -= Time.deltaTime;

            if (cursedFlameTimer <= 0)
            {
                cursedFlameTimer = 1.0f; //重置计时器为1秒

                OnGotHit(0, false, DamageType.Real, 100);
            }
        }

        //耐药debuff
        if (debuffController.activeDebuffs.ContainsKey("耐药"))
        {
            statsManager.ReturnBaseStat();
        }
    }

    //泰坦手套计时器  
    private float TitanGloveTime = 1.0f;
    //再生手环计时器  
    private float BandOfRegenerationTimer = 1.0f;
    //冰龟壳触发器
    private bool FrozenTurtleShellTrigger = true;
    //冰冻护盾计时器  
    private float FrozenShieldTimer = 3.0f;
    //创造之手计时器  
    private float HandOfCreation = 1.0f;
    //英雄护盾计时器
    private float HeroShieldTimer = 1.0f;
    //孢子囊计时器
    private float SporeSacTimer = 3.0f;
    //闪亮石计时器
    private float ShinyStoneTimer = 3.0f;
    //星星面纱触发器
    public bool StarVeilTrigger = true;

    /// <summary>
    /// 处理一些装备效果
    /// </summary>
    public void SomeEquipmentEffect()
    {
        //在存活且处于战斗状态时生效
        if (!isDead && isInCombat)
        {
            //泰坦手套每秒提供3%攻速
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "泰坦手套"))
            {
                TitanGloveTime -= Time.deltaTime;

                if (TitanGloveTime <= 0)
                {
                    TitanGloveTime = 1.0f; //重置计时器为1秒

                    statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.03f, 60));
                }
            }

            //再生手环每秒回复2%生命值
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "再生手环"))
            {
                BandOfRegenerationTimer -= Time.deltaTime;

                if (BandOfRegenerationTimer <= 0)
                {
                    BandOfRegenerationTimer = 1f; //重置计时器

                    currentHealth = Math.Min(maxHealth, currentHealth + maxHealth * 0.02f * RecoverAdjust());
                }
            }

            //冰龟壳提供护盾和减伤
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "冰龟壳"))
            {
                if (FrozenTurtleShellTrigger && currentHealth / Mathf.Max(maxHealth, Mathf.Epsilon) <= 0.5f)
                {
                    FrozenTurtleShellTrigger = false;

                    ChessShield.AddShield("冰龟壳", maxHealth * 0.25f, 60);

                    statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.25f, 10));
                }
            }

            //冰冻护盾提供护盾
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "冰冻护盾"))
            {
                FrozenShieldTimer -= Time.deltaTime;

                if (FrozenShieldTimer <= 0)
                {
                    FrozenShieldTimer = 3f; //重置计时器

                    List<ChessController> OwnControllers = gamePlayController.
                        GetAllChesssOnOwn().
                        Where(n => n.isDead == false).
                        OrderBy(n => n.currentHealth).
                        ToList();

                    if (OwnControllers.Count >= 2)
                    {
                        OwnControllers[0].ChessShield.AddShield("冰冻护盾", 200, 2);
                        OwnControllers[1].ChessShield.AddShield("冰冻护盾", 200, 2);
                    }
                    else if (OwnControllers.Count == 1)
                    {
                        OwnControllers[0].ChessShield.AddShield("冰冻护盾", 200, 2);
                    }
                }
            }

            //创造之手每秒提供3%攻速
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "创造之手"))
            {
                HandOfCreation -= Time.deltaTime;

                if (HandOfCreation <= 0)
                {
                    HandOfCreation = 1.0f; //重置计时器为1秒

                    statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.02f, 60));
                    statsManager.AddModifier(StatType.Damage, new AdditiveModifier(2f, 60));
                    statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(2f, 60));
                    statsManager.AddModifier(StatType.Defense, new AdditiveModifier(2f, 60));
                    statsManager.AddModifier(StatType.Health, new AdditiveModifier(20f, 60));
                    manaSystem.AddMana(2);
                }
            }

            //英雄护盾每秒回复3%生命值
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "英雄护盾"))
            {
                HeroShieldTimer -= Time.deltaTime;

                if (HeroShieldTimer <= 0)
                {
                    HeroShieldTimer = 1f; //重置计时器

                    currentHealth = Math.Min(maxHealth, currentHealth + maxHealth * 0.03f * RecoverAdjust());
                }
            }

            //孢子囊每3秒造成魔法伤害
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "孢子囊"))
            {
                SporeSacTimer -= Time.deltaTime;

                if (SporeSacTimer <= 0)
                {
                    SporeSacTimer = 3f; //重置计时器

                    //1.范围检测：获取以当前棋子为中心、附近范围内的所有Chess碰撞体
                    Collider[] hitColliders = Physics.OverlapSphere(transform.position, 6f, 1 << LayerMask.NameToLayer("Chess"));

                    //2.筛选有效敌人：敌方、存活、非自身
                    List<ChessController> validEnemies = new List<ChessController>();
                    foreach (var collider in hitColliders)
                    {
                        //获取碰撞体对应的ChessController
                        ChessController enemyChamp = collider.GetComponent<ChessController>();

                        //筛选条件：非空、非自身、敌方阵营、存活、可选中
                        if (enemyChamp != null && enemyChamp != this && enemyChamp.teamID != this.teamID && !enemyChamp.isDead && !enemyChamp.isInvulnerable)
                        {
                            validEnemies.Add(enemyChamp);
                        }
                    }

                    //3.敌人排序：按距离由近到远（优先攻击最近的敌人，符合"附近"逻辑）
                    validEnemies.Sort((a, b) =>
                        Vector3.Distance(transform.position, a.transform.position)
                        .CompareTo(Vector3.Distance(transform.position, b.transform.position))
                    );

                    //4.施加伤害：取前3名敌人（不足3名则取全部）
                    int targetsToAttack = Mathf.Min(validEnemies.Count, 3);
                    for (int i = 0; i < targetsToAttack; i++)
                    {
                        ChessController targetEnemy = validEnemies[i];
                        if (targetEnemy != null && !targetEnemy.isDead && !targetEnemy.isInvulnerable)
                        {
                            //调用敌方OnGotHit：300魔法伤害，非暴击，伤害来源为当前棋子
                            targetEnemy.OnGotHit(300, false, DamageType.Magical, 0, this);
                        }
                    }
                }
            }

            //闪亮石每秒回复4%生命值
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "闪亮石"))
            {
                ShinyStoneTimer -= Time.deltaTime;

                //检查是否移动：比较当前位置与上一帧位置
                bool isMoving = Vector3.Distance(transform.position, lastPosition) > 0.01f;
                //更新上一帧位置
                lastPosition = transform.position;

                if (ShinyStoneTimer <= 0)
                {
                    ShinyStoneTimer = 1f; //重置计时器

                    //计算回复比例：移动时4%，静止时8%
                    float recoveryPercent = isMoving ? 0.04f : 0.08f;
                    //计算实际回复量，受回复调整影响
                    float recoveryAmount = maxHealth * recoveryPercent * RecoverAdjust();

                    //应用回复，不超过最大生命值
                    currentHealth = Math.Min(maxHealth, currentHealth + recoveryAmount);
                }
            }

            //星星面纱获得3秒不可选中
            if (equipmentManager.equippedItems.Exists(n => n.uiname == "星星面纱"))
            {
                if (StarVeilTrigger && currentHealth / Mathf.Max(maxHealth, Mathf.Epsilon) <= 0.4f)
                {
                    StarVeilTrigger = false;

                    //开启3秒不可选中状态
                    GetInvulnerable(3f);

                    //清除所有负面效果
                    ClearNegativeStates();

                    ChessShield.AddShield("星星面纱", 500f, 13f);
                }
            }
        }
    }

    #endregion

    #region 击杀统计
    /// <summary>
    /// 当当前棋子被杀死时触发，统计参与击杀和完成击杀
    /// </summary>
    private void OnKilled()
    {
        //1.统计参与击杀（所有对当前棋子造成过伤害的敌方单位）
        foreach (var source in damageSources.Keys)
        {
            // 仅对敌方单位统计（避免统计友方误伤）
            if (source.teamID != this.teamID)
            {
                source.RecordAssistKill();
            }
        }

        //2.统计完成击杀（最后一击的敌方单位）
        if (lastDamageSource != null && lastDamageSource.teamID != this.teamID)
        {
            lastDamageSource.RecordFinalKill();
        }

        //3.清空伤害来源（避免重复统计）
        damageSources.Clear();
        lastDamageSource = null;
    }

    /// <summary>
    /// 记录参与击杀（接口：供外部调用）
    /// </summary>
    public void RecordAssistKill()
    {
        assistKills++;

        OnAssistKillTriggered();
    }

    /// <summary>
    /// 记录完成击杀（接口：供外部调用）
    /// </summary>
    public void RecordFinalKill()
    {
        finalKills++;

        OnFinalKillTriggered();
    }

    /// <summary>
    /// 参与击杀时触发
    /// </summary>
    private void OnAssistKillTriggered()
    {
        //装备效果

        //贪婪戒指装备效果
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "贪婪戒指"))
        {
            if (GamePlayController.HasPercentChance(30))
            {
                gamePlayController.currentGold += 1;
            }
        }
    }

    /// <summary>
    /// 完成击杀时触发
    /// </summary>
    private void OnFinalKillTriggered()
    {
        //手机装备效果
        if (equipmentManager.equippedItems.Exists(n => n.uiname == "手机"))
        {
            manaSystem.AddMana(30);

            ChessShield.AddShield("手机", 300, 5);

            //添加新的属性修饰器
            statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.35f, 5, 0, "手机装备效果"), ModifierSourceBehavior.Overwrite);
            statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(0.5f, 5, 0, "手机装备效果"), ModifierSourceBehavior.Overwrite);
            statsManager.AddModifier(StatType.StealHP, new AdditiveModifier(0.4f, 5, 0, "手机装备效果"), ModifierSourceBehavior.Overwrite);
        }
    }

    #endregion

    /// <summary>
    /// 根据当前锁定者数量更新属性加成
    /// </summary>
    public void UpdateLockChessStats()
    {
        //计算当前锁定者数量（仅统计敌方单位）
        int enemyCount = targetingEnemies.Count(enemy => enemy != null && enemy.teamID != this.teamID && !enemy.isDead);

        //如果装备了“被锁定加成”的装备，应用新加成

        //月亮贝壳装备效果
        if (equipmentManager.equippedItems.Exists(item => item.uiname == "月亮贝壳"))
        {
            //每被1名敌人锁定：+10防御，+5攻击，+5法强
            float defense = enemyCount * 10;
            float damage = enemyCount * 5;
            float spellPower = enemyCount * 5;

            //添加新的属性修饰器
            statsManager.AddModifier(StatType.Defense, new AdditiveModifier(defense, 60, 0, lockChessModifierSource), ModifierSourceBehavior.Overwrite);
            statsManager.AddModifier(StatType.Damage, new AdditiveModifier(damage, 60, 0, lockChessModifierSource), ModifierSourceBehavior.Overwrite);
            statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(spellPower, 60, 0, lockChessModifierSource), ModifierSourceBehavior.Overwrite);
        }
    }
}

