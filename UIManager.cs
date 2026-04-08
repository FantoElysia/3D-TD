using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
//*****************************************
//创建人： Me 
//功能说明：UI功能管理——游戏场景
//***************************************** 
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    //能量值文本
    public Transform Tex_Energy_Trans;
    //能量条组件
    public Transform Sli_Energy_Trans;
    //倒计时文本
    public Transform Tex_LeftTimeNum;
    //卡牌ID数组
    public List<int> CardIDList = new List<int>();
    //卡牌ID数组最大值
    private int MaxCardIDCount = 10;
    //卡牌可使用状态图片数组
    public Sprite[] CardImageList;
    //卡牌不可使用状态图片数组
    public Sprite[] CardDisableImageList;
    //生成的卡牌预制体
    public GameObject CardPre;
    //下一张卡牌的生成位置
    public Transform NextImage_Trans;
    //装载卡牌的面板位置
    public Transform TelaBoard_Trans;
    //卡牌在面板上的位置
    public Transform[] BoardCard_Trans;
    //当前生成卡牌数量
    public int currentCardCount = 0;
    //面板上最多存放卡牌数量
    private int MaxCardCount = 4;
    //卡牌使用区域
    public GameObject CantUseArea;
    //游戏结束面板
    public GameObject EndPanel;
    //游戏结束宝箱面板
    public GameObject ChestPanel;
    //游戏开始时的倒计时面板
    public GameObject StartLeftTimePanel;
    //规则面板
    public GameObject RulePanel;
    //规则按钮
    public Button ruleButton;
    //取消使用卡牌面板
    public GameObject cancelUsePanel;
    public AudioClip[] battleAudios;

    public AudioClip victoryClip;
    public AudioClip loseClip;
    public List<Collider> cardrayhits = new List<Collider>();
    public GameObject errer;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        //int i = Random.Range(0, 3);
        GameManager.Instance.PlayMusic(battleAudios[Random.Range(0,3)], 0.3f, true);
        ChestPanel.SetActive(false);
        ShowCancelPanel(false);
        ShowCantUsePanel(false);
        StartLeftTimePanel.SetActive(true); //显示开始倒计时面板
        Time.timeScale = 0;
        
        Tex_Energy_Trans = transform.Find("Tex_Energy");
        Sli_Energy_Trans = transform.Find("Sli_Energy");
        Tex_LeftTimeNum = transform.Find("Ima_LeftTime").Find("Tex_LeftTimeNum");
        TelaBoard_Trans = transform.Find("Ima_Tela");
        NextImage_Trans = TelaBoard_Trans.Find("Trans_NextIma");
        ruleButton.onClick.AddListener(ShowRulePanel);
        CreateCardRandom();
    }

    void Update()
    {
        
    } 

    /// <summary>
    /// 改变能量值
    /// </summary>
    public void ChangeEnergy()
    {
        Tex_Energy_Trans.GetComponent<Text>().text = ((int)GameController.Instance.energyTimer).ToString();
        Sli_Energy_Trans.GetComponent<Slider>().value = GameController.Instance.energyTimer / 10;
    }

    /// <summary>
    /// 改变倒计时
    /// </summary>
    /// <param name="min"></param>
    /// <param name="sec"></param>
    public void ChangeLeftTime(int min,int sec)
    {
        string time = min.ToString() + ":" + sec.ToString();
        Tex_LeftTimeNum.GetComponent<Text>().text = time;
    }

    /// <summary>
    /// 随机生成卡牌
    /// </summary>
    private void CreateCardRandom()
    {
        if (currentCardCount > MaxCardCount)
        {
            return;
        }
        int randomid = Random.Range(0,10);
        //判断ID是否重复
        while (CardIDList.Contains(randomid))
        {
            randomid = Random.Range(0, 10);
        }
        //判断ID列表是否已满
        if (CardIDList.Count < MaxCardIDCount)
        {
            CardIDList.Add(randomid);
            //在下一张卡牌显示处生成
            InitializeNextCard(randomid);
        }
        else
        {
            return;
        }
        
    }
    //下一张卡牌位置生成卡牌
    public void InitializeNextCard(int cardid)
    {
        //在下一张卡牌显示处生成卡牌
        GameObject cardgo = Instantiate(CardPre, NextImage_Trans);
        cardgo.transform.localPosition = Vector3.zero;
        //生成的卡牌ID
        cardgo.transform.GetComponent<Card>().id = cardid;

        //生成的卡牌图像显示
        cardgo.transform.GetChild(0).transform.GetComponent<Image>().sprite = CardImageList[cardid];
        //设置卡牌不可使用形态
        Button but = cardgo.transform.GetChild(0).GetComponent<Button>();
        SpriteState ss = but.spriteState;
        ss.disabledSprite = CardDisableImageList[cardid];
        but.spriteState = ss;

        if (currentCardCount < MaxCardCount)
        {

            MoveCard(currentCardCount);
            //currentCardCount++;
        }
    }

    /// <summary>
    /// 移动卡牌
    /// </summary>
    public void MoveCard(int terminalID)
    {

        currentCardCount++;
        //卡牌移动至装载面板
        Transform trans = NextImage_Trans.GetChild(0);
        trans.GetComponent<Card>().posId = terminalID;  //卡牌位置ID
        trans.SetParent(TelaBoard_Trans);
        trans.DOScale(Vector3.one, 0.2f);    //改变缩放
        trans.DOLocalMove(BoardCard_Trans[terminalID].localPosition, 0.2f)
            .OnComplete(() => { AfterCompleteMove(trans); });
        
    }

    public void AfterCompleteMove(Transform trans)
    {
        //记录卡牌位置
        trans.transform.GetComponent<Card>().SetInitPos();

        CreateCardRandom();
    }

    /// <summary>
    /// 移除卡牌ID
    /// </summary>
    /// <param name="id">卡牌ID</param>
    public void RemoveCard(int id)
    {
        CardIDList.Remove(id);
    }

    /// <summary>
    /// 显示卡牌使用区域
    /// </summary>
    /// <param name="isShow">是否显示</param>
    public void ShowCantUsePanel(bool isShow)
    {
        if (isShow)
        {
            CantUseArea.SetActive(true);    //显示不可使用卡牌区域
        }
        else
        {
            CantUseArea.SetActive(false);
        }
    }

    /// <summary>
    /// 使用并消耗卡牌
    /// </summary>
    /// <param name="transID">新卡牌移动的终点坐标位置</param>
    public void AssumeCard(int transID)
    {
        currentCardCount--;
        MoveCard(transID);
    }

    /// <summary>
    /// 展示胜利面板
    /// </summary>
    public void ShowVictoryPanel()
    {
        if (EndPanel.transform.parent.gameObject.activeSelf)
        {
            GameManager.Instance.PlaySound(victoryClip,0.5f);
            EndPanel.SetActive(true);
            EndPanel.transform.GetChild(0).gameObject.SetActive(true);//胜利UI
            EndPanel.transform.GetChild(1).gameObject.SetActive(false);//失败UI
            EndPanel.transform.GetChild(2).gameObject.SetActive(false);//提示文字
            //开启协程计时,1.5秒后显示全屏按钮
            StartCoroutine(ShowEndPanelButton());
        }
        else
        {
            EndPanel.transform.parent.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 展示失败面板
    /// </summary>
    public void ShowGameOverPanel()
    {
        //GameManager.Instance.PlaySound(loseClip, 0.2f);

        if (EndPanel.gameObject.activeSelf)
        {
            EndPanel.SetActive(true);
            EndPanel.transform.GetChild(0).gameObject.SetActive(false);//胜利UI
            EndPanel.transform.GetChild(1).gameObject.SetActive(true);//失败UI
            EndPanel.transform.GetChild(2).gameObject.SetActive(false);//提示文字
            //开启协程计时,1.5秒后显示全屏按钮
            StartCoroutine(ShowEndPanelButton());
            //Time.timeScale = 0;

        }
        else
        {
            EndPanel.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 协程——计时并激活结束面板全屏按钮（使用realtimeSinceStartup）
    /// </summary>
    /// <returns></returns>
    IEnumerator ShowEndPanelButton()
    {
        //GameManager.Instance.PlaySound(loseClip, 0.5f);

        Time.timeScale = 0;
        float lastTime = 0;//上一帧时间
        float currentTime = 0;//当前帧时间
        float deltaTime = 0;//相邻两帧的时间差
        float progressTime = 0;//从开启协程到现在所运行帧数的总时间
        while (true)
        {
            lastTime = Time.realtimeSinceStartup;
            yield return null;//保存lastTime
            currentTime = Time.realtimeSinceStartup;
            deltaTime = currentTime - lastTime;
            progressTime += deltaTime;
            //Debug.Log(progressTime);
            if (progressTime>=1.5f)
            {
                ShowScreenButton();

                break;//目标达成，跳出循环
            }
        }

    }

    /// <summary>
    /// 激活结束面板的全屏按钮
    /// </summary>
    public void ShowScreenButton()
    {
        //Time.timeScale = 1;
        EndPanel.GetComponent<Button>().interactable = true;
        EndPanel.transform.GetChild(2).gameObject.SetActive(true);
        EndPanel.GetComponent<Button>().onClick.AddListener(ShowChest);
    }
    /// <summary>
    /// 显示结算宝箱面板
    /// </summary>
    public void ShowChest()
    {
        ChestPanel.SetActive(true);
    }
    /// <summary>
    /// 显示规则面板
    /// </summary>
    public void ShowRulePanel()
    {
        Time.timeScale = 0;
        RulePanel.SetActive(true);
    }
    /// <summary>
    /// 设置取消使用卡牌面板显示状态
    /// </summary>
    /// <param name="active"></param>
    public void ShowCancelPanel(bool active)
    {
        cancelUsePanel.SetActive(active);
    }


    public void errerTest(Vector3 pos)
    {
        Instantiate(errer, pos, Quaternion.identity);
    }
}
