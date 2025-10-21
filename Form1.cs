using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeviceCommunication.Core.Services;
using DeviceCommunication.Core.Models;
using DeviceCommunication.Core.Enums;
using DeviceCommunication.Core.Interfaces;

namespace DeviceCommunication.Manager
{
    public partial class Form1 : Form
    {
        private DeviceManager _deviceManager;
        private Timer _statusUpdateTimer;

        /// <summary>
        /// 选中的设备实例（用于返回给调用方）
        /// </summary>
        public IDeviceCommunication SelectedDevice { get; private set; }

        /// <summary>
        /// 选中的设备配置
        /// </summary>
        public DeviceConfig SelectedDeviceConfig { get; private set; }

        /// <summary>
        /// 是否为选择模式（从外部调用时为true）
        /// </summary>
        private bool _isSelectionMode = false;

        /// <summary>
        /// 要选择的设备类型
        /// </summary>
        private DeviceType? _filterDeviceType = null;

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 构造函数 - 设备选择模式
        /// </summary>
        /// <param name="deviceType">要选择的设备类型</param>
        public Form1(DeviceType deviceType) : this()
        {
            _isSelectionMode = true;
            _filterDeviceType = deviceType;
            this.Text = "选择并连接设备";
        }

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeApplication();
                RefreshDeviceList();

                // 如果是选择模式，调整UI
                if (_isSelectionMode)
                {
                    // 禁用不需要的按钮
                    
                    toolStripButtonDelete.Enabled = false;
                    toolStripButtonDisconnect.Enabled = false;

                    // 显示提示信息
                    string deviceTypeName = _filterDeviceType.HasValue ? _filterDeviceType.Value.ToString() : "设备";
                    LogMessage($"请选择一个 {deviceTypeName} 并点击连接按钮");
                }

