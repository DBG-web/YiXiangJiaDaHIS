using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
//using MySql.Data.MySqlClient;

namespace YiXiangJiaDaHIS.Function
{
    /// <summary>
    /// MySQL帮助类
    /// </summary>
    public class MysqlHelper
    {

        #region  变量

        /// <summary>
        /// 数据库连接串字符串
        /// </summary>
        string ConnectionString = "server={0};port={1};userid={2};password={3};database={4}";

        /// <summary>
        /// MySQL连接实体
        /// </summary>
        //MySqlConnection Mysqlcon;

        /// <summary>
        /// MySQL连接状态  默认关闭off
        /// </summary>
        string Mysql_con_state = "off";

        //创建新的IO流帮助类
        IOHelper ioh = new IOHelper(Directory.GetCurrentDirectory() + "/config.ini");

        #endregion


        #region

        /// <summary>
        /// 构造函数
        /// </summary>
        public MysqlHelper()
        {
            
            //读取配置文件中  config.ini  信息
            //ip
            string ip = ioh.ReadValue("MySqlSetting", "ip");
            //port
            string port = ioh.ReadValue("MySqlSetting", "port");
            //user
            string user = ioh.ReadValue("MySqlSetting", "user");
            //pwd
            string pwd = ioh.ReadValue("MySqlSetting", "pwd");
            //mysqlName
            string mysqlName = ioh.ReadValue("MySqlSetting", "mysqlName");
            //拼接MySql连接字符串
            this.ConnectionString = string.Format(this.ConnectionString, ip, port, user, pwd, mysqlName);
        }

        //#region  连接，关闭

        ///// <summary>
        ///// 连接数据库
        ///// </summary>
        ///// <returns>0-连接成功/-1-连接失败</returns>
        //public int con()
        //{
        //    Mysqlcon = new MySqlConnection(this.ConnectionString);
        //    try
        //    {
        //        Mysqlcon.Open();
        //        //日志信息输出
        //        ioh.WriteLogo(DateTime.Now.ToString() + "：数据库连接成功");
        //        Mysql_con_state = "on";
        //    }
        //    catch (MySqlException ex)
        //    {
        //        //日志信息输出
        //        ioh.WriteLogo(DateTime.Now.ToString() + "：数据库连接失败，" + ex.Message);
        //        Mysql_con_state = "off";
        //        return -1;
        //    }
        //    return 0;
        //}

        ///// <summary>
        ///// 关闭数据库
        ///// </summary>
        //public void close()
        //{
        //    Mysql_con_state = "off";
        //    //日志信息输出
        //    ioh.WriteLogo(DateTime.Now.ToString() + "：数据库连接已关闭！");
        //    Mysqlcon.Close();
        //}

        //#endregion

        //#region   查询，增加，修改，删除

        ///// <summary>
        ///// 查询
        ///// </summary>
        ///// <param name="sql">表名</param>
        ///// <returns></returns>
        //public DataTable db_select(string sql)
        //{
        //    DataTable dt = new DataTable();
        //    if (Mysql_con_state == "on")
        //    {
        //        MySqlCommand cmd = new MySqlCommand(sql, Mysqlcon);
        //        MySqlDataAdapter mda = new MySqlDataAdapter(cmd); //获取结果集
        //        mda.Fill(dt);
        //        //日志信息输出
        //        ioh.WriteLogo(DateTime.Now.ToString() + "：" + sql + " 执行成功");
        //    }
        //    else
        //    {
        //        //日志信息输出
        //        ioh.WriteLogo(DateTime.Now.ToString() + "：数据库未连接！");
        //    }
        //    return dt;
        //}


        ///// <summary>
        ///// 增加
        ///// </summary>
        ///// <param name="sql">SQL语句</param>
        ///// <returns></returns>
        //public int insert_data(string sql)
        //{
        //    if (Mysql_con_state != "on")
        //    {
        //        //日志信息输出
        //        ioh.WriteLogo(DateTime.Now.ToString() + "：数据库未连接！");
        //        return -1;
        //    }
        //    int res;
        //    MySqlCommand cmd = new MySqlCommand(sql, Mysqlcon);
        //    res = cmd.ExecuteNonQuery();
        //    return res;
        //}

        ///// <summary>
        ///// 删除
        ///// </summary>
        ///// <param name="sql">SQL语句</param>
        ///// <returns></returns>
        //public int del_data(string sql)
        //{
        //    if (Mysql_con_state != "on")
        //    {
        //        //日志信息输出
        //        ioh.WriteLogo(DateTime.Now.ToString() + "：数据库未连接！");
        //        return -1;
        //    }
        //    int res;
        //    MySqlCommand cmd = new MySqlCommand(sql, Mysqlcon);
        //    res = cmd.ExecuteNonQuery();
        //    return res;
        //}

        ///// <summary>
        ///// 修改
        ///// </summary>
        ///// <param name="sql">SQL语句</param>
        ///// <returns></returns>
        //public int update_data(string sql)
        //{
        //    if (Mysql_con_state != "on")
        //    {
        //        //日志信息输出
        //        ioh.WriteLogo(DateTime.Now.ToString() + "：数据库未连接！");
        //        return -1;
        //    }
        //    int res;
        //    MySqlCommand cmd = new MySqlCommand(sql, Mysqlcon);
        //    res = cmd.ExecuteNonQuery();
        //    return res;
        //}

        //#endregion

        #endregion




    }
}
