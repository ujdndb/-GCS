using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GCS_Mavlink_Comm
{
    public class MavlinkComm 
    {
        private PX4Comm _pX4Comm = null;
        private OffboardComm _offboardComm = null;
        private RTKCommIn _rTKCommIn = null;
        private RTKCommOut _rTKCommOut = null;
        private RTKComm _rTKComm = null;
        private CabinetComm _cabinetComm = null;
        private AppServerComm _appServerComm = null;

        public MavlinkComm()
        {
            _pX4Comm = new PX4Comm();
            _offboardComm = new OffboardComm();
            _rTKCommIn = new RTKCommIn();
            _rTKCommOut = new RTKCommOut();
            _rTKComm = new RTKComm();
            _cabinetComm = new CabinetComm();
            _appServerComm = new AppServerComm();
        }

        /// <summary>
        /// PX4飞控数据
        /// </summary>
        public PX4Comm PX4 { get => _pX4Comm; }
        /// <summary>
        /// 板载计算机数据
        /// </summary>
        public OffboardComm Offboard { get => _offboardComm; }
        /// <summary>
        /// 透传输入数据
        /// </summary>
        public RTKCommIn RTKCommIn { get => _rTKCommIn;}
        /// <summary>
        /// 透传输出数据
        /// </summary>
        public RTKCommOut RTKCommOut { get => _rTKCommOut;}
        /// <summary>
        /// RTK数据
        /// </summary>
        public RTKComm RTKComm { get => _rTKComm; }
        /// <summary>
        /// 机柜数据
        /// </summary>
        public CabinetComm CabinetComm { get => _cabinetComm; }
        /// <summary>
        /// APP服务器数据
        /// </summary>
        public AppServerComm AppServerComm { get => _appServerComm; }
    }
}
