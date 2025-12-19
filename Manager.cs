using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace YiXiangJiaDaHIS
{
    public class Manager
    {
        #region  变量

        Function.MysqlHelper mysql = new Function.MysqlHelper();

        Function.OracleHelper orcl = new Function.OracleHelper();

        #endregion

        #region   Oracle方法

        /// <summary>
        /// 连接Oracle
        /// </summary>
        /// <returns></returns>
        public void conOracle()
        {
            this.orcl.Open();
        }

        /// <summary>
        /// 关闭Oracle连接
        /// </summary>
        public void closeOracle()
        {
            this.orcl.Close();
        }

        /// <summary>
        /// 获取科室列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getDeptListOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getDeptListOracle, hospitalId);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取就诊类型列表
        /// </summary>
        /// <returns></returns>
        public DataTable getJZLXListOracle()
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getJZLXListOracle);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取性别列表
        /// </summary>
        /// <returns></returns>
        public DataTable getSexListOracle()
        {
            //string re = UTF8ToGB2312(SQL.getSexList.ToString());
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getSexListOracle);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取医嘱类型（新增）列表
        /// </summary>
        /// <returns></returns>
        public DataTable getAdviceTypeListOracle()
        {
            //string re = UTF8ToGB2312(SQL.getSexList.ToString());
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getAdviceTypeListOracle);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取医生职级列表
        /// </summary>
        /// <returns></returns>
        public DataTable getLevelListOracle()
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getLevelListOracle);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取医生列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getDocListOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getDocListOracle, hospitalId);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取频次列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getFreqListOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getFreqListOracle, hospitalId);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取给药途径列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getUsageListOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getUsageListOracle, hospitalId);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取药房列表
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getPharmacyListOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getPharmacyListOracle, hospitalId);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取慢病类型列表
        /// </summary>
        /// <returns></returns>
        public DataTable getManBingListOracle()
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getManBingTypeListOracle);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取诊断类型列表
        /// </summary>
        /// <returns></returns>
        public DataTable getDiagnoseTypeOracle()
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getDiagnoseTypeOracle);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取医院ICD10诊断
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getICD10DiagnoseOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getICD10ListOracle, hospitalId);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取病生理诊断（暂时这样写，后期修改）
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getBingShengLiDiagnoseOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getBingShengLiDiagnoseOracle);
            dt = this.orcl.Query(strsql);
            return dt;
        }

        /// <summary>
        /// 获取医院药品信息
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        /// <returns></returns>
        public DataTable getDrugOracle(string hospitalId)
        {
            DataTable dt = new DataTable();
            string strsql = string.Format(SQL.getDrugListOracle, hospitalId);
            dt = this.orcl.Query(strsql);
            return dt;
        }


        #endregion



        //#region   方法

        ///// <summary>
        ///// 连接mysql
        ///// </summary>
        ///// <returns></returns>
        //public void conMySql()
        //{
        //    this.mysql.con();
        //}

        ///// <summary>
        ///// 关闭MySQL连接
        ///// </summary>
        //public void closeMySql()
        //{
        //    this.mysql.close();
        //}

        ///// <summary>
        ///// 获取科室列表
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getDeptList(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getDeptList, hospitalId);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取就诊类型列表
        ///// </summary>
        ///// <returns></returns>
        //public DataTable getJZLXList()
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getJZLXList);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取性别列表
        ///// </summary>
        ///// <returns></returns>
        //public DataTable getSexList()
        //{
        //    //string re = UTF8ToGB2312(SQL.getSexList.ToString());
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getSexList);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取医嘱类型（新增）列表
        ///// </summary>
        ///// <returns></returns>
        //public DataTable getAdviceTypeList()
        //{
        //    //string re = UTF8ToGB2312(SQL.getSexList.ToString());
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getAdviceTypeList);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取医生职级列表
        ///// </summary>
        ///// <returns></returns>
        //public DataTable getLevelList()
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getLevelList);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取医生列表
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getDocList(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getDocList, hospitalId);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取频次列表
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getFreqList(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getFreqList, hospitalId);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取给药途径列表
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getUsageList(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getUsageList, hospitalId);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取药房列表
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getPharmacyList(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getPharmacyList, hospitalId);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取慢病类型列表
        ///// </summary>
        ///// <returns></returns>
        //public DataTable getManBingList()
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getManBingTypeList);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取诊断类型列表
        ///// </summary>
        ///// <returns></returns>
        //public DataTable getDiagnoseType()
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getDiagnoseType);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取医院ICD10诊断
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getICD10Diagnose(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getICD10List, hospitalId);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取病生理诊断（暂时这样写，后期修改）
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getBingShengLiDiagnose(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getBingShengLiDiagnose);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}

        ///// <summary>
        ///// 获取医院药品信息
        ///// </summary>
        ///// <param name="hospitalId">医院编号</param>
        ///// <returns></returns>
        //public DataTable getDrug(string hospitalId)
        //{
        //    DataTable dt = new DataTable();
        //    string strsql = string.Format(SQL.getDrugList, hospitalId);
        //    dt = this.mysql.db_select(strsql);
        //    return dt;
        //}


        //#endregion


        /// <summary>
        /// UTF8转换成GB2312
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string UTF8ToGB2312(string str)
        {
            try
            {
                Encoding utf8 = Encoding.UTF8;
                Encoding gb2312 = Encoding.GetEncoding("gb2312");//Encoding.Default ,936
                byte[] temp = utf8.GetBytes(str);
                byte[] temp1 = Encoding.Convert(utf8, gb2312, temp);
                string result = gb2312.GetString(temp1);
                return result;
            }
            catch
            {
                return null;
            }
        }

    }

}
