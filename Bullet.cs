using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：子弹逻辑
//***************************************** 
public class Bullet : MonoBehaviour
{

    private Unit parentUnit;
    public Unit traget;    //目标单位
    private float speed = 7.0f;
    public GameObject hitGo;
    public Vector3 movespeed;



    void Start()
    {
        //Debug.Log("子弹创建成功");
        parentUnit = GetComponentInParent<Unit>();
        Collider sphCollider = GetComponentInChildren<SphereCollider>();
    }

    void Update()
    {
        traget = parentUnit.tragetUnit;
        movespeed = (traget.transform.position - transform.position).normalized * speed;

        Debug.DrawRay(transform.position, movespeed, Color.green);
        if (traget)
        {
            transform.LookAt(traget.transform.position - transform.position);
            transform.position += movespeed * Time.deltaTime;
        }
        else
        {
            Destroy(gameObject, 3.0f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Unit otherunit = other.GetComponent<Unit>();
        if (otherunit && otherunit == traget)
        {
            //Debug.Log("击中目标");
            otherunit.Damage(parentUnit.unitInfo.attackValue, parentUnit);
            Instantiate(hitGo, transform.position,transform.rotation);  //击中特效
            Destroy(gameObject);
        }
        else if (!otherunit)
        {
            Instantiate(hitGo, transform.position, transform.rotation);  //击中特效
            Destroy(gameObject);
        }
    }
}
