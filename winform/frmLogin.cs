using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace YiXiangJiaDaHIS.winform
{
    public partial class frmLogin : Form
    {
        public frmLogin(Process p)
        {
            InitializeComponent();
            //初始到门诊上
            this.cmbGZZ.SelectedIndex = 0;
            //初始将焦点放在工号上
            this.txtEmpCode.Focus();
            //将Process赋值
            this.p = p;
        }

        #region  变量

        /// <summary>
        /// 工作站编码  0为门诊   1为住院
        /// </summary>
        string strGZZ = "";

        /// <summary>
        /// 工作站编码  0为门诊   1为住院
        /// </summary>
        public string GzzFlag
        {
            get { return strGZZ; }
        }

        /// <summary>
        /// 医生工号
        /// </summary>
        string strDoctCode = "";

        /// <summary>
        /// 医生工号
        /// </summary>
        public string DoctCode
        {
            get { return strDoctCode; }
        }

        /// <summary>
        /// 医院编号，默认为1
        /// </summary>
        string strHosCode = "";

        /// <summary>
        /// 医院编号，默认为1
        /// </summary>
        public string HosCode
        {
            get { return strHosCode; }
        }

        //接住这个process,往下传
        Process p = null;

        #endregion


        /// <summary>
        /// 退出按钮点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnQuit_Click(object sender, EventArgs e)
        {
            //关闭页面
            this.Close();
        }

        /// <summary>
        /// 登录按钮点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            #region   登录前校验

            if (this.txtEmpCode.Text == "")
            {
                MessageBox.Show("请输入工号。");
                return;
            }
            this.strDoctCode = this.txtEmpCode.Text;

            if (this.txtHospitalId.Text == "")
            {
                MessageBox.Show("请输入医院编号。");
                return;
            }
            //将空格全部去掉
            this.strHosCode = this.txtHospitalId.Text.Trim();

            //怕有人输入空格，所以用Trim()去一下空格
            if (this.cmbGZZ.Text.Trim() == "门诊")
            {
                //门诊
                this.strGZZ = "0";
            }
            else
            {
                //住院
                this.strGZZ = "1";
            }

            #endregion

            //在任务栏中把登录界面隐藏
            this.ShowInTaskbar = false;
            //创建HIS主界面
            winform.frmHIS fh = new frmHIS(this, this.p);
            //正常显示
            fh.WindowState = FormWindowState.Normal;
            //显示在屏幕中间
            fh.StartPosition = FormStartPosition.CenterScreen;
            //显示HIS主界面  用线程的方式进行显示HIS主界面
            Thread t = new Thread(delegate () { fh.ShowDialog(); });
            t.Start();
            //关闭登录界面
            this.Close();


        }

        /// <summary>
        /// 工号文本框按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtEmpCode_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时，焦点落在密码上
            if (e.KeyCode == Keys.Enter)
            {
                //工号文本框按下回车时，焦点落在密码框中
                SendKeys.Send("{tab}");
                //this.txtPassWord.Focus(); 
            }
        }

        /// <summary>
        /// 密码文本框按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtPassWord_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时，焦点落在医院编号上
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时，焦点落在医院编号框中
                SendKeys.Send("{tab}");
                //this.txtHospitalId.Focus();
            }
        }

        /// <summary>
        /// 医院编码文本框按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtHospitalId_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时，焦点落在工作站上
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时，焦点落在工作站框中
                SendKeys.Send("{tab}");
                //this.cmbGZZ.Focus();
            }
        }

        /// <summary>
        /// 工作站选择框按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbGZZ_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时调用登录按钮事件
            if (e.KeyCode == Keys.Enter)
            {
                this.btnLogin_Click(sender, e);
            }
        }
    }
}
