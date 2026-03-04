using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum GameStage { Preparation, Combat, Loss};

/// <summary>
/// 控制绝大多数游戏逻辑和玩家交互
/// </summary>
public class GamePlayController : MonoBehaviour
{
    public Map map;
    public InputController inputController;
    public GameData gameData;
    public UIController uIController;
    public AIopponent aIopponent;
    public ChessShop ChessShop;
    public ChessDetailUI ChessDetailUI;
    public BonusTooltipUI bonusTooltipUI_right;
    public ChessBonusEffect ChessBonusEffect;
    public DebuffUI debuffUI;
    public DataRecording dataRecording;

    [HideInInspector]
    public GameObject[] ownChessInventoryArray;
    [HideInInspector]
    public GameObject[] oponentChessInventoryArray;
    [HideInInspector]
    public GameObject[,] gridChesssArray;

    public GameStage currentGameStage;
    private float timer = 0;

    [HideInInspector]
    public float battleTime = 0;

    ///准备时间
    public int PreparationStageDuration = 16;
    ///最久战斗持续时间
    public int CombatStageDuration = 60;
    ///每回合基本金币
    public int baseGoldIncome = 5;

    [HideInInspector]
    public int currentChessLimit = 3;
    [HideInInspector]
    public int currentChessCount = 0;

    public int currentGold = 0;
    [HideInInspector]
    public int currentHP = 100;
    [HideInInspector]
    public int battleStartHP = 100;
    [HideInInspector]
    public int timerDisplay = 0;

    /// <summary>
    /// 记录战斗场次
    /// </summary>
    [HideInInspector]
    public int battleCount = 0;

    [HideInInspector]
    public Dictionary<ChessType, int> ChessTypeCount;

    [HideInInspector]
    public List<ChessBonus> activeBonusList;

    /// 在第一个帧更新之前会调用 Start 
    void Start()
    {
        //设置游戏初始阶段
        currentGameStage = GameStage.Preparation;

        //初始化数据记录
        dataRecording = new DataRecording();

        //初始化数组
        ownChessInventoryArray = new GameObject[Map.inventorySize];
        oponentChessInventoryArray = new GameObject[Map.inventorySize];
        gridChesssArray = new GameObject[Map.hexMapSizeX, Map.hexMapSizeZ / 2];

        //初始化羁绊计数和激活列表，确保创建独立实例
        ChessTypeCount = new Dictionary<ChessType, int>();
        activeBonusList = new List<ChessBonus>();

        uIController.UpdateUI();
    }

    /// 每帧调用一次更新函数
    void Update()
    {
        //管理游戏阶段
        if (currentGameStage == GameStage.Preparation)
        {
            timer += Time.deltaTime;

            timerDisplay = (int)(PreparationStageDuration - timer);

            uIController.UpdateTimerText();

            if (timer > PreparationStageDuration)
            {
                timer = 0;

                OnGameStageComplete();
            }
        }
        else if (currentGameStage == GameStage.Combat)
        {
            timer += Time.deltaTime;

            timerDisplay = (int)timer;

            battleTime = timer;

            uIController.UpdateTimerText();

            //羁绊效果（开战后）
            //我方
            foreach (var item in ChessTypeCount)
            {
                ChessBonusEffect.ApplyBonusEffect_Battle(item.Key, 0);
            }
            //敌方
            foreach (var item in aIopponent.ChessTypeCount_Enemy)
            {
                ChessBonusEffect.ApplyBonusEffect_Battle(item.Key, 1);
            }

            if (timer > CombatStageDuration)
            {
                timer = 0;

                battleTime = 0;

                OnGameStageComplete();
            }
        }
    }

    /// <summary>
    /// 购买商店的棋子
    /// </summary>
    public bool BuyChessFromShop(Chess Chess)
    {
        //没有足够的金币
        if (currentGold < Chess.cost)
            return false;

        bool TryGet = TryGetNewChess(Chess);

        //添加新棋子失败
        if (!TryGet)
            return false;

        int oldGold = currentGold;
        //减去金币
        currentGold -= Chess.cost;

        //发布金币变化事件
        if (GameEventBus.Instance != null)
        {
            GameEventBus.Instance.Publish(new GoldChangedEvent(oldGold, currentGold));  // 发布金币变化事件
            GameEventBus.Instance.Publish(new ChessPurchasedEvent(Chess, Chess.cost));  // 发布棋子购买事件
        }

        //更新金币数
        uIController.UpdateUI();  // TODO: 重新实现UI更新事件

        //成功购买
        return true;
    }


