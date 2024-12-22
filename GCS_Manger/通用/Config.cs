/* **********************************************
功能说明: 读写本地配置文件
创建时间: 2021.04.14
作    者: 李先江
修改时间:
修 改 人:
备    注:
************************************************* */

using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace GCS_Manger
{
    class Config
    {
        /* =========================== 1. 变量 =========================== */
        [DllImport("kernel32")] private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")] private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        private string _path;   // 存储路径
        private string _name;   // 存储名称

        /* =========================== 2. 构造 =========================== */
        public Config(string path, string name)
        {
            _path = path;
            _name = name;

            if (!Directory.Exists(_path)) Directory.CreateDirectory(_path);
        }

        /* =========================== 3. 方法 =========================== */
        public void ConfigWr(string Section, string Key, string Value)  // 配置写
        {
            if (!Directory.Exists(_path)) Directory.CreateDirectory(_path);

            WritePrivateProfileString(Section, Key, Value, _path + _name);
        }
        public string ConfigRd(string Section, string Key)  // 配置读
        {
            if (!Directory.Exists(_path)) Directory.CreateDirectory(_path);

            StringBuilder temp = new StringBuilder(500);
            int i = GetPrivateProfileString(Section, Key, "", temp, 500, _path + _name);
            return temp.ToString();
        }

        /* =============================================================== */
    }
}
