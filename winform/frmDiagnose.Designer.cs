
namespace YiXiangJiaDaHIS.winform
{
    partial class frmDiagnose
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDiagnose));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.tbFind = new System.Windows.Forms.TextBox();
            this.cmbDiagnoseType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvDiagnoseList = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvCheckedDiagnose = new System.Windows.Forms.DataGridView();
            this.diag_type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diag_code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diag_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoseList)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckedDiagnose)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.tbFind);
            this.panel1.Controls.Add(this.cmbDiagnoseType);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(684, 70);
            this.panel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(342, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 14);
            this.label2.TabIndex = 3;
            this.label2.Text = "搜索框：";
            // 
            // tbFind
            // 
            this.tbFind.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tbFind.Location = new System.Drawing.Point(429, 24);
            this.tbFind.Name = "tbFind";
            this.tbFind.Size = new System.Drawing.Size(199, 23);
            this.tbFind.TabIndex = 2;
            this.tbFind.TextChanged += new System.EventHandler(this.tbFind_TextChanged);
            // 
            // cmbDiagnoseType
            // 
            this.cmbDiagnoseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiagnoseType.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbDiagnoseType.FormattingEnabled = true;
            this.cmbDiagnoseType.Location = new System.Drawing.Point(100, 24);
            this.cmbDiagnoseType.Name = "cmbDiagnoseType";
            this.cmbDiagnoseType.Size = new System.Drawing.Size(140, 22);
            this.cmbDiagnoseType.TabIndex = 1;
            this.cmbDiagnoseType.SelectedValueChanged += new System.EventHandler(this.cmbDiagnoseType_SelectedValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(12, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "诊断类型：";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvDiagnoseList);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 70);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(345, 391);
            this.panel2.TabIndex = 1;
            // 
            // dgvDiagnoseList
            // 
            this.dgvDiagnoseList.AllowUserToAddRows = false;
            this.dgvDiagnoseList.AllowUserToDeleteRows = false;
            this.dgvDiagnoseList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvDiagnoseList.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDiagnoseList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDiagnoseList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDiagnoseList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDiagnoseList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDiagnoseList.Location = new System.Drawing.Point(0, 0);
            this.dgvDiagnoseList.Name = "dgvDiagnoseList";
            this.dgvDiagnoseList.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDiagnoseList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDiagnoseList.RowTemplate.Height = 23;
            this.dgvDiagnoseList.Size = new System.Drawing.Size(345, 391);
            this.dgvDiagnoseList.TabIndex = 0;
            this.dgvDiagnoseList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiagnoseList_CellDoubleClick);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dgvCheckedDiagnose);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(345, 70);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(339, 391);
            this.panel3.TabIndex = 2;
            // 
            // dgvCheckedDiagnose
            // 
            this.dgvCheckedDiagnose.AllowUserToAddRows = false;
            this.dgvCheckedDiagnose.AllowUserToDeleteRows = false;
            this.dgvCheckedDiagnose.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvCheckedDiagnose.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCheckedDiagnose.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCheckedDiagnose.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheckedDiagnose.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.diag_type,
            this.diag_code,
            this.diag_name});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCheckedDiagnose.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvCheckedDiagnose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCheckedDiagnose.Location = new System.Drawing.Point(0, 0);
            this.dgvCheckedDiagnose.Name = "dgvCheckedDiagnose";
            this.dgvCheckedDiagnose.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCheckedDiagnose.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvCheckedDiagnose.RowTemplate.Height = 23;
            this.dgvCheckedDiagnose.Size = new System.Drawing.Size(339, 391);
            this.dgvCheckedDiagnose.TabIndex = 0;
            this.dgvCheckedDiagnose.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCheckedDiagnose_CellDoubleClick);
            this.dgvCheckedDiagnose.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvCheckedDiagnose_KeyPress);
            // 
            // diag_type
            // 
            this.diag_type.HeaderText = "诊断类型";
            this.diag_type.Name = "diag_type";
            this.diag_type.ReadOnly = true;
            this.diag_type.Width = 92;
            // 
            // diag_code
            // 
            this.diag_code.HeaderText = "诊断编码";
            this.diag_code.Name = "diag_code";
            this.diag_code.ReadOnly = true;
            this.diag_code.Width = 92;
            // 
            // diag_name
            // 
            this.diag_name.HeaderText = "诊断名称";
            this.diag_name.Name = "diag_name";
            this.diag_name.ReadOnly = true;
            this.diag_name.Width = 92;
            // 
            // frmDiagnose
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 461);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmDiagnose";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "诊断";
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.frmDiagnose_KeyPress);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiagnoseList)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckedDiagnose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbDiagnoseType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbFind;
        private System.Windows.Forms.DataGridView dgvDiagnoseList;
        private System.Windows.Forms.DataGridView dgvCheckedDiagnose;
        private System.Windows.Forms.DataGridViewTextBoxColumn diag_type;
        private System.Windows.Forms.DataGridViewTextBoxColumn diag_code;
        private System.Windows.Forms.DataGridViewTextBoxColumn diag_name;
    }
}