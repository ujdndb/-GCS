using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GCS_Manger
{
    public static class FormOpen
    {
        // 通用打开窗体
        public static void CommonShowForm<T>(ref T formInstance, Form owner, Func<T> formCreator, byte location) where T : Form
        {
            if (formInstance == null || formInstance.IsDisposed)
            {
                formInstance = formCreator();
                formInstance.Show(owner);
            }
            else if (!formInstance.Visible)
            {
                formInstance.Show(owner);
                formInstance.BringToFront();
            }
            else if (formInstance.WindowState == FormWindowState.Minimized)
            {
                formInstance.WindowState = FormWindowState.Normal;
                formInstance.BringToFront();
            }
            else
            {
                formInstance.BringToFront();
                if (location == 0) formInstance.Location = new Point(owner.Location.X + 10, owner.Location.Y + 10);
                else if (location == 1) formInstance.Location = new Point(owner.Bounds.Left + (owner.Bounds.Width - formInstance.Width) / 2, owner.Bounds.Top + (owner.Bounds.Height - formInstance.Height) / 2);
                else if (location == 2) formInstance.Location = new Point(owner.Bounds.Left + (owner.Bounds.Width - formInstance.Width) / 2, owner.Bounds.Top + owner.Bounds.Height - formInstance.Height - 15);
                else if (location == 3) formInstance.Location = new Point(owner.Bounds.Left + (owner.Bounds.Width - formInstance.Width) / 2, owner.Bounds.Top + 50);
            }
        }

        // 通用关闭窗体
        public static void CommonCloseForm<T>(ref T formInstance) where T : Form
        {
            if (formInstance != null && !formInstance.IsDisposed)
            {
                formInstance.Close();
                formInstance.Dispose(); // 确保释放资源
                formInstance = null;   // 清除引用
            }
        }

    }
}
