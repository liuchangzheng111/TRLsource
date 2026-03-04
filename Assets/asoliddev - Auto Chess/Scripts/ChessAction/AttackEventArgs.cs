using System;

/// <summary>
/// 攻击事件参数
/// </summary>
public class AttackEventArgs : EventArgs
{
    public AttackResult Result { get; }
    
    public AttackEventArgs(AttackResult result)
    {
        Result = result;
    }
}

/// <summary>
/// 伤害造成事件参数
/// </summary>
public class DamageDealtEventArgs : EventArgs
{
    public AttackResult Result { get; }
    
    public DamageDealtEventArgs(AttackResult result)
    {
        Result = result;
    }
}

