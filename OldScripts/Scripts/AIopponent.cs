using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 控制敌方棋子
/// </summary>
public class AIopponent : MonoBehaviour
{
    public ChessShop ChessShop;
    public Map map;
    public UIController uIController;
    public GamePlayController gamePlayController;
    public ChessBonusEffect ChessBonusEffect;

    public GameObject[,] gridChesssArray;

    [HideInInspector]
    public Dictionary<ChessType, int> ChessTypeCount_Enemy = new Dictionary<ChessType, int>();

    [HideInInspector]
    public List<ChessBonus> activeBonusList_Enemy = new List<ChessBonus>();

    ///玩家在输掉一轮比赛时受到的伤害
    public int ChessDamage = 2;

    /// <summary>
    /// 创建地图时调用
    /// </summary>
    public void OnMapReady()
    {
        gridChesssArray = new GameObject[Map.hexMapSizeX, Map.hexMapSizeZ / 2];

        AddRandomChess();
       // AddRandomChess();
    }

    /// <summary>
    /// 阶段完成时调用
    /// </summary>
    /// <param name="stage"></param>
    public void OnGameStageComplate(GameStage stage)
    {
        if (stage == GameStage.Preparation)
        {
            //开始战斗
            for (int x = 0; x < Map.hexMapSizeX; x++)
            {
                for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                {
                    if (gridChesssArray[x, z] != null)
                    {
                        ChessController ChessController = gridChesssArray[x, z].GetComponent<ChessController>();

                        ChessController.OnCombatStart();
                    }

                }
            }
        }

        if (stage == GameStage.Combat)
        {
            //玩家受到的总伤害
            int damage = 0;

            //迭代棋子
            for (int x = 0; x < Map.hexMapSizeX; x++)
            {
                for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
                {
                    if (gridChesssArray[x, z] != null)
                    {
                        ChessController ChessController = gridChesssArray[x, z].GetComponent<ChessController>();

                        if (ChessController.currentHealth > 0)
                            damage += ChessDamage;
                    }

                }
            }

            //玩家受到伤害
            gamePlayController.TakeDamage(damage);


            ResetChesss();


            AddRandomChess();
          //  AddRandomChess();
        }
    }

