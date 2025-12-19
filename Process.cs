using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS
{
    public class Process
    {
        #region   变量

        Manager mgr = new Manager();

        #endregion


        #region  方法

        ///// <summary>
        ///// MySQL连接方法
        ///// </summary>
        ///// <returns></returns>
        //public void conMySql()
        //{
        //    mgr.conMySql();
        //}

        ///// <summary>
        ///// 关闭MySQL连接方法
        ///// </summary>
        //public void closeMySQL()
        //{
        //    mgr.closeMySql();
        //}



        /// <summary>
        /// Oracle连接方法
        /// </summary>
        /// <returns></returns>
        public void conOracle()
        {
            mgr.conOracle();
        }

        /// <summary>
        /// 关闭Oracle连接方法
        /// </summary>
        public void closeOracle()
        {
            mgr.closeOracle();
        }

        /// <summary>
        /// 获取科室列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GetDeptList(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getDeptListOracle(hospitalId);
            return dt;
        }

        /// <summary>
        /// 获取就诊类型列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetJZLXList()
        {
            DataTable dt = new DataTable();
            dt = mgr.getJZLXListOracle();
            return dt;
        }

        /// <summary>
        /// 获取性别列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetSexList()
        {
            DataTable dt = new DataTable();
            dt = mgr.getSexListOracle();
            return dt;
        }

        /// <summary>
        /// 获取医嘱类型（新增）列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetAdviceTypeList()
        {
            DataTable dt = new DataTable();
            dt = mgr.getAdviceTypeListOracle();
            return dt;
        }

        /// <summary>
        /// 获取医生职级列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetLevelList()
        {
            DataTable dt = new DataTable();
            dt = mgr.getLevelListOracle();
            return dt;
        }

        /// <summary>
        /// 获取医生列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GetDocList(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getDocListOracle(hospitalId);
            return dt;
        }

        /// <summary>
        /// 获取频次列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GetFreqList(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getFreqListOracle(hospitalId);
            return dt;
        }

        /// <summary>
        /// 获取给药途径列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GetUsageList(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getUsageListOracle(hospitalId);
            return dt;
        }

        /// <summary>
        /// 获取药房列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GePharmacyList(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getPharmacyListOracle(hospitalId);
            return dt;
        }

        /// <summary>
        /// 获取慢病类型列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetManBingList()
        {
            DataTable dt = new DataTable();
            dt = mgr.getManBingListOracle();
            return dt;
        }

        /// <summary>
        /// 获取诊断类型列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetDiagnoseType()
        {
            DataTable dt = new DataTable();
            dt = mgr.getDiagnoseTypeOracle();
            return dt;
        }

        /// <summary>
        /// 获取ICD10诊断
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GetICD10Diagnose(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getICD10DiagnoseOracle(hospitalId);
            return dt;
        }

        /// <summary>
        /// 获取病生理诊断
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GetBingShengLiDiagnose(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getBingShengLiDiagnoseOracle(hospitalId);
            return dt;
        }

        /// <summary>
        /// 获取医院药品信息
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable GetDrug(string hospitalId)
        {
            DataTable dt = new DataTable();
            dt = mgr.getDrugOracle(hospitalId);
            return dt;
        }

        #endregion


    }
}
