/// <summary>
/// Debuff效果接口
/// </summary>
public interface IDebuffEffect
{
    /// <summary>
    /// 应用效果
    /// </summary>
    void Apply();
    
    /// <summary>
    /// 移除效果
    /// </summary>
    void Remove();
    
    /// <summary>
    /// 更新效果（每帧调用）
    /// </summary>
    void Update(float deltaTime);
}
