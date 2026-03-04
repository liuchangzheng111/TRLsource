using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 备战席管理器 - 管理玩家备战席中的棋子
/// </summary>
public class InventoryManager : MonoBehaviour
{
    private static InventoryManager _instance;
    public static InventoryManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<InventoryManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("InventoryManager");
                    _instance = go.AddComponent<InventoryManager>();
                }
            }
            return _instance;
        }
    }
    
    [Header("棋子预制体容器")]
    [SerializeField] private Transform _inventoryContainer;
    
    private ChessPiece[] _inventorySlots; // 备战席槽位数组
    private const int INVENTORY_SIZE = 9; // 备战席大小
    
    public int InventorySize => INVENTORY_SIZE;
    public int CurrentCount => GetOccupiedSlotCount();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeInventory();
    }
    
    /// <summary>
    /// 初始化备战席
    /// </summary>
    private void InitializeInventory()
    {
        _inventorySlots = new ChessPiece[INVENTORY_SIZE];
        
        // 如果没有指定容器，创建一个
        if (_inventoryContainer == null)
        {
            GameObject container = new GameObject("InventoryContainer");
            container.transform.SetParent(transform);
            _inventoryContainer = container.transform;
        }
    }
    
    /// <summary>
    /// 添加棋子到备战席（购买后调用）
    /// </summary>
    public bool AddChessToInventory(ChessData chessData)
    {
        if (chessData == null)
        {
            Debug.LogError("Cannot add null chess data to inventory!");
            return false;
        }
        
        // 检查是否有空槽位
        int emptySlot = FindEmptySlot();
        if (emptySlot == -1)
        {
            Debug.LogWarning("Inventory is full! Cannot add more chesses.");
            return false;
        }
        
        // 创建棋子实例
        ChessPiece chessPiece = CreateChessPiece(chessData);
        if (chessPiece == null)
        {
            Debug.LogError($"Failed to create chess piece from {chessData.chessName}!");
            return false;
        }
        
        // 放置到备战席
        return PlaceChessInSlot(chessPiece, emptySlot);
    }
    
    /// <summary>
    /// 创建棋子实例
    /// </summary>
    private ChessPiece CreateChessPiece(ChessData chessData)
    {
        if (chessData.prefab == null)
        {
            Debug.LogError($"ChessData {chessData.chessName} has no prefab assigned!");
            return null;
        }
        
        // 实例化棋子预制体
        GameObject chessGO = Instantiate(chessData.prefab, _inventoryContainer);
        
        // 使用辅助方法确保所有必要组件都已添加
        ChessPiece chessPiece = ChessPieceHelper.InitializeChessPiece(chessGO, chessData, true);
        
        if (chessPiece == null)
        {
            Debug.LogError($"Failed to initialize chess piece: {chessData.chessName}");
            Destroy(chessGO);
            return null;
        }
        
        return chessPiece;
    }
    
    /// <summary>
    /// 将棋子放置到指定槽位（公共方法，供外部调用）
    /// </summary>
    public bool PlaceChessInSlot(ChessPiece chess, int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= INVENTORY_SIZE)
        {
            Debug.LogError($"Invalid slot index: {slotIndex}");
            return false;
        }
        
        if (_inventorySlots[slotIndex] != null)
        {
            Debug.LogWarning($"Slot {slotIndex} is already occupied!");
            return false;
        }
        
        _inventorySlots[slotIndex] = chess;
        
        // 设置位置
        if (MapManager.Instance != null)
        {
            Vector3 position = MapManager.Instance.GetPlayerInventoryPosition(slotIndex);
            chess.transform.position = position;
        }
        
        // 发布事件
        EventSystem.Instance.Publish(GameEventType.ChessPieceAddedToInventory, chess);
        
        return true;
    }
    
    /// <summary>
    /// 从备战席移除棋子（部署到战场或出售时调用）
    /// </summary>
    public bool RemoveChessFromInventory(ChessPiece chess)
    {
        if (chess == null) return false;
        
        int slotIndex = FindChessSlot(chess);
        if (slotIndex == -1) return false;
        
        _inventorySlots[slotIndex] = null;
        
        // 发布事件
        EventSystem.Instance.Publish(GameEventType.ChessPieceRemovedFromInventory, chess);
        
        return true;
    }
    
    /// <summary>
    /// 从指定槽位移除棋子
    /// </summary>
    public bool RemoveChessFromSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= INVENTORY_SIZE) return false;
        if (_inventorySlots[slotIndex] == null) return false;
        
        ChessPiece chess = _inventorySlots[slotIndex];
        _inventorySlots[slotIndex] = null;
        
        EventSystem.Instance.Publish(GameEventType.ChessPieceRemovedFromInventory, chess);
        
        return true;
    }
    
    /// <summary>
    /// 查找空槽位
    /// </summary>
    public int FindEmptySlot()
    {
        for (int i = 0; i < INVENTORY_SIZE; i++)
        {
            if (_inventorySlots[i] == null)
            {
                return i;
            }
        }
        return -1;
    }
    
    /// <summary>
    /// 查找棋子所在的槽位
    /// </summary>
    private int FindChessSlot(ChessPiece chess)
    {
        for (int i = 0; i < INVENTORY_SIZE; i++)
        {
            if (_inventorySlots[i] == chess)
            {
                return i;
            }
        }
        return -1;
    }
    
    /// <summary>
    /// 获取已占用的槽位数量
    /// </summary>
    private int GetOccupiedSlotCount()
    {
        int count = 0;
        for (int i = 0; i < INVENTORY_SIZE; i++)
        {
            if (_inventorySlots[i] != null)
            {
                count++;
            }
        }
        return count;
    }
    
    /// <summary>
    /// 获取指定槽位的棋子
    /// </summary>
    public ChessPiece GetChessAtSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= INVENTORY_SIZE) return null;
        return _inventorySlots[slotIndex];
    }
    
    /// <summary>
    /// 获取所有备战席中的棋子
    /// </summary>
    public List<ChessPiece> GetAllInventoryChesses()
    {
        List<ChessPiece> chesses = new List<ChessPiece>();
        for (int i = 0; i < INVENTORY_SIZE; i++)
        {
            if (_inventorySlots[i] != null)
            {
                chesses.Add(_inventorySlots[i]);
            }
        }
        return chesses;
    }
    
    /// <summary>
    /// 检查备战席是否已满
    /// </summary>
    public bool IsFull()
    {
        return GetOccupiedSlotCount() >= INVENTORY_SIZE;
    }
    
    /// <summary>
    /// 检查是否有空槽位
    /// </summary>
    public bool HasEmptySlot()
    {
        return FindEmptySlot() != -1;
    }
    
    /// <summary>
    /// 清空备战席（战斗开始时调用）
    /// </summary>
    public void ClearInventory()
    {
        for (int i = 0; i < INVENTORY_SIZE; i++)
        {
            if (_inventorySlots[i] != null)
            {
                Destroy(_inventorySlots[i].gameObject);
                _inventorySlots[i] = null;
            }
        }
    }
}

