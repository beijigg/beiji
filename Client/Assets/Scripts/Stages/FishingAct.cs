using System.Collections.Generic;
using System.Linq;
using cfg;
using asap.core;
using GameCore;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Random = UnityEngine.Random;
using Game;
using UniRx;
using System.Threading.Tasks;
using game;
using UnityEngine.Rendering;
using UnityEngine.Playables;

public class CameraAnimatorSpeedEvent
{
}
public class LoadFishListEvent
{
    public bool isShow;
}

public class SetWeatherEvent
{
    public bool isChangeBGM = true;
}
public class PlayerRaindropEvent
{
    public string FxWaterSplash;
}
public class MapShowEvent
{
    public bool isShow;
}
public class IsCancelledEvent
{

}
public class IsRecastEvent
{
    public bool isRecast;
}

public class ResetFishingStatusEvent
{
    public bool restart;
    public bool isSupplyDrop = false;
    public bool playSupplyDropClaim = false;
    public int fishItemId;
}
public class RestartShowHomeUIEvent
{
    public bool isPopupStore;
}
public class ShowNewMapEvent
{

}
public class ActChangeRodDataEvent
{
    public int rodId;
    public TaskCompletionSource<bool> source;
    public ActChangeRodDataEvent(int rodId)
    {
        this.rodId = rodId;
        source = new TaskCompletionSource<bool>();
    }
}
public class ChangeMapDataAsyncEvent
{
    public int mapID;
    public TaskCompletionSource<bool> source;
    public ChangeMapDataAsyncEvent(int mapID)
    {
        this.mapID = mapID;
        source = new TaskCompletionSource<bool>();
    }
}
public class ShowHomeMapEvent
{
    public int mapID;
}
public class ChangeFishDataEvent
{
    public int fsihId;
    public ChangeFishDataEvent(int id)
    {
        fsihId = id;
    }
}

public class ResetWaitTime
{
    public float waitTime;
}

public class BuffChangeEvent
{

}
//钓到额外的东西
public class CheckTargetEvent
{
    public int itemID;
}
// 钓鱼管理器
public class FishingAct : AGameAct
{
    public static bool IsHideHomeMap = false;
    private cfg.Tables _tables;
    FishingBehaviorB fishingBehavior;
    private MapData _curMapData;
    string BGMName;
    GameObject _mapObj = null;
    Transform _light = null;
    GameObject mapObjPrefab;

    int _rodId = 0;
    //吃鱼相关
    public Item swimItem;
    //鱼的缩放比例
    private float _fishScale;
    GameObject Raindrop;


    //public float ClickFishFlapping = 1;
    public float BottleOpenDelay = 1.95f;
    //public float FishFlapping = 3.1f;

    PlayerFishData playerFishData;

    float leadboardUpdateTime = 0;
    int leadboardUpdate = 300;

    [SerializeField]
    private Volume fishingVolume;

    public void ResetWaitForUpdateLeadBoard(ResetWaitTime data)
    {
        leadboardUpdateTime = ((float)leadboardUpdate) - data.waitTime;

        ResetWaitForUpdateInvitedListCount(data.waitTime);
    }

    FishingData fishingData;
    CollectingData collectingData;
    protected CompositeDisposable disposables = new CompositeDisposable();

