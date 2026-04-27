using asap.core;
using GameCore;
using System;
using System.Collections.Generic;
using UnityEngine;

public class GiftOneAddTwoItem_Music : GiftOneAddTwoItem
{
    GameObject bg1;
    GameObject bg2;
    protected override void Awake()
    { 
        base.Awake();
        bg1 = this.gameObject.FindChildGameObject(nameof(bg1));
        bg2=this.gameObject.FindChildGameObject(nameof(bg2));
    }
     public override void SetData(Action action, int dropID, int IAPID, int isDone, int dataIndex, List<ItemData> itemDatas)
    {
        base.SetData(action, dropID, IAPID, isDone, dataIndex, itemDatas);
        SKUDetailDataEvent sKUDetailDataEvent = new SKUDetailDataEvent(iAPItemList);
        GContext.Publish(sKUDetailDataEvent);
        bg1.SetActive(sKUDetailDataEvent.prodPrice<=0) ;
        bg2.SetActive(sKUDetailDataEvent.prodPrice > 0);
    }
    
}