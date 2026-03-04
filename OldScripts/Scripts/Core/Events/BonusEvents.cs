/// <summary>
/// 羁绊激活事件
/// </summary>
public class BonusActivatedEvent : IGameEvent
{
    public ChessBonusType BonusType { get; }
    public int Level { get; }
    public int TeamID { get; }
    public string EventName => "BonusActivated";
    
    public BonusActivatedEvent(ChessBonusType bonusType, int level, int teamID)
    {
        BonusType = bonusType;
        Level = level;
        TeamID = teamID;
    }
}

/// <summary>
/// 羁绊失效事件
/// </summary>
public class BonusDeactivatedEvent : IGameEvent
{
    public ChessBonusType BonusType { get; }
    public int TeamID { get; }
    public string EventName => "BonusDeactivated";
    
    public BonusDeactivatedEvent(ChessBonusType bonusType, int teamID)
    {
        BonusType = bonusType;
        TeamID = teamID;
    }
}
