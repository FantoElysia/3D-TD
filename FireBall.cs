using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：火球逻辑
//***************************************** 
public class FireBall : Unit
{
    public Transform createTrans;   //生成位置
    //private float destroyTimer = 5;
    public Vector3 traget;    //目标位置
    private float speed = 10.0f;
    public GameObject hit_FireGo;
    private bool canHit = true;
    public AudioClip fireClip;
    public AudioClip hitClip;

    protected override void Start()
    {
        base.Start();
        if (fireClip)
        {
            GameManager.Instance.PlaySound(fireClip, 0.2f);
        }
        //Destroy(gameObject, destroyTimer);
    }

    void Update()
    {
        Vector3 dec = (traget - transform.position).normalized * speed;
        transform.position += dec * Time.deltaTime;
        if (Vector3.Distance(transform.position,traget)<=0.3f)
        {
            if (AttackTragets.Count>0&&canHit)
            {
                if (hitClip)
                {
                    GameManager.Instance.PlaySound(hitClip, 0.2f);
                }
                for (int i = 0; i < AttackTragets.Count; i++)
                {
                    AttackTragets[i].Damage(unitInfo.attackValue, this);
                }
                Instantiate(hit_FireGo, transform.position, transform.rotation);
                canHit = false;
            }
            //Destroy(gameObject,0.2f);
            Invoke("DeleteObject", 0.2f);
        }
    }

    public void DeleteObject()
    {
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
