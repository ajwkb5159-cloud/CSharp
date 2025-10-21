using System.Drawing;
using System.Windows.Forms;

namespace SJ410_Manual
{
    partial class TaskSettingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ===== 左侧面板 =====
            this.panelLeft = new System.Windows.Forms.Panel();
            this.groupBoxWorkpiece = new System.Windows.Forms.GroupBox();
            this.groupBoxTemplate = new System.Windows.Forms.GroupBox();
            this.groupBoxConditions = new System.Windows.Forms.GroupBox();
            this.groupBoxSpeed = new System.Windows.Forms.GroupBox();

            // ===== 右侧面板 =====
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupBoxParameters = new System.Windows.Forms.GroupBox();

            // ===== 底部按钮 =====
            this.panelBottom = new System.Windows.Forms.Panel();

            // ===== 工件信息控件 =====
            this.label1 = new System.Windows.Forms.Label();
            this.txtPartNumber = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOperation = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAxis = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMod = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtQRCode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMeasurer = new System.Windows.Forms.TextBox();

            // ===== 模板选择控件 =====
            this.labelTemplate = new System.Windows.Forms.Label();
            this.cmbTemplates = new System.Windows.Forms.ComboBox();

            // ===== 测量条件控件 =====
            this.groupBoxStandard = new System.Windows.Forms.GroupBox();
            this.rbStandard_JIS1982 = new System.Windows.Forms.RadioButton();
            this.rbStandard_JIS2001 = new System.Windows.Forms.RadioButton();
            this.rbStandard_ISO1997 = new System.Windows.Forms.RadioButton();

            this.groupBoxProfile = new System.Windows.Forms.GroupBox();
            this.rbProfile_R = new System.Windows.Forms.RadioButton();
            this.rbProfile_P = new System.Windows.Forms.RadioButton();
            this.rbProfile_W = new System.Windows.Forms.RadioButton();

            this.groupBoxFilter = new System.Windows.Forms.GroupBox();
            this.rbFilter_None = new System.Windows.Forms.RadioButton();
            this.rbFilter_Gauss = new System.Windows.Forms.RadioButton();
            this.rbFilter_2RC = new System.Windows.Forms.RadioButton();

            this.labelMeasureSpeed = new System.Windows.Forms.Label();
            this.cmbMeasureSpeed = new System.Windows.Forms.ComboBox();
            this.labelReturnSpeed = new System.Windows.Forms.Label();
            this.cmbReturnSpeed = new System.Windows.Forms.ComboBox();
            this.chkAutoReturn = new System.Windows.Forms.CheckBox();
            this.labelMeasureRange = new System.Windows.Forms.Label();
            this.cmbMeasureRange = new System.Windows.Forms.ComboBox();

            // ===== 测量参数控件（8个核心参数）=====
            this.labelParamHeader1 = new System.Windows.Forms.Label();
            this.labelParamHeader2 = new System.Windows.Forms.Label();
            this.labelParamHeader3 = new System.Windows.Forms.Label();

            // Ra
            this.chkRa = new System.Windows.Forms.CheckBox();
            this.txtRaLower = new System.Windows.Forms.TextBox();
            this.txtRaUpper = new System.Windows.Forms.TextBox();
            this.labelRa = new System.Windows.Forms.Label();

            // Rz
            this.chkRz = new System.Windows.Forms.CheckBox();
            this.txtRzLower = new System.Windows.Forms.TextBox();
            this.txtRzUpper = new System.Windows.Forms.TextBox();
            this.labelRz = new System.Windows.Forms.Label();

            // Rq
            this.chkRq = new System.Windows.Forms.CheckBox();
            this.txtRqLower = new System.Windows.Forms.TextBox();
            this.txtRqUpper = new System.Windows.Forms.TextBox();
            this.labelRq = new System.Windows.Forms.Label();

            // Rt
            this.chkRt = new System.Windows.Forms.CheckBox();
            this.txtRtLower = new System.Windows.Forms.TextBox();
            this.txtRtUpper = new System.Windows.Forms.TextBox();
            this.labelRt = new System.Windows.Forms.Label();

            // Rp
            this.chkRp = new System.Windows.Forms.CheckBox();
            this.txtRpLower = new System.Windows.Forms.TextBox();
            this.txtRpUpper = new System.Windows.Forms.TextBox();
            this.labelRp = new System.Windows.Forms.Label();

            // Rv
            this.chkRv = new System.Windows.Forms.CheckBox();
            this.txtRvLower = new System.Windows.Forms.TextBox();
            this.txtRvUpper = new System.Windows.Forms.TextBox();
            this.labelRv = new System.Windows.Forms.Label();

            // Rmax
            this.chkRmax = new System.Windows.Forms.CheckBox();
            this.txtRmaxLower = new System.Windows.Forms.TextBox();
            this.txtRmaxUpper = new System.Windows.Forms.TextBox();
            this.labelRmax = new System.Windows.Forms.Label();

            // Wt
            this.chkWt = new System.Windows.Forms.CheckBox();
            this.txtWtLower = new System.Windows.Forms.TextBox();
            this.txtWtUpper = new System.Windows.Forms.TextBox();
            this.labelWt = new System.Windows.Forms.Label();

