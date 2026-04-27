public interface IStageData
{
    StageType Type { set; get; }
    int Id { set; get; }
    bool IsRewardSettlement { set; get; }
}
public enum StageType
{
    None = 0,
    SmallGame = 3,
    EventSmallGame = 5,
}
public class FishingStageData : IStageData
{
    public int Id { set; get; }
    public StageType Type { set; get; }
    public bool IsRewardSettlement { set; get; }
}
