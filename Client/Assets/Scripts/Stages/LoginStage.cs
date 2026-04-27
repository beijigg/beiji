using asap.core;
using Game;
using GameCore;
using System.Threading.Tasks;
using TimeManager;

namespace game
{
    public class LoginStage : AStage
    {
        protected override void OnDestroy() { }


        public override async Task StartAsync()
        {
            using (GContext.container.InjectionScope())
            {
                GContext.container.Register<IUserService, PlayFabUserService>().AsSingleton();
                GContext.container.Register<IIAPService, DevIAPService>().AsSingleton();
                GContext.container.Register<PlayerFishData>().AsSingleton();
                GContext.container.Register<PlayerItemData>().AsSingleton();
                GContext.container.Register<CampDataMM>().AsSingleton();
                GContext.container.Register<FishingEventData>().AsSingleton();
                GContext.container.Register<SigninData>().AsSingleton();
                //GContext.container.Register<TaskData>().AsSingleton();
                GContext.container.Register<LeadboardData>().AsSingleton();
                GContext.container.Register<PlayerShopData>().AsSingleton();
                GContext.container.Register<TriggerPackData>().AsSingleton();
                GContext.container.Register<GuideDataCenter>().AsSingleton();
                GContext.container.Register<SmallGameData>().AsSingleton();
                GContext.container.Register<PlayerData>().AsSingleton();
                GContext.container.Register<BuffDataCenter>().AsSingleton();
                GContext.container.Register<FishingBoxData>().AsSingleton();
                GContext.container.Register<FishingBoxDataProvier>().AsSingleton();
                GContext.container.Register<BattlePassDataProvider>().AsSingleton();
                GContext.container.Register<BattlePassData>().AsSingleton();
                GContext.container.Register<EventPackData>().AsSingleton();
                GContext.container.Register<AchievementDataManager>().AsSingleton();

                //GContext.container.Register<PokerScoreData>().AsSingleton();
                // [REMOVED] PiggyBankPackData deleted

                GContext.container.Register<BargainPackData>().AsSingleton();
                GContext.container.Register<IFootPrintService, FootPrintService>().AsSingleton();
                
                GContext.container.Register<TimeRefreshManager>().AsSingleton();
                GContext.container.Register<ITimeTickService, TimeTickService>().AsSingleton();
                
                
                UnityEngine.Debug.Log("LoginStage StartAsync step 2");
            }

            UnityEngine.Debug.Log("LoginStage StartAsync step 3");

            LoadingScreen.SetProgress(0.20f);
            startActId = "PFLoginAct";
            if (!LoadingScreen.isShowing())
            {
                await LoadingScreen.Show();
            }
            LoadingScreen.SetLoadingInfo(Boostrapi18n.Instance.GetText("msg_loggingin"));
            UnityEngine.Debug.Log($"LoginStage StartAsync {startActId}");

            await base.StartAsync();
        }

        protected override async Task RequestNextAct(string actId)
        {
            await GContext.container.Resolve<IStageService>().SwitchStageAsync("FishingStage");
        }
    }
}
