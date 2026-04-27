using asap.core;
using cfg;
using GameCore;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class item_sanddig_tips : MonoBehaviour
{
    public static async void Show(Vector3 pos, int dropID, float inflate)
    {
        GameObject tips = await UIManager.Instance.ShowUI(UITypes.item_sanddig_tips);
        if (tips != null)
        {
            item_sanddig_tips item_Sanddig_Tips = tips.GetComponent<item_sanddig_tips>();
            item_Sanddig_Tips.SetData(pos, dropID, inflate);
        }
    }
    public static async void ShowBeta(Vector3 pos, int dropID, float? inflate)
    {
        GameObject tips = await UIManager.Instance.ShowUI(UITypes.item_sanddig_tips);
        if (tips != null)
        {
            item_sanddig_tips item_Sanddig_Tips = tips.GetComponent<item_sanddig_tips>();
            item_Sanddig_Tips.SetDataBeta(pos, dropID, inflate);
        }
    }
    public static async void Show(Vector3 pos, List<ItemData> itemDatas)
    {
        GameObject tips = await UIManager.Instance.ShowUI(UITypes.item_sanddig_tips);
        if (tips != null)
        {
            item_sanddig_tips item_Sanddig_Tips = tips.GetComponent<item_sanddig_tips>();
            item_Sanddig_Tips.SetData(pos, itemDatas);
        }
    }
    Button btn_close;
    Animation ani;
    RectTransform content;
    Transform arrow;
    public RewardItemNew[] rewardItemNews;
    public GameObject[] rewardItemGo;
    int rewardCount = 4;
    private void Awake()
    {
        btn_close = transform.Find("btn_close").GetComponent<Button>();
        content = transform.Find("tips/bg").GetComponent<RectTransform>();
        arrow = transform.Find("tips/bg/arrow");
        ani = GetComponent<Animation>();
    }
    private void Start()
    {
        btn_close.onClick.AddListener(OnClickClose);
    }

    public void OnClickClose()
    {
        StartCoroutine(Close());
    }
    IEnumerator Close()
    {
        btn_close.enabled = false;
        ani.Play("tips_common_out");
        var length = ani.GetClip("tips_common_out").length;
        yield return new WaitForSeconds(length);
        UIManager.Instance.DestroyUI(UITypes.item_sanddig_tips);
    }
    void OnShow()
    {
        ani.Play("tips_common_show");
        btn_close.enabled = true;
        StopAllCoroutines();
    }
    void SetItem(int dropID, float? inflate)
    {
        var itemDataList = GContext.container.Resolve<PlayerItemData>().GetItemDataByDropIdLureInflation(inflate, dropID);
        rewardCount = itemDataList.Count;
        for (int i = 0; i < rewardItemNews.Length; i++)
        {
            if (i < itemDataList.Count)
            {
                rewardItemNews[i].SetData(itemDataList[i]);
                rewardItemGo[i].SetActive(true);
            }
            else
            {
                rewardItemGo[i].SetActive(false);
            }
        }
    }
    void SetItem(List<ItemData> itemDatas)
    {
        rewardCount = itemDatas.Count;
        for (int i = 0; i < rewardItemNews.Length; i++)
        {
            if (i < itemDatas.Count)
            {
                rewardItemNews[i].SetData(itemDatas[i]);
                rewardItemGo[i].SetActive(true);
            }
            else
            {
                rewardItemGo[i].SetActive(false);
            }
        }
    }
    public void ShowDataBeta(int dropID, float? inflate)
    {
        Tables tables = GContext.container.Resolve<Tables>();
        PlayerItemData playerItemData = GContext.container.Resolve<PlayerItemData>();
        //体力膨胀 需要传入膨胀系数
        Drop drop = tables.TbDrop.GetOrDefault(dropID);
        if (drop.Type != DropType.Beta)
        {
            SetItem(dropID, inflate);
            Debug.LogError($"DropPackageList Type not Beta [DropId]=={dropID} Type=={drop.Type}");
            return;
        }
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
                //var num = ConvertTools.KeepThreeSignificantDigits(count);
                //text = $"x{ConvertTools.GetNumberString(num)}";
            }
            else if (id == 1001)
            {
                min = playerItemData.IntInflation(min, inflate);
                max = playerItemData.IntInflation(max, inflate);
            }
            string minStr = ConvertTools.GetNumberString(min);
            string maxStr = ConvertTools.GetNumberString(max);
            rewardItemNews[j].SetData(id, min == max ? minStr : $"{minStr}-{maxStr}");
            rewardItemGo[j].SetActive(true);
        }
        for (; j < rewardItemNews.Length; j++)
        {
            rewardItemGo[j].SetActive(false);
        }
    }
    void SetPos(Vector3 pos)
    {
        OnShow();
        content.position = pos;
        RectTransform rectTransform = transform.GetComponent<RectTransform>();
        float limit = (rectTransform.rect.width - 210 * rewardCount - 80) / 2;
        //边界检测
        var localPosition = content.transform.localPosition;
        if (localPosition.x > limit)
        {
            localPosition.x = limit;
        }
        else if (localPosition.x < -limit)
        {
            localPosition.x = -limit;
        }
        content.transform.localPosition = localPosition;
        arrow.position = new Vector3(pos.x, arrow.position.y);
    }
    public void SetData(Vector3 pos, int dropID, float? inflate)
    {
        content.gameObject.SetActive(true);
        SetItem(dropID, inflate);
        SetPos(pos);
    }
    public void SetDataBeta(Vector3 pos, int dropID, float? inflate)
    {
        content.gameObject.SetActive(true);
        ShowDataBeta(dropID, inflate);
        SetPos(pos);
    }
    public void SetData(Vector3 pos, List<ItemData> itemDatas)
    {
        content.gameObject.SetActive(true);
        SetItem(itemDatas);
        SetPos(pos);
    }

    public void SetData(List<ItemData> itemDatas)
    {
        content.gameObject.SetActive(true);
        SetItem(itemDatas);
    }
}
