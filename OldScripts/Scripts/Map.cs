using UnityEngine;
/// <summary>
/// 创建地图网格，玩家可以在其中移动棋子
/// </summary>
public class Map : MonoBehaviour
{
    //声明地图网格
    public static int GRIDTYPE_OWN_INVENTORY = 0;
    public static int GRIDTYPE_OPONENT_INVENTORY = 1;
    public static int GRIDTYPE_HEXA_MAP = 2;

    public static int hexMapSizeX = 7;
    public static int hexMapSizeZ = 8;
    public static int inventorySize = 9;

    public Plane m_Plane;

    //初始位置
    public Transform ownInventoryStartPosition;
    public Transform oponentInventoryStartPosition;
    public Transform mapStartPosition;


    //显示我们可以放置棋子位置的辅助图案
    public GameObject squareIndicator;
    public GameObject hexaIndicator;


    public Color indicatorDefaultColor;
    public Color indicatorActiveColor;

    void Start()
    {
        CreateGridPosition();
        CreateIndicators();
        HideIndicators();

        m_Plane = new Plane(Vector3.up, Vector3.zero);

        //告诉其他脚本地图已准备就绪
        this.SendMessage("OnMapReady", SendMessageOptions.DontRequireReceiver);
    }

    void Update()
    {
        
    }



    //在链表里保存图格位置
    [HideInInspector]
    public Vector3[] ownInventoryGridPositions;
    [HideInInspector]
    public Vector3[] oponentInventoryGridPositions;
    [HideInInspector]
    public Vector3[,] mapGridPositions;

    /// <summary>
    /// 为所有地图网格创建位置
    /// </summary>
    private void CreateGridPosition()
    {
        //初始化位置数组
        ownInventoryGridPositions = new Vector3[inventorySize];
        oponentInventoryGridPositions = new Vector3[inventorySize];
        mapGridPositions = new Vector3[hexMapSizeX, hexMapSizeZ];


        //生成玩家备战席
        for (int i = 0; i < inventorySize; i++)
        {
            //计算此插槽的位置 x 偏移量
            float offsetX = i * -2.5f;

            //计算并存储位置
            Vector3 position = GetMapHitPoint(ownInventoryStartPosition.position + new Vector3(offsetX, 0,0));

            //将位置变量添加到数组
            ownInventoryGridPositions[i] = position;
        }

        //生成敌方备战席
        for (int i = 0; i < inventorySize; i++)
        {
            float offsetX = i * -2.5f;

            Vector3 position = GetMapHitPoint(oponentInventoryStartPosition.position + new Vector3(offsetX, 0, 0));

            oponentInventoryGridPositions[i] = position;
        }

        //生成战斗场地
        for (int x = 0; x < hexMapSizeX; x++)
        {
            for (int z = 0; z < hexMapSizeZ; z++)
            {
                //计算偶数或加行
                int rowOffset = z % 2;

                //计算位置 x 和 z
                float offsetX = x * -3f + rowOffset * 1.5f;
                float offsetZ = z * -2.5f;

                Vector3 position = GetMapHitPoint(mapStartPosition.position + new Vector3(offsetX, 0, offsetZ));

                mapGridPositions[x, z] = position;
            }
          
        }

    }



    //声明数组以存储辅助网格提示

    [HideInInspector]
    public GameObject[] ownIndicatorArray;
    [HideInInspector]
    public GameObject[] oponentIndicatorArray;
    [HideInInspector]
    public GameObject[,] mapIndicatorArray;

    [HideInInspector]
    public TriggerInfo[] ownTriggerArray;
    [HideInInspector]
    public TriggerInfo[,] mapGridTriggerArray;



    private GameObject indicatorContainer;

