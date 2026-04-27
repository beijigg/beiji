using System.Linq;
using UnityEngine;

namespace cfg
{
    public partial class TbEventSlapMag
    {
        /// <summary>
        /// 从倍率获取菠菜ID
        /// </summary>
        public int GetSpinachIDFromMag(int mag)
        {
            var magConfig =DataList.FirstOrDefault(m => m.Mag == mag);
            if (magConfig == null)
            {
                Debug.LogWarning($"[EventSlap] Mag {mag} not found in config, using default ID=1");
                return 0;
            }
            return magConfig.SpinachID;
        }
    }
}