using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace YiXiangJiaDaHIS.winform
{
    public partial class frmHIS : Form
    {
        public frmHIS(winform.frmLogin frmLogin, Process p)
        {
            InitializeComponent();
            //将实体赋值到当前类的变量上
            this.fl = frmLogin;
            //将process赋值
            this.p = p;
            //选择门诊或者住院  0-门诊/1-住院
            if (this.fl.GzzFlag == "0")
            {
                //将门诊选择球选择上，住院不选择
                this.rdbOut.Checked = true;
                this.rdbIn.Checked = false;
            }
            else
            {
                //将住院选择球选择上，门诊不选择
                this.rdbOut.Checked = false;
                this.rdbIn.Checked = true;
            }
            //将登录界面填写的医院编号，显示在界面上
            this.tbHospitalId.Text = this.fl.HosCode;
            //调用初始化下拉框方法
            this.initCmb(this.fl.HosCode);
            //调用更新患者事件，初始化一个患者出来
            this.ReNewPatient();
        }

        #region   变量

        //登录界面实体
        winform.frmLogin fl = null;

        //process类
        Process p = null;

        //显示用check框
        winform.frmCheck fc = null;

        //存放DiagnoseShow实体的list
        List<Model.DiagnoseShow> checkedDiagnoseList = new List<Model.DiagnoseShow>();

        /// <summary>
        /// 存储lis
        /// </summary>
        List<Model.Analysis.LisItem> liss = new List<Model.Analysis.LisItem>();

        //创建调用审方方法的类
        Class.AuditHelper audit = new Class.AuditHelper();

        //记录选择的医嘱的第几行
        int rownum;


        //随机患者信息
        //0-姓名，1-出生年月日，2-性别，3-体重，4-身高，5-医保类型（暂弃），6-床号
        //7-科室（暂弃），8-医生（暂弃），9-医生级别，10-孕周，11-孕周单位（暂弃）
        string[,] patientInfo = new string[10, 12] { { "张三", "1993-02-09", "MALE", "65", "165", "0", "NO01", "0", "0", "01","0","1"},
                                                  { "李雪", "1998-04-09", "FEMALE", "45", "175", "2", "NO02", "2", "2", "02","0","1"},
                                                  { "王霞", "1988-06-19", "FEMALE", "55", "155", "3", "NO03", "3", "3", "03","12","1"},
                                                  { "胡民", "1938-08-12", "MALE", "65", "165", "2", "NO04", "4", "4", "02","0","1" },
                                                  { "欧阳建", "1978-05-27", "MALE", "67", "185", "0", "NO05", "2", "2", "03","0" ,"1"},
                                                  { "兰玉", "1988-12-01", "FEMALE", "50", "166", "1", "NO06", "2", "3", "02","0","1"},
                                                  { "南宫旭", "2004-01-19", "MALE", "35", "85", "2", "NO07", "1", "0", "03" ,"0","1"},
                                                  { "东方白", "1999-07-11", "MALE", "40", "135", "3", "NO08", "0", "1", "01","0","1"},
                                                  { "赵倩", "1985-04-09", "FEMALE", "52", "155", "1", "NO09", "2", "3", "03","15","2"},
                                                  { "诸葛一鸣", "2001-01-01", "MALE", "40", "175", "2", "NO10", "1", "1", "03" ,"0","1"}};
        //是否传处方id
        int i = 1;

        #endregion

        #region  方法

        /// <summary>
        /// 显示住院的控件
        /// </summary>
        private void showInpatientForm()
        {
            //临嘱选择球显示
            this.rdbLZ.Visible = true;
            //长嘱选择球显示
            this.rdbCZ.Visible = true;
            //病区号字体显示
            this.label24.Visible = true;
            //病区号文本框显示
            this.tbNurseNo.Visible = true;
            //用药开始时间文字显示
            this.label39.Visible = true;
            //用药开始时间框显示
            this.dtpMoStartDate.Visible = true;
            //用药结束时间文字显示
            this.label40.Visible = true;
            //用药结束时间框显示
            this.dtpMoEndDate.Visible = true;
            //默认将临时医嘱选择球选择上
            this.rdbLZ.Checked = true;
            this.rdbCZ.Checked = false;
            //是否预防用药显示
            this.cbOtsDrug.Visible = true;

            //将就诊类型修改为普通住院
            this.cmbJZLX.SelectedValue = "PTZY";
        }

        /// <summary>
        /// 隐藏住院控件
        /// </summary>
        private void hideInpatientForm()
        {
            //临嘱选择球隐藏
            this.rdbLZ.Visible = false;
            //长嘱选择球隐藏
            this.rdbCZ.Visible = false;
            //病区号字体隐藏
            this.label24.Visible = false;
            //病区号文本框隐藏
            this.tbNurseNo.Visible = false;
            //用药开始时间文字隐藏
            this.label39.Visible = false;
            //用药开始时间框隐藏
            this.dtpMoStartDate.Visible = false;
            //用药结束时间文字隐藏
            this.label40.Visible = false;
            //用药结束时间框隐藏
            this.dtpMoEndDate.Visible = false;
            //是否预防用药隐藏
            this.cbOtsDrug.Visible = false;

            //将就诊类型修改为普通门诊
            this.cmbJZLX.SelectedValue = "PTMZ";
        }

        #region  初始化下拉列表方法

        /// <summary>
        /// 初始化下拉框
        /// </summary>
        private void initCmb(string hospitalId)
        {
            #region   患者基本信息模块

            //初始化科室列表
            this.getDeptList(hospitalId);
            //初始化就诊类型列表
            this.getJZLXList();
            //初始化性别列表
            this.getSexList();
            //初始化医嘱类型（新增）列表
            this.getAdviceTypeList();
            //初始化医生职级列表
            this.getLevelList();
            //初始化医生列表
            this.getDocList(hospitalId);
            //初始化慢病类型列表
            this.getManBingTypeList();

            #endregion

            #region   处方录入模块

            //初始化频次列表
            this.getFreqList(hospitalId);
            //初始化给药途径列表
            this.getUsageList(hospitalId);
            //初始化药房列表
            this.getPharmacyList(hospitalId);

            #endregion
        }

        /// <summary>
        /// 获取医院科室列表
        /// </summary>
        private void getDeptList(string hospitalId)
        {
            //调用获取医院科室列表的方法
            DataTable dt = p.GetDeptList(hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取科室列表失败");
            }
            else
            {
                //清除原来的科室数据
                this.cmbDeptNo.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbDeptNo.DataSource = dt;
                //设置显示属性
                this.cmbDeptNo.DisplayMember = "dept_name";
                //设置选定后的值属性
                this.cmbDeptNo.ValueMember = "dept_code";
                //this.cmbDeptNo.SelectedValue = "231";
            }
        }

        /// <summary>
        /// 获取就诊类型列表
        /// </summary>
        private void getJZLXList()
        {
            //调用获取就诊类型列表的方法
            DataTable dt = p.GetJZLXList();
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取就诊类型列表失败");
            }
            else
            {
                //清除原来的就诊类型数据
                this.cmbJZLX.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbJZLX.DataSource = dt;
                //设置显示属性
                this.cmbJZLX.DisplayMember = "jzlx_name";
                //设置选定后的值属性
                this.cmbJZLX.ValueMember = "jzlx_code";
            }
        }

        /// <summary>
        /// 获取性别列表
        /// </summary>
        private void getSexList()
        {
            //调用获取性别列表的方法
            DataTable dt = p.GetSexList();
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取性别列表失败");
            }
            else
            {
                //清除原来的性别数据
                this.cmbSex.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbSex.DataSource = dt;
                //设置显示属性
                this.cmbSex.DisplayMember = "sex_name";
                //设置选定后的值属性
                this.cmbSex.ValueMember = "sex_code";
            }
        }

        /// <summary>
        /// 获取医嘱类型（新增）列表
        /// </summary>
        private void getAdviceTypeList()
        {
            //调用获取医嘱类型（新增）列表的方法
            DataTable dt = p.GetAdviceTypeList();
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取医嘱类型（新增）列表失败");
            }
            else
            {
                //清除原来的性别数据
                this.cmbAdviceType.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbAdviceType.DataSource = dt;
                //设置显示属性
                this.cmbAdviceType.DisplayMember = "AdviceType_name";
                //设置选定后的值属性
                this.cmbAdviceType.ValueMember = "AdviceType_code";
            }
        }


        /// <summary>
        /// 获取医生职级列表
        /// </summary>
        private void getLevelList()
        {
            //调用获取医生职级列表的方法
            DataTable dt = p.GetLevelList();
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取医生职级列表失败");
            }
            else
            {
                //清除原来的医生职级数据
                this.cmbLevel.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbLevel.DataSource = dt;
                //设置显示属性
                this.cmbLevel.DisplayMember = "level_name";
                //设置选定后的值属性
                this.cmbLevel.ValueMember = "level_code";
            }
        }

        /// <summary>
        /// 获取医生列表
        /// </summary>
        /// <param name="hospitalId">医院编码</param>
        private void getDocList(string hospitalId)
        {
            //调用获取医生列表的方法
            DataTable dt = p.GetDocList(hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取医生列表失败");
            }
            else
            {
                //清除原来的医生数据
                this.cmbDoc.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbDoc.DataSource = dt;
                //设置显示属性
                this.cmbDoc.DisplayMember = "emp_name";
                //设置选定后的值属性
                this.cmbDoc.ValueMember = "emp_code";

                //this.cmbDoc.SelectedValue = "0256";
            }
        }

        /// <summary>
        /// 获取频次列表
        /// </summary>
        /// <param name="hospitalId">医院编码</param>
        private void getFreqList(string hospitalId)
        {
            //调用获取频次列表的方法
            DataTable dt = p.GetFreqList(hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取频次列表失败");
            }
            else
            {
                //清除原来的频次数据
                this.cmbFreq.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbFreq.DataSource = dt;
                //设置显示属性
                this.cmbFreq.DisplayMember = "freq_name";
                //设置选定后的值属性
                this.cmbFreq.ValueMember = "freq_code";
            }
        }

        /// <summary>
        /// 获取给药途径列表
        /// </summary>
        /// <param name="hospitalId">医院编码</param>
        private void getUsageList(string hospitalId)
        {
            //调用获取给药途径列表的方法
            DataTable dt = p.GetUsageList(hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取给药途径列表失败");
            }
            else
            {
                //清除原来的给药途径数据
                this.cmbUsage.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbUsage.DataSource = dt;
                //设置显示属性
                this.cmbUsage.DisplayMember = "use_name";
                //设置选定后的值属性
                this.cmbUsage.ValueMember = "use_code";
            }
        }

        /// <summary>
        /// 获取药房列表
        /// </summary>
        /// <param name="hospitalId"></param>
        private void getPharmacyList(string hospitalId)
        {
            //调用获取药房列表的方法
            DataTable dt = p.GePharmacyList(hospitalId);
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取药房列表失败");
            }
            else
            {
                //清除原来的给药途径数据
                this.cmbPharmacy.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbPharmacy.DataSource = dt;
                //设置显示属性
                this.cmbPharmacy.DisplayMember = "pharmacy_name";
                //设置选定后的值属性
                this.cmbPharmacy.ValueMember = "pharmacy_code";
            }
        }

        /// <summary>
        /// 获取慢病类型列表
        /// </summary>
        private void getManBingTypeList()
        {
            //调用获取医生职级列表的方法
            DataTable dt = p.GetManBingList();
            //判断是否为空
            if (dt.Rows.Count == 0)
            {
                //如果为空提示
                MessageBox.Show("获取慢病类型列表失败");
            }
            else
            {
                //清除原来的慢病类型数据
                this.cmbManBingType.Items.Clear();
                //将DataTable赋值到数据源上
                this.cmbManBingType.DataSource = dt;
                //设置显示属性
                this.cmbManBingType.DisplayMember = "Man_name";
                //设置选定后的值属性
                this.cmbManBingType.ValueMember = "Man_code";
            }
        }

        #endregion

        /// <summary>
        /// 更新患者信息
        /// </summary>
        private void ReNewPatient()
        {
            //取当前时间
            DateTime dt = DateTime.Now;
            //生成病历卡号            
            this.tbCardNo.Text = "BLK" + string.Format("{0:yyyyMMddHHmmss}", dt);
            //生成处方号    
            this.tbRecipeNo.Text = "CF" + string.Format("{0:yyyyMMddHHmmss}", dt);
            //生成就诊号
            this.tbClinicCode.Text = "JZH" + string.Format("{0:yyyyMMddHHmmss}", dt);
            //生成医保卡号
            this.tbMcardNo.Text = "YBK" + string.Format("{0:yyyyMMddHHmmss}", dt);
            //生成身份证号
            this.tbIdCard.Text = "ID" + string.Format("{0:yyyyMMddHHmmss}", dt);

            //将处方时间更新
            this.ReNewDateTime();

            //按秒数最后一位随机取
            int i = dt.Second % 10;
            //姓名
            this.tbName.Text = patientInfo[i, 0];
            //出生年月日
            this.dtpBirthday.Value = DateTime.Parse(patientInfo[i, 1].ToString());
            //性别
            this.cmbSex.SelectedValue = patientInfo[i, 2];
            //体重
            this.tbWeight.Text = patientInfo[i, 3];
            //身高
            this.tbHight.Text = patientInfo[i, 4];
            //床号
            this.tbBedNo.Text = patientInfo[i, 6];
            //医生级别
            this.cmbLevel.SelectedValue = patientInfo[i, 9];
            //孕周
            this.tbYunZhou.Text = patientInfo[i, 10];
        }

        /// <summary>
        /// 更新处方时间
        /// </summary>
        private void ReNewDateTime()
        {
            //取当前时间
            DateTime dt = DateTime.Now;
            //将处方时间更新
            this.dtpRecipeDate.Value = dt;
            //将处方开始时间更新
            this.dtpMoStartDate.Value = dt;
            //将处方结束时间更新
            this.dtpMoEndDate.Value = dt;
        }

        //显示诊断信息
        private void showDiagnoseList()
        {
            //清空显示
            this.dgvDiagnose.RowCount = 0;
            //判断是否为空
            if (this.checkedDiagnoseList != null)
            {
                foreach (Model.DiagnoseShow ds in this.checkedDiagnoseList)
                {
                    //在dgvDiagnose显示出来
                    int index = this.dgvDiagnose.Rows.Add();
                    this.dgvDiagnose.Rows[index].Cells[0].Value = ds.type;
                    this.dgvDiagnose.Rows[index].Cells[1].Value = ds.code;
                    this.dgvDiagnose.Rows[index].Cells[2].Value = ds.name;
                }
            }
        }

        /// <summary>
        /// 展示药品
        /// </summary>
        private void showDrugInfo(Model.CheckedDrug checkedDrug)
        {
            //药品编码
            this.tbDrugCode.Text = checkedDrug.code.ToString();
            //药品名称
            this.tbDrugName.Text = checkedDrug.name.ToString();
            //药品规格
            this.tbSpecs.Text = checkedDrug.spec.ToString();
            //单次量
            this.tbDose.Text = checkedDrug.dose.ToString();
            //单次量单位
            this.tbDoseUnit.Text = checkedDrug.doseUnit.ToString();
            //开药数量单位
            this.tbQtyUnit.Text = checkedDrug.quantity.ToString();
            //医保编码
            if (!string.IsNullOrEmpty(checkedDrug.insuranceNo.ToString()))
            {
                this.tbDrugMNO.Text = checkedDrug.insuranceNo.ToString();
            }
            else
            {
                this.tbDrugMNO.Text = "";
            }

            //用药天数   默认为1
            this.tbDays.Text = "1";
            //组号   默认为1
            this.tbGroupNo.Text = "1";
            //开药数量  默认为1
            this.tbQty.Text = "1";
            //用药理由
            this.tbDrugReason.Text = "";
            //特殊用药理由
            this.tbTSUsage.Text = "";

            //将修改医嘱和删除医嘱按钮隐藏，把医嘱行号给重置
            this.btnDelOrder.Visible = false;
            this.btnUpdateOrder.Visible = false;
            this.rownum = new int();
        }

        /// <summary>
        /// 清除药品信息
        /// </summary>
        private void clearDrugInfo()
        {
            //药品编码
            this.tbDrugCode.Text = "";
            //药品名称
            this.tbDrugName.Text = "";
            //药品规格
            this.tbSpecs.Text = "";
            //单次量
            this.tbDose.Text = "";
            //单次量单位
            this.tbDoseUnit.Text = "";
            //开药数量单位
            this.tbQtyUnit.Text = "";
            //医保编码
            this.tbDrugMNO.Text = "";
            //用药天数   默认为1
            this.tbDays.Text = "1";
            //组号   默认为1
            this.tbGroupNo.Text = "1";
            //开药数量  默认为1
            this.tbQty.Text = "1";
            //用药理由
            this.tbDrugReason.Text = "";
            //特殊用药理由
            this.tbTSUsage.Text = "";

            //将修改医嘱和删除医嘱按钮隐藏，把医嘱行号给重置
            this.btnDelOrder.Visible = false;
            this.btnUpdateOrder.Visible = false;
            this.rownum = new int();
        }

        /// <summary>
        /// 更新处方号
        /// </summary>
        private void UpdateRecipeNo()
        {
            //生成处方号    
            this.tbRecipeNo.Text = "CF" + string.Format("{0:yyyyMMddHHmmss}", DateTime.Now);
            //处方理由去掉
            this.tbReason.Text = "";
        }

        /// <summary>
        /// 增加新医嘱信息在dgvOrderList中
        /// </summary>
        private void AddNewOrder()
        {
            //判断是否选择药品
            if (!string.IsNullOrEmpty(this.tbDrugCode.Text.ToString()))
            {
                //增加一行
                int index = this.dgvOrderList.Rows.Add();
                //药品编码
                this.dgvOrderList.Rows[index].Cells[0].Value = this.tbDrugCode.Text.ToString();
                //药品名称
                this.dgvOrderList.Rows[index].Cells[1].Value = this.tbDrugName.Text.ToString();
                //组号
                this.dgvOrderList.Rows[index].Cells[2].Value = this.tbGroupNo.Text.ToString();
                //处方号
                this.dgvOrderList.Rows[index].Cells[3].Value = this.tbRecipeNo.Text.ToString();
                //规格
                this.dgvOrderList.Rows[index].Cells[4].Value = this.tbSpecs.Text.ToString();
                //单次量
                this.dgvOrderList.Rows[index].Cells[5].Value = this.tbDose.Text.ToString();
                //单位
                this.dgvOrderList.Rows[index].Cells[6].Value = this.tbDoseUnit.Text.ToString();
                //频次编码
                this.dgvOrderList.Rows[index].Cells[7].Value = this.cmbFreq.SelectedValue.ToString();
                //频次名称
                this.dgvOrderList.Rows[index].Cells[8].Value = this.cmbFreq.Text.ToString();
                //天数
                this.dgvOrderList.Rows[index].Cells[9].Value = this.tbDays.Text.ToString();
                //给药途径编码
                this.dgvOrderList.Rows[index].Cells[10].Value = this.cmbUsage.SelectedValue.ToString();
                //给药途径名称
                this.dgvOrderList.Rows[index].Cells[11].Value = this.cmbUsage.Text.ToString();
                //医嘱类型(如果是住院的情况下才显示)
                if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
                {
                    //需要判断一下
                    if (this.rdbLZ.Checked == true && this.rdbCZ.Checked == false)
                    {
                        //临时医嘱
                        this.dgvOrderList.Rows[index].Cells[12].Value = "临时医嘱";
                    }
                    else
                    {
                        //长期医嘱
                        this.dgvOrderList.Rows[index].Cells[12].Value = "长期医嘱";
                    }
                }
                else
                {
                    //如果是门诊，直接为空
                    this.dgvOrderList.Rows[index].Cells[12].Value = "";
                }
                //处方时间
                this.dgvOrderList.Rows[index].Cells[13].Value = this.dtpRecipeDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
                //开药数量
                this.dgvOrderList.Rows[index].Cells[14].Value = this.tbQty.Text.ToString();
                //开药数量单位
                this.dgvOrderList.Rows[index].Cells[15].Value = this.tbQtyUnit.Text.ToString();
                //用药理由
                this.dgvOrderList.Rows[index].Cells[16].Value = this.tbDrugReason.Text.ToString();
                //医保代码
                this.dgvOrderList.Rows[index].Cells[17].Value = this.tbDrugMNO.Text.ToString();
                //特殊煎服方式
                this.dgvOrderList.Rows[index].Cells[18].Value = this.tbTSUsage.Text.ToString();
                //开始时间（住院）
                if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
                {
                    this.dgvOrderList.Rows[index].Cells[19].Value = this.dtpMoStartDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    //如果是门诊，直接为空
                    this.dgvOrderList.Rows[index].Cells[19].Value = "";
                }
                //结束时间（住院）
                if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
                {
                    this.dgvOrderList.Rows[index].Cells[20].Value = this.dtpMoEndDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    //如果是门诊，直接为空
                    this.dgvOrderList.Rows[index].Cells[20].Value = "";
                }
                //预防用药（住院）
                if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
                {
                    //判断区分一下
                    if (this.cbOtsDrug.Checked == true)
                    {
                        this.dgvOrderList.Rows[index].Cells[21].Value = "是";
                    }
                    else
                    {
                        this.dgvOrderList.Rows[index].Cells[21].Value = "否";
                    }
                }
                else
                {
                    //如果是门诊，直接为空
                    this.dgvOrderList.Rows[index].Cells[21].Value = "";
                }

                //药房编码
                if (!string.IsNullOrEmpty(this.cmbPharmacy.Text.ToString()))
                {
                    this.dgvOrderList.Rows[index].Cells[22].Value = this.cmbPharmacy.SelectedValue.ToString();
                }
                else
                {
                    this.dgvOrderList.Rows[index].Cells[22].Value = "";
                }

                //药房名称
                if (!string.IsNullOrEmpty(this.cmbPharmacy.Text.ToString()))
                {
                    this.dgvOrderList.Rows[index].Cells[23].Value = this.cmbPharmacy.Text.ToString();
                }
                else
                {
                    this.dgvOrderList.Rows[index].Cells[23].Value = "";
                }
                
                //处方理由
                this.dgvOrderList.Rows[index].Cells[24].Value = this.tbReason.Text.ToString();
                //处方类型新增
                this.dgvOrderList.Rows[index].Cells[25].Value = this.cmbAdviceType.SelectedValue.ToString();
            }
        }

        /// <summary>
        /// 将医嘱显示在界面上，修改医嘱用
        /// </summary>
        /// <param name="i">行号</param>
        private void UpdateDrugOrder(int i)
        {
            //药品编码
            this.tbDrugCode.Text = this.dgvOrderList.Rows[i].Cells[0].Value.ToString();
            //药品名称
            this.tbDrugName.Text = this.dgvOrderList.Rows[i].Cells[1].Value.ToString();
            //组号
            this.tbGroupNo.Text = this.dgvOrderList.Rows[i].Cells[2].Value.ToString();
            //处方号
            this.tbRecipeNo.Text = this.dgvOrderList.Rows[i].Cells[3].Value.ToString();
            //规格
            this.tbSpecs.Text = this.dgvOrderList.Rows[i].Cells[4].Value.ToString();
            //单次量
            this.tbDose.Text = this.dgvOrderList.Rows[i].Cells[5].Value.ToString();
            //单位
            this.tbDoseUnit.Text = this.dgvOrderList.Rows[i].Cells[6].Value.ToString();
            //频次编码
            this.cmbFreq.SelectedValue = this.dgvOrderList.Rows[i].Cells[7].Value.ToString();
            //天数
            this.tbDays.Text = this.dgvOrderList.Rows[i].Cells[9].Value.ToString();
            //给药途径编码
            this.cmbUsage.SelectedValue = this.dgvOrderList.Rows[i].Cells[10].Value.ToString();
            //医嘱类型(如果是住院的情况下才显示)
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                //需要判断一下
                if (this.dgvOrderList.Rows[i].Cells[12].Value.ToString() == "临时医嘱")
                {
                    //临时医嘱
                    this.rdbLZ.Checked = true;
                    this.rdbCZ.Checked = false;
                }
                else
                {
                    //长期医嘱
                    this.rdbLZ.Checked = false;
                    this.rdbCZ.Checked = true;
                }
            }
            //处方时间
            this.dtpRecipeDate.Value = DateTime.Parse(this.dgvOrderList.Rows[i].Cells[13].Value.ToString());
            //开药数量
            this.tbQty.Text = this.dgvOrderList.Rows[i].Cells[14].Value.ToString();
            //开药数量单位
            this.tbQtyUnit.Text = this.dgvOrderList.Rows[i].Cells[15].Value.ToString();
            //用药理由
            this.tbDrugReason.Text = this.dgvOrderList.Rows[i].Cells[16].Value.ToString();
            //医保代码
            this.tbDrugMNO.Text = this.dgvOrderList.Rows[i].Cells[17].Value.ToString();
            //特殊煎服方式
            this.tbTSUsage.Text = this.dgvOrderList.Rows[i].Cells[18].Value.ToString();
            //开始时间（住院）
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                this.dtpMoStartDate.Value = DateTime.Parse(this.dgvOrderList.Rows[i].Cells[19].Value.ToString());
            }
            //结束时间（住院）
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                this.dtpMoEndDate.Value = DateTime.Parse(this.dgvOrderList.Rows[i].Cells[20].Value.ToString());
            }
            //预防用药（住院）
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                //判断区分一下
                if (this.dgvOrderList.Rows[i].Cells[21].Value.ToString() == "是")
                {
                    this.cbOtsDrug.Checked = true;
                }
                else
                {
                    this.cbOtsDrug.Checked = false;
                }
            }
            //药房编码
            this.cmbPharmacy.SelectedValue = this.dgvOrderList.Rows[i].Cells[22].Value.ToString();
            //处方理由
            this.tbReason.Text = this.dgvOrderList.Rows[i].Cells[24].Value.ToString();
            //处方类型新增
            this.cmbAdviceType.SelectedValue = this.dgvOrderList.Rows[i].Cells[25].Value.ToString();
        }

        /// <summary>
        /// 根据选择的行号修改医嘱
        /// </summary>
        /// <param name="i"></param>
        private void UpdateOrderByIndex(int i)
        {
            //药品编码
            this.dgvOrderList.Rows[i].Cells[0].Value = this.tbDrugCode.Text.ToString();
            //药品名称
            this.dgvOrderList.Rows[i].Cells[1].Value = this.tbDrugName.Text.ToString();
            //组号
            this.dgvOrderList.Rows[i].Cells[2].Value = this.tbGroupNo.Text.ToString();
            //处方号
            this.dgvOrderList.Rows[i].Cells[3].Value = this.tbRecipeNo.Text.ToString();
            //规格
            this.dgvOrderList.Rows[i].Cells[4].Value = this.tbSpecs.Text.ToString();
            //单次量
            this.dgvOrderList.Rows[i].Cells[5].Value = this.tbDose.Text.ToString();
            //单位
            this.dgvOrderList.Rows[i].Cells[6].Value = this.tbDoseUnit.Text.ToString();
            //频次编码
            this.dgvOrderList.Rows[i].Cells[7].Value = this.cmbFreq.SelectedValue.ToString();
            //频次名称
            this.dgvOrderList.Rows[i].Cells[8].Value = this.cmbFreq.Text.ToString();
            //天数
            this.dgvOrderList.Rows[i].Cells[9].Value = this.tbDays.Text.ToString();
            //给药途径编码
            this.dgvOrderList.Rows[i].Cells[10].Value = this.cmbUsage.SelectedValue.ToString();
            //给药途径名称
            this.dgvOrderList.Rows[i].Cells[11].Value = this.cmbUsage.Text.ToString();
            //医嘱类型(如果是住院的情况下才显示)
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                //需要判断一下
                if (this.rdbLZ.Checked == true && this.rdbCZ.Checked == false)
                {
                    //临时医嘱
                    this.dgvOrderList.Rows[i].Cells[12].Value = "临时医嘱";
                }
                else
                {
                    //长期医嘱
                    this.dgvOrderList.Rows[i].Cells[12].Value = "长期医嘱";
                }
            }
            else
            {
                //如果是门诊，直接为空
                this.dgvOrderList.Rows[i].Cells[12].Value = "";
            }
            //处方时间
            this.dgvOrderList.Rows[i].Cells[13].Value = this.dtpRecipeDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
            //开药数量
            this.dgvOrderList.Rows[i].Cells[14].Value = this.tbQty.Text.ToString();
            //开药数量单位
            this.dgvOrderList.Rows[i].Cells[15].Value = this.tbQtyUnit.Text.ToString();
            //用药理由
            this.dgvOrderList.Rows[i].Cells[16].Value = this.tbDrugReason.Text.ToString();
            //医保代码
            this.dgvOrderList.Rows[i].Cells[17].Value = this.tbDrugMNO.Text.ToString();
            //特殊煎服方式
            this.dgvOrderList.Rows[i].Cells[18].Value = this.tbTSUsage.Text.ToString();
            //开始时间（住院）
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                this.dgvOrderList.Rows[i].Cells[19].Value = this.dtpMoStartDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                //如果是门诊，直接为空
                this.dgvOrderList.Rows[i].Cells[19].Value = "";
            }
            //结束时间（住院）
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                this.dgvOrderList.Rows[i].Cells[20].Value = this.dtpMoEndDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                //如果是门诊，直接为空
                this.dgvOrderList.Rows[i].Cells[20].Value = "";
            }
            //预防用药（住院）
            if (this.rdbOut.Checked == false && this.rdbIn.Checked == true)
            {
                //判断区分一下
                if (this.cbOtsDrug.Checked == true)
                {
                    this.dgvOrderList.Rows[i].Cells[21].Value = "是";
                }
                else
                {
                    this.dgvOrderList.Rows[i].Cells[21].Value = "否";
                }
            }
            else
            {
                //如果是门诊，直接为空
                this.dgvOrderList.Rows[i].Cells[21].Value = "";
            }
            //药房编码
            this.dgvOrderList.Rows[i].Cells[22].Value = this.cmbPharmacy.SelectedValue.ToString();
            //药房名称
            this.dgvOrderList.Rows[i].Cells[23].Value = this.cmbPharmacy.Text.ToString();
            //处方理由
            this.dgvOrderList.Rows[i].Cells[24].Value = this.tbReason.Text.ToString();
        }

        //根据行号删除医嘱信息
        private void deleteOrder(int i)
        {
            //删除指定行
            this.dgvOrderList.Rows.RemoveAt(i);
        }

        /// <summary>
        /// 校验医嘱是否可以保存
        /// </summary>
        /// <returns></returns>
        private int CheckOrder()
        {
            //如果有药房再判断下面的
            if (!string.IsNullOrEmpty(this.cmbPharmacy.SelectedValue.ToString()))
            {
                //判断是否保存过其他医嘱
                if (this.dgvOrderList.RowCount > 0)
                {
                    //判断是否是修改医嘱
                    if (this.btnUpdateOrder.Visible == true)
                    {
                        //用for循环遍历来判断
                        for (int i = 0; i < this.dgvOrderList.RowCount; i++)
                        {
                            //判断行数是否是当前修改的行数
                            if (i != this.rownum)
                            {
                                //判断是否是同一处方号
                                if (this.tbRecipeNo.Text.ToString() == this.dgvOrderList.Rows[i].Cells[3].Value.ToString())
                                {
                                    //判断是否是同一个药房
                                    if (this.cmbPharmacy.SelectedValue.ToString() != this.dgvOrderList.Rows[i].Cells[22].Value.ToString())
                                    {
                                        //如果不是同一个药房，不让保存
                                        return -1;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        //用for循环遍历来判断
                        for (int j = 0; j < this.dgvOrderList.RowCount; j++)
                        {
                            //判断是否是同一处方号
                            if (this.tbRecipeNo.Text.ToString() == this.dgvOrderList.Rows[j].Cells[3].Value.ToString())
                            {
                                //判断是否是同一个药房
                                if (this.cmbPharmacy.SelectedValue.ToString() != this.dgvOrderList.Rows[j].Cells[22].Value.ToString())
                                {
                                    //如果不是同一个药房，不让保存
                                    return -1;
                                }
                            }
                        }
                    }
                    return 1;
                }
                else
                {
                    return 1;
                }
            }
            else
            {
                return 1;
            }

        }

        /// <summary>
        /// 获取审核Json串
        /// </summary>
        /// <returns></returns>
        private string GetAuditJson()
        {
            if (this.CheckJson() > 0)
            {
                Model.Analysis.Root root =  this.GetRoot();
                string Json = JsonConvert.SerializeObject(root);
                return Json;
            }
            return "";
        }

        /// <summary>
        /// 获取诊断List
        /// </summary>
        /// <returns></returns>
        private List<Model.Analysis.DiagnosesItem> GetDiagnosesItems()
        {
            List<Model.Analysis.DiagnosesItem> d = new List<Model.Analysis.DiagnosesItem>();
            Model.Analysis.DiagnosesItem diag = null;
            //用for循环取数据
            for (int i = 0; i < this.dgvDiagnose.RowCount; i++)
            {
                diag = new Model.Analysis.DiagnosesItem();
                if (this.dgvDiagnose.Rows[i].Cells[0].Value.ToString() == "ICD10诊断")
                {
                    diag.type = "ICD10";
                }
                else if (this.dgvDiagnose.Rows[i].Cells[0].Value.ToString() == "病生理诊断")
                {
                    diag.type = "STATUS";
                }
                diag.code = this.dgvDiagnose.Rows[i].Cells[1].Value.ToString();
                diag.name = this.dgvDiagnose.Rows[i].Cells[2].Value.ToString();
                d.Add(diag);
            }
            return d;

        }

        /// <summary>
        /// 获取处方List
        /// </summary>
        /// <returns></returns>
        private List<Model.Analysis.PrescriptionsItem> GetPrescriptions()
        {
            List<Model.Analysis.PrescriptionsItem> p = new List<Model.Analysis.PrescriptionsItem>();
            Model.Analysis.PrescriptionsItem pre = null;

            //记录一下处方号
            List<string> recipeNoList = new List<string>();
            //看看有几个处方号
            for (int i = 0; i < this.dgvOrderList.RowCount; i++)
            {
                if (recipeNoList.Count == 0)
                {
                    recipeNoList.Add(this.dgvOrderList.Rows[i].Cells[3].Value.ToString());
                }
                else
                {
                    if (!recipeNoList.Contains(this.dgvOrderList.Rows[i].Cells[3].Value.ToString()))
                    {
                        recipeNoList.Add(this.dgvOrderList.Rows[i].Cells[3].Value.ToString());
                    }
                }
            }

            //逐个击破！
            foreach (string recipeNo in recipeNoList)
            {
                pre = new Model.Analysis.PrescriptionsItem();
                //科室编码
                pre.deptCode = this.cmbDeptNo.SelectedValue.ToString();
                //科室名称
                pre.deptName = this.cmbDeptNo.Text.ToString();
                //医生代码
                pre.doctorCode = this.cmbDoc.SelectedValue.ToString();
                //医生名称
                pre.doctorName = this.cmbDoc.Text.ToString();
                //职称编码
                pre.positionCode = this.cmbLevel.SelectedValue.ToString();
                //职称名称
                pre.positionName = this.cmbLevel.Text.ToString();
                //处方单号
                if (this.i == 1)
                {
                    pre.id = recipeNo;
                }
                else
                {
                    pre.id = "";
                }
                //是否加急,ON-加急、OFF-不加急，默认OFF
                if (this.cmbJZLX.SelectedValue.ToString() == "JZ")
                {
                    pre.urgent = "ON";
                }
                else
                {
                    pre.urgent = "OFF";
                }
                //是否新处方，true/false，默认为true
                pre.isNew = "true";
                //门诊/住院标识，OP-门诊、IP-住院
                if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                {
                    //住院
                    pre.opIp = "IP";
                }
                else
                {
                    //门诊
                    pre.opIp = "OP";
                }
                //只能取第一行了，哈哈哈哈哈哈哈
                for (int j = 0; j < this.dgvOrderList.RowCount; j++)
                {
                    if (this.dgvOrderList.Rows[j].Cells[3].Value.ToString() == recipeNo)
                    {
                        //药房编码
                        pre.pharmacyCode = this.dgvOrderList.Rows[j].Cells[22].Value.ToString();
                        //药房名称
                        pre.pharmacyName = this.dgvOrderList.Rows[j].Cells[23].Value.ToString();
                        //处方理由
                        pre.reason = this.dgvOrderList.Rows[j].Cells[24].Value.ToString();
                        //处方开具时间
                        pre.genTime = this.dgvOrderList.Rows[j].Cells[13].Value.ToString();
                        //医嘱类型（新增）
                        pre.adviceType = this.dgvOrderList.Rows[j].Cells[25].Value.ToString();
                        //取到以后，直接结束
                        break;
                    }
                }
                //药品信息
                pre.medicines = this.GetMedicines(recipeNo);

                //给list中加入
                p.Add(pre);
            }
            //回传实体
            return p;
        }

        /// <summary>
        /// 获取药品信息（根据处方号）
        /// </summary>
        /// <param name="recipeNo">处方号</param>
        /// <returns></returns>
        private List<Model.Analysis.MedicinesItem> GetMedicines(string recipeNo)
        {
            List<Model.Analysis.MedicinesItem> m = new List<Model.Analysis.MedicinesItem>();
            Model.Analysis.MedicinesItem med = null;

            for (int i = 0; i < this.dgvOrderList.RowCount; i++)
            {
                if (this.dgvOrderList.Rows[i].Cells[3].Value.ToString() == recipeNo)
                {
                    med = new Model.Analysis.MedicinesItem();
                    //医院药品编码
                    med.code = this.dgvOrderList.Rows[i].Cells[0].Value.ToString();
                    //医院药品名称
                    med.name = this.dgvOrderList.Rows[i].Cells[1].Value.ToString();
                    //给药途径代码
                    med.administration = this.dgvOrderList.Rows[i].Cells[10].Value.ToString();
                    //用药天数
                    med.days = this.dgvOrderList.Rows[i].Cells[9].Value.ToString();
                    //用药量
                    med.dose = this.dgvOrderList.Rows[i].Cells[5].Value.ToString();
                    //用量单位
                    med.doseUnit = this.dgvOrderList.Rows[i].Cells[6].Value.ToString();
                    //频次代码
                    med.freq = this.dgvOrderList.Rows[i].Cells[7].Value.ToString();
                    //药品医保代码，可为空
                    med.insuranceNo = this.dgvOrderList.Rows[i].Cells[17].Value.ToString();
                    //开药量（包装规格数量）
                    med.quantity = this.dgvOrderList.Rows[i].Cells[14].Value.ToString();
                    //包装规格
                    med.spec = this.dgvOrderList.Rows[i].Cells[4].Value.ToString();
                    //用药理由
                    med.reason = this.dgvOrderList.Rows[i].Cells[16].Value.ToString();
                    //特殊煎服方式
                    med.takingMethod = this.dgvOrderList.Rows[i].Cells[18].Value.ToString();
                    //组号
                    med.group = this.dgvOrderList.Rows[i].Cells[2].Value.ToString();
                    //（住院）用药开始时间（YYYY-MM-DD HH:mm:SS)
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        med.beginTime = this.dgvOrderList.Rows[i].Cells[19].Value.ToString();
                    }
                    else
                    {
                        //门诊
                        med.beginTime = "";
                    }
                    //（住院）用药结束时间（YYYY-MM-DD HH:mm:SS)
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        med.endTime = this.dgvOrderList.Rows[i].Cells[20].Value.ToString();
                    }
                    else
                    {
                        //门诊
                        med.endTime = "";
                    }
                    //（手术）是否预防用药
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        if (this.dgvOrderList.Rows[i].Cells[21].Value.ToString() == "是")
                        {
                            med.preventiveFlag = "1";
                        }
                        else
                        {
                            med.preventiveFlag = "0";
                        }
                    }
                    else
                    {
                        //门诊
                        med.preventiveFlag = "";
                    }
                    //（住院）住院单号
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        med.otno = "";
                    }
                    else
                    {
                        //门诊
                        med.otno = "";
                    }
                    //（手术）签名医师工号
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        med.signerCode = this.cmbDoc.SelectedValue.ToString();
                    }
                    else
                    {
                        //门诊
                        med.signerCode = "";
                    }
                    //（住院）授权时间
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        med.accreditDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        //门诊
                        med.accreditDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    //（住院）允许用药时间
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        med.accreditHour = "";
                    }
                    else
                    {
                        //门诊
                        med.accreditHour = "";
                    }
                    //（住院）允许用药次数
                    if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
                    {
                        //住院
                        med.accreditTimes = "";
                    }
                    else
                    {
                        //门诊
                        med.accreditTimes = "";
                    }

                    //增加到list中
                    m.Add(med);
                }
            }
            return m;
        }

        /// <summary>
        /// 获取患者基本信息
        /// </summary>
        /// <returns></returns>
        private Model.Analysis.Patient GetPatient()
        {

            //患者基本信息
            Model.Analysis.Patient p = new Model.Analysis.Patient();
            //过敏  暂时这么写，后期修改
            List<Model.Analysis.AllergicsItem> listAli = new List<Model.Analysis.AllergicsItem>();
            //lis  暂时这么写，后期修改
            List<Model.Analysis.LisItem> listLis = new List<Model.Analysis.LisItem>();
            //手术  暂时这么写，后期修改
            List<Model.Analysis.OtsItem> listOts = new List<Model.Analysis.OtsItem>();

            //patient
            //出生日期，格式（YYYY-MM-DD）
            p.birth = string.Format("{0:yyyy-MM-dd}", this.dtpBirthday.Value);
            //就诊卡号
            p.treatCode = this.tbCardNo.Text.ToString();
            //婴幼儿标识，0-非婴幼儿，1-婴幼儿
            //1岁以下算婴幼儿
            if ((DateTime.Now - this.dtpBirthday.Value).Days > 365)
            {
                p.isInfant = "0";
            }
            else
            {
                p.isInfant = "1";
            }
            //孕周，单位（周）
            if (string.IsNullOrEmpty(this.tbYunZhou.Text))
            {
                p.gestationWeek = "";
            }
            else
            {
                p.gestationWeek = this.tbYunZhou.Text.ToString();
            }
            //身高，单位cm
            if (string.IsNullOrEmpty(this.tbHight.Text))
            {
                p.height = "";
            }
            else
            {
                p.height = this.tbHight.Text.ToString();
            }
            //医保卡号
            p.insuranceNo = this.tbMcardNo.Text.ToString();
            //患者姓名
            p.name = this.tbName.Text.ToString();
            //性别，MALE-男、FEMALE-女
            p.sex = this.cmbSex.SelectedValue.ToString();
            //体重，单位kg
            if (string.IsNullOrEmpty(this.tbWeight.Text))
            {
                p.weight = "";
            }
            else
            {
                p.weight = this.tbWeight.Text.ToString();
            }

            //修改············
            Model.Analysis.AllergicsItem al = new Model.Analysis.AllergicsItem();
            al.type = "HIS_MEDICINE";
            al.code = "Y00000003736";
            al.name = "注射用头孢唑林钠X";

            listAli.Add(al);

            //allergics过敏
            p.allergics = listAli;
            //diagnoses诊断
            p.diagnoses = this.GetDiagnosesItems();

            //lis结果
            if (this.liss != null)
            {
                p.lis = this.liss;
            }
            else
            {
                p.lis = listLis;
            }
            
            //ots手术
            p.ots = listOts;


            
            //返回实体
            return p;
        }

        /// <summary>
        /// 获取root实体
        /// </summary>
        /// <returns></returns>
        private Model.Analysis.Root GetRoot()
        {
            //创建实体
            //最外层
            Model.Analysis.Root root = new Model.Analysis.Root();

            //当前时间
            DateTime dt = DateTime.Now;

            //root
            //请求ID
            root.requestId = string.Format("{0:yyyyMMddHHmmss}", dt);
            //就诊流水号
            root.caseNo = this.tbClinicCode.Text.ToString();
            //请求来源，默认为his
            root.source = "HIS";
            //医院ID
            root.hospitalId = this.tbHospitalId.Text.ToString();
            //病区号（住院）
            if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
            {
                root.areaNo = this.tbNurseNo.Text.ToString();
            }
            else
            {
                root.areaNo = "";
            }
            //床位号（住院）
            if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
            {
                root.bedNo = this.tbBedNo.Text.ToString();
            }
            else
            {
                root.bedNo = "";
            }
            //就诊卡号
            root.treatCode = this.tbCardNo.Text.ToString();
            //就诊类型，PTMZ-普通门诊、ZKMZ-专科门诊、ZJMZ-专家门诊、JZ-急诊、PTZY-普通住院
            root.treatType = this.cmbJZLX.SelectedValue.ToString();
            //处方类型
            root.presType = this.cmbManBingType.SelectedValue.ToString();
            //科室代码
            root.deptCode = this.cmbDeptNo.SelectedValue.ToString();
            //科室名称
            root.deptName = this.cmbDeptNo.Text.ToString();
            //医生代码
            root.doctorCode = this.cmbDoc.SelectedValue.ToString();
            //医生名称
            root.doctorName = this.cmbDoc.Text.ToString();
            //职称编码
            root.positionCode = this.cmbLevel.SelectedValue.ToString();
            //职称名称
            root.positionName = this.cmbLevel.Text.ToString();
            //HIS服务器系统时间
            root.hisTime = dt.ToString("yyyy-MM-dd HH:mm:ss");
            //门诊/住院标识，OP-门诊、IP-住院
            if (this.rdbIn.Checked == true && this.rdbOut.Checked == false)
            {
                //住院
                root.opIp = "IP";
            }
            else
            {
                //门诊
                root.opIp = "OP";
            }

            //患者信息
            root.patient = this.GetPatient();

            //获取处方信息
            root.prescriptions = this.GetPrescriptions();

            //返回实体
            return root;
        }

        /// <summary>
        /// 判断是否能生成Json串
        /// </summary>
        private int CheckJson()
        {
            //判断诊断个数
            //if (!(this.dgvDiagnose.RowCount > 0))
            //{
            //    MessageBox.Show("请先选择诊断");
            //    return -1;
            //}
            if (!(this.dgvOrderList.RowCount > 0))
            {
                MessageBox.Show("请为患者下医嘱");
                return -1;
            }
            return 1;
        }

        #endregion

        #region   事件

        /// <summary>
        /// 门诊选择球选择切换事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rdbOut_CheckedChanged(object sender, EventArgs e)
        {
            //如果门诊选择球被选中
            if (this.rdbOut.Checked == true)
            {
                //隐藏住院控件
                this.hideInpatientForm();
                //将处方时间更新
                this.ReNewDateTime();

                //直接清空所有处方
                this.dgvOrderList.RowCount = 0;
                //清空药品信息
                this.clearDrugInfo();

                //将修改医嘱和删除医嘱按钮隐藏，把医嘱行号给重置
                this.btnDelOrder.Visible = false;
                this.btnUpdateOrder.Visible = false;
                this.rownum = new int();
            }
        }

        /// <summary>
        /// 住院选择球选择切换事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rdbIn_CheckedChanged(object sender, EventArgs e)
        {
            //如果住院选择球被选中
            if (this.rdbIn.Checked == true)
            {
                //显示住院控件
                this.showInpatientForm();
                //将处方时间更新
                this.ReNewDateTime();

                //直接清空所有处方
                this.dgvOrderList.RowCount = 0;
                //清空药品信息
                this.clearDrugInfo();

                //将修改医嘱和删除医嘱按钮隐藏，把医嘱行号给重置
                this.btnDelOrder.Visible = false;
                this.btnUpdateOrder.Visible = false;
                this.rownum = new int();
            }
        }

        /// <summary>
        /// 临时医嘱选择球切换事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rdbLZ_CheckedChanged(object sender, EventArgs e)
        {
            //如果临时医嘱选择球选中
            if (this.rdbLZ.Checked == true)
            {
                //长期医嘱选择球取消选择
                this.rdbCZ.Checked = false;
                //将处方时间更新
                this.ReNewDateTime();
                //将处方号更新
                this.UpdateRecipeNo();

                //将修改医嘱和删除医嘱按钮隐藏，把医嘱行号给重置
                this.btnDelOrder.Visible = false;
                this.btnUpdateOrder.Visible = false;
                this.rownum = new int();
            }
        }

        /// <summary>
        /// 长期医嘱选择球切换事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rdbCZ_CheckedChanged(object sender, EventArgs e)
        {
            //如果长期医嘱选择球选中
            if (this.rdbCZ.Checked == true)
            {
                //临时医嘱选择球取消选择
                this.rdbLZ.Checked = false;
                //将处方时间更新
                this.ReNewDateTime();
                //将处方号更新
                this.UpdateRecipeNo();

                //将修改医嘱和删除医嘱按钮隐藏，把医嘱行号给重置
                this.btnDelOrder.Visible = false;
                this.btnUpdateOrder.Visible = false;
                this.rownum = new int();
            }
        }

        /// <summary>
        /// 就诊类型选择框选择项修改事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbJZLX_SelectedIndexChanged(object sender, EventArgs e)
        {
            //如果选择在普通住院上时上方的选择球在门诊，直接将就诊类型修改为普通门诊
            if (this.cmbJZLX.SelectedValue.ToString() == "PTZY")
            {
                if (this.rdbOut.Checked == true)
                {
                    MessageBox.Show("门诊HIS不可以选择就诊类型为住院");
                    this.cmbJZLX.SelectedValue = "PTMZ";
                }
            }

            //如果选择在门诊或急诊上时上方的选择球在住院，直接将就诊类型修改为普通住院
            if (this.cmbJZLX.SelectedValue.ToString() == "PTMZ" || this.cmbJZLX.SelectedValue.ToString() == "ZKMZ" ||
                this.cmbJZLX.SelectedValue.ToString() == "ZJMZ" || this.cmbJZLX.SelectedValue.ToString() == "JZ")
            {
                //如果为住院
                if (this.rdbIn.Checked == true)
                {
                    //提示
                    MessageBox.Show("住院HIS不可以选择就诊类型为门诊或急诊");
                    //回到住院上
                    this.cmbJZLX.SelectedValue = "PTZY";
                }
            }
        }

        /// <summary>
        /// 更新患者按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReNew_Click(object sender, EventArgs e)
        {
            //调用更新患者方法
            this.ReNewPatient();
        }

        #region    选择栏空格事件

        /// <summary>
        /// 性别
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbSex_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbSex.DataSource,this.cmbSex.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbSex.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbSex.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbSex.DataSource = fc.dt;
                }
            }
        }

        /// <summary>
        /// 慢病类型
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbType_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbManBingType.DataSource, this.cmbManBingType.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbManBingType.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbManBingType.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbManBingType.DataSource = fc.dt;
                }
            }
        }

        /// <summary>
        /// 就诊类型
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbJZLX_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbJZLX.DataSource, this.cmbJZLX.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbJZLX.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbJZLX.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbJZLX.DataSource = fc.dt;
                }
            }
        }

        /// <summary>
        /// 就诊科室
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbDeptNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbDeptNo.DataSource, this.cmbDeptNo.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbDeptNo.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbDeptNo.SelectedValue = fc.checkd;
                    //病区号，直接赋值上
                    this.tbNurseNo.Text = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbDeptNo.DataSource = fc.dt;
                }
            }
        }

        /// <summary>
        /// 看诊医生
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbDoc_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbDoc.DataSource, this.cmbDoc.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbDoc.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbDoc.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbDoc.DataSource = fc.dt;
                }
            }
        }

        /// <summary>
        /// 医生职级
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbLevel_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbLevel.DataSource, this.cmbLevel.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbLevel.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbLevel.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbLevel.DataSource = fc.dt;
                }
            }
        }

        /// <summary>
        /// 频次
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbFreq_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbFreq.DataSource, this.cmbFreq.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbFreq.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbFreq.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbFreq.DataSource = fc.dt;
                }
            }
            //当按键为回车时
            else if (e.KeyChar == (char)13)
            {
                SendKeys.Send("{tab}");
            }
        }

        /// <summary>
        /// 给药途径
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbUsage_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbUsage.DataSource, this.cmbUsage.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbUsage.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbUsage.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbUsage.DataSource = fc.dt;
                }
            }
            //当按键为回车时
            else if (e.KeyChar == (char)13)
            {
                SendKeys.Send("{tab}");
            }
        }

        /// <summary>
        /// 药房
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbPharmacy_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是空格
            if (e.KeyChar == (char)32)
            {
                //创建新的frmCheck控件
                fc = new frmCheck(this.cmbPharmacy.DataSource, this.cmbPharmacy.DisplayMember);
                //frmCheck控件显示出来
                fc.ShowDialog();
                //判断是否为空
                if (!string.IsNullOrEmpty(fc.checkd))
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbPharmacy.DataSource = fc.dt;
                    //将选择更新一下
                    this.cmbPharmacy.SelectedValue = fc.checkd;
                }
                else
                {
                    //不知道为啥搜索以后就直接少了，在这从新赋值一下
                    this.cmbPharmacy.DataSource = fc.dt;
                }
            }
            //当按键为回车时
            else if (e.KeyChar == (char)13)
            {
                SendKeys.Send("{tab}");
            }
        }

        #endregion

        /// <summary>
        /// 科室选择框选择项修改事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbDeptNo_SelectedValueChanged(object sender, EventArgs e)
        {
            //将病区号赋值
            this.tbNurseNo.Text = this.cmbDeptNo.SelectedValue.ToString();
        }

        /// <summary>
        /// 录入诊断按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddDiagnose_Click(object sender, EventArgs e)
        {
            //新创建frmDiagnose
            frmDiagnose fd = new frmDiagnose(this.p, this.tbHospitalId.Text.ToString(), this.checkedDiagnoseList);
            //显示frmDiagnose
            fd.ShowDialog();
            //将选择的诊断赋值给checkedDiagnoseList
            if (fd.dsList != null)
            {
                this.checkedDiagnoseList = fd.dsList;
            }
            //显示诊断
            this.showDiagnoseList();
        }

        /// <summary>
        /// 药品文本框按键事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbDrugName_KeyPress(object sender, KeyPressEventArgs e)
        {
            //如果按下的是回车或者是空格
            if (e.KeyChar == (char)13 || e.KeyChar == (char)32)
            {
                //创建一个新frmDrug
                frmDrug fdrug = new frmDrug(this.tbDrugName.Text.ToString(), this.p, this.tbHospitalId.Text.ToString());
                //显示frmDrug
                fdrug.ShowDialog();
                //判断是否选择药品
                if (fdrug.cd != null)
                {
                    this.showDrugInfo(fdrug.cd);
                    //光标定在单次量上
                    this.tbDose.Focus();
                }
            }
        }

        /// <summary>
        /// 双击药品文本框
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbDrugName_DoubleClick(object sender, EventArgs e)
        {
            //创建一个新frmDrug
            frmDrug fdrug = new frmDrug(this.tbDrugName.Text.ToString(), this.p, this.tbHospitalId.Text.ToString());
            //显示frmDrug
            fdrug.ShowDialog();
            //判断是否选择药品
            if (fdrug.cd != null)
            {
                this.showDrugInfo(fdrug.cd);
                //光标定在单次量上
                this.tbDose.Focus();
            }
        }

        /// <summary>
        /// 更新处方号按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUpdateRecipeNo_Click(object sender, EventArgs e)
        {
            //将处方时间更新
            this.ReNewDateTime();
            //更新处方号
            this.UpdateRecipeNo();

            //将修改医嘱和删除医嘱按钮隐藏，把医嘱行号给重置
            this.btnDelOrder.Visible = false;
            this.btnUpdateOrder.Visible = false;
            this.rownum = new int();
        }

        /// <summary>
        /// 审方安装
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnInstall_Click(object sender, EventArgs e)
        {
            //安装
            this.audit.AnZhuang();
        }

        /// <summary>
        /// 审方卸载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUnInstall_Click(object sender, EventArgs e)
        {
            //卸载
            this.audit.XieZai();
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogIn_Click(object sender, EventArgs e)
        {
            //登录
            this.audit.Denglu(this.cmbDoc.SelectedValue.ToString());
        }

        /// <summary>
        /// 退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            //退出
            this.audit.TuiChu();
            //关闭页面
            this.Close();
        }

        /// <summary>
        /// 说明书
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnShuoMingShu_Click(object sender, EventArgs e)
        {
            //药品说明书方法
            if (!string.IsNullOrEmpty(this.tbDrugCode.Text.ToString()))
            {
                this.audit.YaoPinShuoMingShu(this.cmbDoc.SelectedValue.ToString(), this.tbDrugCode.Text.ToString());
            }
            else
            {
                MessageBox.Show("请选择一个药品");
            }
        }

        /// <summary>
        /// 保存医嘱按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            //校验一下
            if (this.CheckOrder() > 0)
            {
                //新增一条医嘱信息
                this.AddNewOrder();
                //清除药品信息
                this.clearDrugInfo();
            }
            else
            {
                MessageBox.Show("禁止不同药房药品保存在同一处方内，请修改处方号后再保存医嘱");
            }
        }

        /// <summary>
        /// 删除医嘱按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelOrder_Click(object sender, EventArgs e)
        {
            //删除指定行
            this.deleteOrder(this.rownum);
            //把行号更新
            this.rownum = new int();
            //隐藏修改医嘱按钮
            this.btnUpdateOrder.Visible = false;
            //隐藏删除医嘱按钮
            this.btnDelOrder.Visible = false;
        }

        /// <summary>
        /// 修改医嘱按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUpdateOrder_Click(object sender, EventArgs e)
        {
            //校验一下
            if (this.CheckOrder() > 0)
            {
                //修改医嘱
                this.UpdateOrderByIndex(this.rownum);
                //把行号更新
                this.rownum = new int();
                //隐藏修改医嘱按钮
                this.btnUpdateOrder.Visible = false;
                //隐藏删除医嘱按钮
                this.btnDelOrder.Visible = false;
                //清除药品信息
                this.clearDrugInfo();
            }
            else
            {
                MessageBox.Show("禁止不同药房药品保存在同一处方内，请修改处方号后再修改医嘱");
            }
            
        }

        /// <summary>
        /// 双击单元格
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvOrderList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("别乱点！");
            }
            else
            {
                //将医嘱信息重新展示在界面上，为修改做准备
                this.UpdateDrugOrder(e.RowIndex);
                //记录行号，修改医嘱用
                this.rownum = e.RowIndex;
                //将修改医嘱的按钮显示出来
                this.btnUpdateOrder.Visible = true;
                //隐藏删除医嘱按钮
                this.btnDelOrder.Visible = true;
            }
        }

        /// <summary>
        /// 第一次显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmHIS_Shown(object sender, EventArgs e)
        {
            //将光标定在药品名称上
            this.tbDrugName.Focus();
        }


        #region   回车事件

        private void tbDose_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }

        private void tbDoseUnit_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }

        private void tbDays_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }

        private void tbGroupNo_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }

        private void tbQty_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }

        private void tbQtyUnit_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }

        private void tbDrugReason_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }

        private void tbTSUsage_KeyDown(object sender, KeyEventArgs e)
        {
            //当按键为回车时
            if (e.KeyCode == Keys.Enter)
            {
                //密码文本框按下回车时
                SendKeys.Send("{tab}");
            }
        }


        #endregion

        /// <summary>
        /// 生成json串
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnShengChengJSON_Click(object sender, EventArgs e)
        {
            //获取审核Json串
            string json = this.GetAuditJson();

            if (!string.IsNullOrEmpty(json))
            {
                //新建一个实体
                Function.IOHelper io = new Function.IOHelper(Directory.GetCurrentDirectory());
                //调用方法
                io.WriteJson(json);
                //提示
                MessageBox.Show( json + "          生成JSON成功");
            }
            
        }

        /// <summary>
        /// 审核按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAudit_Click(object sender, EventArgs e)
        {
            string json = this.GetAuditJson();
            if (!string.IsNullOrEmpty(json))
            {
                string result = this.audit.audit(this.cmbDoc.SelectedValue.ToString(), json);
                MessageBox.Show(result);
            }
        }

        /// <summary>
        /// 单元格鼠标单击
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvOrderList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //鼠标右击
            if (e.Button == MouseButtons.Right)
            {
                this.audit.YaoPinShuoMingShu(this.cmbDoc.SelectedValue.ToString(), this.dgvOrderList.Rows[e.RowIndex].Cells[0].Value.ToString());
            }
        }

        #endregion

        /// <summary>
        /// 大字段调用
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            frmBigNote fm = new frmBigNote();
            fm.ShowDialog();
            string json = fm.re;
            string result = this.audit.audit(this.cmbDoc.SelectedValue.ToString(), json);
            MessageBox.Show(result);
        }

        /// <summary>
        /// 处方号修改按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnupdate_Click(object sender, EventArgs e)
        {
            this.i = 1;
            string json = this.GetAuditJson();
            this.i = 0;
            string re = this.audit.updateid(this.cmbDoc.SelectedValue.ToString(), json);
            MessageBox.Show(re);


        }

        /// <summary>
        /// 录入LIS结果按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLIS_Click(object sender, EventArgs e)
        {
            List<Model.Analysis.LisItem> ls = new List<Model.Analysis.LisItem>();

            frmLis flis = new frmLis();
            flis.ShowDialog();
            ls = flis.listLis;
            if (ls != null)
            {
                this.liss = ls;
            }


        }
    }
}
