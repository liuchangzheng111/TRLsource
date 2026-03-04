/// <summary>
/// 装备效果接口 - 用于实现自定义装备效果
/// </summary>
public interface IEquipmentEffect
{
    /// <summary>
    /// 应用装备效果
    /// </summary>
    /// <param name="chessPiece">目标棋子</param>
    /// <param name="equipmentData">装备数据</param>
    void ApplyEffect(ChessPiece chessPiece, EquipmentData equipmentData);
    
    /// <summary>
    /// 移除装备效果
    /// </summary>
    /// <param name="chessPiece">目标棋子</param>
    /// <param name="equipmentData">装备数据</param>
    void RemoveEffect(ChessPiece chessPiece, EquipmentData equipmentData);
}
