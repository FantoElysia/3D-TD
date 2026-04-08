using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：人物角色
//***************************************** 
public class Character : Unit
{

    public GameObject dieLight; //角色死亡销毁模型效果特效
    public Transform characterModelTrans;

    protected override void Start()
    {
        base.Start();
        switch (unitInfo.id)
        {
            case 8:
            case 9:
            case 11:
                break;
            default:
                unitNavAgent.speed = unitInfo.speed;
                break;
        }

        if (!isOrange)
        {
            unitNavAgent.speed = 0.5f;
        }
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }
        UnitMove();
    }



    protected override void Die(Unit attackUnit)
    {
        base.Die(attackUnit);
        switch (unitInfo.id)
        {
            case 0:
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
            case 10:
                Instantiate(dieLight, transform.position, transform.rotation);
                //Invoke("DestroyUnit", 3.5f);
                break;
            default:
                break;
        }

    }


    public void DestroyUnit()
    {
        Destroy(gameObject);
    }
}