    public override async System.Threading.Tasks.Task<bool> StartAsync()
    {
        // await GContext.container.Resolve<LeadboardData>().GetRewards();
        //GContext.Publish(new TitleNewsEvent());
        GContext.container.Unregister<CollectingData>();
        GContext.container.Unregister<FishingData>();
        fishingData = new FishingData();
        await fishingData.Init();
        //fishingData.BottleOpenDelay = BottleOpenDelay;
        GContext.container.RegisterInstance(fishingData);
        collectingData = new CollectingData();
        collectingData.fishingData = fishingData;
        GContext.container.RegisterInstance(collectingData);
        GContext.OnEvent<InGradeAquariumEvent>().Subscribe(OnInAquariumEnevt).AddTo(disposables);
        GContext.OnEvent<LoadFishListEvent>().Subscribe(LoadFishListEvent).AddTo(disposables);
        GContext.OnEvent<SetWeatherEvent>().Subscribe(e =>
        {
            SetWeather(e.isChangeBGM);
        }).AddTo(disposables);
        GContext.OnEvent<PlayerRaindropEvent>().Subscribe(e =>
        {
            PlayerRaindrop(e.FxWaterSplash);
        }).AddTo(disposables);
        GContext.OnEvent<MapShowEvent>().Subscribe(e =>
        {
            SetMapShow(e.isShow);
        }).AddTo(disposables);
        GContext.OnEvent<ResetFishingStatusEvent>().Subscribe(OnResetFishingStatusEvent).AddTo(disposables);
        GContext.OnEvent<RestartShowHomeUIEvent>().Subscribe(RestartShowHomeUIEvent).AddTo(disposables);
        GContext.OnEvent<ActChangeRodDataEvent>().Subscribe(async e =>
        {
            await ChangeRodData(e.rodId);
            e.source?.SetResult(true);
        }).AddTo(disposables);
        GContext.OnEvent<ChangeMapDataAsyncEvent>().Subscribe(async e =>
        {
            await ChangeMapDataAsync(e.mapID);
            PlayBuffWeather();
            e.source?.SetResult(true);
        }).AddTo(disposables);
        GContext.OnEvent<ShowHomeMapEvent>().Subscribe(e =>
        {
            ShowHomeMap(e.mapID);
        }).AddTo(disposables);
        GContext.OnEvent<ShowNewMapEvent>().Subscribe(e =>
        {
            _ = ShowNewMap();
        }).AddTo(disposables);
        GContext.OnEvent<ChangeFishDataEvent>().Subscribe(e =>
        {
            ChangeFishData(e.fsihId);
        }).AddTo(disposables);
        GContext.OnEvent<BuffChangeEvent>().Subscribe(e =>
        {
            //此事件返回主界面就触发
            PlayBuffFx();
            PlayBuffWeather();
        }).AddTo(disposables);
        GContext.OnEvent<PlayNewItemFxEvent>().Subscribe(PlayNewItemFx).AddTo(disposables);
        GContext.OnEvent<CameraAnimatorSpeedEvent>().Subscribe(e =>
        {
            OnCameraSpeedEvent();
        }).AddTo(disposables);
        GContext.OnEvent<CheckTargetEvent>().Subscribe(e =>
        {
            CheckTargetBuff(e.itemID);
        }).AddTo(disposables);

        GContext.OnEvent<EventMainBGM>().Subscribe(OnEventMainBGM).AddTo(disposables);

        GContext.OnEvent<ResetWaitTime>().Subscribe(ResetWaitForUpdateLeadBoard).AddTo(disposables);

        GContext.OnEvent<ChangeSkinEvent>().Subscribe(e =>
        {
            switch (e.Type)
            {
                case RodSkinType.skin:
                    _ = InitFishRodAsync();

                    break;
                case RodSkinType.glove:
                    fishingBehavior?.LoadHand();
                    break;
            }
        }).AddTo(disposables);

        LoadingScreen.SetProgress(0.91f);
        _tables = GContext.container.Resolve<Tables>();
        playerFishData = GContext.container.Resolve<PlayerFishData>();
        var playerData = GContext.container.Resolve<PlayerData>();
        SetRodData(playerData.equipRodID);
        await ChangeMapDataAsync(playerData.currentMapId);
        LoadingScreen.SetProgress(0.99f);

        InitData();
        int level = QualitySettings.GetQualityLevel();
        if (level > 1)
        {
            fishingBehavior?.RodBehaviour.gameObject.SetActive(false);
        }
        GContext.Publish(new ShowHandEvent());
        LoadingScreen.SetProgress(1);

        leadboardUpdateTime = 0;
        PlayableDirector camera_timeline = null;
        if (playerData.lv == 1 && playerData._fishingFrequency == 0)
            camera_timeline = _mapObj.transform.Find("camera_timeline")?.GetComponent<PlayableDirector>();
        if (camera_timeline == null)
        {
            GContext.container.Resolve<FishingEventData>().GetRankData();
            GetUI();
            PlayBuffWeather();
        }
        else
        {
            NewEnterMap(camera_timeline);
        }

        // AIHelp removed

        if (fishingVolume != null)
        {
            fishingVolume.enabled = false;
        }

        EnableFishingVolume(false);

        return await base.StartAsync();
    }
    async void NewEnterMap(PlayableDirector camera_timeline)
    {
        camera_timeline.gameObject.SetActive(true);
        fishingBehavior.cameraAnimator.enabled = false;
        fishingBehavior.cameraAnimator.transform.localEulerAngles = Vector3.zero;
        fishingBehavior.cameraAnimator.transform.localPosition = Vector3.zero;
        await Awaiters.Seconds((float)camera_timeline.duration);
        camera_timeline.gameObject.SetActive(false);
        fishingData.mainCamera.transform.localEulerAngles = Vector3.zero;
        fishingData.mainCamera.transform.localPosition = Vector3.zero;
        fishingBehavior.cameraAnimator.enabled = true;
        GContext.Publish(new EventBGMSound(_curMapData.BGM));
        fishingBehavior.cameraAnimator.Play("EnterMap", -1, 0);
        await OnCameraSpeedEvent();
        var go = await UIManager.Instance.RestartShowUI(UITypes.HomePanel);
        HomePanel homePanel = go.GetComponent<HomePanel>();
        homePanel.OnStart();
    }
    public async System.Threading.Tasks.Task ShowNewMap()
    {
        //进新地图，开Buff
        if (fishingData.isMapBuff)
        {
            fishingData.isMapBuff = false;
        }
        else
        {
            fishingBehavior?.RodBehaviour.gameObject.SetActive(true);
            fishingBehavior.cameraAnimator.speed = 1;
            GContext.Publish(new ShowHandEvent() { isShow = true });

            await RestartShowHomeUI();
        }
    }
    void OnInAquariumEnevt(InGradeAquariumEvent e)
    {
        Debug.Log("OnInAquariumEnevt");

        if (_light != null)
        {
            _light.gameObject.SetActive(e.type == 1);
        }
    }
    void LoadFishListEvent(LoadFishListEvent e)
    {
        LoadFishList(e.isShow);
    }
    async void GetUI()
    {
        HomePanel homePanel = null;
        if (!fishingData.isMapBuff && !IsHideHomeMap)
        {
            var go = await UIManager.Instance.RestartShowUI(UITypes.HomePanel);
            homePanel = go.GetComponent<HomePanel>();
        }
        //实例
        //这里确认补单
        await GContext.container.Resolve<PlayerShopData>().ReleaseReplenishment();
        await Awaiters.SecondsRealtime(0.5f);
        // TODO: restore when ShowRankTierChange is available
        // GContext.container.Resolve<FishingEventData>().ShowRankTierChange();
        if (fishingData.isMapBuff)
        {
            fishingData.isMapBuff = false;
        }
        else
        {
            fishingBehavior?.RodBehaviour.gameObject.SetActive(true);
            fishingBehavior.cameraAnimator.speed = 1;
            GContext.Publish(new ShowHandEvent() { isShow = true });
            SetMapShow(!IsHideHomeMap);
            if (IsHideHomeMap)
            {
                IsHideHomeMap = false;
            }
            else if (homePanel != null)
            {
                homePanel.OnStart();
            }
        }
    }
    async void RestartShowHomeUIEvent(RestartShowHomeUIEvent e)
    {
        await RestartShowHomeUI(e.isPopupStore);
        // AIHelp removed
    }
    async System.Threading.Tasks.Task RestartShowHomeUI(bool isPopupStore = false)
    {
        PlayEventBGMSound();
        SetMapShow(!IsHideHomeMap);
        if (IsHideHomeMap)
        {
            IsHideHomeMap = false;
        }
        else
        {
            var go = await UIManager.Instance.RestartShowUI(UITypes.HomePanel);
            HomePanel homePanel = go.GetComponent<HomePanel>();
            homePanel.OnStart();
            if (isPopupStore)
            {
                homePanel.PopupStore();
            }
        }
    }
    public override async System.Threading.Tasks.Task StopAsync()
    {
        disposables?.Dispose();
        GContext.Publish(new HideHomePanelEvent());
        UIManager.Instance.DestroyUI(UITypes.BattlePassPanel);
        DestroyImmediate(_mapObj);
        _mapObj = null;
        _light = null;
        if (mapObjPrefab)
        {
            Addressables.Release(mapObjPrefab);
            mapObjPrefab = null;
        }
        if (Raindrop != null)
        {
            Addressables.ReleaseInstance(Raindrop);
            Raindrop = null;
        }
        foreach (var item in BuffSceneFx)
        {
            Addressables.ReleaseInstance(item.Value);
        }
        BuffSceneFx.Clear();
        GContext.container.Unregister<CollectingData>();
        GContext.container.Unregister<FishingData>();
        // AIHelp removed
        await base.StopAsync();
    }

