/// <summary>
/// 游戏事件接口 - 所有事件数据类都应实现此接口
/// </summary>
public interface IGameEvent
{
    /// <summary>
    /// 事件名称（用于调试）
    /// </summary>
    string EventName { get; }
}

/// <summary>
/// 空事件 - 用于不需要传递数据的事件
/// </summary>
public class EmptyEvent : IGameEvent
{
    public string EventName => "EmptyEvent";
    
    public static readonly EmptyEvent Instance = new EmptyEvent();
}