                UpdateStatusBar();
                LogMessage("设备通讯管理器启动完成，数据库连接正常");
            }
            catch (Exception ex)
            {
                LogMessage($"启动失败: {ex.Message}");
                MessageBox.Show($"启动失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 初始化应用程序
        /// </summary>
        private void InitializeApplication()
        {
            try
            {
                _deviceManager = new DeviceManager();

                // 测试数据库连接
                if (!_deviceManager.TestDatabaseConnection())
                {
                    throw new Exception("无法连接到数据库，请检查数据库服务是否启动");
                }

                // 初始化定时器用于更新状态
                _statusUpdateTimer = new Timer();
                _statusUpdateTimer.Interval = 2000; // 2秒更新一次
                _statusUpdateTimer.Tick += StatusUpdateTimer_Tick;
                _statusUpdateTimer.Start();

                // 设置日志框样式
                txtLog.BackColor = Color.Black;
                txtLog.ForeColor = Color.LimeGreen;

                LogMessage("应用程序初始化成功");
            }
            catch (Exception ex)
            {
                throw new Exception($"初始化应用程序失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 窗体关闭事件
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                _statusUpdateTimer?.Stop();
                _statusUpdateTimer?.Dispose();
                if (_isSelectionMode && SelectedDevice != null)
                {
                    LogMessage("选择模式：保持设备连接，窗体正在关闭...");
                    // 不调用 _deviceManager?.Dispose(); 保持设备连接
                }
                else
                {
                    // 正常模式：断开所有设备并释放资源
                    _deviceManager?.Dispose();
                    LogMessage("应用程序正在关闭...");
                }
                LogMessage("应用程序正在关闭...");
            }
            catch (Exception ex)
            {
                LogMessage($"关闭应用程序时出错: {ex.Message}");
            }
        }

        #region 工具栏事件处理

        /// <summary>
        /// 添加设备
        /// </summary>
        private void toolStripButtonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var addForm = new DeviceConfigForm();
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    _deviceManager.AddDevice(addForm.DeviceConfig);
                    RefreshDeviceList();
                    LogMessage($"成功添加设备: {addForm.DeviceConfig.Name}");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"添加设备失败: {ex.Message}");
                MessageBox.Show($"添加设备失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 编辑设备
        /// </summary>
        private void toolStripButtonEdit_Click(object sender, EventArgs e)
        {
            if (listViewDevices.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要编辑的设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var selectedItem = listViewDevices.SelectedItems[0];
                var deviceId = selectedItem.Tag.ToString();
                var devices = _deviceManager.GetAllDevices();
                var deviceConfig = devices.FirstOrDefault(d => d.Id == deviceId);

                if (deviceConfig != null)
                {
                    var editForm = new DeviceConfigForm(deviceConfig);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        _deviceManager.UpdateDevice(editForm.DeviceConfig);
                        RefreshDeviceList();
                        LogMessage($"成功编辑设备: {editForm.DeviceConfig.Name}");
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"编辑设备失败: {ex.Message}");
                MessageBox.Show($"编辑设备失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除设备
        /// </summary>
        private void toolStripButtonDelete_Click(object sender, EventArgs e)
        {
            if (listViewDevices.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要删除的设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var selectedItem = listViewDevices.SelectedItems[0];
                var deviceName = selectedItem.SubItems[0].Text;
                var deviceId = selectedItem.Tag.ToString();

                var result = MessageBox.Show($"确定要删除设备 '{deviceName}' 吗？", "确认删除",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _deviceManager.RemoveDevice(deviceId);
                    RefreshDeviceList();
                    LogMessage($"成功删除设备: {deviceName}");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"删除设备失败: {ex.Message}");
                MessageBox.Show($"删除设备失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        private async void toolStripButtonConnect_Click(object sender, EventArgs e)
        {
            if (listViewDevices.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要连接的设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedItem = listViewDevices.SelectedItems[0];
            var deviceName = selectedItem.SubItems[0].Text;
            var deviceId = selectedItem.Tag.ToString();

            toolStripButtonConnect.Enabled = false;
            LogMessage($"正在连接设备: {deviceName}...");

            try
            {
                var result = await _deviceManager.ConnectDeviceAsync(deviceId);
                if (result)
                {
                    LogMessage($"设备连接成功: {deviceName}");
                    RefreshDeviceList();
                    // 如果是选择模式，保存设备实例并关闭窗体
                    if (_isSelectionMode)
                    {
                        // 使用 BeginInvoke 确保在 UI 线程上弹出对话框
                        this.BeginInvoke(new Action(() =>
                        {
                            var confirmResult = MessageBox.Show(
                                this,  // 指定父窗体
                                $"设备 '{deviceName}' 已成功连接！\n\n是否使用此设备？",
                                "确认",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (confirmResult == DialogResult.Yes)
                            {
                                // 保存选中的设备实例和配置
                                SelectedDevice = _deviceManager.GetDevice(deviceId);
                                var devices = _deviceManager.GetAllDevices();
                                SelectedDeviceConfig = devices.FirstOrDefault(d => d.Id == deviceId);

                                LogMessage($"已选择设备: {deviceName}，窗体即将关闭");

                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                LogMessage($"用户取消选择设备: {deviceName}");
                            }
                        }));
                        return;
                    }
                }
                else
                {
                    LogMessage($"设备连接失败: {deviceName}");
                    MessageBox.Show($"设备 '{deviceName}' 连接失败！", "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"设备连接异常: {deviceName} - {ex.Message}");
                MessageBox.Show($"设备连接异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                toolStripButtonConnect.Enabled = true;
            }
        }

        /// <summary>
        /// 断开设备连接
        /// </summary>
        private async void toolStripButtonDisconnect_Click(object sender, EventArgs e)
        {
            if (listViewDevices.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要断开的设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedItem = listViewDevices.SelectedItems[0];
            var deviceName = selectedItem.SubItems[0].Text;
            var deviceId = selectedItem.Tag.ToString();

            toolStripButtonDisconnect.Enabled = false;
            LogMessage($"正在断开设备: {deviceName}...");

            try
            {
                var result = await _deviceManager.DisconnectDeviceAsync(deviceId);
                if (result)
                {
                    LogMessage($"设备断开成功: {deviceName}");
                    RefreshDeviceList();
                }
                else
                {
                    LogMessage($"设备断开失败: {deviceName}");
                    MessageBox.Show($"设备 '{deviceName}' 断开失败！", "断开失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogMessage($"设备断开异常: {deviceName} - {ex.Message}");
                MessageBox.Show($"设备断开异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                toolStripButtonDisconnect.Enabled = true;
            }
        }

        /// <summary>
        /// 测试设备连接
        /// </summary>
        private async void toolStripButtonTest_Click(object sender, EventArgs e)
        {
            if (listViewDevices.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择要测试的设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedItem = listViewDevices.SelectedItems[0];
            var deviceName = selectedItem.SubItems[0].Text;
            var deviceId = selectedItem.Tag.ToString();

            toolStripButtonTest.Enabled = false;
            LogMessage($"正在测试设备: {deviceName}...");

            try
            {
                var device = _deviceManager.GetDevice(deviceId);
                if (device != null)
                {
                    var result = await device.TestConnectionAsync();
                    if (result)
                    {
                        LogMessage($"设备测试成功: {deviceName}");
                        MessageBox.Show($"设备 '{deviceName}' 连接正常！", "测试成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        LogMessage($"设备测试失败: {deviceName}");
                        MessageBox.Show($"设备 '{deviceName}' 连接异常！", "测试失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"设备测试异常: {deviceName} - {ex.Message}");
                MessageBox.Show($"设备测试异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                toolStripButtonTest.Enabled = true;
            }
        }

        /// <summary>
        /// 刷新设备列表
        /// </summary>
        private void toolStripButtonRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                _deviceManager.RefreshFromDatabase();
                RefreshDeviceList();
                LogMessage("设备列表已刷新");
            }
            catch (Exception ex)
            {
                LogMessage($"刷新设备列表失败: {ex.Message}");
                MessageBox.Show($"刷新设备列表失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region ListView事件处理

        /// <summary>
        /// 设备列表选择变化
        /// </summary>
        private void listViewDevices_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasSelection = listViewDevices.SelectedItems.Count > 0;
            toolStripButtonEdit.Enabled = hasSelection;
            toolStripButtonDelete.Enabled = hasSelection;
            toolStripButtonConnect.Enabled = hasSelection;
            toolStripButtonDisconnect.Enabled = hasSelection;
            toolStripButtonTest.Enabled = hasSelection;
        }

        /// <summary>
        /// 双击设备列表项
        /// </summary>
        private void listViewDevices_DoubleClick(object sender, EventArgs e)
        {
            toolStripButtonEdit_Click(sender, e);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 刷新设备列表显示
        /// </summary>
        private void RefreshDeviceList()
        {
            try
            {
                listViewDevices.Items.Clear();

                var devices = _filterDeviceType.HasValue
                ? _deviceManager.GetDevicesByType(_filterDeviceType.Value)
                : _deviceManager.GetAllDevices();
                foreach (var device in devices)
                {
                    var deviceInstance = _deviceManager.GetDevice(device.Id);
                    var connectionStatus = deviceInstance?.IsConnected == true ? "已连接" : "未连接";
                    var statusColor = deviceInstance?.IsConnected == true ? Color.Green : Color.Red;

                    var item = new ListViewItem(device.Name);
                    item.SubItems.Add(GetDeviceTypeDisplayName(device.Type));

                    // IP地址 - 根据设备类型显示不同内容
                    string ipDisplay = GetIPDisplay(device);
                    item.SubItems.Add(ipDisplay);

                    // 端口 - 根据设备类型显示不同内容
                    string portDisplay = GetPortDisplay(device);
                    item.SubItems.Add(portDisplay);

                    // 站号 - Modbus协议才显示
                    string slaveAddressDisplay = GetSlaveAddressDisplay(device);
                    item.SubItems.Add(slaveAddressDisplay);

                    // 串口参数 - 仅RTU显示
                    string serialParamsDisplay = GetSerialParamsDisplay(device);
                    item.SubItems.Add(serialParamsDisplay);

                    item.SubItems.Add(connectionStatus);
                    item.SubItems.Add(device.Description ?? "");
                    item.Tag = device.Id;

                    // 设置连接状态颜色
                    item.SubItems[6].ForeColor = statusColor; // 状态列是第7列（索引6）

                    // 如果设备未启用，显示为灰色
                    if (!device.IsEnabled)
                    {
                        item.ForeColor = Color.Gray;
                    }

                    listViewDevices.Items.Add(item);
                }

                UpdateStatusBar();
            }
            catch (Exception ex)
            {
                LogMessage($"刷新设备列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取IP地址显示内容
        /// </summary>
        private string GetIPDisplay(DeviceConfig device)
        {
            switch (device.Type)
            {
                case DeviceType.SiemensPLC:
                case DeviceType.ModbusTcp:
                    return device.IpAddress;
                case DeviceType.AlsonCamera:
                    return device.AlsonServerIp ?? "-"; // ALSON设备使用专用字段
                case DeviceType.ModbusRtu:
                case DeviceType.SJ410Roughness:
                    return "-"; // RTU和SJ410不使用IP
                default:
                    return device.IpAddress ?? "-";
            }
        }

        /// <summary>
        /// 获取端口显示内容
        /// </summary>
        private string GetPortDisplay(DeviceConfig device)
        {
            switch (device.Type)
            {
                case DeviceType.SiemensPLC:
                case DeviceType.ModbusTcp:
                    return device.Port.ToString();
                case DeviceType.AlsonCamera:
                    return device.AlsonServerPort.ToString(); // ALSON设备使用专用字段
                case DeviceType.ModbusRtu:
                    return "-"; // RTU不使用网络端口
                default:
                    return device.Port > 0 ? device.Port.ToString() : "-";
            }
        }

        /// <summary>
        /// 获取站号显示内容
        /// </summary>
        private string GetSlaveAddressDisplay(DeviceConfig device)
        {
            switch (device.Type)
            {
                case DeviceType.ModbusTcp:
                case DeviceType.ModbusRtu:
                    return device.SlaveAddress.ToString();
                default:
                    return "-"; // 非Modbus协议不显示站号
            }
        }

        /// <summary>
        /// 获取串口参数显示内容
        /// </summary>
        private string GetSerialParamsDisplay(DeviceConfig device)
        {
            if (device.Type == DeviceType.ModbusRtu)
            {
                return $"{device.SerialPort}({device.BaudRate},{device.DataBits},{device.Parity[0]},{device.StopBits})";
            }
            return "-"; // 非RTU协议不显示串口参数
        }

        /// <summary>
        /// 获取设备类型显示名称
        /// </summary>
        private string GetDeviceTypeDisplayName(DeviceType deviceType)
        {
            switch (deviceType)
            {
                case DeviceType.SiemensPLC:
                    return "西门子PLC";
                case DeviceType.ModbusTcp:
                    return "Modbus TCP";
                case DeviceType.ModbusRtu:
                    return "Modbus RTU";
                case DeviceType.SJ410Roughness:
                    return "SJ410粗糙度";
                case DeviceType.AlsonCamera:  
                    return "ALSON 3D相机";
                default:
                    return "自定义";
            }
        }

        /// <summary>
        /// 更新状态栏
        /// </summary>
        private void UpdateStatusBar()
        {
            try
            {
                var stats = _deviceManager.GetDeviceStatistics();
                toolStripStatusLabelDeviceCount.Text = stats.Total.ToString();
                toolStripStatusLabelConnectedCount.Text = stats.Connected.ToString();
            }
            catch (Exception ex)
            {
                LogMessage($"更新状态栏失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 状态更新定时器
        /// </summary>
        private void StatusUpdateTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                UpdateStatusBar();

                // 更新ListView中的连接状态
                foreach (ListViewItem item in listViewDevices.Items)
                {
                    var deviceId = item.Tag?.ToString();
                    if (!string.IsNullOrEmpty(deviceId))
                    {
                        var device = _deviceManager.GetDevice(deviceId);
                        if (device != null)
                        {
                            var connectionStatus = device.IsConnected ? "已连接" : "未连接";
                            var statusColor = device.IsConnected ? Color.Green : Color.Red;

                            if (item.SubItems[4].Text != connectionStatus)
                            {
                                item.SubItems[4].Text = connectionStatus;
                                item.SubItems[4].ForeColor = statusColor;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 定时器中的异常不要弹框，只记录日志
                LogMessage($"状态更新异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 记录日志消息
        /// </summary>
        private void LogMessage(string message)
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action<string>(LogMessage), message);
                    return;
                }

                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var logEntry = $"[{timestamp}] {message}";

                txtLog.AppendText(logEntry + Environment.NewLine);

                // 限制日志行数，避免内存溢出
                var lines = txtLog.Lines;
                if (lines.Length > 1000)
                {
                    var newLines = new string[500];
                    Array.Copy(lines, lines.Length - 500, newLines, 0, 500);
                    txtLog.Lines = newLines;
                }

                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
            catch
            {
                // 日志记录失败时不要抛出异常
            }
        }

        #endregion
    }
}