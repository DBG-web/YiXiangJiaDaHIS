using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YiXiangJiaDaHIS.winform
{
    public partial class frmLis : Form
    {
        public frmLis()
        {
            InitializeComponent();
        }


        public List<Model.Analysis.LisItem> listLis = null;


        private void btn1_Click(object sender, EventArgs e)
        {
            //判断是否填写内容
            if ((!string.IsNullOrEmpty(this.tbJianYanBianHao1.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJianYanName21.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJieGuo1.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJieGuoDanWei1.Text.ToString())))
            {
                //增加一行
                int index = this.dgv1.Rows.Add();
                //检验编号
                this.dgv1.Rows[index].Cells[0].Value = this.tbJianYanBianHao1.Text.ToString();
                //检验名称
                this.dgv1.Rows[index].Cells[1].Value = this.tbJianYanName21.Text.ToString();
                //结果值
                this.dgv1.Rows[index].Cells[2].Value = this.tbJieGuo1.Text.ToString();
                //结果值单位
                this.dgv1.Rows[index].Cells[3].Value = this.tbJieGuoDanWei1.Text.ToString();
                //参考范围上限
                this.dgv1.Rows[index].Cells[4].Value = this.tbJieGuoShangXian1.Text.ToString();
                //参考范围下限
                this.dgv1.Rows[index].Cells[5].Value = this.tbJieGuoXiaXian1.Text.ToString();


            }
            else
            {
                MessageBox.Show("请将信息填写完全！");
            }




        }

        private void btn2_Click(object sender, EventArgs e)
        {
            //判断是否填写内容
            if ((!string.IsNullOrEmpty(this.tbJianYanBianHao2.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJianYanName22.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJieGuo2.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJieGuoDanWei2.Text.ToString())))
            {
                //增加一行
                int index = this.dgv2.Rows.Add();
                //检验编号
                this.dgv2.Rows[index].Cells[0].Value = this.tbJianYanBianHao2.Text.ToString();
                //检验名称
                this.dgv2.Rows[index].Cells[1].Value = this.tbJianYanName22.Text.ToString();
                //结果值
                this.dgv2.Rows[index].Cells[2].Value = this.tbJieGuo2.Text.ToString();
                //结果值单位
                this.dgv2.Rows[index].Cells[3].Value = this.tbJieGuoDanWei2.Text.ToString();
                //参考范围上限
                this.dgv2.Rows[index].Cells[4].Value = this.tbJieGuoShangXian2.Text.ToString();
                //参考范围下限
                this.dgv2.Rows[index].Cells[5].Value = this.tbJieGuoXiaXian2.Text.ToString();


            }
            else
            {
                MessageBox.Show("请将信息填写完全！");
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            //判断是否填写内容
            if ((!string.IsNullOrEmpty(this.tbJianYanBianHao3.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJianYanName23.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJieGuo3.Text.ToString())) &&
                (!string.IsNullOrEmpty(this.tbJieGuoDanWei3.Text.ToString())))
            {
                //增加一行
                int index = this.dgv3.Rows.Add();
                //检验编号
                this.dgv3.Rows[index].Cells[0].Value = this.tbJianYanBianHao3.Text.ToString();
                //检验名称
                this.dgv3.Rows[index].Cells[1].Value = this.tbJianYanName23.Text.ToString();
                //结果值
                this.dgv3.Rows[index].Cells[2].Value = this.tbJieGuo3.Text.ToString();
                //结果值单位
                this.dgv3.Rows[index].Cells[3].Value = this.tbJieGuoDanWei3.Text.ToString();
                //参考范围上限
                this.dgv3.Rows[index].Cells[4].Value = this.tbJieGuoShangXian3.Text.ToString();
                //参考范围下限
                this.dgv3.Rows[index].Cells[5].Value = this.tbJieGuoXiaXian3.Text.ToString();


            }
            else
            {
                MessageBox.Show("请将信息填写完全！");
            }
        }

        /// <summary>
        /// 确定按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOK_Click(object sender, EventArgs e)
        {
            List<Model.Analysis.LisItem> lis = new List<Model.Analysis.LisItem>();
            Model.Analysis.LisItem lisitem = new Model.Analysis.LisItem();
            List<Model.Analysis.ItemsItem> iitem = new List<Model.Analysis.ItemsItem>();
            Model.Analysis.ItemsItem itemsItem = null;

            try
            {
                if ((!string.IsNullOrEmpty(this.tbJianYanNo1.Text.ToString())) &&
                    (!string.IsNullOrEmpty(this.tbJianYanName1.Text.ToString())))
                {
                    if (this.rbjianyan1.Checked.ToString() == "True")
                    {
                        lisitem.lisFlag = "examine";
                    }
                    else
                    {
                        lisitem.lisFlag = "inspect";
                    }

                    if (this.rbweishengwuTrue1.Checked.ToString() == "True")
                    {
                        lisitem.macFlag = "true";
                    }
                    else
                    {
                        lisitem.macFlag = "false";
                    }

                    lisitem.no = this.tbJianYanNo1.Text.ToString();

                    lisitem.projectName = this.tbJianYanName1.Text.ToString();

                    lisitem.resultDate = this.dtp1.Value.ToString();

                    lisitem.sampleCode = this.tbYangBenNo1.Text.ToString();

                    lisitem.sampleName = this.tbYangBenName1.Text.ToString();

                    //用for循环取数据
                    for (int i = 0; i < this.dgv1.RowCount; i++)
                    {
                        itemsItem = new Model.Analysis.ItemsItem();

                        itemsItem.code = this.dgv1.Rows[i].Cells[0].Value.ToString();
                        itemsItem.name = this.dgv1.Rows[i].Cells[1].Value.ToString();
                        itemsItem.value = this.dgv1.Rows[i].Cells[2].Value.ToString();
                        itemsItem.uom = this.dgv1.Rows[i].Cells[3].Value.ToString();
                        itemsItem.upper = this.dgv1.Rows[i].Cells[4].Value.ToString();
                        itemsItem.lower = this.dgv1.Rows[i].Cells[5].Value.ToString();

                        iitem.Add(itemsItem);
                    }
                    lisitem.items = iitem;

                    lis.Add(lisitem);
                }



                if ((!string.IsNullOrEmpty(this.tbJianYanNo2.Text.ToString())) &&
                    (!string.IsNullOrEmpty(this.tbJianYanName2.Text.ToString())))
                {
                    lisitem = new Model.Analysis.LisItem();
                    iitem = new List<Model.Analysis.ItemsItem>();

                    if (this.rbjianyan2.Checked.ToString() == "True")
                    {
                        lisitem.lisFlag = "examine";
                    }
                    else
                    {
                        lisitem.lisFlag = "inspect";
                    }

                    if (this.rbweishengwuTrue2.Checked.ToString() == "True")
                    {
                        lisitem.macFlag = "true";
                    }
                    else
                    {
                        lisitem.macFlag = "false";
                    }

                    lisitem.no = this.tbJianYanNo2.Text.ToString();

                    lisitem.projectName = this.tbJianYanName2.Text.ToString();

                    lisitem.resultDate = this.dtp2.Value.ToString();

                    lisitem.sampleCode = this.tbYangBenNo2.Text.ToString();

                    lisitem.sampleName = this.tbYangBenName2.Text.ToString();

                    //用for循环取数据
                    for (int i = 0; i < this.dgv2.RowCount; i++)
                    {
                        itemsItem = new Model.Analysis.ItemsItem();

                        itemsItem.code = this.dgv2.Rows[i].Cells[0].Value.ToString();
                        itemsItem.name = this.dgv2.Rows[i].Cells[1].Value.ToString();
                        itemsItem.value = this.dgv2.Rows[i].Cells[2].Value.ToString();
                        itemsItem.uom = this.dgv2.Rows[i].Cells[3].Value.ToString();
                        itemsItem.upper = this.dgv2.Rows[i].Cells[4].Value.ToString();
                        itemsItem.lower = this.dgv2.Rows[i].Cells[5].Value.ToString();

                        iitem.Add(itemsItem);
                    }
                    lisitem.items = iitem;

                    lis.Add(lisitem);
                }


                if ((!string.IsNullOrEmpty(this.tbJianYanNo3.Text.ToString())) &&
                    (!string.IsNullOrEmpty(this.tbJianYanName3.Text.ToString())))
                {
                    lisitem = new Model.Analysis.LisItem();
                    iitem = new List<Model.Analysis.ItemsItem>();

                    if (this.rbjianyan3.Checked.ToString() == "True")
                    {
                        lisitem.lisFlag = "examine";
                    }
                    else
                    {
                        lisitem.lisFlag = "inspect";
                    }

                    if (this.rbweishengwuTrue3.Checked.ToString() == "True")
                    {
                        lisitem.macFlag = "true";
                    }
                    else
                    {
                        lisitem.macFlag = "false";
                    }

                    lisitem.no = this.tbJianYanNo3.Text.ToString();

                    lisitem.projectName = this.tbJianYanName3.Text.ToString();

                    lisitem.resultDate = this.dtp3.Value.ToString();

                    lisitem.sampleCode = this.tbYangBenNo3.Text.ToString();

                    lisitem.sampleName = this.tbYangBenName3.Text.ToString();

                    //用for循环取数据
                    for (int i = 0; i < this.dgv3.RowCount; i++)
                    {
                        itemsItem = new Model.Analysis.ItemsItem();

                        itemsItem.code = this.dgv3.Rows[i].Cells[0].Value.ToString();
                        itemsItem.name = this.dgv3.Rows[i].Cells[1].Value.ToString();
                        itemsItem.value = this.dgv3.Rows[i].Cells[2].Value.ToString();
                        itemsItem.uom = this.dgv3.Rows[i].Cells[3].Value.ToString();
                        itemsItem.upper = this.dgv3.Rows[i].Cells[4].Value.ToString();
                        itemsItem.lower = this.dgv3.Rows[i].Cells[5].Value.ToString();

                        iitem.Add(itemsItem);
                    }
                    lisitem.items = iitem;

                    lis.Add(lisitem);
                }


                this.listLis = lis;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }




    }
}
