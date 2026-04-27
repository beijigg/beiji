using asap.core;
using cfg;
using GameCore;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardItemTransfer : MonoBehaviour
{
    public ExchangeItemData data;
    public Image icon;
    public TMP_Text text_num;
    public void Init(ExchangeItemData edata)
    {
        data = edata;
        var _tables = GContext.container.Resolve<Tables>();
        GContext.container.Resolve<IUIService>().SetImageSprite(icon, _tables.GetItemIconName(data.exchangeId));
        text_num.text = $"x{data.exchangeCount}";
    }
}
