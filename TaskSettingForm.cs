using DeviceCommunication.Core.Models;
using DeviceCommunication.Core.Services;
using SixLabors.Fonts;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SJ410_Manual
{
    /// <summary>
    /// 测量任务配置窗体
    /// 用于配置测量任务的所有参数
    /// </summary>
    public partial class TaskSettingForm : Form
    {
        #region 私有字段

        private readonly TaskConfigService _configService;
        private readonly TaskTemplateManager _templateManager;
        private MeasurementTask _currentTask;
        private bool _isStartMeasurement = false; // 标记是否点击了"启动测量"

        #endregion

        #region 公共属性

        /// <summary>
        /// 配置好的测量任务（点击启动后返回）
        /// </summary>
        public MeasurementTask ConfiguredTask { get; private set; }

        /// <summary>
        /// 是否启动测量
        /// </summary>
        public bool IsStartMeasurement => _isStartMeasurement;

        #endregion

        #region 构造函数

        /// <summary>
        /// 默认构造函数 - 创建新任务
        /// </summary>
        public TaskSettingForm()
        {
            InitializeComponent();

            _configService = new TaskConfigService();
            _templateManager = new TaskTemplateManager(_configService);
            _currentTask = new MeasurementTask("新建任务");
        }

        /// <summary>
        /// 带工件信息的构造函数 - 从主窗体传入工件信息
        /// </summary>
        /// <param name="workpieceInfo">工件信息</param>
        public TaskSettingForm(WorkpieceInfo workpieceInfo) : this()
        {
            if (workpieceInfo != null)
            {
                _currentTask.WorkpieceInfo = workpieceInfo.Clone();
            }
        }

        /// <summary>
        /// 编辑现有任务的构造函数
        /// </summary>
        /// <param name="existingTask">现有任务</param>
        public TaskSettingForm(MeasurementTask existingTask) : this()
        {
            if (existingTask != null)
            {
                _currentTask = existingTask.Clone();
            }
        }

        #endregion

        #region 窗体事件

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void TaskSettingForm_Load(object sender, EventArgs e)
        {
            try
            {
                // 初始化模板列表
                LoadTemplateList();

                // 加载当前任务数据到界面
                LoadTaskToUI();

                // 初始化参数表格
                InitializeParameterGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"窗体初始化失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region UI初始化

        /// <summary>
        /// 加载模板列表到下拉框
        /// </summary>
        private void LoadTemplateList()
        {
            try
            {
                // 清空现有项
                cmbTemplates.Items.Clear();

                // 添加"自定义"选项
                cmbTemplates.Items.Add("自定义");

                // 加载内置模板
                var templates = _templateManager.GetBuiltInTemplates();
                foreach (var template in templates)
                {
                    cmbTemplates.Items.Add(template.TaskName);
                }

                // 默认选择"自定义"
                cmbTemplates.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载模板失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 将任务数据加载到界面控件
        /// </summary>
        private void LoadTaskToUI()
        {
            if (_currentTask == null) return;

            // 加载工件信息
            txtPartNumber.Text = _currentTask.WorkpieceInfo.Type;
            txtOperation.Text = _currentTask.WorkpieceInfo.Operation;
            txtQRCode.Text = _currentTask.WorkpieceInfo.QRCode;
            txtMeasurer.Text = _currentTask.WorkpieceInfo.Measurer;
            txtAxis.Text = _currentTask.WorkpieceInfo.Axis;
            txtMod.Text = _currentTask.WorkpieceInfo.Mod;

            // 加载测量条件
            LoadMeasurementConditions();

            // 加载测量参数
            LoadMeasurementParameters();
        }

        /// <summary>
        /// 加载测量条件到界面
        /// </summary>
        private void LoadMeasurementConditions()
        {
            var conditions = _currentTask.Conditions;

            // 标准
            switch (conditions.Standard)
            {
                case 0: rbStandard_JIS1982.Checked = true; break;
                case 1: rbStandard_JIS2001.Checked = true; break;
                case 2: rbStandard_ISO1997.Checked = true; break;
            }

            // 轮廓类型
            switch (conditions.Profile)
            {
                case 0: rbProfile_R.Checked = true; break;
                case 1: rbProfile_P.Checked = true; break;
                case 2: rbProfile_W.Checked = true; break;
            }

            // 滤波器
            switch (conditions.Filter)
            {
                case 0: rbFilter_None.Checked = true; break;
                case 1: rbFilter_Gauss.Checked = true; break;
                case 2: rbFilter_2RC.Checked = true; break;
            }

            // 速度
            cmbMeasureSpeed.SelectedIndex = conditions.MeasureSpeed;
            cmbReturnSpeed.SelectedIndex = conditions.ReturnSpeed;

            // 自动返回
            chkAutoReturn.Checked = conditions.AutoReturn == 1;

            // 测量范围
            cmbMeasureRange.SelectedIndex = conditions.MeasureRange;
        }

        /// <summary>
        /// 加载测量参数到界面
        /// </summary>
        private void LoadMeasurementParameters()
        {
            var parameters = _currentTask.Parameters;

            // Ra参数
            chkRa.Checked = parameters.Ra.IsEnabled;
            txtRaLower.Text = parameters.Ra.LowerLimit.ToString();
            txtRaUpper.Text = parameters.Ra.UpperLimit.ToString();

            // Rz参数
            chkRz.Checked = parameters.Rz.IsEnabled;
            txtRzLower.Text = parameters.Rz.LowerLimit.ToString();
            txtRzUpper.Text = parameters.Rz.UpperLimit.ToString();

            // Rq参数
            chkRq.Checked = parameters.Rq.IsEnabled;
            txtRqLower.Text = parameters.Rq.LowerLimit.ToString();
            txtRqUpper.Text = parameters.Rq.UpperLimit.ToString();

            // Rt参数
            chkRt.Checked = parameters.Rt.IsEnabled;
            txtRtLower.Text = parameters.Rt.LowerLimit.ToString();
            txtRtUpper.Text = parameters.Rt.UpperLimit.ToString();

            // Rp参数
            chkRp.Checked = parameters.Rp.IsEnabled;
            txtRpLower.Text = parameters.Rp.LowerLimit.ToString();
            txtRpUpper.Text = parameters.Rp.UpperLimit.ToString();

            // Rv参数
            chkRv.Checked = parameters.Rv.IsEnabled;
            txtRvLower.Text = parameters.Rv.LowerLimit.ToString();
            txtRvUpper.Text = parameters.Rv.UpperLimit.ToString();

            // Rmax参数
            chkRmax.Checked = parameters.Rmax.IsEnabled;
            txtRmaxLower.Text = parameters.Rmax.LowerLimit.ToString();
            txtRmaxUpper.Text = parameters.Rmax.UpperLimit.ToString();

            // Wt参数
            chkWt.Checked = parameters.Wt.IsEnabled;
            txtWtLower.Text = parameters.Wt.LowerLimit.ToString();
            txtWtUpper.Text = parameters.Wt.UpperLimit.ToString();

            // TODO: 加载其余39个参数...
        }

        /// <summary>
        /// 初始化参数表格（如果使用DataGridView的话）
        /// </summary>
        private void InitializeParameterGrid()
        {
            // 如果使用表格方式显示参数，在这里初始化
            // 目前使用独立控件方式，此方法预留
        }

        #endregion

        #region 模板操作

        /// <summary>
        /// 模板选择改变事件
        /// </summary>
        private void cmbTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedIndex == 0) // "自定义"
            {
                return;
            }

            try
            {
                string templateName = cmbTemplates.SelectedItem.ToString();

                // 提示用户
                var result = MessageBox.Show(
                    $"是否加载模板 '{templateName}'？\n当前配置将被覆盖。",
                    "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LoadTemplate(templateName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载模板失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 加载指定模板
        /// </summary>
        private void LoadTemplate(string templateName)
        {
            var template = _templateManager.GetBuiltInTemplates()
                .FirstOrDefault(t => t.TaskName == templateName);

            if (template != null)
            {
                // 保留工件信息，只加载测量条件和参数
                var oldWorkpieceInfo = _currentTask.WorkpieceInfo.Clone();

                _currentTask = template.Clone();
                _currentTask.WorkpieceInfo = oldWorkpieceInfo;
                _currentTask.IsTemplate = false;

                // 刷新界面
                LoadTaskToUI();

                MessageBox.Show($"已加载模板：{templateName}", "成功",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        #region 数据保存

        /// <summary>
        /// 从界面收集数据到任务对象
        /// </summary>
        private void SaveUIToTask()
        {
            // 保存工件信息
            _currentTask.WorkpieceInfo.Type = txtPartNumber.Text.Trim();
            _currentTask.WorkpieceInfo.Operation = txtOperation.Text.Trim();
            _currentTask.WorkpieceInfo.QRCode = txtQRCode.Text.Trim();
            _currentTask.WorkpieceInfo.Measurer = txtMeasurer.Text.Trim();
            _currentTask.WorkpieceInfo.Axis = txtAxis.Text.Trim();
            _currentTask.WorkpieceInfo.Mod = txtMod.Text.Trim();

            // 保存测量条件
            SaveMeasurementConditions();

            // 保存测量参数
            SaveMeasurementParameters();

            // 更新修改时间
            _currentTask.UpdateModifiedTime();
        }

        /// <summary>
        /// 保存测量条件
        /// </summary>
        private void SaveMeasurementConditions()
        {
            var conditions = _currentTask.Conditions;

            // 标准
            if (rbStandard_JIS1982.Checked) conditions.Standard = 0;
            else if (rbStandard_JIS2001.Checked) conditions.Standard = 1;
            else if (rbStandard_ISO1997.Checked) conditions.Standard = 2;

            // 轮廓
            if (rbProfile_R.Checked) conditions.Profile = 0;
            else if (rbProfile_P.Checked) conditions.Profile = 1;
            else if (rbProfile_W.Checked) conditions.Profile = 2;

            // 滤波器
            if (rbFilter_None.Checked) conditions.Filter = 0;
            else if (rbFilter_Gauss.Checked) conditions.Filter = 1;
            else if (rbFilter_2RC.Checked) conditions.Filter = 2;

            // 速度
            conditions.MeasureSpeed = cmbMeasureSpeed.SelectedIndex;
            conditions.ReturnSpeed = cmbReturnSpeed.SelectedIndex;

            // 自动返回
            conditions.AutoReturn = chkAutoReturn.Checked ? 1 : 0;

            // 测量范围
            conditions.MeasureRange = cmbMeasureRange.SelectedIndex;
        }

        /// <summary>
        /// 保存测量参数
        /// </summary>
        private void SaveMeasurementParameters()
        {
            var parameters = _currentTask.Parameters;

            // Ra
            parameters.Ra.IsEnabled = chkRa.Checked;
            if (double.TryParse(txtRaLower.Text, out double raLower))
                parameters.Ra.LowerLimit = raLower;
            if (double.TryParse(txtRaUpper.Text, out double raUpper))
                parameters.Ra.UpperLimit = raUpper;

            // Rz
            parameters.Rz.IsEnabled = chkRz.Checked;
            if (double.TryParse(txtRzLower.Text, out double rzLower))
                parameters.Rz.LowerLimit = rzLower;
            if (double.TryParse(txtRzUpper.Text, out double rzUpper))
                parameters.Rz.UpperLimit = rzUpper;

            // Rq
            parameters.Rq.IsEnabled = chkRq.Checked;
            if (double.TryParse(txtRqLower.Text, out double rqLower))
                parameters.Rq.LowerLimit = rqLower;
            if (double.TryParse(txtRqUpper.Text, out double rqUpper))
                parameters.Rq.UpperLimit = rqUpper;

            // TODO: 保存其余参数...
        }

        #endregion

        #region 按钮事件

        /// <summary>
        /// 启动测量按钮
        /// </summary>
        private void btnStartMeasurement_Click(object sender, EventArgs e)
        {
            try
            {
                // 收集界面数据
                SaveUIToTask();

                // 验证任务
                var (isValid, errors) = _currentTask.Validate();
                if (!isValid)
                {
                    string errorMsg = "任务验证失败：\n" + string.Join("\n", errors);
                    MessageBox.Show(errorMsg, "验证失败",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 确认启动
                var result = MessageBox.Show(
                    "确认使用当前配置启动测量？",
                    "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    ConfiguredTask = _currentTask;
                    _isStartMeasurement = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动测量失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 保存为模板按钮
        /// </summary>
        private void btnSaveAsTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                // 收集数据
                SaveUIToTask();

                // 输入模板名称
                string templateName = Microsoft.VisualBasic.Interaction.InputBox(
                    "请输入模板名称：", "保存为模板", "我的模板");

                if (string.IsNullOrWhiteSpace(templateName))
                    return;

                // 创建模板
                var template = _currentTask.CreateTemplate(templateName);

                // 保存模板
                _templateManager.SaveTemplate(template);

                MessageBox.Show($"模板 '{templateName}' 保存成功！", "成功",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 刷新模板列表
                LoadTemplateList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存模板失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 取消按钮
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion
    }
}