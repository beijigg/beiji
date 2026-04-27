using asap.core;
using cfg;
using game;
using GameCore;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GiftPopupPanel_10_sub : MonoBehaviour
{
    Button btn_close;
    TMP_Text text_time;
    Tables _tables;
    Transform rewardRoot1;
    List<RewardItemNew> items1 = new List<RewardItemNew>();
    List<ItemData> itemData1;
    Pack pack1;
    IAPItemList iAPItemList1;
    Button btn_buy1;
    TMP_Text text_buy1;
    GameObject done1;
    GameObject lockGo2;

    Transform rewardRoot2;
    List<RewardItemNew> items2 = new List<RewardItemNew>();
    List<ItemData> itemData2;
    Pack pack2;
    //IAPItemList iAPItemList2;
    Button btn_buy2;
    //TMP_Text text_buy2;

    FishingEventData fishingEventData;
    private void Awake()
    {
        _tables = GContext.container.Resolve<Tables>();
        fishingEventData = GContext.container.Resolve<FishingEventData>();
        btn_close = transform.Find("btn_close").GetComponent<Button>();
        text_time = transform.Find("text_time").GetComponent<TMP_Text>();

        rewardRoot1 = transform.Find("gift1/Item/reward");
        int count = rewardRoot1.childCount;
        for (int i = 0; i < count; i++)
        {
            items1.Add(rewardRoot1.GetChild(i).GetComponent<RewardItemNew>());
        }
        btn_buy1 = transform.Find("gift1/Item/btn_buy/btn_green").GetComponent<Button>();
        text_buy1 = transform.Find("gift1/Item/btn_buy/btn_green/Ani_Container/p_text").GetComponent<TMP_Text>();

        rewardRoot2 = transform.Find("gift2/Item/reward");
        count = rewardRoot2.childCount;
        for (int i = 0; i < count; i++)
        {
            items2.Add(rewardRoot2.GetChild(i).GetComponent<RewardItemNew>());
        }
        btn_buy2 = transform.Find("gift2/Item/btn_buy/btn_green").GetComponent<Button>();
        //text_buy2 = transform.Find("gift2/Item/btn_buy/btn_green/Ani_Container/p_text").GetComponent<TMP_Text>();


        done1 = transform.Find("gift1/Item/done").gameObject;
        lockGo2 = transform.Find("gift2/Item/btn_buy/btn_green/Ani_Container/p_text/lock").gameObject;

    }
    protected void Start()
    {
        btn_close.onClick.AddListener(OnClickClose);
        SetEndTime();
        SetData();
        btn_buy1.onClick.AddListener(OnBuy1);
        btn_buy2.onClick.AddListener(OnBuy2);
    }

    void SetData()
    {
        int index = fishingEventData.GetPack1A1Index();
        if (index >= 2)
        {
            OnClickClose();
            return;
        }
        EventPackManager eventPackDataRead = fishingEventData.Get1A1EventPackManager();
        if (eventPackDataRead == null)
        {
            return;
        }
        List<int> vipPackIds = eventPackDataRead.VIPPackList[fishingEventData.Pack1A1Data.vipLevel];
        done1.SetActive(index != 0);
        btn_buy1.gameObject.SetActive(index == 0);
        lockGo2.SetActive(index == 0);

        pack1 = _tables.TbPack.GetOrDefault(vipPackIds[0]);
        iAPItemList1 = _tables.TbIAPItemList.GetOrDefault(pack1.IAPID);
        itemData1 = GContext.container.Resolve<PlayerItemData>().GetItemDataByDropIdLureInflation(null, pack1.DropID);
        int itemCount = itemData1.Count;
        for (int i = 0; i < items1.Count; i++)
        {
            items1[i].gameObject.SetActive(i < itemCount);
            if (i < itemCount)
            {
                items1[i].SetData(itemData1[i]);
                items1[i].SetReceived(index != 0);
            }
        }
        SKUDetailDataEvent sKUDetailDataEvent = new SKUDetailDataEvent(iAPItemList1);
        GContext.Publish(sKUDetailDataEvent);
        text_buy1.text = sKUDetailDataEvent.price;

        pack2 = _tables.TbPack.GetOrDefault(vipPackIds[1]);
        //iAPItemList2 = _tables.TbIAPItemList.GetOrDefault(pack2.IAPID);
        itemData2 = GContext.container.Resolve<PlayerItemData>().GetItemDataByDropIdLureInflation(null, pack2.DropID);
        itemCount = itemData2.Count;
        for (int i = 0; i < items2.Count; i++)
        {
            items2[i].gameObject.SetActive(i < itemCount);
            if (i < itemCount)
            {
                items2[i].SetData(itemData2[i]);
            }
        }
    }
    async void OnBuy1()
    {
        btn_buy1.enabled = false;
        ShopBuyTypeData shopBuyTypeData = new ShopBuyTypeData();
        shopBuyTypeData.type = ShopBuyType.EventPack;
        shopBuyTypeData.ID = fishingEventData.Pack1A1Data.lastID;
        bool Result = await GContext.container.Resolve<PlayerShopData>().OnBuy(pack1.DropID, shopBuyTypeData, iAPItemList1, itemData1);
        if (Result)
        {
            //GContext.container.Resolve<FishingEventData>().SetPack1A1Index(1);
            SetData();
        }
        btn_buy1.enabled = true;
    }
    void OnBuy2()
    {
        if (fishingEventData.GetPack1A1Index() == 0)
        {
            ToastPanel.Show(LocalizationMgr.GetText("UI_ToastPanel_30"));
            return;
        }
        GContext.Publish(new ShowData(itemData2));
        GContext.container.Resolve<PlayerItemData>().AddItem(itemData2, null);
        GContext.Publish(new ShowData());
        GContext.container.Resolve<FishingEventData>().SetPack1A1Index(2);
        UIManager.Instance.DestroyUI(UITypes.GiftPopupPanel_10);
    }
    void SetEndTime()
    {
        DateTime endTime = fishingEventData.GetEvent1A1EndTime();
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
        UIManager.Instance.DestroyUI(UITypes.GiftPopupPanel_10);
    }
}
