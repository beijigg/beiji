using UnityEngine;
using UnityEngine.UI;
using UIScriptBase;

public partial class EventSandDigInfoPopupPanelLogic : MonoBehaviour
{
    private RectTransform _offset;
    private RewardItemNew _reward1;
    private RewardItemNew _reward2;
    private RewardItemNew _reward3;
    private RewardItemNew _reward4;
    private Button _close;

    private void Awake()
    {
        _offset = GetCmp<RectTransform>("root");
        _reward1 = GetCmp<RewardItemNew>("root/info3/target/reward/reward1");
        _reward2 = GetCmp<RewardItemNew>("root/info3/target/reward/reward2");
        _reward3 = GetCmp<RewardItemNew>("root/info3/target/reward/reward3");
        _reward4 = GetCmp<RewardItemNew>("root/info3/target/reward/reward4");
        _close = GetCmp<Button>("Btn_close");
    }
    private T GetCmp<T>(string path) where T : Component
    {
        return UIUtils.GetCmp<T>(this.transform, path);
    }
    private GameObject GetObj(string path)
    {
        return UIUtils.GetObj(this.transform, path);
    }
    private Transform GetTrans(string path)
    {
        return UIUtils.GetTrans(this.transform, path);
    }
    public Transform Root
    {
        get
        {
            return _offset;
        }
    }
}
