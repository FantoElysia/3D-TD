using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//*****************************************
//创建人： Me 
//功能说明：游戏控制逻辑
//***************************************** 
public class GameController : MonoBehaviour
{
    public static GameController Instance;

    //能量值恢复
    public float energyTimer;
    //倒计时初始
    public float LeftTimer;
    //我方单位列表
    public List<UnitInfo> unitinfos;
    //橙色方建筑
    public Building[] orangeBuildings;
    //蓝色方建筑
    public Building[] blueBuildings;
    //当前场上存在敌人数量
    public int CurrentEnmeyCount = 0;
    //火球生成位置
    public Transform[] fireCreateTrans;


    private void Awake()
    {
        if (Instance==null)
        {
            Instance = this;
            
        }
        else
        {
            Destroy(gameObject);
        }

        unitinfos = new List<UnitInfo>()
        {
            new UnitInfo(){ id=0,unitName="精灵弓箭手",cost=3,hp=10,attackArea=1.8f,speed=1,attackValue=2},
            new UnitInfo(){ id=1,unitName="治愈天使",cost=4,hp=10,attackArea=1,speed=0.8f,attackValue=1},
            new UnitInfo(){ id=2,unitName="三头狼",cost=6,hp=15,attackArea=1.2f,speed=0.7f,attackValue=3},
            new UnitInfo(){ id=3,unitName="堕天使",cost=6,hp=12,attackArea=1.3f,speed=1.2f,attackValue=2},
            new UnitInfo(){ id=4,unitName="熔岩巨兽",cost=4,hp=30,attackArea=1.2f,speed=0.7f,attackValue=4},
            new UnitInfo(){ id=5,unitName="弓箭手兄弟",cost=5,hp=10,attackArea=2,speed=1,attackValue=2},
            new UnitInfo(){ id=6,unitName="装甲熊军团",cost=7,hp=10,attackArea=1,speed=0.8f,attackValue=1},
            new UnitInfo(){ id=7,unitName="死神",cost=6,hp=10,attackArea=1.7f,speed=1.2f,attackValue=3},
            new UnitInfo(){ id=8,unitName="毒瘟疫",cost=4,attackArea=0.5f,speed=0,attackValue=1,canCreateAnywhere=true,isMagic=true},
            new UnitInfo(){ id=9,unitName="大火球",cost=4,attackArea=0.4f,speed=18,attackValue=4,canCreateAnywhere=true,isMagic=true},
            new UnitInfo(){ id=10,unitName="骷髅怪",cost=0,hp=8,attackArea=0.7f,speed=1,attackValue=1},
            new UnitInfo(){ id=11,unitName="治疗光环",cost=0,attackArea=0.5f,speed=0,attackValue=-2,isMagic=true},
            new UnitInfo(){ id=12,unitName="防御塔",cost=0,hp=70,attackArea=2.2f,speed=0,attackValue=3},
        };
    }

    void Start()
    {
        LeftTimer = 300;
    }

    void Update()
    {

        if (energyTimer < 10)
        {
            energyTimer += Time.deltaTime;
            UIManager.Instance.ChangeEnergy();
        }
        if (LeftTimer > 0)
        {
            LeftTimer -= Time.deltaTime;
            UIManager.Instance.ChangeLeftTime((int)LeftTimer / 60, (int)LeftTimer % 60);
        }
        else  //时间到，游戏结束
        {
            UIManager.Instance.ShowGameOverPanel();

        }

    } 

    /// <summary>
    /// 判断卡牌是否可以使用
    /// </summary>
    /// <param name="id">卡牌ID</param>
    /// <returns></returns>
    public bool CanUseCard(int id)
    {
        return unitinfos[id].cost <= energyTimer;
    }

    /// <summary>
    /// 消耗能量值
    /// </summary>
    /// <param name="id">卡牌ID</param>
    public void UseEnergy(int id)
    {
        energyTimer -= unitinfos[id].cost;
    }

    /// <summary>
    /// 单位获取默认目标位置,即对立方建筑单位（unit脚本只能写每个单位的行为逻辑，无法获取到局内地图信息，故写到此脚本中）
    /// </summary>
    /// <param name="unit">需要获取目标的单位</param>
    /// <param name="isOrange">所属阵营</param>
    public void UnitGetTragetPos(Unit unit,bool isOrange)
    {
        //Building testBuilding = unit.GetComponent<Building>();
        if (!unit.gameObject.GetComponent<Building>()&&!unit.unitInfo.isMagic)  //判断是否为建筑单位
        {
            //玩家对立建筑
            Building[] buildings = isOrange ? blueBuildings : orangeBuildings;
            //根据国王存活状态实现单位人物目标锁定
            if (!buildings[0])  //国王死亡
            {
                return;
            }
            else  //国王仍存
            {
                //根据人物单位与国王x轴位置比较锁定防御塔目标
                int index = unit.transform.position.x <= buildings[0].transform.position.x ? 1 : 2;
                if (buildings[index].isDead)    //防御塔崩塌，进攻国王
                {
                    unit.defaultTragetUnit = buildings[0];
                }
                else
                {
                    unit.defaultTragetUnit = buildings[index];
                }
            }
        }
        else
        {
            return;
        }
  
    }

    /// <summary>
    /// 唤醒国王
    /// </summary>
    /// <param name="isOrange">所属方</param>
    public void AwakeKing(bool isOrange)
    {
        Building[] buildings = isOrange ? orangeBuildings : blueBuildings;
        string orangeKing = "我方国王已觉醒";
        string blueKing = "敌方国王已觉醒";
        string str = isOrange ? orangeKing : blueKing;
        Debug.Log(str);
        buildings[0].enabled = true;
        buildings[0].SetColliders(true);
    }

    /// <summary>
    /// 创造Unit单位
    /// </summary>
    /// <param name="id">单位ID</param>
    /// <param name="Go">要生成的模型</param>
    /// <param name="pos">生成位置</param>
    /// <param name="rot">生成模型旋转四元数</param>
    /// <param name="isOrange">所属方（默认为橙色方）</param>
    public void CreateUnit(int id, GameObject Go, Vector3 pos, bool isOrange = true)
    {
        //生成人物模型
        GameObject go = Instantiate(Go);
        //初始化人物信息
        switch (id)
        {
            case 0:
            case 1:
            case 2:
            case 3:
            case 4:
            case 7:
            case 8:
            case 10:
            case 11:
                Unit unit = go.GetComponent<Unit>();
                unit.isOrange = isOrange;
                unit.unitInfo = unitinfos[id];
                go.transform.position = pos;
                break;
            case 5:
            case 6:
                for (int i = 0; i < go.transform.childCount; i++)
                {
                    Unit uni = go.transform.GetChild(i).GetComponent<Unit>();
                    uni.isOrange = isOrange;
                    uni.unitInfo = unitinfos[id];
                }
                go.transform.position = pos;
                break;
            case 9:
                Unit fireball = go.GetComponent<Unit>();
                fireball.isOrange = isOrange;
                fireball.gameObject.GetComponent<FireBall>().traget = pos;
                fireball.unitInfo = unitinfos[id];
                go.transform.position = isOrange ? fireCreateTrans[0].position : fireCreateTrans[1].position;
                break;
            default:
                break;
        }
        if (!isOrange)
        {
            //敌方人物初始旋转
            go.transform.rotation = new Quaternion(0, 1, 0, 180);
        }
    }

}
