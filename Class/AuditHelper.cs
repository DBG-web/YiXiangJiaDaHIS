using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace YiXiangJiaDaHIS.Class
{
    public class AuditHelper
    {
        #region   连接审方DLL方法

        /// <summary>
        /// 安装方法
        /// </summary>
        /// <returns></returns>
        [DllImport("AuditDll.dll", EntryPoint = "install", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Install();

        /// <summary>
        /// 登录方法
        /// </summary>
        /// <param name="code">医生工号</param>
        /// <returns></returns>
        [DllImport("AuditDll.dll", EntryPoint = "login", CallingConvention = CallingConvention.Cdecl)]
        public static extern int login(string code);

        /// <summary>
        /// 退出方法
        /// </summary>
        /// <returns></returns>
        [DllImport("AuditDll.dll", EntryPoint = "logout", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Logout();

        /// <summary>
        /// 打开药品说明书方法
        /// </summary>
        /// <param name="doctorCode">医生编码</param>
        /// <param name="code">医院药品编码与hospital_medicine表中code字段对应</param>
        /// <returns></returns>
        [DllImport("AuditDll.dll", EntryPoint = "openMedicineInfo", CallingConvention = CallingConvention.Cdecl)]
        public static extern int OpenMedicineInfo(string doctorCode, string code);

        //审核方法    屏蔽修改，直接调用有问题，用VS2008调用会报错，不知道为啥
        //[DllImport("AuditDll.dll", EntryPoint = "audit", CallingConvention = CallingConvention.Cdecl)]
        //public static extern string Audit(string doctorCode, string json);

        /// <summary>
        /// 审核方法
        /// </summary>
        /// <param name="doctorCode">医生编码</param>
        /// <param name="json">入参字符串</param>
        /// <returns></returns>
        //[DllImport("AuditDll.dll", EntryPoint = "audit", CallingConvention = CallingConvention.Cdecl)]
        //public static extern IntPtr Audit(IntPtr doctorCode, IntPtr json);
        //[DllImport("AuditDll.dll", EntryPoint = "audit", CallingConvention = CallingConvention.Cdecl)]
        //public static extern IntPtr Audit(IntPtr doctorCode, IntPtr json);
        [DllImport("AuditDll.dll", EntryPoint = "audit", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Audit(string doctorCode, string json);

        /// <summary>
        /// 卸载方法
        /// </summary>
        /// <returns></returns>
        [DllImport("AuditDll.dll", EntryPoint = "uninstall", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Uninstall();

        /// <summary>
        /// 修改处方号
        /// </summary>
        /// <returns></returns>
        [DllImport("AuditDll.dll", EntryPoint = "replacePrescription", CallingConvention = CallingConvention.Cdecl)]
        public static extern int replacePrescription(string json);

        #endregion

        #region  外部调用方法

        /// <summary>
        /// 审方安装
        /// </summary>
        public void AnZhuang()
        {
            Install();
        }

        /// <summary>
        /// 卸载
        /// </summary>
        public void XieZai()
        {
            Uninstall();
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="code"></param>
        public void Denglu(string code)
        {
            login(code);
        }

        /// <summary>
        /// 退出
        /// </summary>
        public void TuiChu()
        {
            Logout();
        }

        /// <summary>
        /// 药品说明书
        /// </summary>
        /// <param name="doctorCode"></param>
        /// <param name="code"></param>
        public void YaoPinShuoMingShu(string doctorCode, string code)
        {
            OpenMedicineInfo(doctorCode, code);
        }

        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="doctorCode"></param>
        /// <param name="json"></param>
        public string audit(string doctorCode, string json)
        {


            //IntPtr ptrIn = Marshal.StringToHGlobalAnsi(doctorCode);
            //IntPtr ptrIn2 = Marshal.StringToHGlobalAnsi(json);
            //IntPtr ptrRet = Audit(ptrIn, ptrIn2);
            //string retlust = Marshal.PtrToStringAnsi(ptrRet);

            int i = Audit(doctorCode, json);



            return i.ToString();
        }


        /// <summary>
        /// 修改处方号
        /// </summary>
        /// <param name="doctorCode"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public string updateid(string doctorCode, string json)
        {
            int i = replacePrescription(json);
            return i.ToString();
        }


        #endregion
    }
}
