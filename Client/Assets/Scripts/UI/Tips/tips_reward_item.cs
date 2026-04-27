using asap.core;
using cfg;
using GameCore;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class tips_reward_item : MonoBehaviour
{
    public Image icon;
    public TMP_Text text_num;
    public TMP_Text text_num_yellow;
    public GameObject card_info;
    public TMP_Text text_num_card;
    public List<GameObject> star = new List<GameObject>();
    private void Awake()
    {
        icon = transform.Find("icon").GetComponent<Image>();
        text_num = transform.Find("text_num").GetComponent<TMP_Text>();
        card_info = transform.Find("card_info").gameObject;
        text_num_card = card_info.transform.Find("card_num/text_num").GetComponent<TMP_Text>();
        text_num_yellow = transform.Find("text_num_yellow").GetComponent<TMP_Text>();
        for (int i = 1; i < 6; i++)
        {
            star.Add(transform.Find("card_info/star/star" + i).gameObject);
        }
    }
    public void SetData(int itemId, string text = null)
    {
        Item item = GContext.container.Resolve<Tables>().GetItemData(itemId);
        text_num_yellow.gameObject.SetActive(false);
        card_info.SetActive(false);
        text_num.gameObject.SetActive(false);
        if (item.Type == 1 && (item.SubType == 1 || item.SubType == 2))
        {
            text_num_yellow.gameObject.SetActive(true);
            text_num_yellow.text = text;
        }
        else if (item.Type == 9 && item.SubType == 5)
        {
            string[] strs = item.Desc.Split('#');
            card_info.SetActive(true);
            text_num_card.text = strs[2];
            int starCount = int.Parse(strs[1]);
            for (int i = 0; i < star.Count; i++)
            {
                star[i].SetActive(i < starCount);
            }
        }
        else
        {
            text_num.gameObject.SetActive(true);
            text_num.text = text;
        }
        GContext.container.Resolve<IUIService>().SetImageSprite(icon, item.Icon, BasePanel.PanelName);
        gameObject.SetActive(true);
    }
}
