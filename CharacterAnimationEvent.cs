using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：角色动画帧事件
//***************************************** 
public class CharacterAnimationEvent : MonoBehaviour
{
    public Unit unit;   //父类对象上的unit脚本
    public GameObject bulletGo;
    public AudioClip createbulletClip;
    public AudioClip hitClip;
    public AudioClip dieClip;

    void Start()
    {
        unit = GetComponentInParent<Unit>();
        unit.characterDieClip = dieClip;
    }

    /// <summary>
    /// 人物攻击帧事件
    /// </summary>
    private void AttackEvent()
    {
        unit.AttackAnimationEvent();
        if (hitClip)
        {
            GameManager.Instance.PlaySound(hitClip, 0.2f);
        }

        if (unit.unitInfo.id == 1)
        {
            int canShoot = Random.Range(0, 10);
            //Debug.Log(canShoot);
            if (canShoot % 2 == 0)
            {
                Vector3 dec = unit.GetComponent<HealAngel>().characterModelTrans.position;
                if (createbulletClip)
                {
                    GameManager.Instance.PlaySound(createbulletClip, 0.2f);
                }
                GameObject bullet = Instantiate(bulletGo, dec, Quaternion.identity);
                bullet.transform.SetParent(unit.transform);
            }
        }
    }


    

    /// <summary>
    /// 建筑攻击事件
    /// </summary>
    private void TowerAttackEvent()
    {
        unit.TowerAttack();
    }

    /// <summary>
    /// 人物死亡帧事件
    /// </summary>
    private void DieEvent()
    {
        Building kingBuilding = GetComponentInParent<Building>();

        if (!kingBuilding)
        {
            Destroy(transform.parent.gameObject);
        }
        else
        {
            Destroy(transform.gameObject);
            if (kingBuilding.isKing)
            {
                Time.timeScale = 0;
            }
        }

        //Destroy(gameObject);
    }



}
