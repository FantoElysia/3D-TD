using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//*****************************************
//创建人： Me 
//功能说明：角色血量显示
//***************************************** 
public class CharacterHpSlider : MonoBehaviour
{

    private Camera mainCamera;
    public Slider slider_hp;
    private Unit parentUnit;


    void Start()
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        mainCamera = Camera.main;
        parentUnit = GetComponentInParent<Unit>();
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        slider_hp = parentUnit.isOrange
            ? transform.Find("Slider_Character").GetComponent<Slider>()
            : transform.Find("Slider_Enemy").GetComponent<Slider>();

    }

    private void Update()
    {
        transform.LookAt(transform.position 
            + mainCamera.transform.rotation * Vector3.forward, 
            mainCamera.transform.rotation * Vector3.up);
    }

    /// <summary>
    /// 显示血量
    /// </summary>
    /// <param name="isOrange">人物所属方</param>
    /// <param name="hp">显示的当前血量</param>
    public void ShowHp(bool isOrange,float hp)
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        //gameObject.SetActive(true);
        slider_hp.gameObject.SetActive(true);
        slider_hp.value = hp;
    }
}
