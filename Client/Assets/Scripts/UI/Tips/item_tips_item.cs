using asap.core;
using cfg;
using GameCore;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class item_tips_item : MonoBehaviour
{
    public RewardItemNew rewardItemNew;
    public TMP_Text text_name;
    public TMP_Text text_num;
    public TMP_Text text_content;
    public Image bg_name;
    public void Init(Item item, double count)
    {
        rewardItemNew.SetData(item);
        rewardItemNew.text_num.gameObject.SetActive(false);
        text_name.text = LocalizationMgr.GetText(item.Name_l10n_key);
        text_content.text = LocalizationMgr.GetText(item.Desc_l10n_key);
        //GContext.container.Resolve<IUIService>().SetImageSprite(bg_name, $"bg_itemtips_title_{item.Quality}");
        if (item.Type == 2 && (item.SubType == 4 || item.SubType == 6))
        {
            text_num.text = LocalizationMgr.GetFormatTextValue("UI_item_tips_1", $"{count}%");
        }
        else
        {
            text_num.text = LocalizationMgr.GetFormatTextValue("UI_item_tips_1", ConvertTools.GetNumberString((ulong)count));
        }
    }
}
