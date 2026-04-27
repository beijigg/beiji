using System.Collections.Generic;
using game;
using GameCore;

namespace SideGameFromFishing
{
    /// <summary>
    /// 钓鱼触发的小游戏进度 - 鱼袭
    /// </summary>
    public interface ISideGameFishRaidProgress
    {
        List<TargetAddData> AddFishRaidProgress(int multiple);
    }

    /// <summary>
    /// 钓鱼触发的小游戏进度 - 轰炸
    /// </summary>
    public interface ISideGameBombRaidProgress
    {
        List<TargetAddData> AddBombRaidProgress(int multiple);
    }
}
