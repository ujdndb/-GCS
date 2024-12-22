using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCS_Manger
{
   public class WayPoints
    {
        /// <summary>
        /// 航点号
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public double Lon { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public double Lat { get; set; }
        /// <summary>
        /// 高度
        /// </summary>
        public double Alt { get; set; }
        /// <summary>
        /// 航点动作
        /// </summary>
        public string Action { get; set; }
    }
}
