/// <summary>
/// 游戏阶段变化事件
/// </summary>
public class GameStageChangedEvent : IGameEvent
{
    public GameStage OldStage { get; }
    public GameStage NewStage { get; }
    public string EventName => "GameStageChanged";
    
    public GameStageChangedEvent(GameStage oldStage, GameStage newStage)
    {
        OldStage = oldStage;
        NewStage = newStage;
    }
}

/// <summary>
/// 准备阶段开始事件
/// </summary>
public class PreparationPhaseStartEvent : IGameEvent
{
    public int RoundNumber { get; }
    public string EventName => "PreparationPhaseStart";
    
    public PreparationPhaseStartEvent(int roundNumber)
    {
        RoundNumber = roundNumber;
    }
}

/// <summary>
/// 准备阶段结束事件
/// </summary>
public class PreparationPhaseEndEvent : IGameEvent
{
    public string EventName => "PreparationPhaseEnd";
}

/// <summary>
/// 战斗开始事件
/// </summary>
public class BattleStartEvent : IGameEvent
{
    public string EventName => "BattleStart";
}

/// <summary>
/// 战斗结束事件
/// </summary>
public class BattleEndEvent : IGameEvent
{
    public bool PlayerWin { get; }
    public int PlayerDamage { get; }
    public int EnemyDamage { get; }
    public string EventName => "BattleEnd";
    
    public BattleEndEvent(bool playerWin, int playerDamage = 0, int enemyDamage = 0)
    {
        PlayerWin = playerWin;
        PlayerDamage = playerDamage;
        EnemyDamage = enemyDamage;
    }
}

/// <summary>
/// 回合开始事件
/// </summary>
public class RoundStartEvent : IGameEvent
{
    public int RoundNumber { get; }
    public string EventName => "RoundStart";
    
    public RoundStartEvent(int roundNumber)
    {
        RoundNumber = roundNumber;
    }
}

/// <summary>
/// 回合结束事件
/// </summary>
public class RoundEndEvent : IGameEvent
{
    public int RoundNumber { get; }
    public string EventName => "RoundEnd";
    
    public RoundEndEvent(int roundNumber)
    {
        RoundNumber = roundNumber;
    }
}

/// <summary>
/// 游戏结束事件
/// </summary>
public class GameOverEvent : IGameEvent
{
    public string EventName => "GameOver";
}
