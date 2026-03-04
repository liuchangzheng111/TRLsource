/// <summary>
/// Debuff类型枚举（用于免疫系统）
/// </summary>
public enum DebuffType
{
    None,
    Bleeding,        // 流血
    ArmorBreak,      // 碎甲
    Poison,          // 中毒
    Darkness,        // 黑暗
    Electrified,     // 带电
    Cold,            // 寒冷
    Stench,          // 恶臭
    Stun,            // 眩晕
    Curse,           // 诅咒
    Infatuation,     // 热恋
    Confusion,       // 困惑
    Weakness,        // 虚弱
    DrugResistance,  // 耐药
    WaterCandle,     // 水烛（特殊）
    // ... 其他类型
}

/// <summary>
/// Debuff效果类型
/// </summary>
public enum DebuffEffectType
{
    None,
    // 属性修改
    ReduceAttack,           // 降低攻击力
    ReduceDefense,          // 降低防御
    ReduceAttackSpeed,      // 降低攻击速度
    ReduceAttackDistance,   // 降低攻击范围
    ReduceMoveSpeed,        // 降低移动速度
    ReduceMagicResist,      // 降低魔法抗性
    
    // 持续伤害
    DamageOverTime,         // 持续伤害
    
    // 控制效果
    Stun,                   // 眩晕
    Silence,                // 沉默
    Slow,                   // 减速
    
    // 特殊效果
    Taunt,                  // 嘲讽（强制攻击）
    Mark,                   // 标记（增加受到的伤害）
    Bleeding                // 流血（回血受限）
}

/// <summary>
/// Debuff触发条件
/// </summary>
public enum DebuffTriggerCondition
{
    Always,                 // 总是触发
    OnAttack,               // 攻击时
    OnTakeDamage,           // 受到伤害时
    OnDealDamage,           // 造成伤害时
    OnDeath,                // 死亡时
}