    async void ShowHomeMap(int id)
    {
        if (fishingData.MapId == id)
            return;
        await UIManager.Instance.ShowUI(UITypes.CloudTransitionPanel);
        await new WaitForSeconds(0.5f);
        await ChangeMapDataAsync(id);
        PlayBuffWeather();

        GContext.Publish(new EndTransition());
    }

    void OnResetFishingStatusEvent(ResetFishingStatusEvent e)
    {
        if (e.isSupplyDrop)
        {
            if (e.playSupplyDropClaim)
            {
                fishingBehavior?.PlaySupplyDropClaim();
            }
            else
            {
                OnSupplyDropEnd(e.fishItemId);
            }
        }
        else
        {
            ResetFishingStatus(e.restart);
        }
    }

    // 进入界面后，重置钓鱼状态
    void ResetFishingStatus(bool restart = false)
    {
        if (Raindrop != null)
        {
            Raindrop.SetActive(false);
        }
        fishingBehavior.GetFish.gameObject.SetActive(true);
        fishingBehavior?.RodBehaviour.fishingLineRenderer.gameObject.SetActive(false);
        fishingBehavior?.CameraReset(fishingData.supplyDropCtrl != null);
        fishingBehavior?.RodReset();
        if (!restart)
        {
            GetFishByWeight();
        }
        else
        {
            RestartFishing(fishingData.fishItem.RedirectID);
        }
        InitData();
        fishingBehavior?.PrepareFishing();
        //await Awaiters.Seconds(fishingData.fishingBehaviorConf.rodAppearDelay);
        fishingBehavior?.SetShowRod(!fishingData.IsHideRod);
        // TODO: restore when SupplyDropCtrl is available
        // if (fishingData.supplyDropCtrl != null)
        // {
        //     OpenSupplyDrop();
        //     return;
        // }
    }

    // TODO: restore when SupplyDropCtrl is available
    // void OpenSupplyDrop()
    // {
    //     SupplyDropCtrl supplyDropCtrl = fishingData.supplyDropCtrl;
    //     supplyDropCtrl.ShowSupplyDropModel();
    // }

    void OnSupplyDropEnd(int fishItemID)
    {
        RestartShowHomeUIEvent restartShowHomeUIEvent = new RestartShowHomeUIEvent();
        GContext.Publish(restartShowHomeUIEvent);
        if (fishItemID > 0)
        {
            CheckTargetBuff(fishItemID);
        }
        else
        {
            fishingBehavior?.SetShowRod(true);
        }
        fishingBehavior?.cameraAnimator.SetTrigger("_preparing");
    }


    public async void PlayerRaindrop(string fxName)
    {
        if (Raindrop != null && Raindrop.name != fxName)
        {
            Addressables.ReleaseInstance(Raindrop);
            Raindrop = null;
        }
        if (Raindrop == null)
        {
            Raindrop = await Addressables.InstantiateAsync(fxName, transform).Task;
            if (Raindrop != null)
            {
                Raindrop.name = fxName;
                Raindrop.transform.SetParent(Camera.main.transform);
                Raindrop.transform.localRotation = Quaternion.identity;
            }
        }
        if (Raindrop != null)
        {
            Raindrop.SetActive(false);
            Raindrop.SetActive(true);
        }
    }
    void SetRodData(int id)
    {
        _rodId = id;
        var _fishRodData = _tables.TbRodData[id];
        fishingData.SetRodData(_fishRodData);
        GContext.Publish(new ChangeRodDataEvent(_rodId));
    }
    //切换鱼竿
    async System.Threading.Tasks.Task ChangeRodData(int id)
    {
        if (_rodId == id)
            return;
        SetRodData(id);
        //加载鱼竿模型
        await InitFishRodAsync();
        GContext.Publish(new EventFishingSound(SoundType.audio_fishing_switchrod));
    }

