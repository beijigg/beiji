using asap.core;
using cfg;
using GameCore;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class item_tips_box_2 : MonoBehaviour
{
    public RewardItemNew rewardItemNew;
    public TMP_Text text_name;
    public TMP_Text text_desc;
    public Image bg_name;
    public RewardItemNew[] rewardItemNews;
    public GameObject[] empty;
    public void Show(Item item, double count)
    {
        rewardItemNew.SetData(item);
        rewardItemNew.text_num.gameObject.SetActive(false);
        text_name.text = LocalizationMgr.GetText(item.Name_l10n_key);
        text_desc.text = LocalizationMgr.GetText(item.Desc_l10n_key);

        ItemDropPackage itemDropPackage = GContext.container.Resolve<Tables>().TbItemDropPackage.GetOrDefault(item.RedirectID);
        List<string> CountDisplay = GContext.container.Resolve<PlayerItemData>().ShowItemDropPackage(itemDropPackage);
        for (int i = 0; i < rewardItemNews.Length; i++)
        {
            if (i < itemDropPackage.ItemDisplay.Count)
            {
                empty[i].SetActive(false);
                //宝箱内容展示
                rewardItemNews[i].SetData(itemDropPackage.ItemDisplay[i], CountDisplay[i]/*, true*/);
            }
            else
            {
                rewardItemNews[i].gameObject.SetActive(false);
                empty[i].SetActive(false);
            }
        }
    }
}
