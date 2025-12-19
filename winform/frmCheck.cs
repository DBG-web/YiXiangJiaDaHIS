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
    public partial class frmCheck : Form
    {
        public frmCheck(Object o, string c)
        {
            InitializeComponent();
            //将数据给过来
            this.dt = (DataTable)o;
            //为了检索，修改一下类型
            this.dgvShowList.DataSource = dt.DefaultView;
            //给DataView赋值
            this.dv = dt.DefaultView;
            //列名传过来
            this.column = c;
        }

        #region   变量

        //选择的内容
        public string checkd = "";
        //列名
        public string column = "";
        //备份DataTable
        public DataTable dt = null;
        //为了搜索，创建一个DataView
        DataView dv = null;

        #endregion

        #region   事件

        /// <summary>
        /// 单元格双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvShowList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("别乱点！");
            }
            else
            {
                //将编码的值赋给checkd变量
                this.checkd = this.dgvShowList.Rows[e.RowIndex].Cells[0].Value.ToString();
                //还原DataView
                this.dv.RowFilter = @"" + this.column + " like '%%' ";
                //赋值完直接关闭
                this.Close();
            }
        }

        /// <summary>
        /// 搜索框搜索
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbFind_TextChanged(object sender, EventArgs e)
        {
            //用DataView检索
            this.dv.RowFilter = @"" +  this.column  + " like '%" + this.tbFind.Text + "%' ";
            //给列表赋值
            this.dgvShowList.DataSource = dv;
            //焦点给到表格
            //this.dgvShowList.Focus();
        }

        /// <summary>
        /// txtbox关闭页面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是Esc
            if (e.KeyChar == (char)27)
            {
                //关闭winfrom
                this.Close();
            }
        }

        /// <summary>
        /// datagridview关闭页面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvShowList_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是Esc
            if (e.KeyChar == (char)27)
            {
                //关闭winfrom
                this.Close();
            }
            //回车
            else if (e.KeyChar == (char)13)
            {
                int i = this.dgvShowList.CurrentRow.Index;
                //将编码的值赋给checkd变量
                this.checkd = this.dgvShowList.Rows[i].Cells[0].Value.ToString();
                //还原DataView
                this.dv.RowFilter = @"" + this.column + " like '%%' ";
                //赋值完直接关闭
                this.Close();
            }
        }

        /// <summary>
        /// 显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmCheck_Shown(object sender, EventArgs e)
        {
            this.tbFind.Focus();
        }
        #endregion


    }
}