    void RestartFishing(int id)
    {
        var curFishData = _tables.TbFishData[id];
        fishingData.ChangeFishData(curFishData);
        fishingData.fishEatDataList = new List<FishData>
        {
            fishingData.curFishData
        };
        LoadFishList();
    }

    //切换鱼
    void ChangeFishData(int id)
    {
        var curFishData = _tables.TbFishData[id];
        fishingData.ChangeFishData(curFishData);
        //获取游弋鱼
        GetFishByWeightSwim();
        //连吃序列
        GetFishEatFish();
        //加载游弋鱼模型

        if (swimItem != null)
        {
            var fishEatFish = _tables.TbFishEatFish.GetOrDefault(swimItem.RedirectID);
            if (fishEatFish != null)
            {
                var cruiseList = fishEatFish.CruiseAppearForTargetFishQuality;
                float cruiseProb = Random.Range(0, 100);
                if (cruiseProb < cruiseList[fishingData.fishEatDataList[^1].Quality - 1] * 100)
                {
                    InitSwimFishAsync();
                }
            }
        }
        LoadFishList();
    }
    //随机游弋鱼
    public void GetFishByWeightSwim()
    {
        int itemID = playerFishData.GetFishSwimToMap(fishingData.MapId);
        swimItem = null;
        fishingData.swimFishData = null;
        if (itemID <= 0)
        {
            swimItem = FishBasicRandom();
            if (swimItem == null)
            {
                return;
            }
            fishingData.swimFishData = _tables.TbFishData[swimItem.RedirectID];
            if (swimItem.Quality > fishingData.fishItem.Quality && fishingData.swimFishData.EatFishID > 0)
            {
                var swimFishEatFish = _tables.TbFishEatFish.GetOrDefault(fishingData.swimFishData.EatFishID);
                if (swimFishEatFish != null)
                {
                    //itemID = swimItem.ID;
                    //playerFishData.SetFishSwimToMap(fishingData.MapId, itemID);
                    return;
                }
            }
            swimItem = null;
            fishingData.swimFishData = null;
        }
        else if (itemID != fishingData.fishItem.ID)
        {
            swimItem = _tables.GetItemData(itemID);
            fishingData.swimFishData = _tables.TbFishData[swimItem.RedirectID];
        }
    }
    //获取吃鱼序列
    void GetFishEatFish()
    {
        fishingData.fishEatDataList = new List<FishData>();
        if (fishingData.IsEventGameFish())
        {
            fishingData.fishEatDataList.Add(fishingData.curFishData);
            return;
        }
        if (fishingData.fixedFishList != null && fishingData.fixedFishList.EatFishType != 0)
        {
            var fishItem = _tables.GetItemData(fishingData.fixedFishList.EatenFishID);
            var fishData = _tables.TbFishData[fishItem.RedirectID];
            fishingData.fishEatDataList.Add(fishData);
            fishingData.fishEatDataList.Add(fishingData.curFishData);
            return;
        }
        //目标鱼没有吃鱼编号直接钓起
        if (fishingData.curFishData.EatFishID > 0)
        {
            FishEatFish fishEatFish = _tables.TbFishEatFish.GetOrDefault(fishingData.curFishData.EatFishID);
            if (fishEatFish != null)
            {
                float pullingProb = Random.Range(0, 100);
                //是否直接钓起
                if (pullingProb > fishEatFish.PullingProb * 100)
                {
                    //构建连吃序列 有游弋鱼 且 目标鱼的品质大于等于游弋鱼的品质
                    //if (fishingData.swimFishData != null && fishingData.curFishData.Quality > fishingData.swimFishData.Quality)
                    //{
                    //    //根据游弋鱼的吃鱼编号筛选
                    //    var swimFishEatFish = _tables.TbFishEatFish.GetOrDefault(fishingData.swimFishData.EatFishID);
                    //    if (swimFishEatFish != null)
                    //    {
                    //        //根据游弋鱼的连吃权重选首鱼
                    //        FishData fishData = GetFirstFishQuality(swimFishEatFish);
                    //        if (fishData != null)
                    //        {
                    //            fishingData.fishEatDataList.Add(fishData);
                    //            //游弋鱼添加到列表
                    //            fishingData.fishEatDataList.Add(fishingData.swimFishData);
                    //            playerFishData.SetFishSwimToMap(fishingData.MapId, 0);
                    //            //根据目标鱼的连吃权重筛选连吃数量
                    //            int middleCount = GetMiddleFishCount(fishEatFish);
                    //            //大于游弋鱼品质的MiddleFishQuality
                    //            List<int> quality = fishEatFish.MiddleFishQuality.Where(_ => _ > fishData.Quality).ToList();
                    //            if (middleCount > quality.Count)
                    //            {
                    //                middleCount = quality.Count;
                    //            }
                    //            middleCount -= 1;
                    //            if (middleCount > 0)
                    //            {
                    //                //根据目标鱼的连吃权重筛选
                    //                var fishDataS = GetMiddleFishQuality(fishEatFish, quality, middleCount);
                    //                if (fishDataS.Count > 0)
                    //                {
                    //                    fishingData.fishEatDataList.AddRange(fishDataS);
                    //                }
                    //            }
                    //        }
                    //    }
                    //}
                    //else
                    {
                        //根据目标鱼的连吃权重选首鱼
                        FishData fishData = GetFirstFishQuality(fishEatFish);
                        if (fishData != null)
                        {
                            fishingData.fishEatDataList.Add(fishData);
                            //根据目标鱼的连吃权重筛选连吃数量
                            int middleCount = GetMiddleFishCount(fishEatFish);
                            if (middleCount > 0)
                            {
                                //根据目标鱼编号筛选
                                var fishDataS = GetMiddleFishQuality(fishEatFish, new List<int>(fishEatFish.MiddleFishQuality), middleCount);

                                if (fishDataS.Count > 0)
                                {
                                    fishingData.fishEatDataList.AddRange(fishDataS);
                                }
                            }
                        }
                    }
                }
            }
        }

        fishingData.fishEatDataList.Add(fishingData.curFishData);
    }

