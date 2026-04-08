using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//*****************************************
//创建人： Me 
//功能说明：
//***************************************** 
public class EnemyCreateRandom : MonoBehaviour
{
    public GameObject[] RandomEnemy;
    private int MaxEnemyCount = 1;
 
    //private int CurrentEnemyCount = 0;
    void Start()
    {
        int a = Random.Range(0, 20);
        if (a>10)
        {
            InvokeRepeating("CreateEnemy", 8, 10);
        }
        else
        {
            InvokeRepeating("CreateEnemy", 7, 13);
        }
        
    }

    public void CreateEnemy()
    {
        if (GameController.Instance.CurrentEnmeyCount >= MaxEnemyCount)
        {
            return;
        }
        int id = Random.Range(0,8);
        GameController.Instance.CreateUnit(id, RandomEnemy[id], transform.position, false);
        GameController.Instance.CurrentEnmeyCount++;
    }
}
