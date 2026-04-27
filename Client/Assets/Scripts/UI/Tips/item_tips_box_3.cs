using asap.core;
using cfg;
using GameCore;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class item_tips_box_3 : MonoBehaviour
{
    public RewardItemNew rewardItemNew;
    public TMP_Text text_name;
    public TMP_Text text_desc;
    public Image bg_name;
    public RewardItemNew[] rewardItemNews;
    public GameObject[] empty;
    public void Show(Item item, float inflate)
    {
        rewardItemNew.SetData(item);
        rewardItemNew.text_num.gameObject.SetActive(false);
        text_name.text = LocalizationMgr.GetText(item.Name_l10n_key);
        text_desc.text = LocalizationMgr.GetText(item.Desc_l10n_key);
        ShowDataBeta(item.RedirectID, inflate);
    }
    public void ShowDataBeta(int dropID, float inflate)
    {
        Tables tables = GContext.container.Resolve<Tables>();
        PlayerItemData playerItemData = GContext.container.Resolve<PlayerItemData>();
        //体力膨胀 需要传入膨胀系数
        Drop drop = tables.TbDrop.GetOrDefault(dropID);
        List<int> countList = drop.DropList.DropCountList;
        List<int> idList = drop.DropList.DropIDList;
        int len = idList.Count;
        int len2 = countList.Count / 2;

        if (len != len2)
        {
            Debug.LogError($"DropPackageList count not equal [DropId]=={dropID} DropIDList=={len} DropCountList=={len2}");
            if (len2 < len)
            {
                len = len2;
            }
        }
        int j = 0;
        for (; j < len; j++)
        {
            int id = idList[j];
            int min = countList[j * 2];
            int max = countList[j * 2 + 1];

            if (id == 1002)
            {
                min = playerItemData.GetExtraCoinMag(min);
                max = playerItemData.GetExtraCoinMag(max);
            }
            else if (id == 1001)
            {
                min = playerItemData.IntInflation(min, inflate);
                max = playerItemData.IntInflation(max, inflate);
            }
            string minStr = ConvertTools.GetNumberString(min);
            string maxStr = ConvertTools.GetNumberString(max);
            rewardItemNews[j].SetData(id, min == max ? minStr : $"{minStr}-{maxStr}");
            empty[j].SetActive(false);
        }
        for (; j < rewardItemNews.Length; j++)
        {
            rewardItemNews[j].gameObject.SetActive(false);
            empty[j].SetActive(false);
        }
    }
}