            // ===== 按钮控件 =====
            this.btnStartMeasurement = new System.Windows.Forms.Button();
            this.btnSaveAsTemplate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.groupBoxWorkpiece.SuspendLayout();
            this.groupBoxTemplate.SuspendLayout();
            this.groupBoxConditions.SuspendLayout();
            this.groupBoxSpeed.SuspendLayout();
            this.groupBoxParameters.SuspendLayout();
            this.groupBoxStandard.SuspendLayout();
            this.groupBoxProfile.SuspendLayout();
            this.groupBoxFilter.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelLeft - 左侧面板
            // 
            this.panelLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLeft.Controls.Add(this.groupBoxWorkpiece);
            this.panelLeft.Controls.Add(this.groupBoxTemplate);
            this.panelLeft.Controls.Add(this.groupBoxConditions);
            this.panelLeft.Controls.Add(this.groupBoxSpeed);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(400, 700);
            this.panelLeft.TabIndex = 0;

            // 
            // panelRight - 右侧面板
            // 
            this.panelRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRight.Controls.Add(this.groupBoxParameters);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(400, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(600, 700);
            this.panelRight.TabIndex = 1;

            // 
            // panelBottom - 底部按钮面板
            // 
            this.panelBottom.Controls.Add(this.btnStartMeasurement);
            this.panelBottom.Controls.Add(this.btnSaveAsTemplate);
            this.panelBottom.Controls.Add(this.btnCancel);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 700);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1000, 60);
            this.panelBottom.TabIndex = 2;

            // 
            // groupBoxWorkpiece - 工件信息
            // 
            this.groupBoxWorkpiece.Controls.Add(this.label1);
            this.groupBoxWorkpiece.Controls.Add(this.txtPartNumber);
            this.groupBoxWorkpiece.Controls.Add(this.label2);
            this.groupBoxWorkpiece.Controls.Add(this.txtOperation);
            this.groupBoxWorkpiece.Controls.Add(this.label3);
            this.groupBoxWorkpiece.Controls.Add(this.txtAxis);
            this.groupBoxWorkpiece.Controls.Add(this.label4);
            this.groupBoxWorkpiece.Controls.Add(this.txtMod);
            this.groupBoxWorkpiece.Controls.Add(this.label5);
            this.groupBoxWorkpiece.Controls.Add(this.txtQRCode);
            this.groupBoxWorkpiece.Controls.Add(this.label6);
            this.groupBoxWorkpiece.Controls.Add(this.txtMeasurer);
            this.groupBoxWorkpiece.Location = new System.Drawing.Point(10, 10);
            this.groupBoxWorkpiece.Name = "groupBoxWorkpiece";
            this.groupBoxWorkpiece.Size = new System.Drawing.Size(370, 200);
            this.groupBoxWorkpiece.TabIndex = 0;
            this.groupBoxWorkpiece.TabStop = false;
            this.groupBoxWorkpiece.Text = "工件信息";

            // label1 - 零件号
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "零件号：";

            // txtPartNumber
            this.txtPartNumber.Location = new System.Drawing.Point(75, 22);
            this.txtPartNumber.Name = "txtPartNumber";
            this.txtPartNumber.Size = new System.Drawing.Size(280, 21);
            this.txtPartNumber.TabIndex = 1;

            // label2 - 工序
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "工序：";

            // txtOperation
            this.txtOperation.Location = new System.Drawing.Point(75, 52);
            this.txtOperation.Name = "txtOperation";
            this.txtOperation.Size = new System.Drawing.Size(280, 21);
            this.txtOperation.TabIndex = 3;

            // label3 - 轴
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "轴：";

            // txtAxis
            this.txtAxis.Location = new System.Drawing.Point(75, 82);
            this.txtAxis.Name = "txtAxis";
            this.txtAxis.Size = new System.Drawing.Size(280, 21);
            this.txtAxis.TabIndex = 5;

            // label4 - 模数
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "模数：";

            // txtMod
            this.txtMod.Location = new System.Drawing.Point(75, 112);
            this.txtMod.Name = "txtMod";
            this.txtMod.Size = new System.Drawing.Size(280, 21);
            this.txtMod.TabIndex = 7;

            // label5 - 二维码
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 145);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "二维码：";

            // txtQRCode
            this.txtQRCode.Location = new System.Drawing.Point(75, 142);
            this.txtQRCode.Name = "txtQRCode";
            this.txtQRCode.Size = new System.Drawing.Size(280, 21);
            this.txtQRCode.TabIndex = 9;

            // label6 - 测量人
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 175);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 10;
            this.label6.Text = "测量人：";

            // txtMeasurer
            this.txtMeasurer.Location = new System.Drawing.Point(75, 172);
            this.txtMeasurer.Name = "txtMeasurer";
            this.txtMeasurer.Size = new System.Drawing.Size(280, 21);
            this.txtMeasurer.TabIndex = 11;

            // 
            // groupBoxTemplate - 模板选择
            // 
            this.groupBoxTemplate.Controls.Add(this.labelTemplate);
            this.groupBoxTemplate.Controls.Add(this.cmbTemplates);
            this.groupBoxTemplate.Location = new System.Drawing.Point(10, 220);
            this.groupBoxTemplate.Name = "groupBoxTemplate";
            this.groupBoxTemplate.Size = new System.Drawing.Size(370, 60);
            this.groupBoxTemplate.TabIndex = 1;
            this.groupBoxTemplate.TabStop = false;
            this.groupBoxTemplate.Text = "快速加载模板";

            // labelTemplate
            this.labelTemplate.AutoSize = true;
            this.labelTemplate.Location = new System.Drawing.Point(15, 28);
            this.labelTemplate.Name = "labelTemplate";
            this.labelTemplate.Size = new System.Drawing.Size(53, 12);
            this.labelTemplate.TabIndex = 0;
            this.labelTemplate.Text = "模板：";

            // cmbTemplates
            this.cmbTemplates.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemplates.FormattingEnabled = true;
            this.cmbTemplates.Location = new System.Drawing.Point(75, 25);
            this.cmbTemplates.Name = "cmbTemplates";
            this.cmbTemplates.Size = new System.Drawing.Size(280, 20);
            this.cmbTemplates.TabIndex = 1;
            this.cmbTemplates.SelectedIndexChanged += new System.EventHandler(this.cmbTemplates_SelectedIndexChanged);

            // 
            // groupBoxConditions - 测量条件
            // 
            this.groupBoxConditions.Controls.Add(this.groupBoxStandard);
            this.groupBoxConditions.Controls.Add(this.groupBoxProfile);
            this.groupBoxConditions.Controls.Add(this.groupBoxFilter);
            this.groupBoxConditions.Controls.Add(this.labelMeasureRange);
            this.groupBoxConditions.Controls.Add(this.cmbMeasureRange);
            this.groupBoxConditions.Location = new System.Drawing.Point(10, 290);
            this.groupBoxConditions.Name = "groupBoxConditions";
            this.groupBoxConditions.Size = new System.Drawing.Size(370, 230);
            this.groupBoxConditions.TabIndex = 2;
            this.groupBoxConditions.TabStop = false;
            this.groupBoxConditions.Text = "测量条件";

            // groupBoxStandard
            this.groupBoxStandard.Controls.Add(this.rbStandard_JIS1982);
            this.groupBoxStandard.Controls.Add(this.rbStandard_JIS2001);
            this.groupBoxStandard.Controls.Add(this.rbStandard_ISO1997);
            this.groupBoxStandard.Location = new System.Drawing.Point(15, 25);
            this.groupBoxStandard.Name = "groupBoxStandard";
            this.groupBoxStandard.Size = new System.Drawing.Size(340, 50);
            this.groupBoxStandard.TabIndex = 0;
            this.groupBoxStandard.TabStop = false;
            this.groupBoxStandard.Text = "标准";

            // rbStandard_JIS1982
            this.rbStandard_JIS1982.AutoSize = true;
            this.rbStandard_JIS1982.Location = new System.Drawing.Point(15, 22);
            this.rbStandard_JIS1982.Name = "rbStandard_JIS1982";
            this.rbStandard_JIS1982.Size = new System.Drawing.Size(77, 16);
            this.rbStandard_JIS1982.TabIndex = 0;
            this.rbStandard_JIS1982.Text = "JIS1982";

            // rbStandard_JIS2001
            this.rbStandard_JIS2001.AutoSize = true;
            this.rbStandard_JIS2001.Checked = true;
            this.rbStandard_JIS2001.Location = new System.Drawing.Point(115, 22);
            this.rbStandard_JIS2001.Name = "rbStandard_JIS2001";
            this.rbStandard_JIS2001.Size = new System.Drawing.Size(77, 16);
            this.rbStandard_JIS2001.TabIndex = 1;
            this.rbStandard_JIS2001.TabStop = true;
            this.rbStandard_JIS2001.Text = "JIS2001";

            // rbStandard_ISO1997
            this.rbStandard_ISO1997.AutoSize = true;
            this.rbStandard_ISO1997.Location = new System.Drawing.Point(215, 22);
            this.rbStandard_ISO1997.Name = "rbStandard_ISO1997";
            this.rbStandard_ISO1997.Size = new System.Drawing.Size(77, 16);
            this.rbStandard_ISO1997.TabIndex = 2;
            this.rbStandard_ISO1997.Text = "ISO1997";

            // groupBoxProfile
            this.groupBoxProfile.Controls.Add(this.rbProfile_R);
            this.groupBoxProfile.Controls.Add(this.rbProfile_P);
            this.groupBoxProfile.Controls.Add(this.rbProfile_W);
            this.groupBoxProfile.Location = new System.Drawing.Point(15, 85);
            this.groupBoxProfile.Name = "groupBoxProfile";
            this.groupBoxProfile.Size = new System.Drawing.Size(340, 50);
            this.groupBoxProfile.TabIndex = 1;
            this.groupBoxProfile.TabStop = false;
            this.groupBoxProfile.Text = "轮廓类型";

            // rbProfile_R
            this.rbProfile_R.AutoSize = true;
            this.rbProfile_R.Checked = true;
            this.rbProfile_R.Location = new System.Drawing.Point(15, 22);
            this.rbProfile_R.Name = "rbProfile_R";
            this.rbProfile_R.Size = new System.Drawing.Size(65, 16);
            this.rbProfile_R.TabIndex = 0;
            this.rbProfile_R.TabStop = true;
            this.rbProfile_R.Text = "R(粗糙度)";

            // rbProfile_P
            this.rbProfile_P.AutoSize = true;
            this.rbProfile_P.Location = new System.Drawing.Point(115, 22);
            this.rbProfile_P.Name = "rbProfile_P";
            this.rbProfile_P.Size = new System.Drawing.Size(65, 16);
            this.rbProfile_P.TabIndex = 1;
            this.rbProfile_P.Text = "P(原始轮廓)";

            // rbProfile_W
            this.rbProfile_W.AutoSize = true;
            this.rbProfile_W.Location = new System.Drawing.Point(215, 22);
            this.rbProfile_W.Name = "rbProfile_W";
            this.rbProfile_W.Size = new System.Drawing.Size(65, 16);
            this.rbProfile_W.TabIndex = 2;
            this.rbProfile_W.Text = "W(波纹度)";

            // groupBoxFilter
            this.groupBoxFilter.Controls.Add(this.rbFilter_None);
            this.groupBoxFilter.Controls.Add(this.rbFilter_Gauss);
            this.groupBoxFilter.Controls.Add(this.rbFilter_2RC);
            this.groupBoxFilter.Location = new System.Drawing.Point(15, 145);
            this.groupBoxFilter.Name = "groupBoxFilter";
            this.groupBoxFilter.Size = new System.Drawing.Size(340, 50);
            this.groupBoxFilter.TabIndex = 2;
            this.groupBoxFilter.TabStop = false;
            this.groupBoxFilter.Text = "滤波器";

            // rbFilter_None
            this.rbFilter_None.AutoSize = true;
            this.rbFilter_None.Location = new System.Drawing.Point(15, 22);
            this.rbFilter_None.Name = "rbFilter_None";
            this.rbFilter_None.Size = new System.Drawing.Size(47, 16);
            this.rbFilter_None.TabIndex = 0;
            this.rbFilter_None.Text = "无";

            // rbFilter_Gauss
            this.rbFilter_Gauss.AutoSize = true;
            this.rbFilter_Gauss.Checked = true;
            this.rbFilter_Gauss.Location = new System.Drawing.Point(115, 22);
            this.rbFilter_Gauss.Name = "rbFilter_Gauss";
            this.rbFilter_Gauss.Size = new System.Drawing.Size(59, 16);
            this.rbFilter_Gauss.TabIndex = 1;
            this.rbFilter_Gauss.TabStop = true;
            this.rbFilter_Gauss.Text = "高斯";

            // rbFilter_2RC
            this.rbFilter_2RC.AutoSize = true;
            this.rbFilter_2RC.Location = new System.Drawing.Point(215, 22);
            this.rbFilter_2RC.Name = "rbFilter_2RC";
            this.rbFilter_2RC.Size = new System.Drawing.Size(47, 16);
            this.rbFilter_2RC.TabIndex = 2;
            this.rbFilter_2RC.Text = "2RC";

            // labelMeasureRange
            this.labelMeasureRange.AutoSize = true;
            this.labelMeasureRange.Location = new System.Drawing.Point(15, 205);
            this.labelMeasureRange.Name = "labelMeasureRange";
            this.labelMeasureRange.Size = new System.Drawing.Size(65, 12);
            this.labelMeasureRange.TabIndex = 3;
            this.labelMeasureRange.Text = "测量范围：";

            // cmbMeasureRange
            this.cmbMeasureRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMeasureRange.FormattingEnabled = true;
            this.cmbMeasureRange.Items.AddRange(new object[] { "自动", "低", "中", "高" });
            this.cmbMeasureRange.Location = new System.Drawing.Point(90, 202);
            this.cmbMeasureRange.Name = "cmbMeasureRange";
            this.cmbMeasureRange.Size = new System.Drawing.Size(120, 20);
            this.cmbMeasureRange.TabIndex = 4;
            this.cmbMeasureRange.SelectedIndex = 0;

            // 
            // groupBoxSpeed - 速度设置
            // 
            this.groupBoxSpeed.Controls.Add(this.labelMeasureSpeed);
            this.groupBoxSpeed.Controls.Add(this.cmbMeasureSpeed);
            this.groupBoxSpeed.Controls.Add(this.labelReturnSpeed);
            this.groupBoxSpeed.Controls.Add(this.cmbReturnSpeed);
            this.groupBoxSpeed.Controls.Add(this.chkAutoReturn);
            this.groupBoxSpeed.Location = new System.Drawing.Point(10, 530);
            this.groupBoxSpeed.Name = "groupBoxSpeed";
            this.groupBoxSpeed.Size = new System.Drawing.Size(370, 150);
            this.groupBoxSpeed.TabIndex = 3;
            this.groupBoxSpeed.TabStop = false;
            this.groupBoxSpeed.Text = "速度设置";

            // labelMeasureSpeed
            this.labelMeasureSpeed.AutoSize = true;
            this.labelMeasureSpeed.Location = new System.Drawing.Point(15, 30);
            this.labelMeasureSpeed.Name = "labelMeasureSpeed";
            this.labelMeasureSpeed.Size = new System.Drawing.Size(65, 12);
            this.labelMeasureSpeed.TabIndex = 0;
            this.labelMeasureSpeed.Text = "测量速度：";

            // cmbMeasureSpeed
            this.cmbMeasureSpeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMeasureSpeed.FormattingEnabled = true;
            this.cmbMeasureSpeed.Items.AddRange(new object[] { "极慢", "慢", "中", "快", "极快" });
            this.cmbMeasureSpeed.Location = new System.Drawing.Point(90, 27);
            this.cmbMeasureSpeed.Name = "cmbMeasureSpeed";
            this.cmbMeasureSpeed.Size = new System.Drawing.Size(120, 20);
            this.cmbMeasureSpeed.TabIndex = 1;
            this.cmbMeasureSpeed.SelectedIndex = 2;

            // labelReturnSpeed
            this.labelReturnSpeed.AutoSize = true;
            this.labelReturnSpeed.Location = new System.Drawing.Point(15, 65);
            this.labelReturnSpeed.Name = "labelReturnSpeed";
            this.labelReturnSpeed.Size = new System.Drawing.Size(65, 12);
            this.labelReturnSpeed.TabIndex = 2;
            this.labelReturnSpeed.Text = "返回速度：";

            // cmbReturnSpeed
            this.cmbReturnSpeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReturnSpeed.FormattingEnabled = true;
            this.cmbReturnSpeed.Items.AddRange(new object[] { "极慢", "很慢", "慢", "中", "快", "很快", "极快", "超快" });
            this.cmbReturnSpeed.Location = new System.Drawing.Point(90, 62);
            this.cmbReturnSpeed.Name = "cmbReturnSpeed";
            this.cmbReturnSpeed.Size = new System.Drawing.Size(120, 20);
            this.cmbReturnSpeed.TabIndex = 3;
            this.cmbReturnSpeed.SelectedIndex = 3;

            // chkAutoReturn
            this.chkAutoReturn.AutoSize = true;
            this.chkAutoReturn.Checked = true;
            this.chkAutoReturn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoReturn.Location = new System.Drawing.Point(15, 100);
            this.chkAutoReturn.Name = "chkAutoReturn";
            this.chkAutoReturn.Size = new System.Drawing.Size(72, 16);
            this.chkAutoReturn.TabIndex = 4;
            this.chkAutoReturn.Text = "自动返回";

            // 
            // groupBoxParameters - 测量参数（右侧大面板）
            // 
            this.groupBoxParameters.Controls.Add(this.labelParamHeader1);
            this.groupBoxParameters.Controls.Add(this.labelParamHeader2);
            this.groupBoxParameters.Controls.Add(this.labelParamHeader3);
            // Ra
            this.groupBoxParameters.Controls.Add(this.chkRa);
            this.groupBoxParameters.Controls.Add(this.txtRaLower);
            this.groupBoxParameters.Controls.Add(this.txtRaUpper);
            this.groupBoxParameters.Controls.Add(this.labelRa);
            // Rz
            this.groupBoxParameters.Controls.Add(this.chkRz);
            this.groupBoxParameters.Controls.Add(this.txtRzLower);
            this.groupBoxParameters.Controls.Add(this.txtRzUpper);
            this.groupBoxParameters.Controls.Add(this.labelRz);
            // Rq
            this.groupBoxParameters.Controls.Add(this.chkRq);
            this.groupBoxParameters.Controls.Add(this.txtRqLower);
            this.groupBoxParameters.Controls.Add(this.txtRqUpper);
            this.groupBoxParameters.Controls.Add(this.labelRq);
            // Rt
            this.groupBoxParameters.Controls.Add(this.chkRt);
            this.groupBoxParameters.Controls.Add(this.txtRtLower);
            this.groupBoxParameters.Controls.Add(this.txtRtUpper);
            this.groupBoxParameters.Controls.Add(this.labelRt);
            // Rp
            this.groupBoxParameters.Controls.Add(this.chkRp);
            this.groupBoxParameters.Controls.Add(this.txtRpLower);
            this.groupBoxParameters.Controls.Add(this.txtRpUpper);
            this.groupBoxParameters.Controls.Add(this.labelRp);
            // Rv
            this.groupBoxParameters.Controls.Add(this.chkRv);
            this.groupBoxParameters.Controls.Add(this.txtRvLower);
            this.groupBoxParameters.Controls.Add(this.txtRvUpper);
            this.groupBoxParameters.Controls.Add(this.labelRv);
            // Rmax
            this.groupBoxParameters.Controls.Add(this.chkRmax);
            this.groupBoxParameters.Controls.Add(this.txtRmaxLower);
            this.groupBoxParameters.Controls.Add(this.txtRmaxUpper);
            this.groupBoxParameters.Controls.Add(this.labelRmax);
            // Wt
            this.groupBoxParameters.Controls.Add(this.chkWt);
            this.groupBoxParameters.Controls.Add(this.txtWtLower);
            this.groupBoxParameters.Controls.Add(this.txtWtUpper);
            this.groupBoxParameters.Controls.Add(this.labelWt);

            this.groupBoxParameters.Location = new System.Drawing.Point(10, 10);
            this.groupBoxParameters.Name = "groupBoxParameters";
            this.groupBoxParameters.Size = new System.Drawing.Size(570, 670);
            this.groupBoxParameters.TabIndex = 0;
            this.groupBoxParameters.TabStop = false;
            this.groupBoxParameters.Text = "测量参数配置（启用参数并设置上下限）";

            // 表头标签
            this.labelParamHeader1.AutoSize = true;
            this.labelParamHeader1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
            this.labelParamHeader1.Location = new System.Drawing.Point(15, 25);
            this.labelParamHeader1.Name = "labelParamHeader1";
            this.labelParamHeader1.Size = new System.Drawing.Size(70, 12);
            this.labelParamHeader1.TabIndex = 0;
            this.labelParamHeader1.Text = "参数启用";

            this.labelParamHeader2.AutoSize = true;
            this.labelParamHeader2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
            this.labelParamHeader2.Location = new System.Drawing.Point(200, 25);
            this.labelParamHeader2.Name = "labelParamHeader2";
            this.labelParamHeader2.Size = new System.Drawing.Size(70, 12);
            this.labelParamHeader2.TabIndex = 1;
            this.labelParamHeader2.Text = "下限(um)";

            this.labelParamHeader3.AutoSize = true;
            this.labelParamHeader3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
            this.labelParamHeader3.Location = new System.Drawing.Point(330, 25);
            this.labelParamHeader3.Name = "labelParamHeader3";
            this.labelParamHeader3.Size = new System.Drawing.Size(70, 12);
            this.labelParamHeader3.TabIndex = 2;
            this.labelParamHeader3.Text = "上限(um)";

            // ===== Ra参数 =====
            this.chkRa.AutoSize = true;
            this.chkRa.Location = new System.Drawing.Point(15, 50);
            this.chkRa.Name = "chkRa";
            this.chkRa.Size = new System.Drawing.Size(150, 16);
            this.chkRa.TabIndex = 3;
            this.chkRa.Text = "Ra - 轮廓算术平均偏差";

            this.txtRaLower.Location = new System.Drawing.Point(200, 48);
            this.txtRaLower.Name = "txtRaLower";
            this.txtRaLower.Size = new System.Drawing.Size(100, 21);
            this.txtRaLower.TabIndex = 4;
            this.txtRaLower.Text = "0.0";

            this.txtRaUpper.Location = new System.Drawing.Point(330, 48);
            this.txtRaUpper.Name = "txtRaUpper";
            this.txtRaUpper.Size = new System.Drawing.Size(100, 21);
            this.txtRaUpper.TabIndex = 5;
            this.txtRaUpper.Text = "6.3";

            this.labelRa.AutoSize = true;
            this.labelRa.Location = new System.Drawing.Point(450, 50);
            this.labelRa.Name = "labelRa";
            this.labelRa.Size = new System.Drawing.Size(17, 12);
            this.labelRa.TabIndex = 6;
            this.labelRa.Text = "um";

            // ===== Rz参数 =====
            this.chkRz.AutoSize = true;
            this.chkRz.Location = new System.Drawing.Point(15, 85);
            this.chkRz.Name = "chkRz";
            this.chkRz.Size = new System.Drawing.Size(140, 16);
            this.chkRz.TabIndex = 7;
            this.chkRz.Text = "Rz - 轮廓最大高度";

            this.txtRzLower.Location = new System.Drawing.Point(200, 83);
            this.txtRzLower.Name = "txtRzLower";
            this.txtRzLower.Size = new System.Drawing.Size(100, 21);
            this.txtRzLower.TabIndex = 8;
            this.txtRzLower.Text = "0.0";

            this.txtRzUpper.Location = new System.Drawing.Point(330, 83);
            this.txtRzUpper.Name = "txtRzUpper";
            this.txtRzUpper.Size = new System.Drawing.Size(100, 21);
            this.txtRzUpper.TabIndex = 9;
            this.txtRzUpper.Text = "25.0";

            this.labelRz.AutoSize = true;
            this.labelRz.Location = new System.Drawing.Point(450, 85);
            this.labelRz.Name = "labelRz";
            this.labelRz.Size = new System.Drawing.Size(17, 12);
            this.labelRz.TabIndex = 10;
            this.labelRz.Text = "um";

            // ===== Rq参数 =====
            this.chkRq.AutoSize = true;
            this.chkRq.Location = new System.Drawing.Point(15, 120);
            this.chkRq.Name = "chkRq";
            this.chkRq.Size = new System.Drawing.Size(150, 16);
            this.chkRq.TabIndex = 11;
            this.chkRq.Text = "Rq - 轮廓均方根偏差";

            this.txtRqLower.Location = new System.Drawing.Point(200, 118);
            this.txtRqLower.Name = "txtRqLower";
            this.txtRqLower.Size = new System.Drawing.Size(100, 21);
            this.txtRqLower.TabIndex = 12;
            this.txtRqLower.Text = "0.0";

            this.txtRqUpper.Location = new System.Drawing.Point(330, 118);
            this.txtRqUpper.Name = "txtRqUpper";
            this.txtRqUpper.Size = new System.Drawing.Size(100, 21);
            this.txtRqUpper.TabIndex = 13;
            this.txtRqUpper.Text = "8.0";

            this.labelRq.AutoSize = true;
            this.labelRq.Location = new System.Drawing.Point(450, 120);
            this.labelRq.Name = "labelRq";
            this.labelRq.Size = new System.Drawing.Size(17, 12);
            this.labelRq.TabIndex = 14;
            this.labelRq.Text = "um";

            // ===== Rt参数 =====
            this.chkRt.AutoSize = true;
            this.chkRt.Location = new System.Drawing.Point(15, 155);
            this.chkRt.Name = "chkRt";
            this.chkRt.Size = new System.Drawing.Size(130, 16);
            this.chkRt.TabIndex = 15;
            this.chkRt.Text = "Rt - 轮廓总高度";

            this.txtRtLower.Location = new System.Drawing.Point(200, 153);
            this.txtRtLower.Name = "txtRtLower";
            this.txtRtLower.Size = new System.Drawing.Size(100, 21);
            this.txtRtLower.TabIndex = 16;
            this.txtRtLower.Text = "0.0";

            this.txtRtUpper.Location = new System.Drawing.Point(330, 153);
            this.txtRtUpper.Name = "txtRtUpper";
            this.txtRtUpper.Size = new System.Drawing.Size(100, 21);
            this.txtRtUpper.TabIndex = 17;
            this.txtRtUpper.Text = "100.0";

            this.labelRt.AutoSize = true;
            this.labelRt.Location = new System.Drawing.Point(450, 155);
            this.labelRt.Name = "labelRt";
            this.labelRt.Size = new System.Drawing.Size(17, 12);
            this.labelRt.TabIndex = 18;
            this.labelRt.Text = "um";

            // ===== Rp参数 =====
            this.chkRp.AutoSize = true;
            this.chkRp.Location = new System.Drawing.Point(15, 190);
            this.chkRp.Name = "chkRp";
            this.chkRp.Size = new System.Drawing.Size(140, 16);
            this.chkRp.TabIndex = 19;
            this.chkRp.Text = "Rp - 轮廓最大峰高";

            this.txtRpLower.Location = new System.Drawing.Point(200, 188);
            this.txtRpLower.Name = "txtRpLower";
            this.txtRpLower.Size = new System.Drawing.Size(100, 21);
            this.txtRpLower.TabIndex = 20;
            this.txtRpLower.Text = "0.0";

            this.txtRpUpper.Location = new System.Drawing.Point(330, 188);
            this.txtRpUpper.Name = "txtRpUpper";
            this.txtRpUpper.Size = new System.Drawing.Size(100, 21);
            this.txtRpUpper.TabIndex = 21;
            this.txtRpUpper.Text = "50.0";

            this.labelRp.AutoSize = true;
            this.labelRp.Location = new System.Drawing.Point(450, 190);
            this.labelRp.Name = "labelRp";
            this.labelRp.Size = new System.Drawing.Size(17, 12);
            this.labelRp.TabIndex = 22;
            this.labelRp.Text = "um";

            // ===== Rv参数 =====
            this.chkRv.AutoSize = true;
            this.chkRv.Location = new System.Drawing.Point(15, 225);
            this.chkRv.Name = "chkRv";
            this.chkRv.Size = new System.Drawing.Size(140, 16);
            this.chkRv.TabIndex = 23;
            this.chkRv.Text = "Rv - 轮廓最大谷深";

            this.txtRvLower.Location = new System.Drawing.Point(200, 223);
            this.txtRvLower.Name = "txtRvLower";
            this.txtRvLower.Size = new System.Drawing.Size(100, 21);
            this.txtRvLower.TabIndex = 24;
            this.txtRvLower.Text = "0.0";

            this.txtRvUpper.Location = new System.Drawing.Point(330, 223);
            this.txtRvUpper.Name = "txtRvUpper";
            this.txtRvUpper.Size = new System.Drawing.Size(100, 21);
            this.txtRvUpper.TabIndex = 25;
            this.txtRvUpper.Text = "50.0";

            this.labelRv.AutoSize = true;
            this.labelRv.Location = new System.Drawing.Point(450, 225);
            this.labelRv.Name = "labelRv";
            this.labelRv.Size = new System.Drawing.Size(17, 12);
            this.labelRv.TabIndex = 26;
            this.labelRv.Text = "um";

            // ===== Rmax参数 =====
            this.chkRmax.AutoSize = true;
            this.chkRmax.Location = new System.Drawing.Point(15, 260);
            this.chkRmax.Name = "chkRmax";
            this.chkRmax.Size = new System.Drawing.Size(140, 16);
            this.chkRmax.TabIndex = 27;
            this.chkRmax.Text = "Rmax - 最大粗糙度";

            this.txtRmaxLower.Location = new System.Drawing.Point(200, 258);
            this.txtRmaxLower.Name = "txtRmaxLower";
            this.txtRmaxLower.Size = new System.Drawing.Size(100, 21);
            this.txtRmaxLower.TabIndex = 28;
            this.txtRmaxLower.Text = "0.0";

            this.txtRmaxUpper.Location = new System.Drawing.Point(330, 258);
            this.txtRmaxUpper.Name = "txtRmaxUpper";
            this.txtRmaxUpper.Size = new System.Drawing.Size(100, 21);
            this.txtRmaxUpper.TabIndex = 29;
            this.txtRmaxUpper.Text = "30.0";

            this.labelRmax.AutoSize = true;
            this.labelRmax.Location = new System.Drawing.Point(450, 260);
            this.labelRmax.Name = "labelRmax";
            this.labelRmax.Size = new System.Drawing.Size(17, 12);
            this.labelRmax.TabIndex = 30;
            this.labelRmax.Text = "um";

            // ===== Wt参数 =====
            this.chkWt.AutoSize = true;
            this.chkWt.Location = new System.Drawing.Point(15, 295);
            this.chkWt.Name = "chkWt";
            this.chkWt.Size = new System.Drawing.Size(140, 16);
            this.chkWt.TabIndex = 31;
            this.chkWt.Text = "Wt - 波纹度总高度";

            this.txtWtLower.Location = new System.Drawing.Point(200, 293);
            this.txtWtLower.Name = "txtWtLower";
            this.txtWtLower.Size = new System.Drawing.Size(100, 21);
            this.txtWtLower.TabIndex = 32;
            this.txtWtLower.Text = "0.0";

            this.txtWtUpper.Location = new System.Drawing.Point(330, 293);
            this.txtWtUpper.Name = "txtWtUpper";
            this.txtWtUpper.Size = new System.Drawing.Size(100, 21);
            this.txtWtUpper.TabIndex = 33;
            this.txtWtUpper.Text = "15.0";

            this.labelWt.AutoSize = true;
            this.labelWt.Location = new System.Drawing.Point(450, 295);
            this.labelWt.Name = "labelWt";
            this.labelWt.Size = new System.Drawing.Size(17, 12);
            this.labelWt.TabIndex = 34;
            this.labelWt.Text = "um";

            // 
            // 底部按钮
            // 
            // btnStartMeasurement
            this.btnStartMeasurement.BackColor = System.Drawing.Color.LimeGreen;
            this.btnStartMeasurement.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold);
            this.btnStartMeasurement.Location = new System.Drawing.Point(650, 10);
            this.btnStartMeasurement.Name = "btnStartMeasurement";
            this.btnStartMeasurement.Size = new System.Drawing.Size(150, 40);
            this.btnStartMeasurement.TabIndex = 0;
            this.btnStartMeasurement.Text = "启动测量";
            this.btnStartMeasurement.UseVisualStyleBackColor = false;
            this.btnStartMeasurement.Click += new System.EventHandler(this.btnStartMeasurement_Click);

            // btnSaveAsTemplate
            this.btnSaveAsTemplate.Location = new System.Drawing.Point(450, 15);
            this.btnSaveAsTemplate.Name = "btnSaveAsTemplate";
            this.btnSaveAsTemplate.Size = new System.Drawing.Size(120, 30);
            this.btnSaveAsTemplate.TabIndex = 1;
            this.btnSaveAsTemplate.Text = "保存为模板";
            this.btnSaveAsTemplate.Click += new System.EventHandler(this.btnSaveAsTemplate_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(850, 15);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "取消";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // 
            // TaskSettingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 760);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TaskSettingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "粗糙度测量任务配置";
            this.Load += new System.EventHandler(this.TaskSettingForm_Load);

            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.groupBoxWorkpiece.ResumeLayout(false);
            this.groupBoxWorkpiece.PerformLayout();
            this.groupBoxTemplate.ResumeLayout(false);
            this.groupBoxTemplate.PerformLayout();
            this.groupBoxConditions.ResumeLayout(false);
            this.groupBoxSpeed.ResumeLayout(false);
            this.groupBoxSpeed.PerformLayout();
            this.groupBoxParameters.ResumeLayout(false);
            this.groupBoxParameters.PerformLayout();
            this.groupBoxStandard.ResumeLayout(false);
            this.groupBoxStandard.PerformLayout();
            this.groupBoxProfile.ResumeLayout(false);
            this.groupBoxProfile.PerformLayout();
            this.groupBoxFilter.ResumeLayout(false);
            this.groupBoxFilter.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // 面板
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelBottom;

        // 左侧GroupBox
        private System.Windows.Forms.GroupBox groupBoxWorkpiece;
        private System.Windows.Forms.GroupBox groupBoxTemplate;
        private System.Windows.Forms.GroupBox groupBoxConditions;
        private System.Windows.Forms.GroupBox groupBoxSpeed;

        // 右侧GroupBox
        private System.Windows.Forms.GroupBox groupBoxParameters;

        // 工件信息控件
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPartNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOperation;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAxis;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMod;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtQRCode;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMeasurer;

        // 模板选择
        private System.Windows.Forms.Label labelTemplate;
        private System.Windows.Forms.ComboBox cmbTemplates;

        // 测量条件
        private System.Windows.Forms.GroupBox groupBoxStandard;
        private System.Windows.Forms.RadioButton rbStandard_JIS1982;
        private System.Windows.Forms.RadioButton rbStandard_JIS2001;
        private System.Windows.Forms.RadioButton rbStandard_ISO1997;

        private System.Windows.Forms.GroupBox groupBoxProfile;
        private System.Windows.Forms.RadioButton rbProfile_R;
        private System.Windows.Forms.RadioButton rbProfile_P;
        private System.Windows.Forms.RadioButton rbProfile_W;

        private System.Windows.Forms.GroupBox groupBoxFilter;
        private System.Windows.Forms.RadioButton rbFilter_None;
        private System.Windows.Forms.RadioButton rbFilter_Gauss;
        private System.Windows.Forms.RadioButton rbFilter_2RC;

        private System.Windows.Forms.Label labelMeasureSpeed;
        private System.Windows.Forms.ComboBox cmbMeasureSpeed;
        private System.Windows.Forms.Label labelReturnSpeed;
        private System.Windows.Forms.ComboBox cmbReturnSpeed;
        private System.Windows.Forms.CheckBox chkAutoReturn;
        private System.Windows.Forms.Label labelMeasureRange;
        private System.Windows.Forms.ComboBox cmbMeasureRange;

        // 参数表头
        private System.Windows.Forms.Label labelParamHeader1;
        private System.Windows.Forms.Label labelParamHeader2;
        private System.Windows.Forms.Label labelParamHeader3;

        // 8个核心参数
        private System.Windows.Forms.CheckBox chkRa;
        private System.Windows.Forms.TextBox txtRaLower;
        private System.Windows.Forms.TextBox txtRaUpper;
        private System.Windows.Forms.Label labelRa;

        private System.Windows.Forms.CheckBox chkRz;
        private System.Windows.Forms.TextBox txtRzLower;
        private System.Windows.Forms.TextBox txtRzUpper;
        private System.Windows.Forms.Label labelRz;

        private System.Windows.Forms.CheckBox chkRq;
        private System.Windows.Forms.TextBox txtRqLower;
        private System.Windows.Forms.TextBox txtRqUpper;
        private System.Windows.Forms.Label labelRq;

        private System.Windows.Forms.CheckBox chkRt;
        private System.Windows.Forms.TextBox txtRtLower;
        private System.Windows.Forms.TextBox txtRtUpper;
        private System.Windows.Forms.Label labelRt;

        private System.Windows.Forms.CheckBox chkRp;
        private System.Windows.Forms.TextBox txtRpLower;
        private System.Windows.Forms.TextBox txtRpUpper;
        private System.Windows.Forms.Label labelRp;

        private System.Windows.Forms.CheckBox chkRv;
        private System.Windows.Forms.TextBox txtRvLower;
        private System.Windows.Forms.TextBox txtRvUpper;
        private System.Windows.Forms.Label labelRv;

        private System.Windows.Forms.CheckBox chkRmax;
        private System.Windows.Forms.TextBox txtRmaxLower;
        private System.Windows.Forms.TextBox txtRmaxUpper;
        private System.Windows.Forms.Label labelRmax;

        private System.Windows.Forms.CheckBox chkWt;
        private System.Windows.Forms.TextBox txtWtLower;
        private System.Windows.Forms.TextBox txtWtUpper;
        private System.Windows.Forms.Label labelWt;

        // 按钮
        private System.Windows.Forms.Button btnStartMeasurement;
        private System.Windows.Forms.Button btnSaveAsTemplate;
        private System.Windows.Forms.Button btnCancel;
    }
}