    /// <summary>
    /// 棋子升星
    /// </summary>
    /// <param name="Chess"></param>
    private void TryUpgradeChess(Chess Chess)
    {
        //检查升星棋子
        List<ChessController> ChessList_lvl_1 = new List<ChessController>();
        List<ChessController> ChessList_lvl_2 = new List<ChessController>();

        //是否升星成功
        bool isUpgrade = false;

        //在备战席上搜索
        for (int i = 0; i < ownChessInventoryArray.Length; i++)
        {
            //有一个棋子
            if (ownChessInventoryArray[i] != null)
            {
                //获取棋子种类
                ChessController ChessController = ownChessInventoryArray[i].GetComponent<ChessController>();

                //检测我们是否拥有同类棋子
                if (ChessController.Chess == Chess)
                {
                    if (ChessController.level == 1)
                        ChessList_lvl_1.Add(ChessController);
                    else if (ChessController.level == 2)
                        ChessList_lvl_2.Add(ChessController);
                }
            }

        }

        //在战斗场地上搜索
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                //有一个棋子
                if (gridChesssArray[x, z] != null)
                {
                    //获取棋子种类
                    ChessController ChessController = gridChesssArray[x, z].GetComponent<ChessController>();

                    //检测我们是否拥有同类棋子
                    if (ChessController.Chess == Chess)
                    {
                        if (ChessController.level == 1)
                            ChessList_lvl_1.Add(ChessController);
                        else if (ChessController.level == 2)
                            ChessList_lvl_2.Add(ChessController);
                    }
                }

            }
        }

        //如果我们拥有3个相同的一星棋子则升星并删除用于合成的棋子
        if (ChessList_lvl_1.Count > 2)
        {
            //升级棋子
            ChessList_lvl_1[2].UpgradeLevel();

            //从数组中删除
            RemoveChessFromArray(ChessList_lvl_1[0].gridType, ChessList_lvl_1[0].gridPositionX, ChessList_lvl_1[0].gridPositionZ);
            RemoveChessFromArray(ChessList_lvl_1[1].gridType, ChessList_lvl_1[1].gridPositionX, ChessList_lvl_1[1].gridPositionZ);

            //销毁剩余两个棋子
            Destroy(ChessList_lvl_1[0].gameObject);
            Destroy(ChessList_lvl_1[1].gameObject);

            //二星升三星
            if (ChessList_lvl_2.Count > 2)
            {
                //升级棋子
                ChessList_lvl_1[2].UpgradeLevel();

                //从数组中删除
                RemoveChessFromArray(ChessList_lvl_2[0].gridType, ChessList_lvl_2[0].gridPositionX, ChessList_lvl_2[0].gridPositionZ);
                RemoveChessFromArray(ChessList_lvl_2[1].gridType, ChessList_lvl_2[1].gridPositionX, ChessList_lvl_2[1].gridPositionZ);

                //销毁剩余两个棋子
                Destroy(ChessList_lvl_2[0].gameObject);
                Destroy(ChessList_lvl_2[1].gameObject);
            }

            isUpgrade = true;
        }

        if (isUpgrade)
        {
            //更新棋子数组
            currentChessCount = GetChessCountOnHexGrid();

            //更新羁绊
            CalculateBonuses();
            ApplyBonusesToChesss();
        }
    }

    private GameObject draggedChess = null;            // 拖拽的棋子
    private TriggerInfo dragStartTrigger = null;       // 拖拽开始的触发器信息

    /// <summary>
    /// 开始拖拽棋子
    /// </summary>
    public void StartDrag()
    {
        if (currentGameStage != GameStage.Preparation)
            return;

        //获取触发器信息
        TriggerInfo triggerinfo = inputController.triggerInfo;
        //如果鼠标点到触发器
        if (triggerinfo != null)
        {
            dragStartTrigger = triggerinfo;

            GameObject ChessGO = GetChessFromTriggerInfo(triggerinfo);

            if (ChessGO != null)
            {
                //显示格子
                map.ShowIndicators();

                draggedChess = ChessGO;

                //isDragging = true;

                ChessGO.GetComponent<ChessController>().IsDragged = true;
                //Debug.Log("STARTDRAG");
            }

        }
    }

    /// <summary>
    /// 停止拖拽棋子
    /// </summary>
    public void StopDrag()
    {
        //隐藏格子
        map.HideIndicators();

        int ChesssOnField = GetChessCountOnHexGrid();


        if (draggedChess != null)
        {
            //设置拖拽状态
            draggedChess.GetComponent<ChessController>().IsDragged = false;

            //获取触发器信息
            TriggerInfo triggerinfo = inputController.triggerInfo;

            //如果鼠标点到触发器
            if (triggerinfo != null)
            {
                //通过鼠标光标获取当前棋子
                GameObject currentTriggerChess = GetChessFromTriggerInfo(triggerinfo);

                //路径上有另外一个棋子
                if (currentTriggerChess != null)
                {
                    //交换棋子
                    StoreChessInArray(dragStartTrigger.gridType, dragStartTrigger.gridX, dragStartTrigger.gridZ, currentTriggerChess);
                    StoreChessInArray(triggerinfo.gridType, triggerinfo.gridX, triggerinfo.gridZ, draggedChess);
                }
                else
                {
                    //加入战斗场地
                    if (triggerinfo.gridType == Map.GRIDTYPE_HEXA_MAP)
                    {
                        //如果有额外人口才可上场
                        if (ChesssOnField < currentChessLimit || dragStartTrigger.gridType == Map.GRIDTYPE_HEXA_MAP)
                        {
                            RemoveChessFromArray(dragStartTrigger.gridType, dragStartTrigger.gridX, dragStartTrigger.gridZ);

                            StoreChessInArray(triggerinfo.gridType, triggerinfo.gridX, triggerinfo.gridZ, draggedChess);

                            if (dragStartTrigger.gridType != Map.GRIDTYPE_HEXA_MAP)
                                ChesssOnField++;
                        }
                    }
                    //拖拽地点在备战席上
                    else if (triggerinfo.gridType == Map.GRIDTYPE_OWN_INVENTORY)
                    {
                        RemoveChessFromArray(dragStartTrigger.gridType, dragStartTrigger.gridX, dragStartTrigger.gridZ);

                        StoreChessInArray(triggerinfo.gridType, triggerinfo.gridX, triggerinfo.gridZ, draggedChess);

                        if (dragStartTrigger.gridType == Map.GRIDTYPE_HEXA_MAP)
                            ChesssOnField--;
                    }
                }
            }

            //刷新备战席
            ResetStatsOnInventory();

            //更新羁绊
            CalculateBonuses();
            ApplyBonusesToChesss();

            //更新棋子数
            currentChessCount = GetChessCountOnHexGrid();

            //更新UI
            uIController.UpdateUI();

            //结束拖拽动作
            draggedChess = null;
        }
    }


    /// <summary>
    /// 从触发器信息获取棋子游戏对象
    /// </summary>
    /// <param name="triggerinfo"></param>
    /// <returns></returns>
    private GameObject GetChessFromTriggerInfo(TriggerInfo triggerinfo)
    {
        GameObject ChessGO = null;

        if (triggerinfo.gridType == Map.GRIDTYPE_OWN_INVENTORY)
        {
            ChessGO = ownChessInventoryArray[triggerinfo.gridX];
        }
        else if (triggerinfo.gridType == Map.GRIDTYPE_OPONENT_INVENTORY)
        {
            ChessGO = oponentChessInventoryArray[triggerinfo.gridX];
        }
        else if (triggerinfo.gridType == Map.GRIDTYPE_HEXA_MAP)
        {
            ChessGO = gridChesssArray[triggerinfo.gridX, triggerinfo.gridZ];
        }

        return ChessGO;
    }

    /// <summary>
    /// 将棋子游戏对象存储在数组中
    /// </summary>
    /// <param name="triggerinfo"></param>
    /// <param name="Chess"></param>
    private void StoreChessInArray(int gridType, int gridX, int gridZ, GameObject Chess)
    {
        //将当前触发器分配给棋子
        ChessController ChessController = Chess.GetComponent<ChessController>();
        ChessController.SetGridPosition(gridType, gridX, gridZ);

        if (gridType == Map.GRIDTYPE_OWN_INVENTORY)
        {
            ownChessInventoryArray[gridX] = Chess;
        }
        else if (gridType == Map.GRIDTYPE_HEXA_MAP)
        {
            gridChesssArray[gridX, gridZ] = Chess;
        }
    }

    /// <summary>
    /// 将棋子游戏对象从数组中移除
    /// </summary>
    /// <param name="triggerinfo"></param>
    private void RemoveChessFromArray(int type, int gridX, int gridZ)
    {
        if (type == Map.GRIDTYPE_OWN_INVENTORY)
        {
            ownChessInventoryArray[gridX] = null;
        }
        else if (type == Map.GRIDTYPE_HEXA_MAP)
        {
            gridChesssArray[gridX, gridZ] = null;
        }
    }

    /// <summary>
    /// 获取我方战场上所有棋子数
    /// </summary>
    /// <returns></returns>
    private int GetChessCountOnHexGrid()
    {
        int count = 0;
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// 计算我们拥有的羁绊数
    /// </summary>
    private void CalculateBonuses()
    {
        //清空
        ChessTypeCount.Clear();
        activeBonusList.Clear();

        //使用HashSet确保每个棋子类型只计算一次
        HashSet<Chess> uniqueChesss = new HashSet<Chess>();

        //遍历战场上的所有棋子
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    //获取棋子控制器
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();
                    Chess c = controller.Chess;

                    //跳过重复的棋子（相同棋子只计算一次）
                    if (uniqueChesss.Contains(c)) continue;
                    uniqueChesss.Add(c);

                    //记录该棋子对羁绊的贡献
                    if (c.type1 != null)
                    {
                        if (ChessTypeCount.ContainsKey(c.type1))
                        {
                            int cCount = 0;
                            ChessTypeCount.TryGetValue(c.type1, out cCount);

                            cCount++;

                            ChessTypeCount[c.type1] = cCount;
                        }
                        else
                        {
                            ChessTypeCount.Add(c.type1, 1);
                        }
                    }
                    if (c.type2 != null)
                    {
                        if (ChessTypeCount.ContainsKey(c.type2))
                        {
                            int cCount = 0;
                            ChessTypeCount.TryGetValue(c.type2, out cCount);

                            cCount++;

                            ChessTypeCount[c.type2] = cCount;
                        }
                        else
                        {
                            ChessTypeCount.Add(c.type2, 1);
                        }
                    }

                    if (c.type3 != null)
                    {
                        if (ChessTypeCount.ContainsKey(c.type3))
                        {
                            int cCount = 0;
                            ChessTypeCount.TryGetValue(c.type3, out cCount);

                            cCount++;

                            ChessTypeCount[c.type3] = cCount;
                        }
                        else
                        {
                            ChessTypeCount.Add(c.type3, 1);
                        }
                    }
                }
            }
        }

        foreach (var kvp in ChessTypeCount)
        {
            ChessType type = kvp.Key;
            int uniqueChessCount = kvp.Value;
            ChessBonus bonus = type.ChessBonus;

            //羁绊激活
            if (uniqueChessCount >= bonus.ChessEnable[0])
            {
                activeBonusList.Add(bonus);
            }
        }
    }

    /// <summary>
    /// 重置所有棋子的统计数据和位置
    /// </summary>
    private void ResetChesss()
    {
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController ChessController = gridChesssArray[x, z].GetComponent<ChessController>();

                    //重置
                    ChessController.Reset();
                }
            }
        }
    }

    /// <summary>
    /// 一个游戏阶段结束时调用
    /// </summary>
    private void OnGameStageComplete()
    {
        //告诉 ai 游戏阶段结束
        aIopponent.OnGameStageComplate(currentGameStage);

        //准备阶段结束
        if (currentGameStage == GameStage.Preparation)
        {
            //记录战斗开始前的血量
            battleStartHP = currentHP;

            //发布准备阶段结束事件
            if (GameEventBus.Instance != null)
            {
                GameEventBus.Instance.Publish(new PreparationPhaseEndEvent());
            }

            //下一个阶段（战斗）
            GameStage oldStage = currentGameStage;
            currentGameStage = GameStage.Combat;
            
            //发布阶段变化事件
            if (GameEventBus.Instance != null)
            {
                GameEventBus.Instance.Publish(new GameStageChangedEvent(oldStage, currentGameStage));
                GameEventBus.Instance.Publish(new BattleStartEvent());
            }

            //关闭格子显示
            map.HideIndicators();

            //重置战斗计时器为0
            timer = 0;

            //更新UI显示战斗计时器
            uIController.SetTimerTextActive(true);

            Transform text = uIController.placementText.transform.Find("StageText");
            text.GetComponent<Text>().text = "战斗阶段";

            if (draggedChess != null)
            {
                //停止拖拽
                draggedChess.GetComponent<ChessController>().IsDragged = false;
                draggedChess = null;
            }           

            //备战席状态
            for (int i = 0; i < ownChessInventoryArray.Length; i++)
            {
                if (ownChessInventoryArray[i] != null)
                {
                    ChessController ChessController = ownChessInventoryArray[i].GetComponent<ChessController>();

                    //开始战斗
                    ChessController.OnCombatStart();
                    
                    //发布棋子战斗开始事件
                    if (GameEventBus.Instance != null)
                    {
                        GameEventBus.Instance.Publish(new ChessCombatStartEvent(ChessController));
                    }
                }
            }

            //战场状态
            for (int x = 0; x < Map.hexMapSizeX; x++)
            {
                for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                {
                    if (gridChesssArray[x, z] != null)
                    {
                        ChessController ChessController = gridChesssArray[x, z].GetComponent<ChessController>();

                        //开始战斗
                        ChessController.OnCombatStart();
                        
                        //发布棋子战斗开始事件
                        if (GameEventBus.Instance != null)
                        {
                            GameEventBus.Instance.Publish(new ChessCombatStartEvent(ChessController));
                        }
                    }

                }
            }

            //检查是否空城
            if (IsAllChessDead())
                EndRound();
        }

        //战斗阶段结束
        else if (currentGameStage == GameStage.Combat)
        {
            //判断胜负：战斗结束后的血量不低于战斗开始前的血量（即没有掉血）则为胜利
            dataRecording.isWin  = (currentHP >= battleStartHP);
            
            int playerDamage = battleStartHP - currentHP;
            if (playerDamage < 0) playerDamage = 0;

            if (dataRecording.isWin)
            {
                dataRecording.winRound++;
                dataRecording.winningStreak++;
                dataRecording.loseStreak = 0;
            }
            else 
            {
                dataRecording.loseRound++;
                dataRecording.loseStreak++;
                dataRecording.winningStreak = 0;
            }
            
            //发布战斗结束事件
            if (GameEventBus.Instance != null)
            {
                GameEventBus.Instance.Publish(new BattleEndEvent(dataRecording.isWin, playerDamage, 0));
            }

            //获取当前派对羁绊的等级
            int partyLevel = GetBonusLevel(ChessBonusType.party);

            //更新派对值
            ChessBonusEffect.UpdatePartyAfterBattle(dataRecording.isWin, partyLevel);

            //增加战斗场次计数
            battleCount++;

            //通知所有棋子战斗结束
            NotifyChesssCombatEnd();

            //如果有棋子详情页则关闭
            if (ChessDetailUI != null)
            {
                ChessDetailUI.CloseDetailPanel();
                bonusTooltipUI_right.HideTooltip();
                debuffUI.HidePanel();
            }

            //下一阶段（准备阶段）
            GameStage oldStage = currentGameStage;
            currentGameStage = GameStage.Preparation;
            
            //发布阶段变化事件
            if (GameEventBus.Instance != null)
            {
                GameEventBus.Instance.Publish(new GameStageChangedEvent(oldStage, currentGameStage));
                battleCount++;
                GameEventBus.Instance.Publish(new RoundStartEvent(battleCount));
                GameEventBus.Instance.Publish(new PreparationPhaseStartEvent(battleCount));
            }

            //重置准备计时器
            timer = 0;

            //显示时间
            uIController.SetTimerTextActive(true);

            Transform text = uIController.placementText.transform.Find("StageText");
            text.GetComponent<Text>().text = "准备阶段";

            //重置棋子
            ResetChesss();

            //重置羁绊效果（作用于开战后）
            ChessBonusEffect.ResetBonusEffect_Battle();

            //遍历所有棋子信息
            for (int i = 0; i < gameData.ChesssArray.Length; i++)
            {
                //尝试更新棋子
                TryUpgradeChess(gameData.ChesssArray[i]);
            }

            //获得金币
            int oldGold = currentGold;
            currentGold += CalculateIncome();
            
            //发布金币变化事件
            if (GameEventBus.Instance != null)
            {
                GameEventBus.Instance.Publish(new GoldChangedEvent(oldGold, currentGold));
            }

            //更新UI
            uIController.UpdateUI();

            //刷新商店
            ChessShop.RefreshShop(true);

            //玩家血量是否为0
            if (currentHP <= 0)
            {
                currentGameStage = GameStage.Loss;
                
                //发布游戏结束事件
                if (GameEventBus.Instance != null)
                {
                    GameEventBus.Instance.Publish(new GameOverEvent());
                }
                
                uIController.ShowLossScreen();

            }

        }
    }

    /// <summary>
    /// 通知所有棋子战斗结束
    /// </summary>
    private void NotifyChesssCombatEnd()
    {
        //战场上的棋子
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();
                    controller.OnCombatEnd();
                }
            }
        }
    }

    /// <summary>
    /// 获取金币
    /// </summary>
    /// <returns></returns>
    private int CalculateIncome()
    {
        int income = 0;

        //利息
        int bank = (int)(currentGold / 10);


        income += baseGoldIncome;
        income += bank;

        return income;
    }

    /// <summary>
    /// 将人口数增加 1
    /// </summary>
    public void BuyLevel()
    {
        //没有足够的金币
        if (currentGold < 4)
            return;

        if (currentChessLimit <= 10) //最大10级
        {
            //人口加一
            currentChessLimit++;

            //花费4金币
            currentGold -= 4;

            //更新UI
            uIController.UpdateUI();

        }

    }

    /// <summary>
    /// 输掉战斗
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage)
    {
        int oldHP = currentHP;
        currentHP -= damage;
        
        //发布玩家受到伤害事件
        if (GameEventBus.Instance != null)
        {
            GameEventBus.Instance.Publish(new PlayerTakeDamageEvent(damage, currentHP, 100));
            GameEventBus.Instance.Publish(new PlayerHPChangedEvent(oldHP, currentHP, 100));
        }

        uIController.UpdateUI();
    }

    /// <summary>
    ///输掉游戏
    /// </summary>
    public void RestartGame()
    {
        //移除棋子
        for (int i = 0; i < ownChessInventoryArray.Length; i++)
        {
            if (ownChessInventoryArray[i] != null)
            {
                ChessController ChessController = ownChessInventoryArray[i].GetComponent<ChessController>();

                Destroy(ChessController.gameObject);
                ownChessInventoryArray[i] = null;
            }

        }

        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController ChessController = gridChesssArray[x, z].GetComponent<ChessController>();

                    Destroy(ChessController.gameObject);
                    gridChesssArray[x, z] = null;
                }

            }
        }

        //重置
        currentHP = 100;
        currentGold = 5;
        currentGameStage = GameStage.Preparation;
        currentChessLimit = 3;
        currentChessCount = GetChessCountOnHexGrid();

        //重置战斗记录
        dataRecording = new DataRecording();

        //重置战斗场数
        battleCount = 0;

        //重置派对值
        ChessBonusEffect.partyValue = 1;

        //重置所有棋子的战斗统计
        ResetAllChesssStatsCounters();

        uIController.UpdateUI();

        aIopponent.Restart();

        uIController.ShowGameScreen();

        //重置诅咒库
        ChessBonusEffect.SetDebuffBank();
    }

    /// <summary>
    /// 重置所有棋子的战斗统计
    /// </summary>
    private void ResetAllChesssStatsCounters()
    {
        //战场上的棋子
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();
                    controller.ResetStatsCounters();
                }
            }
        }

        //备战席上的棋子
        for (int i = 0; i < ownChessInventoryArray.Length; i++)
        {
            if (ownChessInventoryArray[i] != null)
            {
                ChessController controller = ownChessInventoryArray[i].GetComponent<ChessController>();
                controller.ResetStatsCounters();
            }
        }
    }

    /// <summary>
    /// 战斗回合直接结束
    /// </summary>
    public void EndRound()
    {
        timer = CombatStageDuration - 3; //直接减少57秒时间
    }


    /// <summary>
    /// 一个棋子死亡时调用
    /// </summary>
    public void OnChessDeath(ChessController Chess, ChessController killer = null)
    {
        //发布棋子死亡事件
        if (GameEventBus.Instance != null)
        {
            GameEventBus.Instance.Publish(new ChessDeathEvent(Chess, killer));
        }
        
        bool allDead = IsAllChessDead();

        if (allDead)
            EndRound();
    }


    /// <summary>
    /// 所有我方棋子死亡时调用
    /// </summary>
    /// <returns></returns>
    public bool IsAllChessDead()
    {
        int ChessCount = 0;
        int ChessDead = 0;

        //检查死亡数和总数
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController ChessController = gridChesssArray[x, z].GetComponent<ChessController>();

                    ChessCount++;

                    if (ChessController.isDead)
                        ChessDead++;

                }

            }
        }

        if (ChessDead == ChessCount)
            return true;

        return false;
    }

    /// <summary>
    /// 还原备战席棋子的相关数值
    /// </summary>
    private void ResetStatsOnInventory()
    {
        foreach (var item in ownChessInventoryArray)
        {
            if (item != null)
            {
                ChessController ChessController = item.GetComponent<ChessController>();

                if (ChessController != null)
                {
                    //还原基础数值
                    ChessController.ResetStats();

                    //卸下不占空间的装备
                    EquipmentManager.equipmentList.AddRange(ChessController.equipmentManager.Space_savingEquipments);
                    ChessController.equipmentManager.Space_savingEquipments.Clear();
                }
            }
        }
    }

    #region 为羁绊效果服务
    /// <summary>
    /// 获取当前羁绊等级
    /// </summary>
    private int GetBonusLevel(ChessBonusType ChessBonusType)
    {
        int Level = 0;
        foreach (var kvp in ChessTypeCount)
        {
            if (kvp.Key.ChessBonus.ChessBonusType == ChessBonusType)
            {
                Level = kvp.Value;
                break;
            }
        }
        return Level;
    }

    /// <summary>
    /// 将激活的羁绊效果应用到所有棋子
    /// </summary>
    private void ApplyBonusesToChesss()
    {
        //清空所有棋子的当前羁绊效果
        ClearAllChessBonuses();

        //应用每个激活的羁绊
        foreach (var item in ChessTypeCount)
        {
            ChessBonusEffect.ApplyBonusEffect_Stat(item.Key, 0);
        }
    }

    /// <summary>
    /// 清除所有棋子的羁绊效果
    /// </summary>
    private void ClearAllChessBonuses()
    {
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();
                    controller.statsManager.ClearModifier();
                }
            }
        }
    }
    #endregion

    #region 功能函数
    /// <summary>
    /// 按照棋子名称获取战斗场上棋子的控制器
    /// </summary>
    public ChessController GetChessControllerByName(string ChessName)
    {
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();
                    if (controller.Chess.name == ChessName)
                    {
                        return controller;
                    }
                }
            }
        }
        return null;
    }

    /// <summary>
    /// 按照羁绊获取战斗场上所有属于这个羁绊的棋子控制器字典
    /// </summary>
    public List<ChessController> GetChesssByBonus(ChessBonusType targetType)
    {
        List<ChessController> result = new List<ChessController>();

        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();
                    if ((controller.Chess.type1 != null && controller.Chess.type1.ChessBonus.ChessBonusType == targetType) ||
                        (controller.Chess.type2 != null && controller.Chess.type2.ChessBonus.ChessBonusType == targetType) ||
                        (controller.Chess.type3 != null && controller.Chess.type3.ChessBonus.ChessBonusType == targetType))
                    {
                        result.Add(controller);
                    }
                }
            }
        }
        return result;
    }

    /// <summary>
    /// 按照棋子的职业获取战斗场上所有属于这个职业的棋子控制器字典
    /// </summary>
    public List<ChessController> GetChesssByCareer(Career career)
    {
        List<ChessController> result = new List<ChessController>();

        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();

                    if (controller.Chess.career == career)
                    {
                        result.Add(controller);
                    }
                }
            }
        }
        return result;
    }

    /// <summary>
    /// 获取战场上所有我方棋子
    /// </summary>
    /// <returns></returns>
    public List<ChessController> GetAllChesssOnOwn()
    {
        List<ChessController> result = new List<ChessController>();

        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();

                    result.Add(controller);
                }
            }
        }
        return result;
    }

    /// <summary>
    /// 获取战场上所有携带装备的我方棋子
    /// </summary>
    /// <returns></returns>
    public List<ChessController> GetAllChesssOnOwnWithEquipment()
    {
        List<ChessController> result = new List<ChessController>();

        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController controller = gridChesssArray[x, z].GetComponent<ChessController>();

                    if (controller != null && controller.equipmentManager.equippedItems.Count > 0)
                    {
                        result.Add(controller);
                    }
                }
            }
        }
        return result;
    }

    /// <summary>
    /// 获取战场上某一行的我方棋子
    /// </summary>
    /// <returns></returns>
    public List<ChessController> GetRowChesssOnOwn(int row)
    {
        List<ChessController> result = new List<ChessController>();

        //校验行索引有效性（避免数组越界）
        if (row < 0 || row >= Map.hexMapSizeZ / 2)
        {
            //若行索引超出范围，返回空列表（或可根据需求抛出异常）
            return result;
        }

        //遍历当前行的所有列（x轴），收集非空棋子
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            //检查当前格子是否有棋子
            if (gridChesssArray[x, row] != null)
            {
                //获取棋子控制器并添加到结果列表
                ChessController controller = gridChesssArray[x, row].GetComponent<ChessController>();
                if (controller != null)
                {
                    result.Add(controller);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 获取战场上所有棋子（包括敌方）
    /// </summary>
    /// <returns></returns>
    public List<ChessController> GetAllChesssOnAll()
    {
        List<ChessController> result = new List<ChessController>();

        //添加我方棋子
        var ownChesss = GetAllChesssOnOwn();

        foreach (var kvp in ownChesss)
        {
            result.Add(kvp);
        }

        //添加敌方棋子
        var enemyChesss = aIopponent.GetAllChesssOnOwn();

        foreach (var kvp in enemyChesss)
        {
            result.Add(kvp);
        }

        return result;
    }

    /// <summary>
    /// 获取第一个空备战席槽
    /// </summary>
    /// <returns></returns>
    public int GetEmptyIndexInInventoryArray()
    {
        //获取第一个空库存槽
        int emptyIndex = -1;
        for (int i = 0; i < ownChessInventoryArray.Length; i++)
        {
            if (ownChessInventoryArray[i] == null)
            {
                emptyIndex = i;
                break;
            }
        }
        return emptyIndex;
    }

    /// <summary>
    /// 按teamID获取战场上队伍棋子
    /// </summary>
    /// <param name="teamID"></param>
    /// <returns></returns>
    public List<ChessController> GetChesssByTeam(int teamID)
    {
        return teamID == 0 ? GetAllChesssOnOwn() : aIopponent.GetAllChesssOnOwn();
    }

    /// <summary>
    /// 移除所有子物体
    /// </summary>
    /// <param name="parent"></param>
    public static void RemoveAllChildren(GameObject parent)
    {
        Transform transform;
        for (int i = 0; i < parent.transform.childCount; i++)
        {
            transform = parent.transform.GetChild(i);
            GameObject.Destroy(transform.gameObject);
        }
    }

    /// <summary>
    /// 获取一个新棋子到备战席
    /// </summary>
    public bool TryGetNewChess(Chess Chess)
    {
        int emptyIndex = GetEmptyIndexInInventoryArray();

        //如果没有位置添加棋子，则返回
        if (emptyIndex == -1)
            return false;

        //实例化棋子预制件
        GameObject ChessPrefab = Instantiate(Chess.prefab);

        //获取 ChessController
        ChessController ChessController = ChessPrefab.GetComponent<ChessController>();

        //设置 ChessController
        ChessController.Init(Chess, ChessController.TEAMID_PLAYER);

        //设置图格位置
        ChessController.SetGridPosition(Map.GRIDTYPE_OWN_INVENTORY, emptyIndex, -1);

        //设置位置和旋转
        ChessController.SetWorldPosition();
        ChessController.SetWorldRotation();

        //将棋子存储到 inventory（备战席） 数组中
        StoreChessInArray(Map.GRIDTYPE_OWN_INVENTORY, map.ownTriggerArray[emptyIndex].gridX, -1, ChessPrefab);

        //只有在准备阶段才更新棋子状态
        if (currentGameStage == GameStage.Preparation)
            TryUpgradeChess(Chess); //更新棋子

        return true;
    }

    /// <summary>
    /// 概率器
    /// </summary>
    /// <param name="Chance"></param>
    /// <returns></returns>
    public static bool HasPercentChance(int Chance)
    {
        int randomValue = new System.Random().Next(0, 100);

        return randomValue < Chance;
    }
    #endregion

    #region 为debuff效果服务

    //全局维护带有水烛debuff的敌方棋子列表（按阵营区分）
    [HideInInspector]
    public List<ChessController> playerWaterCandleTargets = new List<ChessController>(); //玩家方的水烛目标（供AI锁定）
    [HideInInspector]
    public List<ChessController> aiWaterCandleTargets = new List<ChessController>();     //AI方的水烛目标（供玩家锁定）

    //向水烛列表添加目标
    public void AddWaterCandleTarget(ChessController target)
    {
        if (target.teamID == ChessController.TEAMID_PLAYER)
        {
            if (!playerWaterCandleTargets.Contains(target))
                playerWaterCandleTargets.Add(target);
        }
        else
        {
            if (!aiWaterCandleTargets.Contains(target))
                aiWaterCandleTargets.Add(target);
        }
    }

    //从水烛列表移除目标
    public void RemoveWaterCandleTarget(ChessController target)
    {
        if (target.teamID == ChessController.TEAMID_PLAYER)
            playerWaterCandleTargets.Remove(target);
        else
            aiWaterCandleTargets.Remove(target);
    }

    #endregion

    #region 为装备效果服务

    /// <summary>
    /// 按UI名移除所有装备
    /// </summary>
    /// <param name="uiname"></param>
    public void RemoveAllEquipmentByName(string uiname)
    {
        EquipmentManager.equipmentList.RemoveAll(n => n.uiname == uiname);
        EquipmentManager.AllEquipments.RemoveAll(n => n.uiname == uiname);

        foreach (var item in GetAllChesssOnOwn())
        {
            item.equipmentManager.Space_savingEquipments.RemoveAll(n => n.uiname == uiname);
        }
    }
    #endregion
}
