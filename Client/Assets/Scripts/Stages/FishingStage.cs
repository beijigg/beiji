using asap.core;
using cfg;
using Game;
using GameCore;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace game
{
    public struct RewardPanelClose
    {

    }
    public struct EvtAPISvrUnauthorized
    {
    }
    public struct EvtAPISvrLoginSuccess
    {
    }
    public struct RewardPanelCloseSkipFace
    {

    }
    public struct TargetAddData
    {
        public TargetAddData(int id, int curCount, int addCount, bool fly = true)
        {
            this.id = id;
            this.curCount = curCount;
            this.addCount = addCount;
            this.fly = fly;
        }
        public int id;
        public int curCount;
        public int addCount;
        public bool fly;
    }
    public struct ShowData
    {
        public ShowData(List<ItemData> itemDatas, RewardType rewardType = RewardType.Normal, int id = 0)
        {
            this.itemDatas = itemDatas;
            this.rewardType = rewardType;
            this.id = id;
            textValue = "";
        }
        public ShowData(ItemData itemData)
        {
            this.itemDatas = new List<ItemData>
            {
                itemData
            };
            this.rewardType = RewardType.Normal;
            this.id = 0;
            textValue = "";
        }
        public ShowData(RewardType rewardType = RewardType.Open, int id = 0, string textValue = "")
        {
            this.itemDatas = null;
            this.rewardType = rewardType;
            //弹窗相应-1数量中断
            this.id = id;
            this.textValue = textValue;
        }
        public List<ItemData> itemDatas;
        public RewardType rewardType;
        public int id;
        public string textValue;
    }
    public class CurRewardQCount
    {
        public int count;
    }
    public enum RewardType
    {
        Open,
        Normal,
        CardHolder,
        SkillUpgrade,
        CollectionAlbum,
        FeaturesUnlock,
        BenefitUpgrade,
        Destroy,
        NormalOne,
        NormalRestore,

        FishBoxOpen,
        NewRod,
        AutoOpen,

        FishBoxFly,
        FishBoxFlyRestore,

        FishCardBoxOpen,
    }
    public class UnloadActToNextAct
    {
        public UnloadActToNextAct(string actId = "FishingAct", UIType transitionPanel = null, float time = 0.5f)
        {
            this.actId = actId;
            if (transitionPanel == null)
            {
                TransitionPanel = UITypes.CloudTransitionPanel;
            }
            else
            {
                TransitionPanel = transitionPanel;
            }

            this.time = time;
        }
        public string actId;
        public UIType TransitionPanel = UITypes.CloudTransitionPanel;
        public float time = 0.5f;
    }
    public class FishingStage : AStage
    {
        public List<TargetAddData> q_TargetAddData = new List<TargetAddData>();
        public List<TargetAddData> q_TargetShowData = new List<TargetAddData>();
        [Inject]
        public IUserService UserService { get; set; }

        Queue<ShowData> itemDatasQueue = new Queue<ShowData>();
        ShowData fishBoxOpen = new ShowData();
        bool fishCardOpen = false;
        //Queue<ShowData> itemDatasQueueNext = new Queue<ShowData>();

        Dictionary<string, Queue<ShowData>> itemDatasQueueNextDic = new Dictionary<string, Queue<ShowData>>();

        public bool IsNextQueue = false;
        public string NextQueueKey;
        CompositeDisposable disposable = new CompositeDisposable();
        string actName = "";
        FishingStageData stageData;
        bool rewardShowing = false;

        private AutoRestart _autoRestart;

        public override async Task StartAsync()
        {
            LoadingScreen.SetProgress(0.54f);
            await Awaiters.NextFrame;

            // wait authorize , 5 sec max
            var checkAuthorTimes = 0;
            while (checkAuthorTimes < 10 && !UserService.IsAuthorized)
            {
                await Task.Delay(500);
                checkAuthorTimes++;
            }

            if (!UserService.IsAuthorized)
            {
                Debug.LogWarning("[FishingStage::startAsync] Api Svr not author");
            }

            if (GContext.container.Resolve<IConfig>().Get("DEBUG", "0") == "1")
            {
                await UnityEngine.AddressableAssets.Addressables.InstantiateAsync("IngameDebugConsole");
            }
            await GContext.container.Resolve<SoundMgr>().Init((progress) => LoadingScreen.SetProgress(0.55f + progress * 0.2f));
            //GContext.Publish()
            stageData = new FishingStageData();

            LoadingScreen.SetProgress(0.75f);

            // 注册 EventTokenService 为单例，供活动代币相关逻辑统一使用
            // TODO: restore when EventTokenService is available
            // GContext.container.Register<IEventTokenService,EventTokenService>().AsSingleton();

            InitData();
            InitManager();
            GContext.container.RegisterInstance<IStageData>(stageData);
            GContext.OnEvent<TargetAddData>().Subscribe(OnAddTarget).AddTo(disposable);
            GContext.OnEvent<ShowData>().Subscribe(OnShowDataEvent).AddTo(disposable);
            GContext.OnEvent<ItemClick>().Subscribe(OnItemClickSettlementEvent).AddTo(disposable);
            GContext.OnEvent<CurRewardQCount>().Subscribe(GetShowDataCount).AddTo(disposable);
            GContext.OnEvent<UnloadActToNextAct>().Subscribe(ToFishingStageAct).AddTo(disposable);
            // GContext.OnEvent<game.EvtAPISvrUnauthorized>().Subscribe(OnUnauthorized).AddTo(disposable);
            await GContext.container.Resolve<IUIService>().LoadAtlas();
            LoadingScreen.SetProgress(0.77f);

            //这里拿补单信息，拿到之后再进入主界面处理
            await GContext.container.Resolve<PlayerShopData>().GetReplenishmentData();
            PlayerData playerData = GContext.container.Resolve<PlayerData>();
            //加载当前场景
            var mapData = playerData.GetCurrentMapData();
            ILoadResourceService loadResourceService = GContext.container.Resolve<ILoadResourceService>();
            List<string> mapNames = new List<string>() { mapData.EnvName };
            mapNames.AddRange(GContext.container.Resolve<CampDataMM>().AllPrefabs);
            bool result = await loadResourceService.Loading(mapNames, (progress) => LoadingScreen.SetProgress(0.77f + progress * 0.13f));
            if (!result)
            {
                playerData.SetCurrentMapId(GContext.container.Resolve<Tables>().TbMapData.DataList[0].ID);
            }
            LoadingScreen.SetLoadingInfo(LocalizationMgr.GetText("msg_loadingfinishing"));

            GContext.container.Resolve<LeadboardData>().SetLvData();
            await base.StartAsync();
            //静默加载后续场景
            playerData.LoadNewMap();
            //更新数据
            //GContext.container.Resolve<LeadboardData>().UpdateMemberRank();
            LoadingScreen.SetProgress(1);
            //AntiAddiction
            // InitEvent();
            // GContext.container.Resolve<AntiCheatManager>().CheckBan();
            _autoRestart = new AutoRestart();
            _autoRestart.Init();
        }

        void InitEvent()
        {
            MainThreadDispatcher.OnApplicationPauseAsObservable()
                .Where(paused => !paused)
                .Subscribe(paused => { _ = OnApplicationResumedAsync(); })
                .AddTo(disposable);
        }

        private async Task OnApplicationResumedAsync()
        {
            var userService = UserService;
            if (userService == null || !userService.IsLogin)
                return;

            var mailService = GContext.container.Resolve<IInGameMailService>();
            if (mailService != null)
            {
                await mailService.FetchMail();
            }
        }

        void InitData()
        {
            GContext.container.Resolve<CampDataMM>().Init();
            GContext.container.Resolve<PlayerData>().Init();
            GContext.container.Resolve<FishingEventData>().Init();
            GContext.container.Resolve<PlayerFishData>().Init();
            GContext.container.Resolve<GuideDataCenter>().Init();
            GContext.container.Resolve<PlayerShopData>().Init();
            GContext.container.Resolve<TriggerPackData>().Init();
            //- 不要再这里Init,保持原来的数据
            GContext.container.Resolve<AchievementDataManager>().Init();
            GContext.container.Resolve<SmallGameData>().Init();
            GContext.Publish(new ConditionTypeEvent { type = cfg.ConditionType.LoginDays, count = 1 });
        }
        private void OnAddTarget(TargetAddData data)
        {
            if (data.fly)
            {
                q_TargetAddData.Add(data);
            }
            q_TargetShowData.Add(data);
        }

        public void ClearTargetAddData()
        {
            q_TargetAddData.Clear();
            q_TargetShowData.Clear();
        }

        void GetShowDataCount(CurRewardQCount curRewardQCount)
        {
            curRewardQCount.count = itemDatasQueue.Count;
            if (fishCardOpen)
            {
                curRewardQCount.count++;
            }
            if (fishBoxOpen.id > 0)
            {
                curRewardQCount.count++;
            }
        }

        void OnShowDataEvent(ShowData data)
        {
            if (data.rewardType == RewardType.Open || data.rewardType == RewardType.AutoOpen)
            {
                ShowReward(data);
            }
            else if (data.rewardType == RewardType.Destroy)
            {
                OnDestroyUI(data);
            }
            else
            {
                OnAddItem(data);
            }
        }

        void OnAddItem(ShowData showData)
        {
            if (IsNextQueue)
            {
                //if (showData.rewardType == RewardType.FishBoxOpen)
                //{
                //    if (itemDatasQueueNext.Where((_) => _.rewardType == showData.rewardType).Count() > 0)
                //    {
                //        return;
                //    }
                //}
                //itemDatasQueueNext.Enqueue(showData);
                if (!itemDatasQueueNextDic.TryGetValue(NextQueueKey, out Queue<ShowData> queue))
                {
                    queue = new Queue<ShowData>();
                    itemDatasQueueNextDic.Add(NextQueueKey, queue);
                }
                queue.Enqueue(showData);
            }
            else
            {
                if (showData.rewardType == RewardType.FishBoxOpen)
                {
                    if (fishBoxOpen.id > 0)
                    {
                        showData.itemDatas = null;
                    }
                    fishBoxOpen = showData;
                }
                else if (showData.rewardType == RewardType.CardHolder)
                {
                    fishCardOpen = true;
                }
                else
                {
                    itemDatasQueue.Enqueue(showData);
                }
            }
        }
        public void NextToQueue(string nextQueueKey)
        {
            if (itemDatasQueueNextDic.ContainsKey(nextQueueKey))
            {
                var queue = itemDatasQueueNextDic[nextQueueKey];
                if (queue.Count > 0)
                {
                    while (queue.Count > 0)
                    {
                        itemDatasQueue.Enqueue(queue.Dequeue());
                    }
                }
                itemDatasQueueNextDic.Remove(nextQueueKey);
            }
            //if (itemDatasQueueNext.Count > 0)
            //{
            //    while (itemDatasQueueNext.Count > 0)
            //    {
            //        itemDatasQueue.Enqueue(itemDatasQueueNext.Dequeue());
            //    }
            //}
        }
        ShowData showData;
        void ShowReward(ShowData showData)
        {
            AddBox();
            if (itemDatasQueue.Count == 0 || rewardShowing)
            {
                return;
            }
            this.showData = showData;
            ShowPeek();
        }
        void AddBox()
        {
            if (fishCardOpen)
            {
                var fishCardShowData = new ShowData(RewardType.CardHolder);
                itemDatasQueue.Enqueue(fishCardShowData);
                fishCardOpen = false;
            }

            if (fishBoxOpen.id > 0)
            {
                itemDatasQueue.Enqueue(fishBoxOpen);
                fishBoxOpen = new ShowData();
            }
        }
        void OnDestroyUI(ShowData showData)
        {
            rewardShowing = false;
            AddBox();
            GContext.container.Resolve<PlayerData>().ShowNewRod();

            if (itemDatasQueue.Count > 0)
            {
                itemDatasQueue.Dequeue();
                ShowPeek();
            }
            else
            {
                DestroyRewardPanel();
            }
        }

        void DestroyRewardPanel()
        {
            UIManager.Instance.DestroyUI(UITypes.RewardPopupPanel);
            GContext.Publish(new RewardPanelClose());
            if (itemClick != null)
            {
                GContext.Publish<ItemClick>(itemClick);
            }
        }

        async void ShowPeek()
        {
            if (itemDatasQueue.Count == 0 || this.showData.id == 1)
            {
                rewardShowing = false;
                DestroyRewardPanel();
            }
            else
            {
                rewardShowing = true;
                this.showData.id--;
                ShowData curShowData = itemDatasQueue.Peek();
                RewardPopupPanel rewardPopupPanel = (await UIManager.Instance.ShowUI(UITypes.RewardPopupPanel)).GetComponent<RewardPopupPanel>();
                rewardPopupPanel.ShowPanel(curShowData, showData.textValue, showData.rewardType);
            }
        }
        private ItemClick itemClick;
        private async void OnItemClickSettlementEvent(ItemClick data)
        {
            if (data == null)
                return;
            //缓存数据 等待奖励界面关闭，触发
            if (itemClick == null)
            {
                itemClick = data;
                return;
            }
            if (string.IsNullOrEmpty(data.Prefab))
            {
                itemClick = null;
                return;
            }
            // TODO: restore when ItemClickSettlementPanel is available
            // UITypes.ItemClickSettlementPanel.SetType(data.Prefab);
            // var panel = (await UIManager.Instance.ShowUILoad(UITypes.ItemClickSettlementPanel))
            //     ?.GetComponent<ItemClickSettlementPanel>();
            // panel?.SetData(data);
            itemClick = null;
        }
        void ToFishingStageAct(UnloadActToNextAct toFishingStageAct)
        {
            if (actName == toFishingStageAct.actId)
            {
                return;
            }
            var faceService = GContext.container.Resolve<IFaceUIService>();
            faceService.StopFaceUI();
            faceService.StopPostFaceUI();
            UIManager.Instance.panelStack.Clear();
            actName = toFishingStageAct.actId;
            _transitionPanel = toFishingStageAct.TransitionPanel;
            transitionTime = toFishingStageAct.time;
            CloudTransitionPanel();
        }

        async void CloudTransitionPanel()
        {
            var transitionPanel = _transitionPanel ?? UITypes.CloudTransitionPanel;
            await UIManager.Instance.ShowUI(transitionPanel);
            await Awaiters.Seconds(transitionTime);
            UIManager.Instance.DestroyUI(UITypes.LackOfResourcePopupPanel);
            await LoadActAsync(actName);
        }

        // private async void OnUnauthorized(EvtAPISvrUnauthorized evt)
        // {
        //     var userService = GContext.container.Resolve<IUserService>();
        //     // if (userService.IsAuthorized)
        //     // {
        //     //     GameObject go = await UIManager.Instance.ShowUI(UITypes.NoticeConfirmPopupPanel);
        //     //     var noticeConfirmPopupPanel = go.GetComponent<NoticeConfirmPopupPanel>();
        //     //     string title = LocalizationMgr.GetText("UI_NoticePopupPanel_3");
        //     //     string info = LocalizationMgr.GetText("UI_NoticePopupPanel_4");
        //     //     string label = LocalizationMgr.GetText("UI_COMMON_confirm");
        //     //     var stageService = GContext.container.Resolve<IStageService>();
        //     //     noticeConfirmPopupPanel.Init(1, title, info,
        //     //             onClickLeft: () => { stageService.SwitchStageAsync("QuitStage"); },
        //     //             onClose: () => { stageService.SwitchStageAsync("QuitStage"); },
        //     //             btn_left_text: label);
        //     // }
        // }

        public override async Task Stop()
        {
            GContext.container.Unregister<IStageData>();
            disposable.Dispose();
            disposable = null;
            _autoRestart?.Dispose();
            _autoRestart = null;
            await base.Stop();
        }
        protected override void OnDestroy() { }

        //protected override async Task OnActUnload(IAct act, bool requestNextAct)
        //{
        //    if (requestNextAct)
        //    {
        //        var transitionPanel = _transitionPanel ?? UITypes.CloudTransitionPanel; 
        //        await UIManager.Instance.ShowUI(transitionPanel);
        //        await Task.Delay(500);
        //        UIManager.Instance.DestroyUI(UITypes.LackOfResourcePopupPanel);
        //    }
        //    await base.OnActUnload(act, requestNextAct);
        //}

        private UIType _transitionPanel;
        float transitionTime = 0.5f;
        protected override async Task OnActLoaded(IAct act)
        {
            GContext.Publish(new EndTransition());
            await base.OnActLoaded(act);
            await Awaiters.SecondsRealtime(0.5f);
            LoadingScreen.Hide();
        }

        protected override async Task RequestNextAct(string actId)
        {
            await Task.CompletedTask;
            //await LoadActAsync(actName);
        }

        //init by type
        public void InitManager()
        {
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
            {
                // TODO: restore when OrderManager is available
                // OrderManager.OrderManager.Init(type);
            }
        }
    }
}

