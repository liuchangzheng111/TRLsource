/// <summary>
/// 金币变化事件
/// </summary>
public class GoldChangedEvent : IGameEvent
{
    public int OldGold { get; }
    public int NewGold { get; }
    public int ChangeAmount { get; }
    public string EventName => "GoldChanged";
    
    public GoldChangedEvent(int oldGold, int newGold)
    {
        OldGold = oldGold;
        NewGold = newGold;
        ChangeAmount = newGold - oldGold;
    }
}

/// <summary>
/// 商店刷新事件
/// </summary>
public class ShopRefreshedEvent : IGameEvent
{
    public string EventName => "ShopRefreshed";
}

/// <summary>
/// 棋子购买事件
/// </summary>
public class ChessPurchasedEvent : IGameEvent
{
    public Chess Chess { get; }
    public int Cost { get; }
    public string EventName => "ChessPurchased";
    
    public ChessPurchasedEvent(Chess Chess, int cost)
    {
        Chess = Chess;
        Cost = cost;
    }
}

/// <summary>
/// 棋子出售事件
/// </summary>
public class ChessSoldEvent : IGameEvent
{
    public ChessController Chess { get; }
    public int GoldReceived { get; }
    public string EventName => "ChessSold";
    
    public ChessSoldEvent(ChessController Chess, int goldReceived)
    {
        Chess = Chess;
        GoldReceived = goldReceived;
    }
}

/// <summary>
/// 经验购买事件
/// </summary>
public class ExperiencePurchasedEvent : IGameEvent
{
    public int ExperienceGained { get; }
    public int Cost { get; }
    public string EventName => "ExperiencePurchased";
    
    public ExperiencePurchasedEvent(int experienceGained, int cost)
    {
        ExperienceGained = experienceGained;
        Cost = cost;
    }
}

/// <summary>
/// 玩家升级事件
/// </summary>
public class PlayerLevelUpEvent : IGameEvent
{
    public int OldLevel { get; }
    public int NewLevel { get; }
    public int NewMaxPopulation { get; }
    public string EventName => "PlayerLevelUp";
    
    public PlayerLevelUpEvent(int oldLevel, int newLevel, int newMaxPopulation)
    {
        OldLevel = oldLevel;
        NewLevel = newLevel;
        NewMaxPopulation = newMaxPopulation;
    }
}

/// <summary>
/// 人口变化事件
/// </summary>
public class PopulationChangedEvent : IGameEvent
{
    public int OldPopulation { get; }
    public int NewPopulation { get; }
    public int MaxPopulation { get; }
    public string EventName => "PopulationChanged";
    
    public PopulationChangedEvent(int oldPopulation, int newPopulation, int maxPopulation)
    {
        OldPopulation = oldPopulation;
        NewPopulation = newPopulation;
        MaxPopulation = maxPopulation;
    }
}
