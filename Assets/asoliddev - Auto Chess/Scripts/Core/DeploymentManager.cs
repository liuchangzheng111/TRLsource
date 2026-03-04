using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 部署管理器 - 管理棋子从备战席到战场的部署
/// </summary>
public class DeploymentManager : MonoBehaviour
{
    private static DeploymentManager _instance;
    public static DeploymentManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<DeploymentManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("DeploymentManager");
                    _instance = go.AddComponent<DeploymentManager>();
                }
            }
            return _instance;
        }
    }
    
    private List<ChessPiece> _deployedChesses = new List<ChessPiece>(); // 已部署到战场的棋子
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }
    
    /// <summary>
    /// 从备战席部署棋子到战场
    /// </summary>
    public bool DeployChessFromInventory(ChessPiece chess, Vector2Int gridPosition)
    {
        if (chess == null)
        {
            Debug.LogError("Cannot deploy null chess!");
            return false;
        }
        
        // 检查棋子是否在备战席中
        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager is not initialized!");
            return false;
        }
        
        int slotIndex = FindChessInInventory(chess);
        if (slotIndex == -1)
        {
            Debug.LogWarning("Chess is not in inventory!");
            return false;
        }
        
        // 检查人口限制
        if (EconomyManager.Instance != null)
        {
            if (EconomyManager.Instance.PopulationSystem.IsFull)
            {
                Debug.LogWarning("Population is full! Cannot deploy more chesses.");
                return false;
            }
        }
        
        // 检查位置是否有效
        if (MapManager.Instance == null || !MapManager.Instance.IsValidBattleFieldPosition(gridPosition))
        {
            Debug.LogWarning($"Invalid grid position: {gridPosition}");
            return false;
        }
        
        // 检查位置是否被占用
        if (BattleManager.Instance != null)
        {
            var battleField = GetBattleField();
            if (battleField != null && battleField.GetChessAt(gridPosition) != null)
            {
                Debug.LogWarning($"Position {gridPosition} is already occupied!");
                return false;
            }
        }
        
        // 从备战席移除
        InventoryManager.Instance.RemoveChessFromInventory(chess);
        
        // 部署到战场
        if (DeployToBattleField(chess, gridPosition))
        {
            // 更新人口
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.PopulationSystem.TryDeployChess(chess);
            }
            
            // 发布事件
            EventSystem.Instance.Publish(GameEventType.ChessPieceDeployed, new DeploymentData
            {
                chess = chess,
                gridPosition = gridPosition
            });
            
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// 从战场撤回棋子到备战席
    /// </summary>
    /// <param name="chess">要撤回的棋子</param>
    /// <param name="targetSlotIndex">目标槽位索引（-1表示自动查找空位）</param>
    public bool UndeployChessToInventory(ChessPiece chess, int targetSlotIndex = -1)
    {
        if (chess == null) return false;
        
        // 检查棋子是否已部署
        if (!_deployedChesses.Contains(chess))
        {
            Debug.LogWarning("Chess is not deployed!");
            return false;
        }
        
        // 从战场移除
        if (!RemoveFromBattleField(chess))
        {
            return false;
        }
        
        // 更新人口
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.PopulationSystem.RemoveChess(chess);
        }
        
        // 确定目标槽位
        int slotIndex = targetSlotIndex;
        if (slotIndex == -1)
        {
            // 如果没有指定槽位，查找第一个空位
            if (InventoryManager.Instance == null || InventoryManager.Instance.IsFull())
            {
                Debug.LogWarning("Inventory is full! Cannot undeploy chess.");
                // 如果备战席已满，放回战场
                ReturnToBattleField(chess);
                return false;
            }
            slotIndex = InventoryManager.Instance.FindEmptySlot();
        }
        
        // 检查目标槽位是否有效
        if (slotIndex < 0 || slotIndex >= InventoryManager.Instance.InventorySize)
        {
            Debug.LogWarning($"Invalid slot index: {slotIndex}");
            ReturnToBattleField(chess);
            return false;
        }
        
        // 检查目标槽位是否被占用
        ChessPiece targetChess = InventoryManager.Instance.GetChessAtSlot(slotIndex);
        if (targetChess != null)
        {
            // 目标槽位有棋子，不能放置
            Debug.LogWarning($"Slot {slotIndex} is occupied!");
            ReturnToBattleField(chess);
            return false;
        }
        
        // 添加到备战席的指定槽位
        if (InventoryManager.Instance.PlaceChessInSlot(chess, slotIndex))
        {
            // 发布事件
            EventSystem.Instance.Publish(GameEventType.ChessPieceUndeployed, chess);
            return true;
        }
        
        // 如果放置失败，放回战场
        ReturnToBattleField(chess);
        return false;
    }
    
    /// <summary>
    /// 将棋子放回战场（撤回失败时使用）
    /// </summary>
    private void ReturnToBattleField(ChessPiece chess)
    {
        if (chess == null) return;
        
        var battleField = GetBattleField();
        if (battleField == null) return;
        
        Vector2Int originalPos = chess.GridPosition;
        if (battleField.PlaceChess(chess, originalPos))
        {
            Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(originalPos);
            chess.transform.position = worldPos;
            _deployedChesses.Add(chess);
            
            // 恢复人口
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.PopulationSystem.TryDeployChess(chess);
            }
        }
    }
    
    /// <summary>
    /// 部署到战场
    /// </summary>
    private bool DeployToBattleField(ChessPiece chess, Vector2Int gridPosition)
    {
        if (BattleManager.Instance == null)
        {
            Debug.LogError("BattleManager is not initialized!");
            return false;
        }
        
        var battleField = GetBattleField();
        if (battleField == null) return false;
        
        // 放置到战斗场地
        if (battleField.PlaceChess(chess, gridPosition))
        {
            // 设置世界位置
            Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(gridPosition);
            chess.transform.position = worldPos;
            chess.GridPosition = gridPosition;
            
            _deployedChesses.Add(chess);
            
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// 从战场移除
    /// </summary>
    private bool RemoveFromBattleField(ChessPiece chess)
    {
        if (BattleManager.Instance == null) return false;
        
        var battleField = GetBattleField();
        if (battleField == null) return false;
        
        Vector2Int gridPos = chess.GridPosition;
        battleField.RemoveChess(gridPos);
        
        _deployedChesses.Remove(chess);
        
        return true;
    }
    
    /// <summary>
    /// 获取BattleField
    /// </summary>
    private BattleField GetBattleField()
    {
        if (BattleManager.Instance != null)
        {
            return BattleManager.Instance.GetBattleField();
        }
        return null;
    }
    
    /// <summary>
    /// 查找棋子在备战席中的槽位
    /// </summary>
    private int FindChessInInventory(ChessPiece chess)
    {
        if (InventoryManager.Instance == null) return -1;
        
        // 遍历所有槽位查找
        for (int i = 0; i < InventoryManager.Instance.InventorySize; i++)
        {
            if (InventoryManager.Instance.GetChessAtSlot(i) == chess)
            {
                return i;
            }
        }
        return -1;
    }
    
    /// <summary>
    /// 获取所有已部署的棋子
    /// </summary>
    public List<ChessPiece> GetDeployedChesses()
    {
        return new List<ChessPiece>(_deployedChesses);
    }
    
    /// <summary>
    /// 清空所有已部署的棋子（游戏结束时调用）
    /// </summary>
    public void ClearDeployedChesses()
    {
        _deployedChesses.Clear();
    }
    
    /// <summary>
    /// 手动添加已部署的棋子（用于交换位置时）
    /// </summary>
    public void AddDeployedChess(ChessPiece chess)
    {
        if (chess != null && !_deployedChesses.Contains(chess))
        {
            _deployedChesses.Add(chess);
        }
    }
    
    /// <summary>
    /// 手动移除已部署的棋子（用于交换位置时）
    /// </summary>
    public void RemoveDeployedChess(ChessPiece chess)
    {
        if (chess != null)
        {
            _deployedChesses.Remove(chess);
        }
    }

    /// <summary>
    /// 重置已部署的棋子
    /// </summary>
    public void ResetDeployedChesses()
    {
        foreach (var chess in _deployedChesses)
        {
            if (chess != null)
            {
                chess.ResetChess(chess);
            }
        }
    }
}   

/// <summary>
/// 部署数据（用于事件传递）
/// </summary>
public class DeploymentData
{
    public ChessPiece chess;
    public Vector2Int gridPosition;
}

