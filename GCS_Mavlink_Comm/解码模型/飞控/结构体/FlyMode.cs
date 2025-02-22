using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCS_Mavlink_Comm
{
    public enum FlyMode
    {
        /// <summary>
        /// 手动模式
        /// </summary>
        Manual =1,
        /// <summary>
        /// 高度控制模式
        /// </summary>
        Altitude = 2,
        /// <summary>
        /// 位置控制模式
        /// </summary>
        Position = 3,
        /// <summary>
        /// 任务模式
        /// </summary>
        Mission = 4,
        /// <summary>
        /// 特技模式
        /// </summary>
        Acro = 5,
        /// <summary>
        /// 板载控制模式
        /// </summary>
        Offboard = 6,
        /// <summary>
        /// 自稳模式
        /// </summary>
        Stabilized = 7,
        /// <summary>
        /// 起飞
        /// </summary>
        Takeoff = 8,
        /// <summary>
        /// 位置保持
        /// </summary>
        Hold = 9,
        /// <summary>
        /// 降落
        /// </summary>
        Land = 10,
        /// <summary>
        /// 返航
        /// </summary>
        Return = 11,
        /// <summary>
        /// 跟随模式
        /// </summary>
        Follow = 12

    }
}