    List<FishData> GetMiddleFishQuality(FishEatFish fishEatFish, List<int> quality, int count)
    {
        if (fishEatFish.MiddleFishQuality.Count > count)
        {
            int reward = fishEatFish.MiddleFishQuality.Count - count;
            for (int i = 0; i < reward; i++)
            {
                quality.RemoveAt(Random.Range(0, quality.Count));
            }
        }
        List<FishData> fishDataList = new List<FishData>();

        var DropFishList = _curMapData.DropFishList;
        for (int i = 0; i < quality.Count; i++)
        {
            List<int> FishItemIDList = DropFishList[quality[i] - 1].FishIDList;
            if (FishItemIDList.Count > 0)
            {
                int id = FishItemIDList[Random.Range(0, FishItemIDList.Count)];
                Item item = _tables.GetItemData(id);
                if (item.Type == 4 && item.SubType == 1)
                {
                    fishDataList.Add(_tables.TbFishData[item.RedirectID]);
                }
            }
        }
        return fishDataList;
    }
    FishData GetFirstFishQuality(FishEatFish fishEatFish)
    {
        var DropFishList = _curMapData.DropFishList;
        List<int> FishItemIDList = new List<int>();
        for (int i = 0; i < DropFishList.Count - 1; i++)
        {
            if (fishEatFish.FirstFishQuality.Contains(i + 1))
            {
                FishItemIDList.AddRange(DropFishList[i].FishIDList);
            }
        }
        if (FishItemIDList.Count > 0)
        {
            int id = FishItemIDList[Random.Range(0, FishItemIDList.Count)];
            Item item = _tables.GetItemData(id);
            if (item.Type == 4 && item.SubType == 1)
            {
                return _tables.TbFishData[item.RedirectID];
            }
        }
        return null;
    }
    int GetMiddleFishCount(FishEatFish fishEatFish)
    {
        int count = 0;
        var MiddleFishCountWeight = fishEatFish.MiddleFishCountWeight;
        float allWeight = MiddleFishCountWeight.Sum();
        float randomValue = Random.Range(0, allWeight);
        float curValue = 0;
        for (int i = 0; i < fishEatFish.MiddleFishCount.Count; i++)
        {
            curValue += MiddleFishCountWeight[i];
            if (randomValue <= curValue)
            {
                count = fishEatFish.MiddleFishCount[i];
                break;
            }
        }
        return count;
    }
    void InitSwimFishAsync()
    {
        fishingBehavior?.InitSwimFishAsync(fishingData.swimFishData);
    }
    void LoadFishList(bool isShow = false)
    {
        fishingData.UIEatHpPercent = -1;

        if (fishingData.fishEatDataList.Count > 0)
        {
            var curFishData = fishingData.fishEatDataList[0];
            fishingData.curFishData = curFishData;
            var StrengthToScaleParam = _tables.TbFishStatsConfig.StrengthToScale;
            fishingData.StrengthToScale = new List<float>();
            float value;
            fishingData.StrugglingPower = curFishData.StrugglingPower * collectingData.StatsChange(0);
            fishingData.Speed = curFishData.Speed * collectingData.StatsChange(1);
            fishingData.Vigilance = curFishData.Vigilance * collectingData.StatsChange(2);
            for (int i = 0; i < 4; i++)
            {
                value = fishingData.StrugglingPower * StrengthToScaleParam[i + 2];
                fishingData.StrengthToScale.Add(Mathf.Clamp(value, StrengthToScaleParam[0], StrengthToScaleParam[1]));
            }
            var VigilanceToTimeParam = _tables.TbFishStatsConfig.VigilanceToTime;
            //Param鱼速度参数 = -(鱼的警惕性 - 参数1) * 参数2，可以为负数
            var viligance = (VigilanceToTimeParam[2] - fishingData.Vigilance) * VigilanceToTimeParam[3];
            fishingData.FishVigilanceToTime = Mathf.Clamp(viligance, VigilanceToTimeParam[0], VigilanceToTimeParam[1]);
            SetWeightIncEvent();
            if (fishingData.fishEatDataList.Count == 1)
            {
                var afterDrop = collectingData.OnChangeFishData();
                if (fishingData.IsRetry)
                {
                    fishingData.FishingRetryPowerReduction *= _tables.TbGlobalConfig.FishingRetryPowerReduction;
                    fishingData.FishingRetryEscapeReduction *= _tables.TbGlobalConfig.FishingRetryEscapeReduction;
                    fishingData.FishingRetryHPReduction *= _tables.TbGlobalConfig.FishingRetryHPReduction;

                    Debug.Log("FishingRetryPowerReduction :" + fishingData.FishingRetryPowerReduction);

                    fishingData.StrugglingPower *= fishingData.FishingRetryPowerReduction;
                }
                fishingBehavior?.InitFishAsync(fishingData.curFishData.Fbx, _fishScale, isShow, afterDrop);
            }
            else
            {
                fishingBehavior?.InitFishAsync(fishingData.curFishData.Fbx, _fishScale, isShow);
            }
            fishingData.fishEatDataList.RemoveAt(0);
            GContext.Publish(new OnFishChangeEvent());
        }
        if (fishingData.fishEatDataList.Count > 0)
        {
            //加载吃鱼模型
            var data = fishingData.fishEatDataList[0];
            fishingData.swimFishData = data;
            fishingData.InitEatHp();
            fishingBehavior?.InitSwimFishAsync(data);
        }
    }
    private void InitData()
    {
        // 初始化是否正在收线
        fishingData.IsDrawing = false;
        fishingBehavior?.InitAni();
        // 初始化是否正在抓鱼
        fishingData.IsCatchingFish = false;
        // 初始化是否抓到鱼了
        fishingData.IsCaughtFish = false;
        // 是否弹出奖励界面
        fishingData.IsShowRewardPanel = false;
    }
    private void SetWeightIncEvent()
    {
        fishingData.CardLevel = playerFishData.GetDataLevel(fishingData.curFishData.ID);
        if (fishingData.CardLevel > 0)
        {
            cfg.FishCard fishCard = _tables.TbFishCard[fishingData.curFishData.FishCardID];
            fishingData.WeightIncEvent = fishCard.WeightMagList[fishingData.CardLevel - 1]; //重量加成参数 = 针对特定鱼的重量加成 + 基于基础重量的重量加成 + 总体重量加成，初始为0
            fishingData.CardDamageMag = fishCard.DamageMagList[fishingData.CardLevel - 1]; //伤害加成参数 = 针对特定鱼的伤害加成 + 基于基础伤害的伤害加成 + 总体伤害加成，初始为0
        }
        else
        {
            fishingData.WeightIncEvent = 0;
            fishingData.CardDamageMag = 0;
        }

        if (fishingData.IsNewItemFish())
        {
            fishingData.EventFishDamageMag = GContext.container.Resolve<PlayerData>().benefitsEventFishDamage;
        }
        else
        {
            fishingData.EventFishDamageMag = 0;
        }

        //鱼的缩放比例
        _fishScale = Mathf.Min(fishingData.curFishData.MaxWeightMag, fishingData.WeightIncEvent) / fishingData.curFishData.MaxWeightMag *
                     (fishingData.curFishData.MaxScale - fishingData.curFishData.MinScale) +
                     fishingData.curFishData.MinScale;
    }

