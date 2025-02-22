using GCS_Mavlink_Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCS_Mavlink_Comm
{
    public class RTKComm : MavlinkTransceiver
    {
        public RTKComm()
        {

        }

        public void Decode()
        {
            Stream dataStream = Data();
            RTKPacket(dataStream);
        }

        private void RTKPacket(Stream packages)
        {

        }

    }
}
