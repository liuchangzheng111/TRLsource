/// <summary>
/// Debuff事件数据
/// </summary>
public class DebuffEventData
{
    public ChessPiece chessPiece;
    public DebuffData debuffData;
}

/// <summary>
/// Debuff叠加事件数据
/// </summary>
public class DebuffStackEventData : DebuffEventData
{
    public int stackCount;
}
