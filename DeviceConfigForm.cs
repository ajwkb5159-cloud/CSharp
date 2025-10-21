using DeviceCommunication.Core.Enums;
using DeviceCommunication.Core.Models;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeviceCommunication.Manager
{
    public partial class DeviceConfigForm : Form
    {
        public DeviceConfig DeviceConfig { get; private set; }

        /// <summary>
        /// 构造函数 - 添加新设备
        /// </summary>
        public DeviceConfigForm()
        {
            InitializeComponent();
            InitializeForm();
            this.Text = "添加设备";
        }

        /// <summary>
        /// 构造函数 - 编辑现有设备
        /// </summary>
        /// <param name="config">现有设备配置</param>
        public DeviceConfigForm(DeviceConfig config)
        {
            InitializeComponent();
            InitializeForm();
            LoadDeviceConfig(config);
            this.Text = "编辑设备";
        }

        /// <summary>
        /// 初始化窗体
        /// </summary>
        private void InitializeForm()
        {
            // 初始化设备类型下拉框
            cmbDeviceType.Items.Clear();
            cmbDeviceType.Items.Add(new ComboBoxItem("西门子PLC", DeviceType.SiemensPLC));
            cmbDeviceType.Items.Add(new ComboBoxItem("Modbus TCP", DeviceType.ModbusTcp));
            cmbDeviceType.Items.Add(new ComboBoxItem("Modbus RTU", DeviceType.ModbusRtu));
            cmbDeviceType.Items.Add(new ComboBoxItem("SJ410粗糙度设备", DeviceType.SJ410Roughness));
            cmbDeviceType.Items.Add(new ComboBoxItem("ALSON 3D相机", DeviceType.AlsonCamera));
            cmbDeviceType.Items.Add(new ComboBoxItem("自定义", DeviceType.Custom));
            cmbDeviceType.SelectedIndex = 0;

            // 初始化串口下拉框
            cmbSerialPort.Items.Clear();
            for (int i = 1; i <= 20; i++)
            {
                cmbSerialPort.Items.Add($"COM{i}");
            }
            cmbSerialPort.Text = "COM1";

            // 初始化波特率下拉框
            cmbBaudRate.Items.Clear();
            cmbBaudRate.Items.AddRange(new object[] { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 });
            cmbBaudRate.Text = "9600";

            // 初始化数据位下拉框
            cmbDataBits.Items.Clear();
            cmbDataBits.Items.AddRange(new object[] { 5, 6, 7, 8 });
            cmbDataBits.Text = "8";

            // 初始化停止位下拉框
            cmbStopBits.Items.Clear();
            cmbStopBits.Items.AddRange(new object[] { 1, 2 });
            cmbStopBits.Text = "1";

            // 初始化奇偶校验下拉框
            cmbParity.Items.Clear();
            cmbParity.Items.AddRange(new object[] { "None", "Odd", "Even" });
            cmbParity.Text = "None";

            // 设置默认值
            numPort.Value = 502;
            numSlaveAddress.Value = 1;
            numTimeout.Value = 5000;
            chkEnabled.Checked = true;

            // 初始化控件显示状态
            UpdateControlsVisibility();
        }

        /// <summary>
        /// 设备类型选择变化事件
        /// </summary>
        private void cmbDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateControlsVisibility();
            UpdateDefaultValues();
        }

        /// <summary>
        /// 根据设备类型更新默认值
        /// </summary>
        private void UpdateDefaultValues()
        {
            if (cmbDeviceType.SelectedItem == null) return;

            var selectedType = ((ComboBoxItem)cmbDeviceType.SelectedItem).Value;

            switch (selectedType)
            {
                case DeviceType.SiemensPLC:
                    numPort.Value = 102;
                    txtIpAddress.Text = "192.168.12.10";
                    break;
                case DeviceType.ModbusTcp:
                    numPort.Value = 502;
                    txtIpAddress.Text = "192.168.12.200";
                    numSlaveAddress.Value = 1;
                    break;
                case DeviceType.ModbusRtu:
                    cmbSerialPort.Text = "COM1";
                    cmbBaudRate.Text = "9600";
                    numSlaveAddress.Value = 1;
                    break;
                case DeviceType.SJ410Roughness:
                    // SJ410设备不需要IP和端口，但保留默认值避免错误
                    txtIpAddress.Text = "-";
                    numPort.Value = 102;  // 保持一个有效值，实际不使用
                    break;
                case DeviceType.AlsonCamera:  
                    // ALSON相机默认配置
                    txtIpAddress.Text = "192.168.1.100";  // ALSON服务器默认IP
                    numPort.Value = 5577;  // ALSON服务器默认端口
                    break;
            }
        }

        /// <summary>
        /// 设置控件外观
        /// </summary>
        private void SetControlsAppearance(bool showTcp, bool showModbus, bool showRtu)
        {
            Color enabledColor = SystemColors.WindowText;
            Color disabledColor = SystemColors.GrayText;

            // TCP控件颜色
            label3.ForeColor = showTcp ? enabledColor : disabledColor;
            label4.ForeColor = showTcp ? enabledColor : disabledColor;

            // Modbus控件颜色
            labelSlaveAddress.ForeColor = showModbus ? enabledColor : disabledColor;

            // RTU控件颜色
            labelSerialPort.ForeColor = showRtu ? enabledColor : disabledColor;
            labelBaudRate.ForeColor = showRtu ? enabledColor : disabledColor;
            labelDataBits.ForeColor = showRtu ? enabledColor : disabledColor;
            labelStopBits.ForeColor = showRtu ? enabledColor : disabledColor;
            labelParity.ForeColor = showRtu ? enabledColor : disabledColor;
        }

        /// <summary>
        /// 根据设备类型更新控件显示状态
        /// </summary>
        private void UpdateControlsVisibility()
        {
            if (cmbDeviceType.SelectedItem == null) return;

            var selectedType = ((ComboBoxItem)cmbDeviceType.SelectedItem).Value;

            // TCP/IP相关控件 (西门子PLC, Modbus TCP, ALSON Camera)
            bool showTcpControls = (selectedType == DeviceType.SiemensPLC ||
                                   selectedType == DeviceType.ModbusTcp ||
                                   selectedType == DeviceType.AlsonCamera);  // ← 添加 AlsonCamera
            txtIpAddress.Enabled = showTcpControls;
            numPort.Enabled = showTcpControls;
            label3.Enabled = showTcpControls;
            label4.Enabled = showTcpControls;

            // Modbus通用控件 (Modbus TCP, Modbus RTU)
            bool showModbusControls = (selectedType == DeviceType.ModbusTcp || selectedType == DeviceType.ModbusRtu);
            numSlaveAddress.Enabled = showModbusControls;
            labelSlaveAddress.Enabled = showModbusControls;

            // RTU专用控件 (仅Modbus RTU)
            bool showRtuControls = (selectedType == DeviceType.ModbusRtu);
            cmbSerialPort.Enabled = showRtuControls;
            cmbBaudRate.Enabled = showRtuControls;
            cmbDataBits.Enabled = showRtuControls;
            cmbStopBits.Enabled = showRtuControls;
            cmbParity.Enabled = showRtuControls;
            labelSerialPort.Enabled = showRtuControls;
            labelBaudRate.Enabled = showRtuControls;
            labelDataBits.Enabled = showRtuControls;
            labelStopBits.Enabled = showRtuControls;
            labelParity.Enabled = showRtuControls;

            

            // 控件颜色设置
            SetControlsAppearance(showTcpControls, showModbusControls, showRtuControls);
        }

        /// <summary>
        /// 加载设备配置到窗体
        /// </summary>
        /// <param name="config">设备配置</param>
        private void LoadDeviceConfig(DeviceConfig config)
        {
            if (config == null) return;

            txtName.Text = config.Name;

            // 根据设备类型加载不同的IP和端口字段
            if (config.Type == DeviceType.AlsonCamera)
            {
                // ALSON设备使用专用字段
                txtIpAddress.Text = config.AlsonServerIp;
                numPort.Value = config.AlsonServerPort;
            }
            else
            {
                // 其他设备使用通用字段
                txtIpAddress.Text = config.IpAddress;
                numPort.Value = config.Port;
            }

            numSlaveAddress.Value = config.SlaveAddress;
            cmbSerialPort.Text = config.SerialPort;
            cmbBaudRate.Text = config.BaudRate.ToString();
            cmbDataBits.Text = config.DataBits.ToString();
            cmbStopBits.Text = config.StopBits.ToString();
            cmbParity.Text = config.Parity;
            numTimeout.Value = config.TimeOut;
            chkEnabled.Checked = config.IsEnabled;
            txtDescription.Text = config.Description ?? "";

            // 设置设备类型
            for (int i = 0; i < cmbDeviceType.Items.Count; i++)
            {
                var item = (ComboBoxItem)cmbDeviceType.Items[i];
                if (item.Value.Equals(config.Type))
                {
                    cmbDeviceType.SelectedIndex = i;
                    break;
                }
            }

            DeviceConfig = config;
            UpdateControlsVisibility();
        }

        /// <summary>
        /// 确定按钮点击事件
        /// </summary>
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            // 创建或更新设备配置
            if (DeviceConfig == null)
            {
                DeviceConfig = new DeviceConfig();
            }

            DeviceConfig.Name = txtName.Text.Trim();
            DeviceConfig.Type = ((ComboBoxItem)cmbDeviceType.SelectedItem).Value;

            // 根据设备类型保存到不同的IP和端口字段
            if (DeviceConfig.Type == DeviceType.AlsonCamera)
            {
                // ALSON设备保存到专用字段
                DeviceConfig.AlsonServerIp = txtIpAddress.Text.Trim();
                DeviceConfig.AlsonServerPort = (int)numPort.Value;
            }
            else
            {
                // 其他设备保存到通用字段
                DeviceConfig.IpAddress = txtIpAddress.Text.Trim();
                DeviceConfig.Port = (int)numPort.Value;
            }

            DeviceConfig.SlaveAddress = (byte)numSlaveAddress.Value;
            DeviceConfig.SerialPort = cmbSerialPort.Text.Trim();

            // 安全转换数值（添加异常处理）
            try
            {
                DeviceConfig.BaudRate = int.Parse(cmbBaudRate.Text);
                DeviceConfig.DataBits = byte.Parse(cmbDataBits.Text);
                DeviceConfig.StopBits = byte.Parse(cmbStopBits.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数值转换失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DeviceConfig.Parity = cmbParity.Text.Trim();
            DeviceConfig.TimeOut = (int)numTimeout.Value;
            DeviceConfig.IsEnabled = chkEnabled.Checked;
            DeviceConfig.Description = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(DeviceConfig.Id))
            {
                DeviceConfig.Id = Guid.NewGuid().ToString();
                DeviceConfig.CreateTime = DateTime.Now;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// 取消按钮点击事件
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// 验证输入
        /// </summary>
        /// <returns>验证结果</returns>
        private bool ValidateInput()
        {
            // 验证设备名称
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("请输入设备名称！", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            var selectedType = ((ComboBoxItem)cmbDeviceType.SelectedItem).Value;

            // 验证TCP协议的IP地址
            if (selectedType == DeviceType.SiemensPLC || selectedType == DeviceType.ModbusTcp)
            {
                if (string.IsNullOrWhiteSpace(txtIpAddress.Text))
                {
                    MessageBox.Show("请输入IP地址！", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIpAddress.Focus();
                    return false;
                }

                if (!IsValidIPAddress(txtIpAddress.Text.Trim()))
                {
                    MessageBox.Show("IP地址格式不正确！", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIpAddress.Focus();
                    return false;
                }
            }

            // ✅ 验证Modbus RTU的串口参数
            if (selectedType == DeviceType.ModbusRtu)
            {
                if (string.IsNullOrWhiteSpace(cmbSerialPort.Text))
                {
                    MessageBox.Show("请选择串口！", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbSerialPort.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(cmbBaudRate.Text))
                {
                    MessageBox.Show("请选择波特率！", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbBaudRate.Focus();
                    return false;
                }
            }

            return true;
        }



        /// <summary>
        /// 验证IP地址格式
        /// </summary>
        /// <param name="ip">IP地址字符串</param>
        /// <returns>验证结果</returns>
        private bool IsValidIPAddress(string ip)
        {
            System.Net.IPAddress address;
            return System.Net.IPAddress.TryParse(ip, out address);
        }

        /// <summary>
        /// 测试连接按钮点击事件
        /// </summary>
        private async void btnTest_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            btnTest.Enabled = false;
            btnTest.Text = "测试中...";

            try
            {
                // 创建临时设备配置进行测试
                var tempConfig = new DeviceConfig
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = txtName.Text.Trim(),
                    Type = ((ComboBoxItem)cmbDeviceType.SelectedItem).Value,
                    IpAddress = txtIpAddress.Text.Trim(),
                    Port = (int)numPort.Value,
                    TimeOut = (int)numTimeout.Value
                };

                // 根据设备类型创建测试实例
                bool testResult = false;
                switch (tempConfig.Type)
                {
                    case DeviceType.SiemensPLC:
                        testResult = await TestSiemensPLC(tempConfig);
                        break;
                    case DeviceType.ModbusTcp:
                        testResult = await TestModbusTcp(tempConfig);
                        break;
                    default:
                        MessageBox.Show("暂不支持该设备类型的连接测试！", "提示",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                }

                if (testResult)
                {
                    MessageBox.Show("连接测试成功！", "测试结果",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("连接测试失败！请检查配置参数。", "测试结果",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"测试异常: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTest.Enabled = true;
                btnTest.Text = "测试连接";
            }
        }

        /// <summary>
        /// 测试西门子PLC连接
        /// </summary>
        private async Task<bool> TestSiemensPLC(DeviceConfig config)
        {
            try
            {
                var device = new DeviceCommunication.Core.Protocols.SiemensPLCDevice(config);
                var result = await device.ConnectAsync();
                if (result)
                {
                    await device.DisconnectAsync();
                }
                device.Dispose();
                return result;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 测试Modbus TCP连接
        /// </summary>
        private async Task<bool> TestModbusTcp(DeviceConfig config)
        {
            // TODO: 实现Modbus TCP测试
            await Task.Delay(1000); // 模拟测试时间
            return false; // 暂时返回失败，等实现Modbus协议后修改
        }
    }

    /// <summary>
    /// 下拉框项目类
    /// </summary>
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public DeviceType Value { get; set; }

        public ComboBoxItem(string text, DeviceType value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}