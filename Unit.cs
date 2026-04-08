using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
//*****************************************
//创建人： Me 
//功能说明：单位类
//***************************************** 
public class Unit : MonoBehaviour
{
    //基础属性与状态
    public UnitInfo unitInfo;
    public bool isOrange;
    public bool isDead;
    public bool hasTraget;
    public float currentHP;

    //组件
    public Animator unitAni;
    public NavMeshAgent unitNavAgent;
    public CharacterHpSlider hpSlider;

    //其他
    public Unit tragetUnit; //当前攻击目标
    public Unit defaultTragetUnit; //默认攻击目标
    public List<Unit> AttackTragets = new List<Unit>(); //攻击目标列表
    public List<Unit> AttackSourceTragets = new List<Unit>(); //攻击自身目标列表
    public List<Unit> FellowUnits = new List<Unit>();   //周围同伴数组
    public Collider[] colliderList;  //角色身上的碰撞器
    public AudioClip characterDieClip;
    

    protected virtual void Start()
    {
        unitAni = GetComponentInChildren<Animator>();
        unitNavAgent = GetComponent<NavMeshAgent>();
        colliderList = GetComponentsInChildren<Collider>();
        hpSlider = GetComponentInChildren<CharacterHpSlider>();
        
        GetComponentInChildren<SphereCollider>().radius = unitInfo.attackArea * 2;
        //if (GetComponentInChildren<SphereCollider>() && isOrange)
        //{
        //    Debug.Log("得到攻击距离组件");
        //    Debug.Log(GetComponentInChildren<SphereCollider>().radius);
        //    Debug.Log(unitInfo.attackArea);
        //}
        currentHP = unitInfo.hp;    //初始血量
    }

    /// <summary>
    /// 人物移动,每个单位的UpDate调用
    /// </summary>
    protected virtual void UnitMove()
    {
        //有目标锁定
        if (hasTraget)
        {
            //判断目标状态
            if (tragetUnit != null && !tragetUnit.isDead&&unitNavAgent!=null)
            {
                //朝向目标位置移动(使用nav导航移动)
                unitNavAgent.SetDestination(tragetUnit.transform.position);
                JudgmentFromUnitPos(transform.position, tragetUnit.transform.position);
            }
            else
            {
                //重置目标
                ReSetTraget(tragetUnit);
            }
        }
        //无目标锁定
        else
        {
            //获取默认目标位置
            GameController.Instance.UnitGetTragetPos(this,isOrange);
            //如果默认目标不为空，执行逻辑
            if (defaultTragetUnit != null && unitNavAgent != null)
            {
                //朝向默认目标移动
                unitNavAgent.SetDestination(defaultTragetUnit.transform.position);
                JudgmentFromUnitPos(transform.position, defaultTragetUnit.transform.position);
            }
        }
    }
    /// <summary>
    /// 重置并刷新目标(攻击锁定的目标移出射程范围后调用)
    /// </summary>
    /// <param name="unit">移出的目标单位</param>
    public void ReSetTraget(Unit unit)
    {
        AttackTragets.Remove(unit);
        if (unit)
        {
            unit.AttackSourceTragets.Remove(this);
        }
        ClearDeadUnitInList();
        if (AttackTragets.Count > 0)
        {
            SetTraget();
        }
        else
        {
            hasTraget = false;
            tragetUnit = defaultTragetUnit;
            //Debug.Log(unit.unitInfo.id);
            GameController.Instance.UnitGetTragetPos(this,isOrange);
        }
    }

    /// <summary>
    /// 基于两个单位之间距离的逻辑判断
    /// </summary>
    /// <param name="unitPos">自身位置</param>
    /// <param name="tragetPos">目标位置</param>
    public void JudgmentFromUnitPos(Vector3 unitPos,Vector3 tragetPos)
    {
        Vector3 unitpos = new Vector3(unitPos.x, 0, unitPos.z);
        Vector3 tragetpos = new Vector3(tragetPos.x, 0, tragetPos.z);
        //大于单位攻击范围
        if (Vector3.Distance(unitpos, tragetpos) > unitInfo.attackArea)
        {
            //单位的行为逻辑方法
            UnitBehaviour();
        }
        else
        {
            //停止导航移动
            unitNavAgent.isStopped = true;
            //播放攻击动画
            unitAni.SetBool("isWalk", false);
            unitAni.SetBool("isAttack", true);
        }
    }
 