    void BotLuckBasicRandom()
    {
        var config = _tables.TbGlobalConfig;
        //if (playerFishData.BotCount >= config.BotSeqExtraWeight.Count)
        //{
        //    playerFishData.BotCount = config.BotSeqExtraWeight.Count - 1;
        //}
        float BotLuck = config.BotLuckBasic[0] /** config.BotSeqExtraWeight[playerFishData.BotCount]*/ + playerFishData.InitBotLuck * config.BotLuckParam[0];
        float FishLuck = config.BotLuckBasic[1] + playerFishData.InitBotLuck * config.BotLuckParam[1];
        if (BotLuck < 0.0001f)
        {
            SetFishBasic();
            return;
        }
        if (FishLuck < 0.0001f)
        {
            BotBasicRandom();
            return;
        }
        float allLuck = BotLuck + FishLuck;
        float randomValue = Random.Range(0, allLuck);
        if (randomValue < FishLuck)
        {
            SetFishBasic();
        }
        else
        {
            //漂流瓶
            BotBasicRandom();
        }
    }
    void SetFishBasic()
    {
        int activateItemId = GContext.container.Resolve<FishingEventData>().GetActivateItemId();
        if (activateItemId == 0)
        {
        }

        if (activateItemId > 0)
        {
            fishingData.fishItem = GContext.container.Resolve<Tables>().GetItemData(activateItemId);
            return;
        }
        
        collectingData.GetFishByWeight();
        if (fishingData.fishItem == null)
        {
            fishingData.fishItem = FishBasicRandom();
        }
        collectingData.ExtraDrop();
    }
    Item FishBasicRandom()
    {
        var config = _tables.TbGlobalConfig;
        var FishLuckBasic = new List<float>(config.FishLuckBasic);
        var FishLuckParam = new List<float>(config.FishLuckParam);
        MoreFish moreFish = GContext.container.Resolve<BuffDataCenter>().GetWeelyBuffTimeData<MoreFish>();
        if (moreFish != null && moreFish.Quality > 0 && moreFish.Quality <= FishLuckBasic.Count)
        {
            FishLuckBasic[moreFish.Quality - 1] = moreFish.FishLuckBasic;
            FishLuckParam[moreFish.Quality - 1] = moreFish.FishLuckParam;
        }

        float[] fishBasic = new float[FishLuckBasic.Count];
        float allBasic = 0;
        for (int i = 0; i < FishLuckBasic.Count; i++)
        {
            fishBasic[i] = FishLuckBasic[i] + playerFishData.InitFishLuck * FishLuckParam[i];
            if (fishBasic[i] > 0.0001f)
            {
                allBasic += fishBasic[i];
            }
        }
        float randomValue = Random.Range(0, allBasic);
        float curValue = 0;
        int index = 0;
        for (int i = 0; i < FishLuckBasic.Count; i++)
        {
            if (fishBasic[i] > 0.0001f)
            {
                curValue += fishBasic[i];
                if (randomValue <= curValue)
                {
                    index = i;
                    break;
                }
            }
        }
        List<int> FishIDList = _curMapData.DropFishList[index].FishIDList;
        int selectFishIndex = Random.Range(0, FishIDList.Count);
        return _tables.GetItemData(FishIDList[selectFishIndex]);
    }
    void BotBasicRandom()
    {
        var config = _tables.TbGlobalConfig;
        float all = config.BotRandParam.Sum();
        float randomValue = Random.Range(0, all);
        float curValue = 0;
        for (int i = 0; i < config.BotRandParam.Count; i++)
        {
            if (config.BotRandParam[i] > 0.0001f)
            {
                curValue += config.BotRandParam[i];
                if (randomValue <= curValue)
                {
                    fishingData.fishItem = _tables.GetItemData(_curMapData.DropFishList[^1].FishIDList[i]);
                    break;
                }
            }
        }
    }
    public void GetFishByWeight()
    {
        fishingData.Reset();
        collectingData.Reset();

        if (playerFishData.GetAnglingCount() < _tables.TbFixedFishList.DataList.Count && GContext.container.Resolve<PlayerData>().lastMapId == _tables.TbMapData.DataList[0].ID)
        {

            fishingData.fixedFishList = _tables.TbFixedFishList.DataList[playerFishData.GetAnglingCount()];
            fishingData.fishItem = _tables.GetItemData(fishingData.fixedFishList.FishID);
            if (fishingData.fixedFishList.IsEventtargetTrigger && GContext.container.Resolve<FishingEventData>().VirtualCollectingTargetEvent)
            {
                collectingData.GetFishByWeight(fishingData.fixedFishList.EventtargetTriggerParam);
                collectingData.ExtraDrop(true);
            }
        }
        else
        {
            BotLuckBasicRandom();
        }
        int id = 10111;

        if (fishingData.fishItem?.RedirectID > 0)
        {
            id = fishingData.fishItem.RedirectID;
        }
        ChangeFishData(id);
    }

