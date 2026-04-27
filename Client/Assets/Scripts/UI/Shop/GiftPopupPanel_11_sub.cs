using asap.core;
using cfg;
using game;
using GameCore;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System.Collections;

public class GiftPopupPanel_11_sub : MonoBehaviour
{
    Button btn_close;
    TMP_Text text_time;
    List<GiftOneAddTwoItem> giftPopupItems = new List<GiftOneAddTwoItem>();
    GiftOneAddTwoItem giftOneAddTwoItem4;
    GiftOneAddTwoItem curItem;
    FishingEventData fishingEventData;
    IDisposable disposable;
    Animation ani;
    CanvasGroup canvasGroup;
    [SerializeField] private string loopAniName = "4reward_loop";
    [SerializeField] private string changedAniName = "4reward_change";
    private void Awake()
    {
        fishingEventData = GContext.container.Resolve<FishingEventData>();
        btn_close = transform.Find("btn_close").GetComponent<Button>();
        text_time = transform.Find("text_time").GetComponent<TMP_Text>();
        ani = GetComponent<Animation>();
        canvasGroup = GetComponent<CanvasGroup>();
        giftPopupItems.Capacity = 3;
        for (int i = 2; i < 5; i++)
        {
            giftPopupItems.Add(transform.Find($"gift{i}/Item").GetComponent<GiftOneAddTwoItem>());
        }
        giftOneAddTwoItem4 = transform.Find("gift1/Item").GetComponent<GiftOneAddTwoItem>();
        disposable = GContext.OnEvent<RewardPanelClose>().Subscribe(OnRewardPanelClose);
    }
    protected void Start()
    {
        //btn_mask.onClick.AddListener(OnClickClose);
        btn_close.onClick.AddListener(OnClickClose);
        SetEndTime();
        SetData(false);
    }
    void OnBuySuccess()
    {
        //fishingEventData.SetPack1A2Index();
        curItem.SetReceived();
    }
    void OnRewardPanelClose(RewardPanelClose e)
    {
        SetData(true);
    }
    private void SetData(bool isPlay)
    {
        Tables tables = GContext.container.Resolve<Tables>();
        List<int> items = new List<int>();
        int curIndex = fishingEventData.GetPack1A2Index();
        EventPackManager eventPackManager = fishingEventData.Get1A2EventPackManager();
        List<int> packIDs = eventPackManager.VIPPackList[fishingEventData.Pack1A2Data.vipLevel];
        int startIndex = curIndex;
        Pack pack;
        if (curIndex > packIDs.Count - 3 && packIDs.Count >= 3)
        {
            startIndex = packIDs.Count - 3;
        }
        else if (isPlay)
        {
            pack = tables.TbPack.GetOrDefault(packIDs[startIndex - 1]);
            List<ItemData> itemDatas = fishingEventData.Get1A2ItemDatasBuyPack(pack.DropID);
            giftOneAddTwoItem4.SetData(OnBuySuccess, pack.DropID, pack.IAPID, 0, startIndex - 1, itemDatas);

            //for (int i = 0; i < 3; i++)
            //{
            //    giftPopupItems[i].PlayMove();
            //}
            //移动后重新设置数据
            StartCoroutine(PlayAni());
        }
        int isDone = 1;
        for (int i = 0; i < 3; i++)
        {
            if (startIndex + i == curIndex)
            {
                isDone = 1;
                curItem = giftPopupItems[i];
            }
            else if (startIndex + i < curIndex)
            {
                isDone = 0;
            }
            else
            {
                isDone = 2;
            }
            if (startIndex + i >= packIDs.Count)
            {
                break;
            }
            pack = tables.TbPack.GetOrDefault(packIDs[startIndex + i]);
            List<ItemData> itemDatas = fishingEventData.Get1A2ItemDatasBuyPack(pack.DropID);
            giftPopupItems[i].SetData(OnBuySuccess, pack.DropID, pack.IAPID, isDone, startIndex + i, itemDatas);
        }
    }
    IEnumerator PlayAni()
    {
        ani.Play(changedAniName);
        canvasGroup.blocksRaycasts = false;
        yield return new WaitForSeconds(1f);
        canvasGroup.blocksRaycasts = true;
        yield return new WaitForSeconds(1.6f);
        ani.Play(loopAniName);
    }
    void SetEndTime()
    {
        DateTime endTime = fishingEventData.GetEvent1A2EndTime();
        TimeSpan all = endTime - ZZTimeHelper.UtcNow().UtcNowOffset();
        double seconds = all.TotalSeconds;
        this.AttachTimer((float)seconds,
            () => { OnClickClose(); },
            (elapsed) =>
            {
                TimeSpan now = endTime - ZZTimeHelper.UtcNow().UtcNowOffset();

                text_time.text = ConvertTools.ConvertTime2(now.Days, now.Hours, now.Minutes, now.Seconds);
            }, useRealTime: true);
    }
    void OnClickClose()
    {
        UIManager.Instance.DestroyUI(UITypes.GiftPopupPanel_11);
    }
    private void OnDestroy()
    {
        disposable?.Dispose();
        disposable = null;
    }
}
