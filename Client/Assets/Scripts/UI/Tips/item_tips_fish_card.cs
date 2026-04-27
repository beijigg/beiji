using asap.core;
using cfg;
using GameCore;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class item_tips_fish_card : MonoBehaviour
{
    public RewardItemNew rewardItemNew;
    public Image bg_name;
    public TMP_Text text_name;
    public TMP_Text text_num;
    public GameObject[] cardGo;
    public GameObject[] emptyGo;

    public TMP_Text[] textCardNums;
    public TMP_Text text_map;
    private void Reset()
    {
        rewardItemNew = transform.Find("reward").GetComponent<RewardItemNew>();
        bg_name = transform.Find("bg_name").GetComponent<Image>();
        text_name = transform.Find("text_name").GetComponent<TMP_Text>();
        text_num = transform.Find("info/text_num").GetComponent<TMP_Text>();
        cardGo = new GameObject[5];
        emptyGo = new GameObject[5];
        textCardNums = new TMP_Text[5];
        for (int i = 0; i < cardGo.Length; i++)
        {
            cardGo[i] = transform.Find($"card_info/card_{i + 1}").gameObject;
            emptyGo[i] = transform.Find($"card_info/card_{i + 1}/empty").gameObject;
            textCardNums[i] = transform.Find($"card_info/card_{i + 1}/bg/text_num").GetComponent<TMP_Text>();
        }

    }
    public void Init(Item item)
    {
        rewardItemNew.SetData(item);
        rewardItemNew.text_num.gameObject.SetActive(false);
        //var titleIndex = item.Quality > 6 ? 6 : item.Quality;
        //GContext.container.Resolve<IUIService>().SetImageSprite(bg_name, $"bg_itemtips_title_{titleIndex}");
        List<int> allCount = new List<int>() { 0, 0, 0, 0, 0 };
        text_map.gameObject.SetActive(item.SubType == 1);
        if (item.SubType == 1)
        {
            var fishCard = GContext.container.Resolve<Tables>().TbFishCardDrop.GetOrDefault(item.RedirectID);
            allCount = fishCard.CountByQuality;
            MapData mapData = GContext.container.Resolve<Tables>().TbMapData.GetOrDefault(fishCard.MapID);
            text_map.text = LocalizationMgr.GetText(mapData.Name_l10n_key);
        }
        else if (item.SubType == 2)
        {
            var fishCard = GContext.container.Resolve<Tables>().TbGeneralCardWeight.GetOrDefault(item.RedirectID);
            allCount = fishCard.CountByQuality;
        }
        text_name.text = LocalizationMgr.GetText(item.Name_l10n_key);
        text_num.text = LocalizationMgr.GetFormatTextValue("UI_item_tips_2", allCount.Sum());
        for (int i = 0; i < cardGo.Length; i++)
        {
            if (allCount[i] > 0)
            {
                textCardNums[i].text = $"x{allCount[i]}";
            }
            else
            {
                textCardNums[i].text = "";
            }
            emptyGo[i].SetActive(allCount[i] <= 0);
        }
    }
}
