using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：治愈光环逻辑
//***************************************** 
public class HealCircle : Unit
{
    private float destroyTime = 3.2f;
    private float healCd = 1.0f;
    private float healTimer;

    protected override void Start()
    {
        base.Start();
        //Destroy(gameObject, destroyTime);
        Invoke("DeleteObject", destroyTime);
    }

    void Update()
    {
        //if (Time.time-healTimer>=healCd)
        //{
        //    for (int i = 0; i < AttackTragets.Count; i++)
        //    {
        //        if (AttackTragets[i]!=null)
        //        {
        //            AttackTragets[i].Damage(unitInfo.attackValue, this);
        //        }
        //    }
        //    healTimer = Time.time;
        //}
        healTimer += Time.deltaTime;
        if (healTimer >= healCd)
        {
            for (int i = 0; i < FellowUnits.Count; i++)
            {
                if (FellowUnits[i] != null)
                {
                    FellowUnits[i].Damage(unitInfo.attackValue, this);
                }
                else
                {
                    continue;
                }
            }
            healTimer = 0;
        }
    }


    public void DeleteObject()
    {
        //for (int i = 0; i < AttackSourceTragets.Count; i++)
        //{
        //    //将自己从攻击者的攻击列表中移除
        //    AttackSourceTragets[i].AttackTragets.Remove(this);
        //    //攻击者重置目标
        //    //AttackSourceTragets[i].ReSetTraget(this);
        //}
        for (int i = 0; i < AttackTragets.Count; i++)
        {
            AttackTragets[i].AttackSourceTragets.Remove(this);
        }

        for (int i = 0; i < FellowUnits.Count; i++)
        {
            FellowUnits[i].FellowUnits.Remove(this);
        }
        Destroy(gameObject);
    }
}
