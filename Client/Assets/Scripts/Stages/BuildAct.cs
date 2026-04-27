using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using asap.core;
using DG.Tweening;
using Game;
using GameCore;
using UniRx;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace game
{
    /// <summary>
    /// 快速建造镜头事件：Enable=true 关闭 Timeline 镜头并开始 360° 旋转，Enable=false 恢复。
    /// </summary>
    public class FastBuildCameraEvent
    {
        public bool Enable;
        public float RotationDurationSeconds;
    }

    public class BuildAct : AGameAct
    {
        private Dictionary<string, Building> _buildings;
        private Dictionary<string, GameObject> _buildingObjs;
        private List<AsyncOperationHandle<GameObject>> handles;
        [SerializeField]
        private UnityEngine.UI.Image _transitionImage;
        CampDataMM campData;
        GameObject _intoObjs;
        private string _currentBuilding;

        private string CurrentBuilding
        {
            get => _currentBuilding;
            set
            {
                if (_currentBuilding != value)
                {
                    if (!string.IsNullOrEmpty(_currentBuilding))
                    {
                        _buildingObjs[_currentBuilding].SetActive(false);
                    }

                    _currentBuilding = value;

                    if (!string.IsNullOrEmpty(_currentBuilding))
                    {
                        _buildingObjs[_currentBuilding].SetActive(true);
                        _buildings[_currentBuilding].Show(campData);
                    }
                }
            }
        }

        CompositeDisposable disposables = new CompositeDisposable();

        const float FastBuildCameraRotationDuration = 5f;
        IDisposable _fastBuildCameraSub;
        Tweener _fastBuildRotationTween;
        bool _fastBuildVcamWasEnabled;

        public override async Task<bool> StartAsync()
        {
            Debug.Log("[BuildAct]StartAsync");

            campData = GContext.container.Resolve<CampDataMM>();
            _buildings = new Dictionary<string, Building>();
            _buildingObjs = new Dictionary<string, GameObject>();
            handles = new List<AsyncOperationHandle<GameObject>>();

            var tasks = new List<Task>();
            foreach (var addr in campData.AllPrefabs)
            {
                var handle = Addressables.InstantiateAsync(addr);
                handles.Add(handle);
                tasks.Add(handle.Task);
            }
            await Task.WhenAll(tasks);

            foreach (var handle in handles)
            {
                var buildGo = handle.Result;
                var goName = buildGo.name.Replace("(Clone)", "");
                var buildComp = buildGo.GetComponentInChildren<Building>();
                buildGo.name = goName;
                _buildingObjs.Add(goName, buildGo);
                _buildings.Add(goName, buildComp);
            }

            await InitTimeline();

            foreach (var go in _buildingObjs.Values)
            {
                go.SetActive(false);
            }

            if (campData.IsFix)
            {
                CurrentBuilding = campData.BasePrefab;
                _buildings[campData.BasePrefab].ShowFix();
            }
            else
            {
                CurrentBuilding = campData.CurrentPrefab;
            }

            GContext.Publish(new EventBGMSound(campData.BGM));
            GetUI();
            GContext.OnEvent<InGradeAquariumEvent>().Subscribe(OnInAquariumEnevt).AddTo(disposables);
            GContext.OnEvent<MapShowEvent>().Subscribe(e =>
            {
                SetMapShow(e.isShow);
            }).AddTo(disposables);
            GContext.OnEvent<EventMainBGM>().Subscribe(OnEventMainBGM).AddTo(disposables);
            GContext.OnEvent<OnUpgradeBuildingData>().Subscribe(OnUpgradeBuilding).AddTo(disposables);
            GContext.OnEvent<HomeintoEvent>().Subscribe(HomeintoEvent).AddTo(disposables);
            GContext.OnEvent<OnUpgradeBuildingFix>().Subscribe(OnFix).AddTo(disposables);
            _fastBuildCameraSub = GContext.OnEvent<FastBuildCameraEvent>().Subscribe(OnFastBuildCameraEvent).AddTo(disposables);
            return await base.StartAsync();
        }

        void OnFastBuildCameraEvent(FastBuildCameraEvent e)
        {
            if (e.Enable)
                StartFastBuildCamera(e.RotationDurationSeconds > 0 ? e.RotationDurationSeconds : FastBuildCameraRotationDuration);
            else
                EndFastBuildCamera();
        }

        void StartFastBuildCamera(float durationSeconds)
        {
            _fastBuildRotationTween?.Kill();
            _fastBuildRotationTween = null;
            if (string.IsNullOrEmpty(CurrentBuilding)) return;

            var buildGo = _buildingObjs[CurrentBuilding];
            if (buildGo == null) return;

            var rotationPivot = buildGo.transform.Find("Camera");
            if (rotationPivot != null)
            {
                rotationPivot.gameObject.SetActive(true);
                var startY = rotationPivot.localEulerAngles.y;
                _fastBuildRotationTween = rotationPivot.DOLocalRotate(
                    new Vector3(rotationPivot.localEulerAngles.x, startY + 360f, rotationPivot.localEulerAngles.z),
                    durationSeconds,
                    RotateMode.FastBeyond360
                ).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
            }
        }

        void EndFastBuildCamera()
        {
            _fastBuildRotationTween?.Kill();
            _fastBuildRotationTween = null;

            if (!string.IsNullOrEmpty(CurrentBuilding) && _buildingObjs != null && _buildingObjs.TryGetValue(CurrentBuilding, out var buildGo) && buildGo != null)
            {
                var rotationPivot = buildGo.transform.Find("Camera");
                if (rotationPivot != null)
                    rotationPivot.gameObject.SetActive(false);
            }
        }

        void SetMapShow(bool isShow)
        {
            if (!string.IsNullOrEmpty(_currentBuilding))
            {
                _buildingObjs[_currentBuilding].SetActive(isShow);
            }
        }

        void OnInAquariumEnevt(InGradeAquariumEvent e)
        {
            Debug.Log("OnInAquariumEnevt");
            if (!string.IsNullOrEmpty(_currentBuilding))
            {
                _buildingObjs[_currentBuilding].SetActive(e.type == 1);
                if (e.type == 1)
                {
                    GContext.Publish(new OnEventTriggerGuide("CampPanel"));
                }
            }
        }

        void OnEventMainBGM(EventMainBGM e)
        {
            GContext.Publish(new EventBGMSound(campData.BGM));
        }

        async void GetUI()
        {
            await Task.Delay(500);
            await UIManager.Instance.ShowUI(UITypes.CampPanel);
        }

        public override async Task StopAsync()
        {
            EndFastBuildCamera();
            _fastBuildCameraSub?.Dispose();
            _fastBuildCameraSub = null;
            disposables?.Dispose();
            disposables = null;

            _buildings.Clear();
            _buildings = null;

            if (_buildingObjs != null)
            {
                foreach (var item in _buildingObjs)
                {
                    DestroyImmediate(item.Value);
                }
                _buildingObjs.Clear();
                _buildingObjs = null;
            }
            foreach (var handle in handles)
            {
                if (handle.IsValid())
                {
                    Debug.Log("BuildAct  Release");
                    Addressables.Release(handle);
                }
            }
            UIManager.Instance.DestroyUI(UITypes.CampPanel);
            await Awaiters.NextFrame;
        }

        protected override void OnDestroy()
        {
            _buildingObjs = null;
        }

        private async Task InitTimeline()
        {
            var areaIndex = campData.AreaIndex;
            var areaCount = campData.AreaList.Count;

            await Awaiters.NextFrame;

            if (areaIndex >= areaCount)
            {
                for (int i = 0; i < areaCount; i++)
                {
                    var completeArea = campData.GetAreaByIndex(i);
                    var completeBuild = _buildings[completeArea.BuildingPrefeb];
                    completeBuild.SetTimelineDone(completeArea.TimelineID);
                }
            }
            else
            {
                if (areaIndex > 0)
                {
                    for (int i = 0; i < areaIndex; i++)
                    {
                        var completeArea = campData.GetAreaByIndex(i);
                        var completeBuild = _buildings[completeArea.BuildingPrefeb];
                        completeBuild.SetTimelineDone(completeArea.TimelineID);
                    }
                }

                var startTime = campData.StepInfo.StartTime;
                var duration = campData.StepInfo.PlayTime;

                var currentArea = campData.GetAreaByIndex(areaIndex);

                var buildComp = _buildings[currentArea.BuildingPrefeb];

                await Awaiters.NextFrame;

                buildComp.SetCurrentTimeLine(currentArea.TimelineID, startTime, duration, false);
            }

            foreach (var item in _buildings)
            {
                item.Value.EvaluateAllDrictors();
            }

            await Awaiters.NextFrame;
        }
        async void HomeintoEvent(HomeintoEvent e)
        {
            TravelMapCtrl travelMapCtrl = new TravelMapCtrl();
            travelMapCtrl.Init(false);
            GContext.container.RegisterInstance(travelMapCtrl);
            //判断是否开游艇场景
            // if (campData.Id == 102 && GContext.container.Resolve<MMTService>().MMBuilding)
            // {
            //     Into();
            // }
            // else
            {
                await UIManager.Instance.ShowUI(UITypes.TravelMapPanel);
            }
            UIManager.Instance.DestroyUI(UITypes.TravelMapCampPhotoPanel);
        }
        async void Into()
        {
            await BlockColor();

            if (!string.IsNullOrEmpty(_currentBuilding))
            {
                _buildingObjs[_currentBuilding].SetActive(false);
            }
            //=====进入开游艇场景=====
            // intoObjs = await Addressables.InstantiateAsync("HomeintoName").Task;
            _intoObjs = await Addressables.InstantiateAsync("Env_into").Task;
            TransColor();
            if (_intoObjs != null)
            {
                Debug.Log("intoObjs.IsValid()");
                await Awaiters.Seconds(6);
                await UIManager.Instance.ShowUI(UITypes.TravelMapPanel);
                Addressables.ReleaseInstance(_intoObjs);
            }
            else
            {
                await UIManager.Instance.ShowUI(UITypes.TravelMapPanel);
            }
        }
        private bool _switchBuilding;

        void OnUpgradeBuilding(OnUpgradeBuildingData onUpgradeBuildingData)
        {
            var buildName = onUpgradeBuildingData.CurrentPrefab;
            if (string.IsNullOrEmpty(buildName))
                buildName = campData.CurrentPrefab;
            var evtType = onUpgradeBuildingData.type;

            //Debug.Log($"OnUpgradeBuilding {evtType} {buildName} {campData.TimelineId} {campData.StepInfo.StartTime} {campData.StepInfo.StartTime + campData.StepInfo.PlayTime}");

            if (_switchBuilding)
            {
                if (evtType == EBuildingType.UpgradeBuilding)
                {
                    //先拍照，再切换
                    SwitchBuilding(onUpgradeBuildingData);
                }
            }
            else
            {
                if (evtType == EBuildingType.Next)
                {
                    buildName = onUpgradeBuildingData.NextPrefab;
                    if (buildName != CurrentBuilding)
                        _switchBuilding = true;
                    var building = _buildings[buildName];
                    building.OnUpgradeBuilding(onUpgradeBuildingData);
                }
                else if (evtType == EBuildingType.UpgradeBuilding)
                {
                    CurrentBuilding = buildName;
                    var building = _buildings[buildName];
                    building.OnUpgradeBuilding(onUpgradeBuildingData);
                }
                else
                {
                    CurrentBuilding = buildName;
                    var building = _buildings[buildName];
                    building.OnUpgradeBuilding(onUpgradeBuildingData);
                }
            }
        }

        private Color blockColor = new Color(0, 0, 0, 1);
        private Color transColor = new Color(0, 0, 0, 0);

        async Task SwitchBuilding()
        {
            var building = _buildings[CurrentBuilding];
            if (building.fade != null)
            {
                var buildFadeTime = building.Fade();
                if (buildFadeTime > 0)
                {
                    await Awaiters.Seconds((float)buildFadeTime);
                }
            }

            await BlockColor();

            var buildName = campData.CurrentPrefab;

            CurrentBuilding = buildName;

            await Awaiters.Seconds(0.2f);
            TransColor();
            building = _buildings[CurrentBuilding];
            if (building.enter != null)
            {
                var buildFadeTime = building.Enter();
                if (buildFadeTime > 0)
                {
                    await Awaiters.Seconds((float)buildFadeTime);
                }
            }
            _switchBuilding = false;
        }
        async Task BlockColor()
        {
            _transitionImage.color = transColor;
            var startTime = Time.time;
            var duration = 0f;
            while (duration <= 0.5)
            {
                var rate = duration / 0.5f;
                _transitionImage.color = Color.Lerp(transColor, blockColor, rate);
                await Awaiters.NextFrame;
                duration = Time.time - startTime;
            }
            _transitionImage.color = blockColor;
        }

        async void TransColor()
        {
            float startTime = Time.time;
            float duration = 0f;
            while (duration <= 1)
            {
                var rate = duration / 1f;
                _transitionImage.color = Color.Lerp(blockColor, transColor, rate);
                await Awaiters.NextFrame;
                duration = Time.time - startTime;
            }
            _transitionImage.color = transColor;
        }
        [ContextMenu("SwitchBuilding")]
        async Task SwitchBuilding(OnUpgradeBuildingData onUpgradeBuildingData)
        {
            await SwitchBuilding();
            var building = _buildings[CurrentBuilding];
            building.OnUpgradeBuilding(onUpgradeBuildingData);
        }

        void OnFix(OnUpgradeBuildingFix onUpgradeBuildingFix)
        {
            var buildName = campData.BasePrefab;
            var building = _buildings[buildName];
            building.OnFix(onUpgradeBuildingFix, async () =>
            {
                if (buildName != campData.CurrentPrefab)
                {
                    await SwitchBuilding(new OnUpgradeBuildingData(EBuildingType.Pause));
                }
                onUpgradeBuildingFix.ts.SetResult(true);
            });
        }
    }

}

