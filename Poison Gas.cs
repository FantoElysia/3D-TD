using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：毒气运行逻辑
//***************************************** 
public class PoisonGas : Unit
{
    private float damageTimer;
    private float damageCd = 0.5f;
    private float destroyTime = 3.2f;
    public AudioClip createClip;

    protected override void Start()
    {
        base.Start();
        if (createClip)
        {
            GameManager.Instance.PlaySound(createClip, 0.2f);
        }
        //Destroy(gameObject, destroyTime);
        Invoke("DeleteObject", destroyTime);
    }

    void Update()
    {
        damageTimer += Time.deltaTime;
        if (AttackTragets != null && damageTimer >= damageCd)
        {

            for (int i = 0; i < AttackTragets.Count; i++)
            {
                AttackTragets[i].Damage(unitInfo.attackValue, this);
            }
            damageTimer = 0;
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
