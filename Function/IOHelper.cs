using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace YiXiangJiaDaHIS.Function
{
    /// <summary>
    /// 读取文件帮助类
    /// </summary>
    public class IOHelper
    {

        // 声明INI文件的写操作函数 WritePrivateProfileString()  

        [System.Runtime.InteropServices.DllImport("kernel32")]

        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        // 声明INI文件的读操作函数 GetPrivateProfileString()  

        [System.Runtime.InteropServices.DllImport("kernel32")]

        private static extern int GetPrivateProfileString(string section, string key, string def, System.Text.StringBuilder retVal, int size, string filePath);


        private string sPath = null;
        public IOHelper(string path)
        {
            this.sPath = path;
        }

        /// <summary>
        /// 写日志用
        /// </summary>
        System.IO.TextWriter output;

        /// <summary>
        /// 写入ini配置文件
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Writue(string section, string key, string value)
        {

            // section=配置节，key=键名，value=键值，path=路径  

            WritePrivateProfileString(section, key, value, sPath);

        }


        /// <summary>
        /// 读取ini文件
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string ReadValue(string section, string key)
        {

            // 每次从ini中读取多少字节  

            System.Text.StringBuilder temp = new System.Text.StringBuilder(255);

            // section=配置节，key=键名，temp=上面，读取该键名的值最大长度，path=路径  

            GetPrivateProfileString(section, key, "", temp, 255, sPath);

            return temp.ToString();

        }

        /// <summary>
        /// 日志输出
        /// </summary>
        /// <param name="text">日志内容</param>
        public void WriteLogo(string text)
        {
            try
            {
                output = System.IO.File.AppendText(Directory.GetCurrentDirectory() + "/his.log");
                output.WriteLine("\n" + text);
                output.Close();
            }
            catch { }

        }


        /// <summary>
        /// 输出
        /// </summary>
        /// <param name="text"></param>
        public void WriteJson(string text)
        {
            try
            {
                output = System.IO.File.AppendText(Directory.GetCurrentDirectory() + "/JSON.txt");
                output.WriteLine(DateTime.Now.ToString() + "：" + text);
                output.Close();
            }
            catch { }
        }
        
    }
}
