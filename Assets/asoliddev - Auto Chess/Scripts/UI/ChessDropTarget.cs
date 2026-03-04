using UnityEngine;

/// <summary>
/// 棋子拖拽目标 - 用于检测拖拽装备到世界空间的棋子
/// </summary>
[RequireComponent(typeof(Collider))]
public class ChessDropTarget : MonoBehaviour
{
    private ChessPiece _chessPiece;

    private void Awake()
    {
        _chessPiece = GetComponent<ChessPiece>();
        if (_chessPiece == null)
        {
            _chessPiece = GetComponentInParent<ChessPiece>();
        }

        // 确保有Collider用于射线检测
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            // 如果没有Collider，尝试添加BoxCollider
            BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
            boxCollider.size = new Vector3(1f, 2f, 1f); // 默认大小
            boxCollider.isTrigger = true; // 设置为触发器，不影响物理
        }
    }

    /// <summary>
    /// 获取关联的棋子
    /// </summary>
    public ChessPiece GetChessPiece()
    {
        return _chessPiece;
    }
}
