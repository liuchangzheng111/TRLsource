using UnityEngine;

/// <summary>
/// 棋子生成事件
/// </summary>
public class ChessSpawnedEvent : IGameEvent
{
    public ChessController Chess { get; }
    public string EventName => "ChessSpawned";
    
    public ChessSpawnedEvent(ChessController Chess)
    {
        Chess = Chess;
    }
}

/// <summary>
/// 棋子死亡事件
/// </summary>
public class ChessDeathEvent : IGameEvent
{
    public ChessController Chess { get; }
    public ChessController Killer { get; }
    public string EventName => "ChessDeath";
    
    public ChessDeathEvent(ChessController Chess, ChessController killer = null)
    {
        Chess = Chess;
        Killer = killer;
    }
}

/// <summary>
/// 棋子移动事件（使用int数组表示位置）
/// </summary>
public class ChessMovedEvent : IGameEvent
{
    public ChessController Chess { get; }
    public int OldX { get; }
    public int OldZ { get; }
    public int NewX { get; }
    public int NewZ { get; }
    public string EventName => "ChessMoved";
    
    public ChessMovedEvent(ChessController Chess, int oldX, int oldZ, int newX, int newZ)
    {
        Chess = Chess;
        OldX = oldX;
        OldZ = oldZ;
        NewX = newX;
        NewZ = newZ;
    }
}

/// <summary>
/// 棋子升级事件
/// </summary>
public class ChessUpgradedEvent : IGameEvent
{
    public ChessController Chess { get; }
    public int OldLevel { get; }
    public int NewLevel { get; }
    public string EventName => "ChessUpgraded";
    
    public ChessUpgradedEvent(ChessController Chess, int oldLevel, int newLevel)
    {
        Chess = Chess;
        OldLevel = oldLevel;
        NewLevel = newLevel;
    }
}

/// <summary>
/// 棋子战斗开始事件
/// </summary>
public class ChessCombatStartEvent : IGameEvent
{
    public ChessController Chess { get; }
    public string EventName => "ChessCombatStart";
    
    public ChessCombatStartEvent(ChessController Chess)
    {
        Chess = Chess;
    }
}

/// <summary>
/// 棋子重置事件
/// </summary>
public class ChessResetEvent : IGameEvent
{
    public ChessController Chess { get; }
    public string EventName => "ChessReset";
    
    public ChessResetEvent(ChessController Chess)
    {
        Chess = Chess;
    }
}

/// <summary>
/// 棋子添加到备战席事件
/// </summary>
public class ChessAddedToInventoryEvent : IGameEvent
{
    public ChessController Chess { get; }
    public int SlotIndex { get; }
    public string EventName => "ChessAddedToInventory";
    
    public ChessAddedToInventoryEvent(ChessController Chess, int slotIndex)
    {
        Chess = Chess;
        SlotIndex = slotIndex;
    }
}

/// <summary>
/// 棋子从备战席移除事件
/// </summary>
public class ChessRemovedFromInventoryEvent : IGameEvent
{
    public ChessController Chess { get; }
    public int SlotIndex { get; }
    public string EventName => "ChessRemovedFromInventory";
    
    public ChessRemovedFromInventoryEvent(ChessController Chess, int slotIndex)
    {
        Chess = Chess;
        SlotIndex = slotIndex;
    }
}

/// <summary>
/// 棋子部署到战场事件
/// </summary>
public class ChessDeployedEvent : IGameEvent
{
    public ChessController Chess { get; }
    public int GridX { get; }
    public int GridZ { get; }
    public string EventName => "ChessDeployed";
    
    public ChessDeployedEvent(ChessController Chess, int gridX, int gridZ)
    {
        Chess = Chess;
        GridX = gridX;
        GridZ = gridZ;
    }
}

/// <summary>
/// 棋子从战场撤回事件
/// </summary>
public class ChessUndeployedEvent : IGameEvent
{
    public ChessController Chess { get; }
    public int GridX { get; }
    public int GridZ { get; }
    public string EventName => "ChessUndeployed";
    
    public ChessUndeployedEvent(ChessController Chess, int gridX, int gridZ)
    {
        Chess = Chess;
        GridX = gridX;
        GridZ = gridZ;
    }
}
