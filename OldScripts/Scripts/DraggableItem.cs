
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;


public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image icon;
    public GameObject parentUI;

    private GameObject closeButton;

    private CanvasGroup canvasGroup;
    private Vector3 originalPosition;

    private void Start()
    {

    }

    void Awake()
    {
        //自动获取CanvasGroup（如果没有则自动添加）
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        //自动获取图标组件（当前物体的Image）
        if (icon == null)
        {
            icon = GetComponent<Image>();
        }

        //自动初始化父容器（当前物体的直接父物体）
        if (parentUI == null && transform.parent != null)
        {
            parentUI = transform.parent.gameObject;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (parentUI == null) return; //安全校验：父容器为空则不执行拖拽

        originalPosition = transform.position;
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;

        //拖拽时临时脱离父容器（避免被滚动视图等UI组件影响位置）
        Transform canvasRoot = parentUI.GetComponentInParent<Canvas>().transform;
        transform.SetParent(canvasRoot);

        //拖拽时将装备UI置于底层，避免遮挡棋子的射线检测
        transform.SetAsLastSibling();

        closeButton = GameObject.Find("BackgroundButton");
        if (closeButton != null)
        {
            //禁用按钮的射线检测（Button的射线检测由内部Image组件控制）
            Image buttonImage = closeButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = false;
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (icon == null) return; //图标为空则不响应拖拽

        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (parentUI == null) return;

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        //未成功放置到目标位置：回到原父容器和原位置
        if (transform.parent == transform.root)
        {
            transform.SetParent(parentUI.transform);
            transform.position = originalPosition;
        }

        //如果父对象是装备槽
        EquipmentUI equipmentUI = parentUI.GetComponentInParent<EquipmentUI>();
        if (equipmentUI != null)
            equipmentUI.UpdateVisibleEquipment();

        closeButton = GameObject.Find("BackgroundButton");
        if (closeButton != null)
        {
            Image buttonImage = closeButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.raycastTarget = true; //恢复
            }
        }
    }

    public Vector3 GetOriginalPosition()
    {
        return originalPosition;
    }
}
