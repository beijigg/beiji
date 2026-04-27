using asap.core;
using GameCore;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UniRx;

public class SmallGameAct : AGameAct
{
    public int gameId;
    private StageType stageType;
    GameObject cannon;
    IDisposable disposable;
    public override async Task<bool> StartAsync()
    {
        var stageData = GContext.container.Resolve<IStageData>();
        gameId = stageData.Id;
        stageType = stageData.Type;
        if (stageType == StageType.SmallGame)
        {
            if (gameId == 11)
            {
                OpponentItemData opponentItemData = GContext.container.Resolve<SmallGameData>().GetBankHeistOpponent(game.EnemyType.Heist);
                await UIManager.Instance.GetUIAsync(UITypes.EventBankHeistPanel);
            }
            else if (gameId == 12)
            {
                OpponentItemData opponentItemData = GContext.container.Resolve<SmallGameData>().GetBankHeistOpponent(game.EnemyType.Bomb);
                disposable = GContext.OnEvent<ChangeSmallGameTargetEvent>().Subscribe(ChangeSmallGameTargetEvent);
                int bombID = opponentItemData.BombID;
                string bombPrefab = await GetBombPrefab(bombID);
                cannon = await Addressables.InstantiateAsync(bombPrefab).Task;
                cannon.name = bombPrefab;
                await UIManager.Instance.GetUIAsync(UITypes.EventIslandBombHeistPanel);
            }
            UIManager.Instance.DestroyUI(UITypes.EventGamePlayPanel);
        }
        else if (stageType == StageType.EventSmallGame)
        {
            await UIManager.Instance.GetUIAsync(UITypes.EventShowDownPanel);
        }
        return await base.StartAsync();
    }
    async Task<string> GetBombPrefab(int bombID)
    {
        var _tables = GContext.container.Resolve<cfg.Tables>();
        var BombList = _tables.TbMapData.GetOrDefault(GContext.container.Resolve<PlayerData>().lastMapId).BombList;
        if (!BombList.Contains(bombID))
        {
            bombID = BombList[UnityEngine.Random.Range(0, BombList.Count)];
        }
        ILoadResourceService loadResourceService = GContext.container.Resolve<ILoadResourceService>();

        CampDataMM campdata = GContext.container.Resolve<CampDataMM>();
        string bombPrefab = _tables.TbConstruction.GetOrDefault(bombID).BombPrefab;
        bombPrefab = campdata.GetMMTString(bombPrefab);
        bool isCanEnter = await loadResourceService.Load(bombPrefab);
        if (!isCanEnter)
        {
            bombID = campdata.Id;
            bombPrefab = _tables.TbConstruction.GetOrDefault(bombID).BombPrefab; ;
            bombPrefab = campdata.GetMMTString(bombPrefab);
        }
        GContext.container.Resolve<SmallGameData>().opponentData.BombID = bombID;
        return bombPrefab;
    }
    public async void ChangeSmallGameTargetEvent(ChangeSmallGameTargetEvent changeSmallGameTargetEvent)
    {
        await UIManager.Instance.ShowUI(UITypes.CloudTransitionPanel);
        await Task.Delay(500);
        int bombID = changeSmallGameTargetEvent.opponentItemData.BombID;
        string bombPrefab = await GetBombPrefab(bombID);
        if (cannon.name == bombPrefab)
        {
            changeSmallGameTargetEvent.ts.SetResult(false);
        }
        else
        {
            Addressables.ReleaseInstance(cannon);
            DestroyImmediate(cannon);
            cannon = await Addressables.InstantiateAsync(bombPrefab).Task;
            cannon.name = bombPrefab;
            changeSmallGameTargetEvent.ts.SetResult(true);
        }

        GContext.Publish(new EndTransition());
    }
    public override async Task StopAsync()
    {
        if (stageType == StageType.SmallGame)
        {
            disposable?.Dispose();
            disposable = null;
            if (gameId == 11)
            {
                UIManager.Instance.DestroyUI(UITypes.EventBankHeistPanel);
            }
            else if (gameId == 12)
            {
                UIManager.Instance.DestroyUI(UITypes.EventIslandBombHeistPanel);
                Addressables.ReleaseInstance(cannon);
                DestroyImmediate(cannon);
            }
        }
        else if (stageType == StageType.EventSmallGame)
        {
            UIManager.Instance.DestroyUI(UITypes.EventShowDownPanel);
        }
        await Awaiters.NextFrame;
    }

    protected override void OnDestroy()
    {
    }
}