    //切换地图
    async System.Threading.Tasks.Task ChangeMapDataAsync(int id)
    {
        if (fishingData.MapId == id)
            return;
        fishingData.MapId = id;
        GContext.container.Resolve<PlayerData>().SetCurrentMapId(id);
        PlayBuffFx();
        _curMapData = _tables.TbMapData[id];
        fishingData.curMapData = _curMapData;
        //检查Buff
        fishingData.isMapBuff = GContext.container.Resolve<BuffDataCenter>().CheckMapBuff(id);
        await LoadMapByCurID();
    }
    async Task CheckTargetBuff(int itemID)
    {
        Item item = _tables.GetItemData(itemID);
        if (item.IsSpinachItem())
            return;
        //鱼线消失
        fishingData.isAddTargetBuff = item.SubType == 4;
        fishingData.isAddPiggyBank = item.SubType == 22;
        fishingData.isAddBarginPack = item.SubType == 21;
        fishingData.isAwaitTargetBuff = true;
        if (fishingData.isAddTargetBuff)
        {
            GContext.container.Resolve<BuffDataCenter>().CheckTargetBuff();
        }
        //显示 buff 界面
        //fishingBehavior.cameraAnimator.SetTrigger("_pullingkeepsakeclaim");
        await Awaiters.Seconds(0.333f /*+ fishingData.fishingBehaviorConf.rodAppearDelay*/);
        fishingBehavior.ShowRod(true);
        fishingBehavior.RodBehaviour.fishingLineRenderer.gameObject.SetActive(true);
        await Awaiters.Seconds(0.25f);
        await Awaiters.Until(() => !fishingData.isAwaitTargetBuff);
        fishingData.isShowTargetPanel = true;
        if (fishingData.isAddTargetBuff)
        {
            await UIManager.Instance.ShowUI(UITypes.HomeTargetBuffPopupPanel);
        }
        else if (fishingData.isAddPiggyBank || fishingData.isAddBarginPack)
        {
            await UIManager.Instance.ShowUI(UITypes.HomeGiftButtonPopupPanel);
        }
        await Awaiters.Seconds(2.5f);
    }
    async System.Threading.Tasks.Task LoadMapByCurID()
    {

#if AGG
        using (var e = GEvent.GameEvent("enter_map", gaSend: false))
        {
            e.AddContent("camp_id", GContext.container.Resolve<CampDataMM>().Id)
            .AddContent("map_name", _curMapData.Name);
        }
#endif
        if (mapObjPrefab)
        {
            Addressables.Release(mapObjPrefab);
        }
        if (_mapObj != null)
        {
            DestroyImmediate(_mapObj);
            _mapObj = null;
            fishingBehavior = null;
        }


        mapObjPrefab = await Addressables.LoadAssetAsync<GameObject>(_curMapData.EnvName).Task;
        if (mapObjPrefab != null)
        {
            _mapObj = Instantiate(mapObjPrefab);
            _light = _mapObj.transform.Find("Light");
            Transform switchOb = _mapObj.transform.Find("Misc/switch");
            if (switchOb != null)
            {
                //天气系统
                Weather weather = switchOb.GetComponent<Weather>();
                if (weather == null)
                {
                    switchOb.gameObject.AddComponent<Weather>();
                }
            }
            //_mapObj.transform.Find("FishingPoint/FishingTool").gameObject.SetActive(false);
            fishingBehavior = _mapObj.transform.Find("FishingPoint/FishingTool").GetComponent<FishingBehaviorB>();
            fishingBehavior.fishCome.LoadSplines(_curMapData.Splines);
            fishingBehavior.gameObject.SetActive(true);
            fishingBehavior.Init();
            await fishingBehavior.LoadHand();
            fishingBehavior.cameraAnimator.Play("Preparing01", -1, 0);
            fishingBehavior.cameraAnimator.speed = 0;
            if (fishingData.fishRodData != null)
            {
                LoadingScreen.SetProgress(0.95f);
                await InitFishRodAsync();
            }

            fishingBehavior?.OnFishingEnable();

            //加载鱼模型
            GetFishByWeight();
            if (fishingData.isMapBuff)
            {
                await UIManager.Instance.ShowUI(UITypes.UnlockNewMapPopupPanel);
                fishingBehavior.cameraAnimator.Play("EnterMap", -1, 0);
            }
            GContext.Publish(new EndTransition());
        }
        else
        {
            Debug.LogError($"加载地图::{_curMapData.EnvName} 失败,没有资源");
        }
    }
    async System.Threading.Tasks.Task InitFishRodAsync()
    {
        await fishingBehavior?.InitFishRodAsync(fishingData.fishRodData);
    }
    async Task OnCameraSpeedEvent()
    {
        fishingBehavior.cameraAnimator.speed = 1;
        await Awaiters.Seconds(fishingData.fishingBehaviorConf.rodEnterMapDelay);
        fishingBehavior?.RodBehaviour.gameObject.SetActive(true);
        GContext.Publish(new ShowHandEvent() { isShow = true });
    }
    float friendUpdateTime = 0;
    float friendUpdate = 1800f;
    public void ResetWaitForUpdateInvitedListCount(float waitTime)
    {
        friendUpdateTime = ((float)friendUpdate) - waitTime;
    }
    void FriendUpdate()
    {
    }

