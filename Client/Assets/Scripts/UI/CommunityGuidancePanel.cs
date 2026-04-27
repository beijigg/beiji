using asap.core;
using cfg;
using GameCore;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

public class CommunityGuidancePanel : MonoBehaviour
{
    [SerializeField] private Button btnClose;
    private Tables _tables;
    private TbJoinUs _tableJoin;
    private TbDrop _tableDrop;
    private TbItem _tableItem;
    private PlayerItemData _playerItemData;
    private IFootPrintService _footPrintService;

    [SerializeField] private CommunityGuidanceSlot[] communityGuidanceSlots;

    // Start is called before the first frame update
    private void Start()
    {
        btnClose.onClick.AddListener(OnClickClose);
        _tables = GContext.container.Resolve<Tables>();
        _tableDrop = _tables.TbDrop;
        _tableJoin = _tables.TbJoinUs;
        _tableItem = _tables.TbItem;
        _playerItemData = GContext.container.Resolve<PlayerItemData>();
        GContext.container.Resolve<FishingEventData>();
        _footPrintService = GContext.container.Resolve<IFootPrintService>();
        int tbCount = _tableJoin.DataList.Count, prefabCount = communityGuidanceSlots.Length;
        Assert.IsTrue(tbCount == prefabCount,
            $"Quantity mismatch: {tbCount} records found in table and {prefabCount} prefabs found in GameObject.");
        _footPrintService.UpdateFootPrint(EFootPrint.HasCommunityGuidancePanelBeenOpened);
        string channel = ChannelManager.CurrentChannel.ToString();
        for (int i = 0; i < tbCount; i++)
        {
            communityGuidanceSlots[i].Init(new CommunityGuidanceCtx(_tableJoin.DataList[i].Url,
                _tableJoin.DataList[i].Reward, _tableDrop, _tableItem, _playerItemData,
                _footPrintService, i + 1, _tableJoin.DataList[i].Name, _tableJoin.DataList[i].Channel.Count == 0 || _tableJoin.DataList[i].Channel.Contains(channel)));
        }
    }

    private void OnClickClose()
    {
        UIManager.Instance.DestroyUI(UITypes.CommunityGuidancePanel);
    }

    public class CommunityGuidanceCtx
    {
        public readonly string Url;
        public readonly int DropId, Index;
        public readonly TbDrop TableDrop;
        public readonly TbItem TableItem;
        public readonly PlayerItemData PlayerItemData;
        public readonly IFootPrintService FootPrintService;
        public readonly string Name;
        public readonly bool Show;

        public CommunityGuidanceCtx(string url, int dropId, TbDrop drop, TbItem item,
            PlayerItemData playerItemData, IFootPrintService footPrintService, int idx, string name, bool show)
        {
            Url = url;
            DropId = dropId;
            TableDrop = drop;
            TableItem = item;
            PlayerItemData = playerItemData;
            FootPrintService = footPrintService;
            Index = idx;
            Name = name;
            Show = show;
        }
    }
}