using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCS_Mavlink_Comm
{
    public enum LocationMode
    {
        /// <summary>
        /// 无GPS
        /// </summary>
        No_GPS = 0,
        /// <summary>
        /// GPS可用，无定位信息
        /// </summary>
        No_Fix = 1,
        /// <summary>
        /// 提供水平定位，垂直精度低
        /// </summary>
        Fix_2D = 2,
        /// <summary>
        /// 三维定位
        /// </summary>
        Fix_3D = 3,
        /// <summary>
        /// 差分定位
        /// </summary>
        DGPS = 4,
        /// <summary>
        /// RTK浮动
        /// </summary>
        RTK_Float = 5,
        /// <summary>
        /// RTK锁定（精度最高）
        /// </summary>
        RTK_Fixed = 6

    }
}