    /// <summary>
    /// 单位行为逻辑
    /// </summary>
    protected virtual void UnitBehaviour()
    {
        if (unitNavAgent.enabled)
        {
            unitNavAgent.isStopped = false;
        }
        unitAni.SetBool("isWalk", true);
        unitAni.SetBool("isAttack", false);
    }

    /// <summary>
    /// 受击逻辑
    /// </summary>
    /// <param name="damageVale">伤害值</param>
    /// <param name="attackUnit">伤害来源方</param>
    public virtual void Damage(int damageValue,Unit attackUnit)
    {
        currentHP -= damageValue;
        if (currentHP>=unitInfo.hp)
        {
            currentHP = unitInfo.hp;
        }
        if (currentHP<=0)
        {
            currentHP = 0;
        }
        //Mathf.Clamp(currentHP, 0, unitInfo.hp);
        hpSlider.ShowHp(isOrange, (float)currentHP / unitInfo.hp);

        if (currentHP<=0)
        {
            Die(attackUnit);
        }
    }

    /// <summary>
    /// 死亡逻辑
    /// </summary>
    /// <param name="attackUnit">击杀者</param>
    protected virtual void Die(Unit attackUnit)
    {
        if (characterDieClip)
        {
            GameManager.Instance.PlaySound(characterDieClip, 0.2f);
        }
        isDead = true;
        if (unitNavAgent!=null&& unitNavAgent.enabled)
        {
            unitNavAgent.isStopped = true;
        } 
        SetColliders(false);    //清除自身所有碰撞器
        attackUnit.ReSetTraget(this);   //将自身从击杀者目标列表移出，并使对方重置锁定目标
        RemoveSelfFromAttackSource();
        unitAni.SetTrigger("Die");  //播放死亡动画
        //Invoke("DelayToDestroy", 5f);

        if (!isOrange)
        {
            GameController.Instance.CurrentEnmeyCount--;
        }
    }

    /// <summary>
    /// 死亡后延迟销毁尸体
    /// </summary>
    public void DelayToDestroy()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// 死亡后将自己从所有攻击者的目标列表中移除，防止除击杀对象以外的对象无法切换目标产生报错
    /// </summary>
    public void RemoveSelfFromAttackSource()
    {

        for (int i = 0; i < AttackSourceTragets.Count; i++)
        {
            //将自己从攻击者的攻击列表中移除
            AttackSourceTragets[i].AttackTragets.Remove(this);
            //攻击者重置目标
            AttackSourceTragets[i].ReSetTraget(this);
        }
        for (int i = 0; i < AttackTragets.Count; i++)
        {
            AttackTragets[i].AttackSourceTragets.Remove(this);
        }

        for (int i = 0; i < FellowUnits.Count; i++)
        {
            FellowUnits[i].FellowUnits.Remove(this);
        }
    }



    /// <summary>
    /// 单位攻击动画帧事件
    /// </summary>
    public virtual void AttackAnimationEvent()
    {
        if (hasTraget)  //若存在攻击目标，看向目标
        {
            transform.LookAt(tragetUnit.transform);
        }
        else   //没有攻击目标，看向默认目标
        {
            transform.LookAt(defaultTragetUnit.transform);
        }
        //判断目标状态
        if (tragetUnit!=null&&tragetUnit.isDead==false&&!tragetUnit.unitInfo.isMagic)
        {
            //对目标造成伤害
            tragetUnit.Damage(unitInfo.attackValue, this);
        }
        else
        {
            ReSetTraget(tragetUnit);
        }


        if (tragetUnit==null&& defaultTragetUnit.isDead)
        {
            hasTraget = false;
            UnitBehaviour();
        }

    }

    /// <summary>
    /// 建筑攻击帧事件
    /// </summary>
    public void TowerAttack()
    {
        if (tragetUnit!=null)
        {
            tragetUnit.Damage(unitInfo.attackValue, tragetUnit);
        }
    }

