using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：治愈天使行为逻辑
//***************************************** 
public class HealAngel : MonoBehaviour
{
    public Transform characterModelTrans;   //子弹生成位置
    private float healCD = 10.0f;   //释放治疗光环CD
    private float timer = 0;    //治疗光环计时
    private Unit parentUnit;
    public GameObject healCircleGo;
    public AudioClip healcircleClip;//召唤治愈光环音效

    void Start()
    {
        parentUnit =gameObject.GetComponent<Unit>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        Unit unit_healed = GetFellowHp();
        if (unit_healed && unit_healed.currentHP <= parentUnit.unitInfo.hp * 0.5f)
        {
            if (timer >= healCD)
            {
                if (healcircleClip)
                {
                    GameManager.Instance.PlaySound(healcircleClip, 0.2f);
                }
                GameController.Instance.CreateUnit(11, healCircleGo, unit_healed.transform.position, parentUnit.isOrange);
                //Instantiate(healCircleGo, unit_healed.transform.position, Quaternion.identity);
                timer = 0;
            }
        }
        //if (GetFellowHp() && GetFellowHp().currentHP <= parentUnit.unitInfo.hp * 0.5f)
        //{
        //    Instantiate(healCircleGo, GetFellowHp().transform.position, Quaternion.identity);

        //}
    } 

    /// <summary>
    /// 获取父类Unit中血量最少的友方单位
    /// </summary>
    /// <returns></returns>
    private Unit GetFellowHp()
    {
        List<Unit> healList = new List<Unit>();
        for (int i = 0; i < parentUnit.FellowUnits.Count-1; i++)
        {
            for (int j = i+1; j < parentUnit.FellowUnits.Count; j++)
            {
                if (parentUnit.FellowUnits[i].currentHP>=parentUnit.FellowUnits[j].currentHP)
                {
                    healList.Add(parentUnit.FellowUnits[j]);
                }
            }
        }
        if (healList.Count>0)
        {
            return healList[0];
        }
        else
        {
            return null;
        }

    }
}
