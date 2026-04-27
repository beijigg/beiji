using System.Threading.Tasks;
using asap.core;
using Game;
using GameCore;
using UnityEngine;

namespace game
{
    public class QuitAct : AGameAct
    {
        [Inject]
        public IConfig config { get; set; }


        [Inject]
        public IUserService userService { get; set; }

        [Inject]
        public SoundMgr soundMgr { get; set; }

        [Inject]
        public IAdsService adsService { get; set; }

#if AGG
        [Inject]
        public HeartBeat heartBeat {get; set;}
#endif

        protected override void OnDestroy() { }

        public string[] DestoryRoot;

        public override async Task<bool> StartAsync()
        {
            LoadingScreen.Hide();
            GameObject.Destroy(UIManager.Instance.gameObject);

            config.Rest();


            adsService.Release();

            GameEventMgr.Instance.Clear();

#if AGG
            heartBeat?.Dispose();
#endif
            GameCore.Timer.CancelAllRegisteredTimers();

            soundMgr.Release();
            RedPointManager.Instance.Init();
            return await base.StartAsync();
        }

        protected override void OnStarted()
        {
            RootCtx.DestoryRootCtx();
            for (int i = 0; i < DestoryRoot.Length; i++)
            {
                GameObject go = GameObject.Find(DestoryRoot[i]);
                if (go != null)
                {
                    GameObject.DestroyImmediate(go);
                }
            }
            if (QuitStage.Logout)
            {
                userService.Logout();
                QuitStage.Logout = false;
            }
            base.OnStarted();
            Invoke("Unload", 2f);
        }
    }
}
