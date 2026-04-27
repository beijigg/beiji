using asap.core;
using GameCore;
using UnityEngine;
using UnityEngine.UI;

public class PlayerGradeAquariumInfoPanel : MonoBehaviour
{
    Button mask;
    Button btn_close;
    RewardItemNew rewardItemNew;
    private void Awake()
    {
        rewardItemNew = transform.Find("root/info2/reward").GetComponent<RewardItemNew>();
        mask = transform.Find("mask").GetComponent<Button>();
        btn_close = transform.Find("btn_close").GetComponent<Button>();
    }
    private void Start()
    {
        mask.onClick.AddListener(Close);
        btn_close.onClick.AddListener(Close);
    }
    public void Init(int dorpID)
    {
        ItemData drop = GContext.container.Resolve<PlayerItemData>().GetItemDataOne(dorpID);
        rewardItemNew.SetData(drop);
    }
    void Close()
    {
        UIManager.Instance.DestroyUI(UITypes.PlayerGradeAquariumInfoPanel);
    }
}
