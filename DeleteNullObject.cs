using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：自动销毁没有子物体的空对象
//***************************************** 
public class DeleteNullObject : MonoBehaviour
{

    private float DieCD = 5;
    private float DieTimer = 0;

    void Start()
    {

    }

    void Update()
    {
        if (transform.childCount==0)
        {
            DieTimer += Time.deltaTime;
            if (DieTimer>=DieCD)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            DieTimer = 0;
        }
    } 


}
