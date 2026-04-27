using System;
using System.Threading;
using System.Threading.Tasks;
using asap.core;
using UnityEngine;
using UnityEngine.UI;
using GameCore;
using System.Linq;

namespace game
{

    public class PFLoginAct : AGameAct
    {
        [Inject] public IUserService userService { get; set; }
        [Inject] public IConfig config { get; set; }

        private PlayFabUserService playFabUserService => userService as PlayFabUserService;

        [SerializeField]
        private GameObject customInput;

        [SerializeField]
        private InputField customIdInput;
        [SerializeField]
        private Button inputOkBtn;

        [SerializeField] private InputField passwordInput;

        [SerializeField] SimpleDialog dialog;
        private string[] loadingInfos;

        public override async Task<bool> StartAsync()
        {
            Debug.Log("PFLoginAct StartAsync");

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

            await base.StartAsync();
            DoLogin();
            return true;
        }

        private async void DoLogin()
        {
            UpdateLoadingInfo();

            LoadingScreen.HideProgressBar();
            StopLoadingInfo();
            await InputID();
            LoadingScreen.ShowProgressBar();
            UpdateLoadingInfo();

            var step = await userService.Login(OnLoginStep);
            if (step != ELoginStep.Done)
            {
                await ReytryDialog(userService.Login, LocalizationMgr.GetText("subtitle_loginfailed")
                    , LocalizationMgr.GetText("msg_loginfailed"));
            }

            StopLoadingInfo();
            Unload();
        }

        private async Task InputID()
        {
        ReInput:
            customInput.SetActive(true);
            passwordInput.text = "";
            var tempInput = PlayerPrefs.GetString("CustomID", string.Empty);
            var inputTask = new TaskCompletionSource<string>();
            inputOkBtn.onClick.AddListener(() => inputTask.TrySetResult(customIdInput.text));
            customIdInput.text = tempInput;
            tempInput = await inputTask.Task;
            inputOkBtn.onClick.RemoveAllListeners();

            if (passwordInput.text != "cbd999")
            {
                dialog.Config(new SimpleDialog.Context()
                {
                    message = LocalizationMgr.GetText("subtitle_loginfailed"),
                    message2 = "Password incorrect",
                    okAction = () => { }
                });
                await Awaiters.Seconds(1.5f);
                goto ReInput;
            }

            if (!string.IsNullOrEmpty(tempInput))
            {
                PlayerPrefs.SetString("CustomID", tempInput);
            }
            if (playFabUserService != null)
                playFabUserService.CustomId = tempInput;
            else
                throw new NotImplementedException("playFabUserService is null");

            customInput.SetActive(false);
        }

        private async Task ReytryDialog(Func<Action<int>, bool, Task<ELoginStep>> func, string title, string message)
        {
            while (true)
            {
                var retry = new TaskCompletionSource<ELoginStep>();
                dialog.Config(new SimpleDialog.Context()
                {
                    message = title,
                    message2 = message,
                    okAction = async () =>
                    {
                        retry.SetResult(await func(OnLoginStep, true));
                    },
                    closeAction = async () => retry.SetResult(await func(OnLoginStep, true))
                });
                var result = await retry.Task;
                await Task.Delay(1000);
                if (result == ELoginStep.Done)
                    return;
            }
        }

        private void OnLoginStep(int step)
        {
            LoadingScreen.SetProgress(0.2f + step / 2.0f * 0.3f);
        }

        float lastChangeTime = 0;
        float lastWaitTime = 0;
        int lastChangeIndex = 0;
        float Text_Change_interval = 1.5f;
        float Text_Wait_Interval = 0.15f;
        bool isUpdatingLoadingInfo;

        private async void UpdateLoadingInfo()
        {
            if (isUpdatingLoadingInfo) return;
            isUpdatingLoadingInfo = true;
            var deltaTime = 0f;
            var info = string.Empty;
            while (isUpdatingLoadingInfo)
            {
                info = GetTextByDeltaTime(deltaTime, info);
                LoadingScreen.SetLoadingInfo(info);
                await Awaiters.NextFrame;
                deltaTime += Time.deltaTime;
            }
        }

        private string GetTextByDeltaTime(float deltaTime, string txt)
        {
            if (deltaTime == 0)
            {
                lastChangeTime = 0;
                lastChangeIndex = 0;
                return loadingInfos[0];
            }

            var interval = deltaTime - lastChangeTime;

            if (interval > Text_Change_interval)
            {
                lastWaitTime = deltaTime;
                lastChangeTime = deltaTime;
                lastChangeIndex++;
                return loadingInfos[lastChangeIndex % loadingInfos.Length];
            }

            return txt;
        }

        private void StopLoadingInfo()
        {
            isUpdatingLoadingInfo = false;
        }

        protected override void OnDestroy() { }
    }
}
