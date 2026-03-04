using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 控制玩家的输入
/// </summary>
public class InputController : MonoBehaviour
{
    public GamePlayController gamePlayController;

    //地图脚本
    public Map map;


    public LayerMask triggerLayer;

    //声明光线起始位置
    private Vector3 rayCastStartPosition;

    void Start()
    {
        //设置触发对象的光线起点位置
        rayCastStartPosition = new Vector3(0, 20, 0);
    }

    //存储鼠标位置
    private Vector3 mousePosition;

    
    [HideInInspector]
    public TriggerInfo triggerInfo = null;

    void Update()
    {
        triggerInfo = null;
        map.resetIndicators();

        //声明射线碰撞
        RaycastHit hit;

        //将鼠标屏幕位置转换为光线
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out hit, 100f, triggerLayer, QueryTriggerInteraction.Collide))
        {
            //获取命中对象的触发信息
            triggerInfo = hit.collider.gameObject.GetComponent<TriggerInfo>();

            //有触发器
            if(triggerInfo != null)
            {
                //获取辅助格子调试
                GameObject indicator = map.GetIndicatorFromTriggerInfo(triggerInfo);

                if(indicator != null)
                //辅助格子高亮
                indicator.GetComponent<MeshRenderer>().material.color = map.indicatorActiveColor;
            }
            else
                map.resetIndicators(); //重置颜色
        }
               

        if (Input.GetMouseButtonDown(0))
        {
            gamePlayController.StartDrag();
        }

        if (Input.GetMouseButtonUp(0))
        {
            gamePlayController.StopDrag();
        }

        //存储鼠标位置
        mousePosition = Input.mousePosition;
    }
}