    /// <summary>
    /// 攻击范围接触检测
    /// </summary>
    /// <param name="other"></param>
    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Unit"))
        {
            if (unitInfo.id==4)
            {
                Building building = other.GetComponentInParent<Building>();
                if (building && building.isOrange != isOrange)
                {
                    //添加进目标列表
                    AttackTragets.Add(building);
                    building.AddAttackerToList(this);
                    SetTraget();
                }
                else
                {
                    return;
                }
            }
            else
            {
                Unit otherunit = other.GetComponentInParent<Unit>();
                if (isOrange != otherunit.isOrange&& !otherunit.unitInfo.isMagic)
                {
                    //添加进目标列表
                    AttackTragets.Add(otherunit);
                    otherunit.AddAttackerToList(this);
                    SetTraget();
                }
                else if(isOrange==otherunit.isOrange)
                {
                    FellowUnits.Add(otherunit); //添加进友方列表

                }
            }

        }
    }

    /// <summary>
    /// 锁定的攻击目标移出射程检测，执行逻辑
    /// </summary>
    /// <param name="other"></param>
    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Unit"))
        {
            Unit otherunit = other.GetComponentInParent<Unit>();
            if (isOrange != otherunit.isOrange && tragetUnit == otherunit && otherunit != null)
            {
                ReSetTraget(otherunit);
            }
            if (isOrange==otherunit.isOrange)
            {
                FellowUnits.Remove(otherunit);
            }
        }
    }

    /// <summary>
    /// 设置单位挂在的所有碰撞器的激活状态，防止死亡后影响其他单位判定
    /// </summary>
    /// <param name="state"></param>
    public void SetColliders(bool state)
    {
        for (int i = 0; i < colliderList.Length; i++)
        {
            colliderList[i].enabled = state;
        }
    }

    /// <summary>
    /// 受到攻击后，将伤害来源对象加入到自己的伤害来源对象列表中
    /// </summary>
    /// <param name="unit">伤害来源</param>
    public void AddAttackerToList(Unit unit)
    {
        AttackSourceTragets.Add(unit);
    }

    /// <summary>
    /// 清除目标列表中已死亡的对象（角色对象死亡后会删除该物体，不清除死亡物体系统会报错）
    /// </summary>
    public void ClearDeadUnitInList()
    {
        //目标列表中需要清除的对象索引
        List<int> clearlist = new List<int>();
        //遍历目标数组，检查每个对象
        for (int i = 0; i < AttackTragets.Count; i++)
        {
            if (AttackTragets[i]==null||AttackTragets[i].isDead)
            {
                clearlist.Add(i);
            }
        }

        for (int i = 0; i < clearlist.Count; i++)
        {
            try
            {
                if (clearlist[i] < AttackTragets.Count && AttackTragets[clearlist[i]] == null)
                {
                    AttackTragets.RemoveAt(clearlist[i]);

                }
                //else
                //{
                //    continue;
                //}
            }
            catch (System.Exception)
            {
                Debug.Log("有错误"+clearlist[i]);
                Debug.Log("目标数组长度：" + AttackTragets.Count);
                throw;
            }
            finally
            {
                
            }
        }
        clearlist.Clear();
    }

    /// <summary>
    /// 设置锁定目标(默认最短距离)
    /// </summary>
    private void SetTraget()
    {
        float minDis = Mathf.Infinity;  //最小距离
        Unit u = null;  //锁定单位的临时变量
        if (AttackTragets == null)
        {
            return;
        }
        for (int i = 0; i < AttackTragets.Count; i++)
        {
            if (AttackTragets[i]!=null)
            {
                float dis = Vector3.Distance(transform.position, AttackTragets[i].transform.position);
                if (dis < minDis)
                {
                    minDis = dis;
                    u = AttackTragets[i];
                }
            }
            else
            {
                continue;
            }

        }
        if (u!=null)
        {   
            tragetUnit = u;
            hasTraget = true;
        }
        else
        {
            return;
        }
    }
}


/// <summary>
/// 单位信息
/// </summary>
public struct UnitInfo
{
    public int id;
    public string unitName;
    public int cost;
    public float hp;
    public float attackArea;
    public float speed;
    public int attackValue;
    public bool canCreateAnywhere;
    public bool isMagic;
}
