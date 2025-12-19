using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YiXiangJiaDaHIS.TEST
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
            this.timer1.Start();
        }

        public int i = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.toolStripStatusLabel1.Text = DateTime.Now.ToString();

            if (this.toolStripProgressBar1.Value != 100)
            {
                this.toolStripProgressBar1.Value = this.i + 1;
                this.i = this.toolStripProgressBar1.Value;
            }
            else
            {
                this.i = 0;
                this.toolStripProgressBar1.Value = this.i;
            }
             
        }

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {

        }
    }
}
