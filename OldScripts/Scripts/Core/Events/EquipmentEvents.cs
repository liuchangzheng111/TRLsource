/// <summary>
/// 装备装备事件
/// </summary>
public class EquipmentEquippedEvent : IGameEvent
{
    public ChessController Chess { get; }
    public Equipment Equipment { get; }
    public string EventName => "EquipmentEquipped";
    
    public EquipmentEquippedEvent(ChessController Chess, Equipment equipment)
    {
        Chess = Chess;
        Equipment = equipment;
    }
}

/// <summary>
/// 装备卸下事件
/// </summary>
public class EquipmentUnequippedEvent : IGameEvent
{
    public ChessController Chess { get; }
    public Equipment Equipment { get; }
    public string EventName => "EquipmentUnequipped";
    
    public EquipmentUnequippedEvent(ChessController Chess, Equipment equipment)
    {
        Chess = Chess;
        Equipment = equipment;
    }
}
