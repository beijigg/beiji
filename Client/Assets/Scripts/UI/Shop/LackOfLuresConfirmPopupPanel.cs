using asap.core;
using cfg;
using game;
using GameCore;
using UnityEngine;
using UnityEngine.UI;

public class LackOfLuresConfirmPopupPanel : MonoBehaviour
{
    Button confirmButton;
    Button cancelButton;
    private void Awake()
    {
        confirmButton = transform.Find("root/btn_confrim/btn_green").GetComponent<Button>();
        cancelButton = transform.Find("btn_close").GetComponent<Button>();
    }
    private void Start()
    {
        confirmButton.onClick.AddListener(OnConfirmButtonClick);
        cancelButton.onClick.AddListener(OnCancelButtonClick);
    }
    private async void OnConfirmButtonClick()
    {
        // TODO: restore when CampDataMM is available
        var campData = GContext.container.Resolve<CampDataMM>();
        ILoadResourceService loadResourceService = GContext.container.Resolve<ILoadResourceService>();
        bool isCanEnter = await loadResourceService.Loads(campData.AllPrefabs);
        if (isCanEnter)
        {
            GContext.Publish(new UnloadActToNextAct("BuildAct"));
        }
        else
        {
            var panel = await UIManager.Instance.ShowUI(UITypes.CloudTransitionPanel);
            panel.GetComponent<CloudTransitionPanel>().SetBtn(true, () => GContext.Publish(new UnloadActToNextAct("BuildAct")));
            //var panel = await UIManager.Instance.ShowUI(UITypes.FishingDownLoadPopupPanel);
        }
        await System.Threading.Tasks.Task.CompletedTask;
        UIManager.Instance.DestroyUI(UITypes.LackOfLuresConfirmPopupPanel);
    }
    private void OnCancelButtonClick()
    {
        UIManager.Instance.DestroyUI(UITypes.LackOfLuresConfirmPopupPanel);
    }
}
