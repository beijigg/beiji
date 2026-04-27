using asap.core;
using cfg;
using GameCore;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingRodWaytogetPopupPanel : MonoBehaviour
{
    public GameObject[] gameObjects;
    public Image[] images;
    public TMP_Text[] tMP_Texts;
    public Button[] buttons;
    Button btn_close;
    FishingRodUpSystem upSystem;

    private void Awake()
    {
        upSystem = GContext.container.Resolve<FishingRodUpSystem>();
        btn_close = transform.Find("btn_close").GetComponent<Button>();
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].onClick.AddListener(OnClickGo);
        }
        btn_close.onClick.AddListener(OnClickClose);
    }
    private void Start()
    {
        var data = upSystem.GetCurrentRodItemData();
        cfg.RodData rodData = data.config;
        List<int> GetFromFishingBox = rodData.GetFromFishingBox;

        for (int i = 0; i < gameObjects.Length; i++)
        {
            if (i < GetFromFishingBox.Count)
            {
                cfg.Item item = GContext.container.Resolve<Tables>().GetItemData(GetFromFishingBox[i]);
                tMP_Texts[i].text = LocalizationMgr.GetText(item.Name_l10n_key);
                GContext.container.Resolve<IUIService>().SetImageSprite(images[i], item.Icon, BasePanel.PanelName);
            }
            else
            {
                gameObjects[i].SetActive(false);
            }
        }
    }
    private async void OnClickGo()
    {
        await UIManager.Instance.ShowUI(UITypes.FishingShopPanel);
        UIManager.Instance.DestroyUI(UITypes.FishingRodBagPanel);
        UIManager.Instance.DestroyUI(UITypes.FishingRodPanel);
        GContext.Publish(new LackOfResourceConfirmEvent() { state = 1 });
        OnClickClose();
    }
    private void OnClickClose()
    {
        UIManager.Instance.DestroyUI(gameObject.name);
    }

}
