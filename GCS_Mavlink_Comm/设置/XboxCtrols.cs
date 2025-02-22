using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCS_Mavlink_Comm
{
    public partial class SetCMD
    {
        public static byte[] XboxCtrols(double leftX,double leftY,double rightX,double rightY,bool[] buttons,byte sysID)
        {
            var Rcchannels = new MAVLink.mavlink_rc_channels_override_t()
            {
                chan1_raw = (ushort)(leftX * 500 + 1000),
                chan2_raw = (ushort)(leftY * 500 + 1000),
                chan3_raw = (ushort)(rightX * 500 + 1000),
                chan4_raw = (ushort)(rightY * 500 + 1000),
                target_system = sysID,
                target_component = 1
            };

            if (buttons.Length >= 6)
            {
                Rcchannels.chan5_raw = (ushort)(buttons[0] ? 2000 : 1000);
                Rcchannels.chan6_raw = (ushort)(buttons[1] ? 2000 : 1000);
                Rcchannels.chan7_raw = (ushort)(buttons[2] ? 2000 : 1000);
                Rcchannels.chan8_raw = (ushort)(buttons[3] ? 2000 : 1000);
                Rcchannels.chan9_raw = (ushort)(buttons[4] ? 2000 : 1000);
                Rcchannels.chan10_raw = (ushort)(buttons[5] ? 2000 : 1000);
            }

            byte[] packet = mavlinkParse.GenerateMAVLinkPacket20(MAVLink.MAVLINK_MSG_ID.RC_CHANNELS_OVERRIDE, Rcchannels);
            return packet;
        }
    }
}
