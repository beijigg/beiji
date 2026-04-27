using System.Linq;
using UnityEngine;

namespace cfg
{
    /// <summary>
    /// 关卡 NPC 攻击间隔表：按 Weight 对全表加权随机选取 AttackInterval（秒）
    /// </summary>
    public static class TbEventStageRobotAttackIntervalEx
    {
        /// <summary>
        /// 对表中所有行按 <see cref="EventStageRobotAttackInterval.Weight"/> 加权随机，返回选中行的间隔（秒）。
        /// </summary>
        public static int PickRandomAttackInterval(this TbEventStageRobotAttackInterval table)
        {
            if (table?.DataList == null || table.DataList.Count == 0)
            {
                Debug.LogError("[TbEventStageRobotAttackInterval] 表数据为空");
                return -1;
            }

            var list = table.DataList;
            int idx = FtUtils.GetRandomIdxFromWeightList(list.Select(c => c.Weight));
            return list[idx].AttackInterval;
        }
    }
}
