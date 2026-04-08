using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：熔岩巨兽行为逻辑
//***************************************** 
public class LavaMonster : MonoBehaviour
{
    private Unit parentUnit;

    void Start()
    {
        parentUnit = GetComponentInParent<Unit>();
        //parentUnit.hasTraget = false;
    }

    void Update()
    {

    } 
}
