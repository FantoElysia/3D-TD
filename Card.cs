using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
//*****************************************
//创建人： Me 
//功能说明：卡牌功能
//***************************************** 
public class Card : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    
    public int id;  //卡牌ID
    public Button button;   //卡牌图片上的按钮组件
    public Vector3 initPos;    //卡牌在面板上的位置
    public int initID;    //卡牌在面板上的位置ID
    public Vector3 initSca;   //卡牌初始缩放
    public Tween tween;   //卡牌上移 动画
    private bool isDraging;    //是否拖拽
    private bool showModel;    //是否显示模型
    public GameObject ModelShowedGo;    //要显示的模型
    public GameObject[] ModelCreated;   //要生成的模型
    public Text NameText;    //角色名称文本
    public GameObject MagicCircleGo;    //魔法光圈物体
    private Camera cam;    //
    public int posId;   //当前面板上的位置ID
    public bool canCreateAnywhere;
    public bool canuseCard = true; //
    public AudioClip usecardClip;   //使用卡牌的音效

    private void Awake()
    {
        button = transform.GetChild(0).GetComponent<Button>();
        cam = Camera.main;
        
    }
    void Start()
    {
        canCreateAnywhere = GameController.Instance.unitinfos[id].canCreateAnywhere;
    }

    void Update()
    {
        //实时更新卡牌是否可交互
        button.interactable = GameController.Instance.CanUseCard(id);
    }

    /// <summary>
    /// 保存卡牌在面板上的位置
    /// </summary>
    public void SetInitPos()
    {
        initPos = transform.localPosition;
        initSca = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable)
        {
            return;
        }
        if (!isDraging)
        {
            tween = transform.DOLocalMove(initPos + new Vector3(0, 50, 0), 0.1f);
        }

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!button.interactable)
        {
            return;
        }
        if (!isDraging)
        {
            tween.Pause();
            transform.localPosition = initPos;
        }

    }
    //进入拖拽
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!button.interactable)
        {
            return;
        }
        tween.Pause();
        isDraging = true;
    }
    //拖拽中
    public void OnDrag(PointerEventData eventData)
    {
        if (!button.interactable)
        {
            return;
        }
        UIManager.Instance.ShowCancelPanel(true);  //显示取消使用面板     
        if (!canCreateAnywhere)
        {
            UIManager.Instance.ShowCantUsePanel(true); //显示禁止放置卡牌面板
        }


        //切换坐标系，将鼠标屏幕坐标转换为局部平面坐标
        Vector2 cardPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle
            (transform.parent.GetComponent<RectTransform>(),
            Input.mousePosition, null, out cardPos);
        transform.localPosition = cardPos;


        //卡牌与模型两形态切换
        if (showModel)
        {
            //模型状态
            float scale = Mathf.Clamp(((transform.localPosition.y - initPos.y) - 200) / 200, 0, 1);
            ModelShowedGo.transform.position = ScreenPointToWorldPoint(transform.position, 3.24f);
            ModelShowedGo.transform.localScale = Vector3.one * scale;
            if (ModelShowedGo.transform.localScale.x <= 0) //模型状态切换为卡牌状态
            {
                showModel = false;

                button.gameObject.SetActive(true);
                NameText.gameObject.SetActive(false);
                if (id<8)
                {
                    ModelShowedGo.gameObject.SetActive(false);
                    ModelShowedGo.transform.GetChild(id).gameObject.SetActive(false);
                }else if (id>=8&&id!=10)
                {
                    MagicCircleGo.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            //卡牌状态
            float scale = Mathf.Clamp((200 - (transform.localPosition.y - initPos.y)) / 200, 0, 1);
            button.transform.localScale = Vector3.one * scale;
            if (button.transform.localScale.x <= 0) //卡牌状态切换模型状态
            {
                showModel = true;
                button.gameObject.SetActive(false);
                NameText.gameObject.SetActive(true);
                if (id<8)
                {
                    ModelShowedGo.gameObject.SetActive(true);
                    ModelShowedGo.transform.GetChild(id).gameObject.SetActive(true);
                }else if (id >= 8&&id!=10)
                {
                    MagicCircleGo.gameObject.SetActive(true);
                }
            }
        }
    }
    //拖拽结束
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!button.interactable)
        {
            return;
        }
        UIManager.Instance.ShowCantUsePanel(false);//隐藏禁止放置卡牌面板

        if (showModel)
        {
            //射线检测判断及生成模型  
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit[] hits = Physics.RaycastAll(ray);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].collider.CompareTag("Cancel"))
                {
                    CardInitializeState();
                    UIManager.Instance.ShowCancelPanel(false);
                    return;
                }
            }
            if (!canCreateAnywhere&&hits.Length>0)
            {
                for (int i = 0; i < hits.Length; i++)
                {

                    if (hits[i].collider.CompareTag("CantClick"))
                    {

                        CardInitializeState();
                        return;
                    }
                }
            }

            UseCard(hits);
        }
        else
        {
            CardInitializeState();
        }


        #region
        //for (int i = 0; i < hits.Length; i++)
        //{
        //    RaycastHit hit = hits[i];
        //    if (hit.collider.tag=="CantClick")
        //    {
        //        canuseCard = false;
        //        break;
        //    }
        //}
        //if (canuseCard)
        //{
        //    for (int i = 0; i < hits.Length; i++)
        //    {
        //        RaycastHit hit = hits[i];
        //        if (hit.collider.tag == "Plane")
        //        {
        //            //canuseCard = true;
        //            UseCard(hit.point);
        //            break;
        //        }
        //    }
        //}
        //else
        //{
        //    CardInitializeState();
        //}
        #endregion
        UIManager.Instance.ShowCancelPanel(false);//隐藏取消使用面板

    }

    /// <summary>
    /// 屏幕坐标系转为世界坐标系
    /// </summary>
    /// <param name="screenPoint">屏幕坐标系</param>
    /// <param name="planeDis_z">z轴方向的距离</param>
    /// <returns></returns>
    public Vector3 ScreenPointToWorldPoint(Vector2 screenPoint, float planeDis_z)
    {
        return cam.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, planeDis_z));
    }

    /// <summary>
    /// 卡牌的初始状态
    /// </summary>
    private void CardInitializeState()
    {
        showModel = false;
        button.gameObject.SetActive(true);
        NameText.gameObject.SetActive(false);
        ModelShowedGo.gameObject.SetActive(false);
        MagicCircleGo.gameObject.SetActive(false);
        button.transform.localScale = initSca;
        transform.DOLocalMove(initPos, 0.2f).OnComplete(() => { isDraging = false; });
    }

    /// <summary>
    /// 使用卡牌
    /// </summary>
    /// <param name="hits"></param>
    public void UseCard(RaycastHit[] hits)
    {
        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit hit = hits[i];
            if (hit.collider.CompareTag("Plane"))//人物卡牌
            {
                //消耗能量值
                GameController.Instance.UseEnergy(id);
                //生成模型
                GameController.Instance.CreateUnit(id, ModelCreated[id], hit.point);
                //生成模型成功，销毁卡牌
                DestroyCard();
                //补充卡牌
                UIManager.Instance.AssumeCard(posId);
            }
            else
            {
                CardInitializeState();
            }
        }

    }

    /// <summary>
    /// 使用卡牌后销毁卡牌
    /// </summary>
    public void DestroyCard()
    {
        UIManager.Instance.RemoveCard(id);  //移出ID数组
        Destroy(gameObject);    //摧毁自身物体

    }

    private void OnDisable()
    {
        DOTween.KillAll();

    }
}
