using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiXiangJiaDaHIS.Function
{
    public class OracleHelper
    {
        public static OracleHelper helper = new OracleHelper();
        public static OracleConnection con;

        //创建新的IO流帮助类
        IOHelper ioh = new IOHelper(Directory.GetCurrentDirectory() + "/config.ini");

        /// <summary>
        /// 数据库连接串字符串
        /// </summary>
        string ConnectionString = "data source={0}/{3};password={2};persist security info=False;user id={1};Pooling=False";


        public OracleHelper()
        {
            //读取配置文件中  config.ini  信息
            //ip
            string ip = ioh.ReadValue("OracleSetting", "ip");
            //port
            string port = ioh.ReadValue("OracleSetting", "port");
            //user
            string user = ioh.ReadValue("OracleSetting", "user");
            //pwd
            string pwd = ioh.ReadValue("OracleSetting", "pwd");
            //mysqlName
            string mysqlName = ioh.ReadValue("OracleSetting", "mysqlName");
            //拼接MySql连接字符串
            this.ConnectionString = string.Format(this.ConnectionString, ip, user, pwd, mysqlName);
        }


        public void Open()
        {

            try
            {
                con = new OracleConnection(this.ConnectionString);
                con.Open();
            }
            catch (Exception e)
            {

            }


        }

        public void Close()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

        public DataTable Query(string SQLString)
        {

            DataSet ds = new DataSet();
            try
            {
                //con.Open();
                OracleDataAdapter command = new OracleDataAdapter(SQLString, con);
                command.Fill(ds, "ds");
            }
            catch (System.Data.OracleClient.OracleException ex)
            {
                throw new Exception(ex.Message);
            }
            return ds.Tables[0];
        }



    }
}
