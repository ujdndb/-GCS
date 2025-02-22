using GCS_Mavlink_Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCS_Mavlink_Comm
{
    public class RTKCommOut : MavlinkTransceiver
    {
        public RTKCommOut()
        {

        }
        public void Send(byte[] packet)
        {
            Write(packet);
        }

    }
}
