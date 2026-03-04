using UnityEngine;

/// <summary>
/// 棋子辅助类 - 提供棋子相关的工具方法
/// </summary>
public static class ChessPieceHelper
{
    /// <summary>
    /// 确保棋子有所有必要的组件
    /// </summary>
    /// <param name="chessGameObject">棋子GameObject</param>
    /// <returns>ChessPiece组件</returns>
    public static ChessPiece EnsureRequiredComponents(GameObject chessGameObject)
    {
        if (chessGameObject == null)
        {
            Debug.LogError("ChessPieceHelper: chessGameObject is null!");
            return null;
        }

        // 1. 确保有ChessPiece组件
        ChessPiece chessPiece = chessGameObject.GetComponent<ChessPiece>();
        if (chessPiece == null)
        {
            chessPiece = chessGameObject.AddComponent<ChessPiece>();
            Debug.Log($"ChessPieceHelper: Added ChessPiece component to {chessGameObject.name}");
        }

        // 2. 确保有HealthComponent（ChessPiece的RequireComponent会自动添加，但这里确保一下）
        HealthComponent healthComponent = chessGameObject.GetComponent<HealthComponent>();
        if (healthComponent == null)
        {
            healthComponent = chessGameObject.AddComponent<HealthComponent>();
            Debug.Log($"ChessPieceHelper: Added HealthComponent to {chessGameObject.name}");
        }

        // 3. 确保有AttackComponent
        AttackComponent attackComponent = chessGameObject.GetComponent<AttackComponent>();
        if (attackComponent == null)
        {
            attackComponent = chessGameObject.AddComponent<AttackComponent>();
            Debug.Log($"ChessPieceHelper: Added AttackComponent to {chessGameObject.name}");
        }

        // 4. 确保有NavMeshAgent（用于战斗移动）
        UnityEngine.AI.NavMeshAgent navMeshAgent = chessGameObject.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (navMeshAgent == null)
        {
            navMeshAgent = chessGameObject.AddComponent<UnityEngine.AI.NavMeshAgent>();
            navMeshAgent.enabled = false; // 默认禁用，战斗时启用
            navMeshAgent.stoppingDistance = 0.5f;
            navMeshAgent.speed = 3.5f; // 默认移动速度
            Debug.Log($"ChessPieceHelper: Added NavMeshAgent to {chessGameObject.name}");
        }

        // 5. 确保有CombatAI（用于战斗AI）
        CombatAI combatAI = chessGameObject.GetComponent<CombatAI>();
        if (combatAI == null)
        {
            combatAI = chessGameObject.AddComponent<CombatAI>();
            Debug.Log($"ChessPieceHelper: Added CombatAI to {chessGameObject.name}");
        }

        // 6. 确保有ChessDragHandler（用于拖拽功能）
        ChessDragHandler dragHandler = chessGameObject.GetComponent<ChessDragHandler>();
        if (dragHandler == null)
        {
            dragHandler = chessGameObject.AddComponent<ChessDragHandler>();
            Debug.Log($"ChessPieceHelper: Added ChessDragHandler to {chessGameObject.name}");
        }

        // 7. 确保有Collider（用于射线检测和拖拽）
        CapsuleCollider collider = chessGameObject.GetComponent<CapsuleCollider>();
        if (collider == null)
        {
            // 添加CapsuleCollider用于棋子检测
            CapsuleCollider capsuleCollider = chessGameObject.AddComponent<CapsuleCollider>();
            capsuleCollider.isTrigger = false; // 重要：设为false才能被射线检测到
            capsuleCollider.center = new Vector3(0f, 1f, 0f);
            capsuleCollider.radius = 0.5f;
            capsuleCollider.height = 2f;
            chessGameObject.layer = LayerMask.NameToLayer("Default");
            Debug.Log($"ChessPieceHelper: Added CapsuleCollider to {chessGameObject.name} (isTrigger=false, Layer=Default)");
        }
        else
        {
            // 如果已有Collider，确保设置正确
            collider.isTrigger = false; // 确保不是Trigger
            if (chessGameObject.layer == LayerMask.NameToLayer("Triggers"))
            {
                chessGameObject.layer = LayerMask.NameToLayer("Default");
                Debug.LogWarning($"ChessPieceHelper: Changed {chessGameObject.name} layer from Triggers to Default");
            }
        }

        return chessPiece;
    }

    /// <summary>
    /// 初始化棋子（设置数据并确保组件）
    /// </summary>
    /// <param name="chessGameObject">棋子GameObject</param>
    /// <param name="chessData">棋子数据</param>
    /// <param name="isPlayerSide">是否属于玩家</param>
    /// <returns>ChessPiece组件</returns>
    public static ChessPiece InitializeChessPiece(GameObject chessGameObject, ChessData chessData, bool isPlayerSide = true)
    {
        // 确保有所有必要组件
        ChessPiece chessPiece = EnsureRequiredComponents(chessGameObject);

        if (chessPiece == null)
        {
            Debug.LogError("ChessPieceHelper: Failed to get or create ChessPiece component!");
            return null;
        }

        // 设置棋子数据
        if (chessData != null)
        {
            chessPiece.SetChessData(chessData);
        }

        // 设置玩家方
        chessPiece.IsPlayerSide = isPlayerSide;

        return chessPiece;
    }

    /// <summary>
    /// 配置棋子的Collider（根据棋子类型选择合适的Collider）
    /// </summary>
    /// <param name="chessGameObject">棋子GameObject</param>
    /// <param name="useBoxCollider">是否使用BoxCollider（默认true，false则使用SphereCollider）</param>
    public static void SetupCollider(GameObject chessGameObject, bool useBoxCollider = true)
    {
        if (chessGameObject == null) return;

        Collider existingCollider = chessGameObject.GetComponent<Collider>();
        if (existingCollider != null)
        {
            // 如果已经有Collider，检查类型是否合适
            if ((useBoxCollider && existingCollider is BoxCollider) ||
                (!useBoxCollider && existingCollider is SphereCollider))
            {
                return; // 类型正确，不需要修改
            }

            // 类型不匹配，移除旧的
            Object.Destroy(existingCollider);
        }

        // 添加新的Collider
        if (useBoxCollider)
        {
            BoxCollider boxCollider = chessGameObject.AddComponent<BoxCollider>();
            // 设置合适的大小（可以根据需要调整）
            boxCollider.size = new Vector3(1f, 2f, 1f);
            boxCollider.center = new Vector3(0f, 1f, 0f);
        }
        else
        {
            SphereCollider sphereCollider = chessGameObject.AddComponent<SphereCollider>();
            sphereCollider.radius = 0.5f;
            sphereCollider.center = new Vector3(0f, 1f, 0f);
        }
    }
}

