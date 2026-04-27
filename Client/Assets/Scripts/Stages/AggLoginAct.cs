using System;
using System.Threading.Tasks;
using asap.core;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using GameCore;
using System.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace game
{
    public class AggLoginAct : AGameAct
    {
        [Inject] public IUserService userService { get; set; }

        [SerializeField] SimpleDialog dialog;

        [Inject] public IInGameMailService MailService { get; set; }

        [Inject] public IIAPService iapService { get; set; }

        [SerializeField] private GameObject loginPanel;
        [SerializeField] private GameObject recoveryDialog;
        [SerializeField] Button guestBtn;
        [SerializeField] Button recoverBtn;
        [SerializeField] Button googleRecoveryBtn;
        [SerializeField] Button facebookRecoveryBtn;
        [SerializeField] Button appleRecoveryBtn;
        [SerializeField] Button vkRecoveryBtn;
        [SerializeField] Button guestRecoveryBtn;
        [SerializeField] Button closeRecoveryBtn;
        [SerializeField] Button helpBtn;
        [SerializeField] Button repairBtn;

        private IDisposable disposable;
        private string[] loadingInfos;

        public override async Task<bool> StartAsync()
        {
            Debug.Log("AggLoginAct StartAsync");
            loadingInfos = new string[] {
                "UI_FishingLoginPanel_LoginGameStage_1",
                "UI_FishingLoginPanel_LoginGameStage_2",
                "UI_FishingLoginPanel_LoginGameStage_3",
                "UI_FishingLoginPanel_LoginGameStage_4",
                "UI_FishingLoginPanel_LoginGameStage_5",
                "UI_FishingLoginPanel_LoginGameStage_6",
                "UI_FishingLoginPanel_LoginGameStage_7",
                "UI_FishingLoginPanel_LoginGameStage_8",
                "UI_FishingLoginPanel_LoginGameStage_9"
            }.Select(key => LocalizationMgr.GetText(key)).ToArray();

            // Hide login panel - using anonymous login directly
            loginPanel.SetActive(false);

            await base.StartAsync();
            DoLogin();
            return true;
        }

        protected override void OnDestroy()
        {
            disposable?.Dispose();
            disposable = null;
        }

        private async void DoLogin()
        {
            using (var e = GEvent.TackEvent("loading"))
            {
                e.AddContent("step", 7);
            }


            var step = await userService.Login(OnLoginStep);
            if (step != ELoginStep.Done)
            {
                await ReytryDialog(userService.Login, LocalizationMgr.GetText("subtitle_loginfailed")
                    , LocalizationMgr.GetText("msg_loginfailed"), step);
            }

            MailService.Init();
            iapService.Init();
            TikTokEventManager.Init();
            Unload();
        }

        private async Task ReytryDialog(Func<Action<int>, bool, Task<ELoginStep>> func, string title, string message, ELoginStep step)
        {
            while (true)
            {
                using (var e = GEvent.TackEvent("loginretry"))
                {
                    e.AddContent("loginstep", step.ToString());
                }
                var retry = new TaskCompletionSource<ELoginStep>();

                dialog.Config(new SimpleDialog.Context()
                {
                    message = title,
                    message2 = message,
                    okAction = async () => retry.SetResult(await func(OnLoginStep, true)),
                    closeAction = async () => retry.SetResult(await func(OnLoginStep, false))
                });

                step = await retry.Task;
                await Task.Delay(1000);
                if (step == ELoginStep.Done)
                    return;
            }
        }

        private void OnLoginStep(int step)
        {
            LoadingScreen.SetProgress(0.2f + step / 3.0f * 0.3f);
        }
    }
}
