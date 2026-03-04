
/// <summary>
/// 伤害事件
/// </summary>
public class DamageDealtEvent : IGameEvent
{
    public ChessController Attacker { get; }
    public ChessController Target { get; }
    public float Damage { get; }
    public bool IsCritical { get; }
    public string EventName => "DamageDealt";
    
    public DamageDealtEvent(ChessController attacker, ChessController target, float damage, bool isCritical = false)
    {
        Attacker = attacker;
        Target = target;
        Damage = damage;
        IsCritical = isCritical;
    }
}

/// <summary>
/// 玩家受到伤害事件
/// </summary>
public class PlayerTakeDamageEvent : IGameEvent
{
    public int Damage { get; }
    public int CurrentHP { get; }
    public int MaxHP { get; }
    public string EventName => "PlayerTakeDamage";
    
    public PlayerTakeDamageEvent(int damage, int currentHP, int maxHP)
    {
        Damage = damage;
        CurrentHP = currentHP;
        MaxHP = maxHP;
    }
}

/// <summary>
/// 玩家回复生命值事件
/// </summary>
public class PlayerHealedEvent : IGameEvent
{
    public int HealAmount { get; }
    public int CurrentHP { get; }
    public int MaxHP { get; }
    public string EventName => "PlayerHealed";
    
    public PlayerHealedEvent(int healAmount, int currentHP, int maxHP)
    {
        HealAmount = healAmount;
        CurrentHP = currentHP;
        MaxHP = maxHP;
    }
}

/// <summary>
/// 玩家生命值变化事件
/// </summary>
public class PlayerHPChangedEvent : IGameEvent
{
    public int OldHP { get; }
    public int NewHP { get; }
    public int MaxHP { get; }
    public string EventName => "PlayerHPChanged";
    
    public PlayerHPChangedEvent(int oldHP, int newHP, int maxHP)
    {
        OldHP = oldHP;
        NewHP = newHP;
        MaxHP = maxHP;
    }
}
