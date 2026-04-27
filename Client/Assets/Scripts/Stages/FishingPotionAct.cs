using asap.core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UniRx;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using GameCore;
using UnityEngine.U2D;
using cfg;

namespace game
{
    public class FishingPotionAct : AGameAct
    {
        #region 场景相关
        //private AsyncOperationHandle<SceneInstance> asyncOperationHandle;
        AsyncOperationHandle<GameObject> asyncOperationHandle2;
        #endregion

        #region 图集相关
        private AsyncOperationHandle<SpriteAtlas> spriteAtlasHandler;
        //private SpriteAtlas m_SpriteAtlas;
        #endregion

        // EventPotionDataManager m_DataManager;

        #region 生命周期
        private static bool m_IsInitControllerComplete = false;
        public static bool IsInitControllerComplete { get { return m_IsInitControllerComplete; } set { m_IsInitControllerComplete = value; } }
        private static bool m_IsInitPanelComplete = false;
        public static bool IsInitPanelComplete { get { return m_IsInitPanelComplete; } set { m_IsInitPanelComplete = value; } }

        public override async Task<bool> StartAsync()
        {
            m_IsInitControllerComplete = false;
            m_IsInitPanelComplete = false;

            disposables = new CompositeDisposable();
            eventAggregator = new EventAggregator();

            // 数据处理
            // m_DataManager = GContext.container.Resolve<EventPotionDataManager>();
            // m_DataManager.Init();
            // m_DataManager.FixPotionData();
            // m_DataManager.InitLevel();

            // 加载图集
            // EventPotionMain potion = m_DataManager.GetEventPotionMain(m_DataManager.PotionData.PotionID);

            // spriteAtlasHandler = Addressables.LoadAssetAsync<SpriteAtlas>(potion.Atlas);
            await spriteAtlasHandler.Task;
            // m_DataManager.SpriteAtlas = spriteAtlasHandler.Result;

            // 加载场景
            //asyncOperationHandle = Addressables.LoadSceneAsync("potion", LoadSceneMode.Additive);
            //await asyncOperationHandle.Task;

            // asyncOperationHandle2 = Addressables.InstantiateAsync(potion.Prefab);
            await asyncOperationHandle2.Task;

            while (m_IsInitControllerComplete == false || m_IsInitPanelComplete == false)
            {
                await Task.Yield();
            }

            // 关闭主UI
            GContext.Publish(new HideHomePanelEvent());

            return await base.StartAsync();
        }
        public override async Task StopAsync()
        {
            // m_DataManager.SyncData();

            // UIManager.Instance.DestroyUI(m_DataManager.GetUIPanel());

            //await Addressables.UnloadSceneAsync(asyncOperationHandle).Task;
            Addressables.Release(asyncOperationHandle2);

            Addressables.Release(spriteAtlasHandler);

            // m_DataManager.ClearData();

            disposables.Dispose();
            disposables = null;

            eventAggregator = null;

            await base.StopAsync();
        }
        protected override void OnDestroy()
        {
            
        }
        #endregion

        #region 事件相关
        private static CompositeDisposable disposables;
        private static IEventAggregator eventAggregator;

        public static CompositeDisposable Disposables { get => disposables; }

        public static void Subscribe<T>(Action<T> eventAction, string eventId = null)
        {
            if (disposables == null) return;
            IObservable<T> observable = eventAggregator.GetEvent<T>(eventId);
            if (observable != null)
            {
                observable.Subscribe<T>(eventAction).AddTo(disposables);
            }
        }

        public static IObservable<T> GetEvent<T>(string eventId = null)
        {
            return eventAggregator.GetEvent<T>(eventId);
        }

        public static void Publish<T>(T evt, string eventId = null)
        {
            if (eventAggregator != null)
                eventAggregator.Publish(evt, eventId);
        }
        #endregion
    }
}
