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
    public partial class frmDiagnose : Form
    {
        public frmDiagnose(Process pIn,string hospitalid, List<Model.DiagnoseShow> HISShowList)
        {
            InitializeComponent();

            //将process给进来
            this.p = pIn;

            //将hospitalId赋值
            this.hospitalId = hospitalid;

            //将诊断list赋值
            if (HISShowList != null)
            {
                this.dsList = HISShowList;
            }

            //初始化诊断类型
            this.initDiagType();

            //初始化显示ICD10诊断
            //先不显示了，太慢了，哈哈哈哈哈
            //this.getICD10Diagnose(hospitalid);

            //显示已选择诊断列表
            this.showDiagnoseList();
        }

        #region 变量

        //process实体
        Process p = null;

        //医院编号
        string hospitalId = "";

        //DataView实体，为了检索
        DataView dv = null;

        //存放DiagnoseShow实体的list
        public List<Model.DiagnoseShow> dsList = new List<Model.DiagnoseShow>();

        #endregion  


        #region   方法

        /// <summary>
        /// 初始化诊断类型
        /// </summary>
        private void initDiagType()
        {
            //调用获取诊断类型列表的方法
            DataTable dt = this.p.GetDiagnoseType();
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取诊断类型列表失败");
            }
            else
            {
                //清除原来的诊断类型数据
                this.cmbDiagnoseType.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbDiagnoseType.DataSource = dt;
                //设置显示属性
                this.cmbDiagnoseType.DisplayMember = "type_name";
                //设置选定后的值属性
                this.cmbDiagnoseType.ValueMember = "type_code";
            }
        }

        /// <summary>
        /// 获取ICD10诊断
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        private void getICD10Diagnose(string hospitalId)
        {
            //调用获取ICD10诊断的方法
            DataTable dt = this.p.GetICD10Diagnose(hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取ICD10诊断失败");
                this.dgvDiagnoseList.DataSource = null;
                this.dv = null;
                //将搜索框直接只读
                this.tbFind.ReadOnly = true;
            }
            else
            {
                //将搜索出来的数据赋值给DataSource
                this.dgvDiagnoseList.DataSource = dt.DefaultView;
                //给DataView赋值
                this.dv = dt.DefaultView;
                //将搜索框可用
                this.tbFind.ReadOnly = false;
            }
        }

        /// <summary>
        /// 获取病生理诊断
        /// </summary>
        /// <param name="hospitalId">医院编号</param>
        private void getBingShengLiDiagnose(string hospitalId)
        {
            //调用获取病生理诊断的方法
            DataTable dt = this.p.GetBingShengLiDiagnose(hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取病生理诊断失败");
                this.dgvDiagnoseList.DataSource = null;
                this.dv = null;
                //将搜索框直接只读
                this.tbFind.ReadOnly = true;
            }
            else
            {
                //将搜索出来的数据赋值给DataSource
                this.dgvDiagnoseList.DataSource = dt.DefaultView;
                //给DataView赋值
                this.dv = dt.DefaultView;
                //将搜索框可用
                this.tbFind.ReadOnly = false;
            }
        }

        /// <summary>
        /// 诊断比较方法
        /// </summary>
        /// <param name="diagnew">新诊断实体</param>
        /// <returns>-1为相同，1为不相同</returns>
        private int CompareDiagnose(Model.DiagnoseShow diagnew)
        {
            //判断已选择的诊断数量有多少
            if (this.dsList.Count > 0)
            {
                //遍历List进行比较
                foreach (Model.DiagnoseShow diagnoseChecked in this.dsList)
                {
                    if (diagnoseChecked.type == diagnew.type &&
                        diagnoseChecked.code == diagnew.code &&
                        diagnoseChecked.name == diagnew.name)
                    {
                        return -1;
                    }
                }
                return 1;
            }
            else
            {
                return 1;
            }
        }

        /// <summary>
        /// 显示诊断
        /// </summary>
        private void showDiagnoseList()
        {
            //判断诊断List是否为空
            if (this.dsList != null)
            {
                foreach (Model.DiagnoseShow ds in this.dsList)
                {
                    //在dgvCheckedDiagnose显示出来
                    int index = this.dgvCheckedDiagnose.Rows.Add();
                    this.dgvCheckedDiagnose.Rows[index].Cells[0].Value = ds.type;
                    this.dgvCheckedDiagnose.Rows[index].Cells[1].Value = ds.code;
                    this.dgvCheckedDiagnose.Rows[index].Cells[2].Value = ds.name;
                }
            }
        }

        #endregion

        #region   事件

        /// <summary>
        /// 诊断类型选择修改事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbDiagnoseType_SelectedValueChanged(object sender, EventArgs e)
        {
            //判断为ICD10还是病生理诊断
            if (this.cmbDiagnoseType.Text == "IDC10诊断")
            {
                this.getICD10Diagnose(this.hospitalId);
                //清空搜索框
                this.tbFind.Text = "";
            }
            else if (this.cmbDiagnoseType.Text == "病生理诊断")
            {
                this.getBingShengLiDiagnose(this.hospitalId);
                //清空搜索框
                this.tbFind.Text = "";
            }
            else
            {
                this.dgvDiagnoseList.DataSource = null;
                this.dv = null;
                //清空搜索框
                this.tbFind.Text = "";
                //将搜索框直接只读
                this.tbFind.ReadOnly = true;
            }

        }

        /// <summary>
        /// 搜索框文字修改事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbFind_TextChanged(object sender, EventArgs e)
        {
            //用DataView检索
            this.dv.RowFilter = "诊断名称 like '%" + this.tbFind.Text + "%' or 拼音码 like '%" + this.tbFind.Text + "%'";
            //给列表赋值
            this.dgvDiagnoseList.DataSource = this.dv;
        }

        /// <summary>
        /// 左侧诊断列表双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDiagnoseList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("别乱点！");
            }
            else
            {
                //新建一个DiagnoseShow实体
                Model.DiagnoseShow ds = new Model.DiagnoseShow();
                //诊断类型
                ds.type = this.cmbDiagnoseType.SelectedValue.ToString();
                //诊断编码
                ds.code = this.dgvDiagnoseList.Rows[e.RowIndex].Cells[0].Value.ToString();
                //诊断名称
                ds.name = this.dgvDiagnoseList.Rows[e.RowIndex].Cells[1].Value.ToString();

                //需要判断一下是否已经添加了此诊断
                if (this.CompareDiagnose(ds) < 0)
                {
                    MessageBox.Show("此诊断已添加，请勿重复添加");
                }
                else
                {
                    //在dgvCheckedDiagnose显示出来
                    int index = this.dgvCheckedDiagnose.Rows.Add();
                    this.dgvCheckedDiagnose.Rows[index].Cells[0].Value = ds.type;
                    this.dgvCheckedDiagnose.Rows[index].Cells[1].Value = ds.code;
                    this.dgvCheckedDiagnose.Rows[index].Cells[2].Value = ds.name;

                    //将实体给dsList
                    this.dsList.Add(ds);
                }
            }
        }

        /// <summary>
        /// 右侧诊断列表双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvCheckedDiagnose_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("别乱点！");
            }
            else
            {
                //新建一个DiagnoseShow实体
                Model.DiagnoseShow ds = new Model.DiagnoseShow();
                //诊断类型
                ds.type = this.dgvCheckedDiagnose.Rows[e.RowIndex].Cells[0].Value.ToString();
                //诊断编码
                ds.code = this.dgvCheckedDiagnose.Rows[e.RowIndex].Cells[1].Value.ToString();
                //诊断名称
                ds.name = this.dgvCheckedDiagnose.Rows[e.RowIndex].Cells[2].Value.ToString();

                //移除此诊断
                this.dsList.Remove(ds);
                //删除指定行
                this.dgvCheckedDiagnose.Rows.RemoveAt(e.RowIndex);
            }
        }

        /// <summary>
        /// winfrom按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmDiagnose_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是Esc
            if (e.KeyChar == (char)27)
            {
                //关闭winfrom
                this.Close();
            }
        }

        /// <summary>
        /// dgvCheckedDiagnose按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvCheckedDiagnose_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是Esc
            if (e.KeyChar == (char)27)
            {
                //关闭winfrom
                this.Close();
            }
        }

        #endregion


    }
}
