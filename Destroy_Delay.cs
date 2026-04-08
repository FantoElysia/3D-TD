using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：延时销毁物体
//***************************************** 
public class Destroy_Delay : MonoBehaviour
{

    private float Des_hitLight = 0.3f;
    void Start()
    {
        Destroy(gameObject, Des_hitLight);
    }

    void Update()
    {

    } 
}
