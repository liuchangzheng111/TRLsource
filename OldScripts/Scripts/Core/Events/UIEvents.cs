/// <summary>
/// UI更新事件
/// </summary>
public class UIUpdateEvent : IGameEvent
{
    public string UpdateType { get; }
    public string EventName => "UIUpdate";
    
    public UIUpdateEvent(string updateType)
    {
        UpdateType = updateType;
    }
}

/// <summary>
/// 显示棋子信息事件
/// </summary>
public class ShowChessInfoEvent : IGameEvent
{
    public ChessController Chess { get; }
    public string EventName => "ShowChessInfo";
    
    public ShowChessInfoEvent(ChessController Chess)
    {
        Chess = Chess;
    }
}

/// <summary>
/// 隐藏棋子信息事件
/// </summary>
public class HideChessInfoEvent : IGameEvent
{
    public string EventName => "HideChessInfo";
}
