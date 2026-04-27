namespace cfg
{
    public partial class EventMowForTreasureTool
    {
        public bool IsCanBreakWithTool(int type)
        {
            return type switch
            {
                1 or 3 => IsSuperBreak,
                _ => true
            };
        }
    }
}