    /// <summary>
    /// 创建所有地图辅助网格提示
    /// </summary>
    private void CreateIndicators()
    {
        indicatorContainer = new GameObject();
        indicatorContainer.name = "IndicatorContainer";

        GameObject triggerContainer = new GameObject();
        triggerContainer.name = "TriggerContainer";


        //初始化数组以存储辅助网格提示
        ownIndicatorArray = new GameObject[inventorySize];
        oponentIndicatorArray = new GameObject[inventorySize];
        mapIndicatorArray = new GameObject[hexMapSizeX, hexMapSizeZ];

        ownTriggerArray = new TriggerInfo[inventorySize];
        mapGridTriggerArray = new TriggerInfo[hexMapSizeX, hexMapSizeZ];


        //迭代玩家备战席的网格位置
        for (int i = 0; i < inventorySize; i++)
        {
            //生成辅助网格提示对象
            GameObject indicatorGO = Instantiate(squareIndicator);

            //设置辅助网格提示位置
            indicatorGO.transform.position = ownInventoryGridPositions[i];

            //设置辅助网格提示父类
            indicatorGO.transform.parent = indicatorContainer.transform;

            //在数组里存储辅助网格提示
            ownIndicatorArray[i] = indicatorGO;

            //创建碰撞体触发器游戏对象
            GameObject trigger = CreateBoxTrigger(GRIDTYPE_OWN_INVENTORY, i);

            //设置触发器的父物体
            trigger.transform.parent = triggerContainer.transform;

            //设置触发器游戏对象位置
            trigger.transform.position = ownInventoryGridPositions[i];

            //存储触发器组件信息
            ownTriggerArray[i] = trigger.GetComponent<TriggerInfo>();
        }

        /*
        //迭代敌方备战席的网格位置
        for (int i = 0; i < inventorySize; i++)
        {
            //create indicator gameobject
            GameObject indicatorGO = Instantiate(squareIndicator);

            //set indicator gameobject position
            indicatorGO.transform.position = oponentInventoryGridPositions[i];

            //set indicator parent
            indicatorGO.transform.parent = indicatorContainer.transform;

            //store indicator gameobject in array
            oponentIndicatorArray[i] = indicatorGO;


        }
        */

        //迭代玩家战斗区域的网格位置
        for (int x = 0; x < hexMapSizeX; x++)
        {
            for (int z = 0; z < hexMapSizeZ / 2; z++)
            {
                //生成辅助网格提示对象
                GameObject indicatorGO = Instantiate(hexaIndicator);

                //设置辅助网格提示位置
                indicatorGO.transform.position = mapGridPositions[x,z];

                //设置辅助网格提示父类
                indicatorGO.transform.parent = indicatorContainer.transform;

                //在数组里存储辅助网格提示
                mapIndicatorArray[x, z] = indicatorGO;

                //创建碰撞体触发器游戏对象
                GameObject trigger = CreateSphereTrigger(GRIDTYPE_HEXA_MAP, x, z);

                //设置触发器的父物体
                trigger.transform.parent = triggerContainer.transform;

                //设置触发器游戏对象位置
                trigger.transform.position = mapGridPositions[x, z];

                //存储触发器组件信息
                mapGridTriggerArray[x, z] = trigger.GetComponent<TriggerInfo>();

            }
        }

        /*
        //迭代敌方战斗区域的网格位置
        for (int x = 0; x < hexMapSizeX; x++)
        {
            for (int z = hexMapSizeZ - 1; z >= hexMapSizeZ / 2; z--)
            {
                
                //生成辅助网格提示对象
                GameObject indicatorGO = Instantiate(hexaIndicator);

                //设置辅助网格提示位置
                indicatorGO.transform.position = mapGridPositions[x, z];

                //设置辅助网格提示父类
                indicatorGO.transform.parent = indicatorContainer.transform;

                //在数组里存储辅助网格提示
                mapIndicatorArray[x, z] = indicatorGO;
                

                //创建碰撞体触发器游戏对象
                GameObject trigger = CreateSphereTrigger(GRIDTYPE_HEXA_MAP, x, z);

                //设置触发器的父物体
                trigger.transform.parent = triggerContainer.transform;

                //设置触发器游戏对象位置
                trigger.transform.position = mapGridPositions[x, z];

                //存储触发器组件信息
                mapGridTriggerArray[x, z] = trigger.GetComponent<TriggerInfo>();

            }
        }
        */
    }

    /// <summary>
    /// 获取具有准确 y 轴的点
    /// </summary>
    /// <returns></returns>
    public Vector3 GetMapHitPoint(Vector3 p)
    {
        Vector3 newPos = p;

        RaycastHit hit;

        if (Physics.Raycast(newPos + new Vector3(0, 10, 0), Vector3.down, out hit, 15))
        {
            newPos = hit.point;
        }

        return newPos;
    }

    /// <summary>
    /// 创建触发器碰撞器游戏对象并返回它（BoxTrigger）
    /// </summary>
    /// <returns></returns>
    private GameObject CreateBoxTrigger(int type, int x)
    {
        //创建原始游戏对象
        GameObject trigger = new GameObject();

        //添加碰撞体组件
        BoxCollider collider = trigger.AddComponent<BoxCollider>();

        collider.size = new Vector3(2, 0.5f, 2);

        collider.isTrigger = true;

        //添加和存储触发器信息
        TriggerInfo trigerInfo = trigger.AddComponent<TriggerInfo>();
        trigerInfo.gridType = type;
        trigerInfo.gridX = x;

        trigger.layer = LayerMask.NameToLayer("Triggers");

        return trigger;
    }

