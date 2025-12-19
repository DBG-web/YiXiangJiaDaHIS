using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YiXiangJiaDaHIS.winform
{
    public partial class frmDrug : Form
    {
        public frmDrug(string st, Process pIn, string hospitalid)
        {
            InitializeComponent();
            //将process给进来
            this.p = pIn;
            //将医院ID赋值
            this.hospitalId = hospitalid;
            //初始化药品信息
            this.InitDrugInfo();
            //初始化搜索
            if (this.dgvDrugList.DataSource != null)
            {
                this.findDrug(st);
                //关闭只读
                this.tbFind.ReadOnly = false;
                //将初始条件赋值
                this.tbFind.Text = st;
            }
        }

        #region   变量

        //process实体
        Process p = null;

        //医院ID
        string hospitalId = "";

        //DataView实体，为了检索
        DataView dv = null;

        //选择好的药品
        public Model.CheckedDrug cd = null;


        #endregion


        #region  方法

        /// <summary>
        /// 初始化药品信息
        /// </summary>
        private void InitDrugInfo()
        {
            //调用获取药品信息方法
            DataTable dt = this.p.GetDrug(this.hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取药品信息失败");
                //将搜索框直接只读
                this.tbFind.ReadOnly = true;
            }
            else
            {
                //将搜索出来的数据赋值给DataSource
                this.dgvDrugList.DataSource = dt.DefaultView;
                //给DataView赋值
                this.dv = dt.DefaultView;
                //将搜索框可用
                this.tbFind.ReadOnly = false;
            }

        }

        /// <summary>
        /// 搜索方法
        /// </summary>
        /// <param name="findText">匹配的字符串</param>
        private void findDrug(string findText)
        {
            //用DataView检索
            this.dv.RowFilter = "药品名称 like '%" + findText + "%' or 拼音码 like '%" + findText + "%' or 药品编码 like '%" + findText + "%'";
            //给列表赋值
            this.dgvDrugList.DataSource = this.dv;
        }

        #endregion

        #region   事件

        /// <summary>
        /// 搜索框事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbFind_TextChanged(object sender, EventArgs e)
        {
            this.findDrug(this.tbFind.Text.ToString());
        }

        /// <summary>
        /// 双击列表事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDrugList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("别乱点！");
            }
            else
            {
                //新建一个CheckedDrug实体
                cd = new Model.CheckedDrug();
                //药品编码
                cd.code = this.dgvDrugList.Rows[e.RowIndex].Cells[0].Value.ToString();
                //药品名称
                cd.name = this.dgvDrugList.Rows[e.RowIndex].Cells[1].Value.ToString();
                //药品规格
                cd.spec = this.dgvDrugList.Rows[e.RowIndex].Cells[2].Value.ToString();
                //单次量
                cd.dose = this.dgvDrugList.Rows[e.RowIndex].Cells[3].Value.ToString();
                //单次量单位
                cd.doseUnit = this.dgvDrugList.Rows[e.RowIndex].Cells[4].Value.ToString();
                //包装单位
                cd.quantity = this.dgvDrugList.Rows[e.RowIndex].Cells[5].Value.ToString();
                //医保编码
                cd.insuranceNo = this.dgvDrugList.Rows[e.RowIndex].Cells[7].Value.ToString();

                //关闭界面
                this.Close();
            }
        }

        /// <summary>
        /// 按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDrugList_KeyPress(object sender, KeyPressEventArgs e)
        {
            //回车事件
            if (e.KeyChar == (char)13)
            {
                int i = this.dgvDrugList.CurrentRow.Index;
                //新建一个CheckedDrug实体
                cd = new Model.CheckedDrug();
                //药品编码
                cd.code = this.dgvDrugList.Rows[i].Cells[0].Value.ToString();
                //药品名称
                cd.name = this.dgvDrugList.Rows[i].Cells[1].Value.ToString();
                //药品规格
                cd.spec = this.dgvDrugList.Rows[i].Cells[2].Value.ToString();
                //单次量
                cd.dose = this.dgvDrugList.Rows[i].Cells[3].Value.ToString();
                //单次量单位
                cd.doseUnit = this.dgvDrugList.Rows[i].Cells[4].Value.ToString();
                //包装单位
                cd.quantity = this.dgvDrugList.Rows[i].Cells[5].Value.ToString();
                //医保编码
                cd.insuranceNo = this.dgvDrugList.Rows[i].Cells[7].Value.ToString();

                //关闭界面
                this.Close();
            }
        }

        /// <summary>
        /// 改一下焦点
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmDrug_Shown(object sender, EventArgs e)
        {
            this.dgvDrugList.Focus();
        }

        #endregion

        
    }
}
