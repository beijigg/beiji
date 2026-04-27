namespace GameCore.Events
{
    /// <summary>
    /// 物品添加事件，当玩家获得物品时发布
    /// 活动系统监听此事件，通过配置表反向查找并添加代币
    /// </summary>
    public class ItemAddedEvent
    {
        /// <summary>
        /// 物品ID
        /// </summary>
        public int ItemId { get; set; }

        /// <summary>
        /// 物品类型
        /// </summary>
        public int ItemType { get; set; }

        /// <summary>
        /// 物品子类型
        /// </summary>
        public int ItemSubType { get; set; }

        /// <summary>
        /// 物品数量
        /// </summary>
        public int Count { get; set; }
    }
}
