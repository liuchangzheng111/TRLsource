/// <summary>
/// Debuff应用事件
/// </summary>
public class DebuffAppliedEvent : IGameEvent
{
    public ChessController Target { get; }
    public Debuff Debuff { get; }
    public string EventName => "DebuffApplied";
    
    public DebuffAppliedEvent(ChessController target, Debuff debuff)
    {
        Target = target;
        Debuff = debuff;
    }
}

/// <summary>
/// Debuff移除事件
/// </summary>
public class DebuffRemovedEvent : IGameEvent
{
    public ChessController Target { get; }
    public string DebuffName { get; }
    public string EventName => "DebuffRemoved";
    
    public DebuffRemovedEvent(ChessController target, string debuffName)
    {
        Target = target;
        DebuffName = debuffName;
    }
}