    void LeadboardUpdate()
    {
        leadboardUpdateTime += Time.deltaTime;
        if (leadboardUpdateTime >= leadboardUpdate)
        {
            leadboardUpdateTime = 0;
            GContext.container.Resolve<FishingEventData>().GetRankData();
        }
    }

    // 更新鱼的血量和状态，通过 FishingPanelB 的 update 函数调用
    void Update()
    {
        if (_tables == null)
        {
            return;
        }
        LeadboardUpdate();
        FriendUpdate();
    }
    public void SetWeather(bool changeSound = true)
    {
        if (fishingData.isWeather)
        {
            fishingData.isWeather = false;
            GContext.Publish(new WeatherEvent() { State = 2 });
            if (changeSound)
            {
                PlayEventBGMSound();
            }
        }
    }
    public void PlayEventBGMSound()
    {
        bool IsDarkness = GContext.container.Resolve<BuffDataCenter>().IsDarkness(fishingData.MapId);
        if (IsDarkness)
        {
            if (BGMName == "BGM_Rain")
            {
                return;
            }
            BGMName = "BGM_Rain";
            GContext.Publish(new EventBGMSound("BGM_Rain"));
            return;
        }
        if (BGMName == _curMapData.BGM)
        {
            return;
        }
        BGMName = _curMapData.BGM;
        GContext.Publish(new EventBGMSound(_curMapData.BGM));
    }

    public void SetMapShow(bool show)
    {
        if (_mapObj != null)
        {
            _mapObj.SetActive(show);
        }
    }
    Dictionary<string, GameObject> BuffSceneFx = new Dictionary<string, GameObject>();
    bool isLoadBuffFxIng;
    async void PlayBuffFx()
    {
        string fxName = GContext.container.Resolve<BuffDataCenter>().GetSceneFx(fishingData.MapId);
        foreach (var item in BuffSceneFx)
        {
            item.Value.SetActive(item.Key == fxName);
        }
        if (!isLoadBuffFxIng && !string.IsNullOrEmpty(fxName) && !BuffSceneFx.ContainsKey(fxName))
        {
            isLoadBuffFxIng = true;
            GameObject buffFx = await Addressables.InstantiateAsync(fxName, transform).Task;
            BuffSceneFx[fxName] = buffFx;
            isLoadBuffFxIng = false;
        }
    }
    void PlayBuffWeather()
    {
        bool IsDarkness = GContext.container.Resolve<BuffDataCenter>().IsDarkness(fishingData.MapId);
        WeatherEvent weatherEvent = new WeatherEvent() { State = IsDarkness ? 1 : 2 };
        GContext.Publish(weatherEvent);
        //目标奖励活动 天气变化
        PlayEventBGMSound();
    }
    GameObject newItemFx = null;

    void ReleaseNewItemFx()
    {
        if (newItemFx != null)
        {
            Addressables.ReleaseInstance(newItemFx);
            newItemFx = null;
        }
        GContext.Publish(new EventBGMSound(_curMapData.BGM));
    }
    async void PlayNewItemFx(PlayNewItemFxEvent e)
    {
        if (e.type == 0)
        {
            await Awaiters.Seconds(e.PerformanceDelay);
            if (e.IsDarkness)
            {
                WeatherEvent weatherEvent = new WeatherEvent() { State = 1 };
                GContext.Publish(weatherEvent);
                fishingData.isWeather = true;
            }
            if (!string.IsNullOrEmpty(e.fxName) && e.fxName != "None")
            {
                newItemFx = await Addressables.InstantiateAsync(e.fxName, transform).Task;
            }
            if (!string.IsNullOrEmpty(e.audioName) && e.audioName != "None")
            {
                GContext.Publish(new EventBGMSound(e.audioName));
            }
        }
        else if (e.type == 1)
        {
            if (newItemFx != null)
            {
                Addressables.ReleaseInstance(newItemFx);
                newItemFx = null;
            }
        }
        else
        {
            ReleaseNewItemFx();
        }
    }

    void OnEventMainBGM(EventMainBGM e)
    {
        GContext.Publish(new EventBGMSound(_curMapData.BGM));
    }
    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    protected override void OnDestroy()
    {
        EnableFishingVolume(false);
    }

    public void EnableFishingVolume(bool enable)
    {
        if (fishingVolume != null)
        {
            fishingVolume.enabled = enable;
        }
        Camera.main?.GetComponent<FishingCamHelper>()?.EnableFishingCam(enable);
    }

    public void SetFishingFocalVolume(float value)
    {
        if (fishingVolume != null)
        {
            //修改 fishingVolume里面的Depth of Field 里面 FocalLength 的值
            var dof = fishingVolume.sharedProfile.components.Find(x => x is UnityEngine.Rendering.Universal.DepthOfField) as UnityEngine.Rendering.Universal.DepthOfField;
            if (dof != null)
            {
                dof.focalLength.Override(value);
            }
        }
    }
}
