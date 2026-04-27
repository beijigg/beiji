using asap.core;
using cfg;
using GameCore;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class item_tips_box : MonoBehaviour
{
    public RewardItemNew rewardItemNew;
    public TMP_Text text_name;
    public TMP_Text text_num;
    public Image bg_name;
    public RewardItemNew[] rewardItemNews;
    public TMP_Text[] text_possibility;
    public GameObject[] empty;
    public void Show(Item item, double count)
    {
        rewardItemNew.SetData(item);
        rewardItemNew.text_num.gameObject.SetActive(false);
        text_name.text = LocalizationMgr.GetText(item.Name_l10n_key);
        //GContext.container.Resolve<IUIService>().SetImageSprite(bg_name, $"bg_itemtips_title_{item.Quality}");
        text_num.text = LocalizationMgr.GetFormatTextValue("UI_item_tips_1", ConvertTools.GetNumberString((int)count));

        ItemDropPackage itemDropPackage = GContext.container.Resolve<Tables>().TbItemDropPackage.GetOrDefault(item.RedirectID);
        List<string> CountDisplay = GContext.container.Resolve<PlayerItemData>().ShowItemDropPackage(itemDropPackage);
        for (int i = 0; i < rewardItemNews.Length; i++)
        {
            if (i < itemDropPackage.ItemDisplay.Count)
            {
                //宝箱内容展示
                rewardItemNews[i].SetData(itemDropPackage.ItemDisplay[i], CountDisplay[i]/*, true*/);
                empty[i].SetActive(false);
                if (text_possibility.Length <= i)
                {
                    continue;
                }
                if (itemDropPackage.ProbDisplay.Count > i)
                {
                    text_possibility[i].text = itemDropPackage.ProbDisplay[i].ToPercentageString();
                }
                else
                {
                    text_possibility[i].text = "";
                }
            }
            else
            {
                rewardItemNews[i].gameObject.SetActive(false);
                empty[i].SetActive(true);
            }
        }
    }
}