    /// <summary>
    /// 创建触发器碰撞器游戏对象并返回它（SphereTrigger）
    /// </summary>
    /// <returns></returns>
    private GameObject CreateSphereTrigger(int type, int x, int z)
    {
        //创建原始游戏对象
        GameObject trigger = new GameObject();

        //添加碰撞体组件
        SphereCollider collider = trigger.AddComponent<SphereCollider>();

        collider.radius = 1.4f;

        collider.isTrigger = true;

        //添加和存储触发器信息
        TriggerInfo trigerInfo = trigger.AddComponent<TriggerInfo>();
        trigerInfo.gridType = type;
        trigerInfo.gridX = x;
        trigerInfo.gridZ = z;

        trigger.layer = LayerMask.NameToLayer("Triggers");

        return trigger;
    }


    /// <summary>
    /// 从 triggerinfo 返回辅助网格提示
    /// </summary>
    /// <param name="triggerinfo"></param>
    /// <returns></returns>
    public GameObject GetIndicatorFromTriggerInfo(TriggerInfo triggerinfo)
    {
        GameObject triggerGo = null;

        if(triggerinfo.gridType == GRIDTYPE_OWN_INVENTORY)
        {
            triggerGo = ownIndicatorArray[triggerinfo.gridX];
        }
        else if (triggerinfo.gridType == GRIDTYPE_OPONENT_INVENTORY)
        {
            triggerGo = oponentIndicatorArray[triggerinfo.gridX];
        }
        else if (triggerinfo.gridType == GRIDTYPE_HEXA_MAP)
        {
            triggerGo = mapIndicatorArray[triggerinfo.gridX, triggerinfo.gridZ];
        }


        return triggerGo;
    }

    /// <summary>
    /// 将所有辅助网格提示颜色重置为默认值
    /// </summary>
    public void resetIndicators()
    {
        for (int x = 0; x < hexMapSizeX; x++)
        {
            for (int z = 0; z < hexMapSizeZ / 2; z++)
            {
                mapIndicatorArray[x, z].GetComponent<MeshRenderer>().material.color = indicatorDefaultColor;
            }
        }

        
        for (int x = 0; x < 9; x++)
        {
           ownIndicatorArray[x].GetComponent<MeshRenderer>().material.color = indicatorDefaultColor;
          // oponentIndicatorArray[x].GetComponent<MeshRenderer>().material.color = indicatorDefaultColor;
        }
        
    }

    /// <summary>
    /// 使所有地图辅助网格提示可见
    /// </summary>
    public void ShowIndicators()
    {
        indicatorContainer.SetActive(true);
    }

    /// <summary>
    /// 使所有地图辅助网格提示不可见
    /// </summary>
    public void HideIndicators()
    {
        indicatorContainer.SetActive(false);
    }
}















/*! \mainpage Auto Chess documentation
 * 
* <b>Thank you for purchasing Auto Chess.</b><br>
* <br>For any question don't hesitate to contact me at : asoliddev@gmail.com
* <br>AssetStore Profile : https://assetstore.unity.com/publishers/38620 
* <br>ArtStation Profile : https://asoliddev.artstation.com/
* 
*  \subsection Basics
* Auto Chess complete and fully functional game, <br>
* it has been created with simplicity in mind. <br>
* Great as a starting point to create your own Auto Chess game. <br>
* All the scripts are attached to the Script Gameobject In the Hierarchy window. <br>
* Basic game rules and Chesss can be changed by adjusting public variables. <br>
* Core game changes can be done by changing the source code. <br>
* Source code uses MVC design and can be easly expanded on.
*  
* 
*  \subsection Chesss
* Existing Chesss and ChessTypes are located in the <b>Chesss</b> and <b>ChessTypes</b> folder. <br>
* To Create new Chess or ChessType go to Assets Menu -> Create -> Auto Chess -> Chess or ChessType. <br>
* Chesss can be customised with this two classes from the editor. <br>
* For detailed options check out : Chess and ChessType documentation. <br>
* All Chesss and ChessTypes need to be assigned to the GameData script to be recognised by the ChessShop.
* 
* 
* \subsection Packages
* Auto chess uses Post Processing package for better visuals. <br>
* To install it go to Window Menu -> Package Manager and install Post Processing
* 
*/