    /// <summary>
    /// 返回地图网格中的空位置
    /// </summary>
    /// <param name="emptyIndexX"></param>
    /// <param name="emptyIndexZ"></param>
    private void GetEmptySlot(out int emptyIndexX, out int emptyIndexZ)
    {
        emptyIndexX = -1;
        emptyIndexZ = -1;

        //获得第一个空战斗场地格
        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] == null)
                {
                    emptyIndexX = x;
                    emptyIndexZ = z;
                    break;
                }
            }    
        }
    }

    /// <summary>
    /// 创建新的随机棋子并将其添加到地图中
    /// </summary>
    public void AddRandomChess()
    {
        //获取一个空位
        int indexX;
        int indexZ;
        GetEmptySlot(out indexX, out indexZ);

        //如果没有空位，则不要添加棋子
        if (indexX == -1 || indexZ == -1)
            return;

        Chess Chess = ChessShop.GetRandomChessInfo();

        //实例化棋子预制件
        GameObject ChessPrefab = Instantiate(Chess.prefab);

        //将棋子添加到数组
        gridChesssArray[indexX, indexZ] = ChessPrefab;

        //获取棋子控制器
        ChessController ChessController = ChessPrefab.GetComponent<ChessController>();

        //初始化 ChessController
        ChessController.Init(Chess, ChessController.TEAMID_AI);

        //设置网格位置
        ChessController.SetGridPosition(Map.GRIDTYPE_HEXA_MAP, indexX, indexZ + 4);

        //设置位置和旋转
        ChessController.SetWorldPosition();
        ChessController.SetWorldRotation();

        //检查棋子升级
        List<ChessController> ChessList_lvl_1 = new List<ChessController>();
        List<ChessController> ChessList_lvl_2 = new List<ChessController>();

        for (int x = 0; x < Map.hexMapSizeX; x++)
        {
            for (int z = 0; z < Map.hexMapSizeZ / 2; z++)
            {
                if (gridChesssArray[x, z] != null)
                {
                    ChessController cc = gridChesssArray[x, z].GetComponent<ChessController>();

                    if (cc.Chess == Chess)
                    {
                        if (cc.level == 1)
                            ChessList_lvl_1.Add(cc);
                        else if (cc.level == 2)
                            ChessList_lvl_2.Add(cc);
                    }
                }

            }
        }

        //如果我们有3个相同棋子，则升级一个棋子并删除剩下两个
        if (ChessList_lvl_1.Count == 3)
        {
            ChessList_lvl_1[2].UpgradeLevel();

            Destroy(ChessList_lvl_1[0].gameObject);
            Destroy(ChessList_lvl_1[1].gameObject);

            if (ChessList_lvl_2.Count == 2)
            {
                ChessList_lvl_1[2].UpgradeLevel();

                Destroy(ChessList_lvl_2[0].gameObject);
                Destroy(ChessList_lvl_2[1].gameObject);
            }
        }

        //更新羁绊
        CalculateBonuses();
        ApplyBonusesToChesss();
    }

    /// <summary>
    /// 重置网格上所有拥有的棋子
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

                    ChessController.Reset();
                }
            }
        }
    }

    /// <summary>
    /// 在游戏结束并需要重启时调用
    /// </summary>
    public void Restart()
    {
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

        AddRandomChess();
        //AddRandomChess();
    }

    /// <summary>
    /// 当棋子生命值消失时调用
    /// </summary>
    public void OnChessDeath(ChessController Chess = null)
    {
        bool allDead = IsAllChessDead();

        if (allDead)
            gamePlayController.EndRound();
    }

    /// <summary>
    /// 检查所有棋子是否都已死亡
    /// </summary>
    /// <returns></returns>
    private bool IsAllChessDead()
    {
        int ChessCount = 0;
        int ChessDead = 0;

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
    /// 计算棋子羁绊
    /// </summary>
    public void CalculateBonuses()
    {
        //清空
        ChessTypeCount_Enemy.Clear();
        activeBonusList_Enemy.Clear();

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
                        if (ChessTypeCount_Enemy.ContainsKey(c.type1))
                        {
                            int cCount = 0;
                            ChessTypeCount_Enemy.TryGetValue(c.type1, out cCount);

                            cCount++;

                            ChessTypeCount_Enemy[c.type1] = cCount;
                        }
                        else
                        {
                            ChessTypeCount_Enemy.Add(c.type1, 1);
                        }
                    }
                    if (c.type2 != null)
                    {
                        if (ChessTypeCount_Enemy.ContainsKey(c.type2))
                        {
                            int cCount = 0;
                            ChessTypeCount_Enemy.TryGetValue(c.type2, out cCount);

                            cCount++;

                            ChessTypeCount_Enemy[c.type2] = cCount;
                        }
                        else
                        {
                            ChessTypeCount_Enemy.Add(c.type2, 1);
                        }
                    }

                    if (c.type3 != null)
                    {
                        if (ChessTypeCount_Enemy.ContainsKey(c.type3))
                        {
                            int cCount = 0;
                            ChessTypeCount_Enemy.TryGetValue(c.type3, out cCount);

                            cCount++;

                            ChessTypeCount_Enemy[c.type3] = cCount;
                        }
                        else
                        {
                            ChessTypeCount_Enemy.Add(c.type3, 1);
                        }
                    }
                }
            }
        }

        foreach (var kvp in ChessTypeCount_Enemy)
        {
            ChessType type = kvp.Key;
            int uniqueChessCount = kvp.Value;
            ChessBonus bonus = type.ChessBonus;

            //羁绊激活
            if (uniqueChessCount >= bonus.ChessEnable[0])
            {
                activeBonusList_Enemy.Add(bonus);
            }
        }
    }


    #region 为羁绊效果服务

    /// <summary>
    /// 将激活的羁绊效果应用到所有棋子
    /// </summary>
    public void ApplyBonusesToChesss()
    {
        //清空所有棋子的当前羁绊效果
        ClearAllChessBonuses();

        //应用每个激活的羁绊
        foreach (var item in ChessTypeCount_Enemy)
        {
            ChessBonusEffect.ApplyBonusEffect_Stat(item.Key, 1);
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


    #endregion
}
