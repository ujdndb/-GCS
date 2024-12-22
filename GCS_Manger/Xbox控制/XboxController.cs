using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using GCS_Mavlink_Comm;
using SharpDX.XInput;


namespace GCS_Manger
{
    public class XboxController
    {
        private Controller controller;
        private bool isRunning;
        private Thread controllerThread;
        private MavlinkComm _mavlinkComm;
        

        public delegate void MavlinkPacketGeneratedHandler(byte[] xboxPacket1,byte[] xboxPacket12);
        public event MavlinkPacketGeneratedHandler OnMavlinkPacketGenerated;

        public XboxController(MavlinkComm mavlinkComm)
        {
            controller = new Controller(UserIndex.One);
            _mavlinkComm = mavlinkComm;
        }


        private bool IsXboxControllerConnected()
        {
            return controller.IsConnected;
        }

        /// <summary>
        /// 系统ID
        /// </summary>
        /// <param name="systemID"></param>
        private byte _sysID = 0;
        public byte SysID
        {
            get =>_sysID;
            set
            {
                _sysID = value;
            }
        }

        /// <summary>
        /// 控制类型,0为美国手，1为日本手
        /// </summary>
        private byte _controlType = 0;
        public byte ControlType
        {
            get => _controlType;
            set
            {
                _controlType = value;
            }
        }

        /// <summary>
        /// 启用XBOX控制
        /// </summary>
        public void StartController()
        {
            if (!IsXboxControllerConnected())
            {
                MessageBox.Show("未检测到XBOX设备");
                return ;
            }

            isRunning = true;
            controllerThread = new Thread(ControllerLoop);
            controllerThread.Start();
            return ;
        }

        /// <summary>
        /// 停止Xbox控制
        /// </summary>
        public void StopController()
        {
            isRunning = false;
            if (controllerThread != null && controllerThread.IsAlive)
            {
                controllerThread.Join();
            }
        }

        private void ControllerLoop()
        {
            while (isRunning)
            {
                if (!controller.IsConnected)
                {
                    break;
                }

                //获取当前控制器状态
                var state = controller.GetState();
                var gamepad = state.Gamepad;

                //左摇杆X和Y值
                double leftStickX = gamepad.LeftThumbX / 32768.0;
                double leftStickY = gamepad.LeftThumbY / 32768.0;
                //右摇杆X和Y值
                double rightStickX = gamepad.RightThumbX / 32768.0;
                double rightStickY = gamepad.RightThumbY / 32768.0;

                //读取按钮数据
                bool[] buttons = new bool[6];
                buttons[0] = (gamepad.Buttons & GamepadButtonFlags.A) != 0; //按键A
                buttons[1] = (gamepad.Buttons & GamepadButtonFlags.B) != 0; //按键B
                buttons[2] = (gamepad.Buttons & GamepadButtonFlags.X) != 0; //按键X
                buttons[3] = (gamepad.Buttons & GamepadButtonFlags.Y) != 0; //按键Y
                buttons[4] = (gamepad.Buttons & GamepadButtonFlags.LeftShoulder) != 0; 
                buttons[5] = (gamepad.Buttons & GamepadButtonFlags.RightShoulder) != 0;


                if (ControlType == 0)//美国手操作
                {
                    byte[] rcPacketMode1 = SetCMD.XboxCtrols(rightStickX, rightStickY, rightStickY, rightStickX, buttons, SysID);
                    _mavlinkComm.PX4.Send(rcPacketMode1);
                    Thread.Sleep(50);
                }
                else if(ControlType == 1)//日本手操作
                {
                    byte[] rcPacketMode2 = SetCMD.XboxCtrols(rightStickX, leftStickY, rightStickY, leftStickX, buttons, SysID);
                    _mavlinkComm.PX4.Send(rcPacketMode2);
                    Thread.Sleep(50);
                }

                
            }
        }

    }
}
