using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：建筑
//***************************************** 
public class Building : Unit
{
    public bool isKing;
    public GameObject boom; //建筑爆炸效果
    public Transform ChildTrans; //
    private Quaternion defaultRot;
    private float attackCD = 1.5f;
    private float attackTimer;
    public AudioClip hitClip;
    public AudioClip kinghitClip;
    public AudioClip destroyClip;


    protected override void Start()
    {

        unitInfo = GameController.Instance.unitinfos[12];
        if (isKing)
        {
            SetColliders(false);
            unitInfo.hp += 50;
            unitInfo.attackArea += 0.12f;
            unitInfo.attackValue += 2;
            //GetComponent<Building>().enabled = false;
        }
        //Debug.Log("建筑创建成功");
        ChildTrans = transform.GetChild(0);
        defaultRot = ChildTrans.rotation;
        base.Start();
        
        //Invoke("Fun", 0.5f);
    }
    private void Fun()
    {
        Instantiate(boom, transform.position, transform.rotation);
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }
        AttackAnimationEvent();
    }

    /// <summary>
    /// 建筑攻击方法
    /// </summary>
    public override void AttackAnimationEvent()
    {
        if (hasTraget)
        {
            if (!tragetUnit.isDead &&
                    Vector3.Distance(transform.position, tragetUnit.transform.position)
                    <= unitInfo.attackArea)
            {
                Vector3 dir = new Vector3
                    (tragetUnit.transform.position.x,
                    transform.position.y,
                    tragetUnit.transform.position.z);
                ChildTrans.LookAt(dir);
                if (Time.time - attackTimer >= attackCD)
                {
                    attackTimer = Time.time;

                    //Debug.DrawRay(ChildTrans.position, dir, Color.green, 100);
                    unitAni.SetBool("TowerAttack", true);
                    if (tragetUnit != null && tragetUnit.isOrange != isOrange)
                    {
                        if (hitClip&&!isKing)
                        {
                            GameManager.Instance.PlaySound(hitClip, 0.2f);
                        }
                        if (kinghitClip&&isKing)
                        {
                            GameManager.Instance.PlaySound(kinghitClip, 0.2f);
                        }
                        tragetUnit.Damage(unitInfo.attackValue, this);
                    }
                    else
                    {
                        return;
                    }
                }
            }

        }
        else
        {
            ChildTrans.rotation = defaultRot;
            unitAni.SetBool("TowerAttack", false);
        }
    }

    /// <summary>
    /// 建筑死亡
    /// </summary>
    /// <param name="attackUnit">攻击方</param>
    protected override void Die(Unit attackUnit)
    {
        base.Die(attackUnit);
        //Destroy(unitAni.gameObject);
        transform.GetChild(1).gameObject.SetActive(false);
        Instantiate(boom, transform.position, transform.rotation);  //生成爆炸效果
        if (destroyClip)
        {
            GameManager.Instance.PlaySound(destroyClip, 0.2f);
        }
        transform.GetChild(2).gameObject.SetActive(true);
        if (isKing)
        {
            //游戏结束
            if (!isOrange)
            {
                StartCoroutine(RealTimer(1.5f,ShowVictory));
            }
            else
            {
                StartCoroutine(RealTimer(1.5f, ShowGameOver));
            }

        }
        else
        {

            GameController.Instance.AwakeKing(isOrange);
        }
    }

    /// <summary>
    /// 显示胜利面板
    /// </summary>
    public void ShowVictory()
    {
        UIManager.Instance.ShowVictoryPanel();
    }

    /// <summary>
    /// 显示失败面板
    /// </summary>
    public void ShowGameOver()
    {
        UIManager.Instance.ShowGameOverPanel();
    }

    /// <summary>
    /// 协程计时器——RealTime
    /// </summary>
    /// <param name="time">需要计时的时间</param>
    /// <param name="act">时间到了之后执行的方法</param>
    /// <returns></returns>
    IEnumerator RealTimer(float time,Action act)
    {
        Time.timeScale = 0.3f;
        float lastTime = 0;
        float currentTime = 0;
        float deltaTime = 0;
        float progressTime = 0;
        while (true)
        {
            lastTime = Time.realtimeSinceStartup;
            yield return null;
            currentTime = Time.realtimeSinceStartup;
            deltaTime = currentTime - lastTime;
            progressTime += deltaTime;
            if (progressTime>=time)
            {
                act();
                break;
            }
        }
    }
}
