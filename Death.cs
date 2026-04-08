using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：死神角色运行逻辑
//***************************************** 
public class Death : MonoBehaviour
{
    public GameObject SkeletonGo;
    private Vector3[] skeletonTrans = new Vector3[3];
    private float createCD = 2.5f;
    private float createTimer = 2.0f;
    private int currentskeletonCount = 0;
    private int MaxskeletonCount = 3;
    private bool isOrange;
    public AudioClip callskeletonClip;

    void Start()
    {
        //Vector3 trans1 = transform.position + Vector3.right;
        //Vector3 trans2 = transform.position + Vector3.left;
        //Vector3 trans3 = transform.position + Vector3.back;
        //skeletonTrans[0] = transform.position + Vector3.right;
        //skeletonTrans[1] = transform.position + Vector3.left;
        //skeletonTrans[2] = transform.position + Vector3.back;
        isOrange = GetComponentInParent<Unit>().isOrange;
    }

    void Update()
    {
        skeletonTrans[0] = transform.position + Vector3.right;
        skeletonTrans[1] = transform.position + Vector3.left;
        skeletonTrans[2] = transform.position + Vector3.back;
        createTimer += Time.deltaTime;
        if (createTimer>=createCD)
        {
            for (int i = 0; i < skeletonTrans.Length; i++)
            {
                if (currentskeletonCount<MaxskeletonCount)
                {
                    if (callskeletonClip)
                    {
                        GameManager.Instance.PlaySound(callskeletonClip, 0.2f);

                    }
                    GameController.Instance.CreateUnit(10, SkeletonGo, skeletonTrans[i], isOrange);
                    currentskeletonCount++;
                }
                else
                {
                    break;
                }
            }
            createTimer = 0;
        }
    } 
}
