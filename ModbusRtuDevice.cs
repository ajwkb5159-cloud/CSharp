using System;
using System.IO.Ports;
using System.Threading.Tasks;
using DeviceCommunication.Core.Interfaces;
using DeviceCommunication.Core.Models;

namespace DeviceCommunication.Core.Protocols
{
    /// <summary>
    /// Modbus RTU 设备通讯实现（使用标准串口通讯）
    /// </summary>
    public class ModbusRtuDevice : IDeviceCommunication
    {
        private SerialPort _serialPort;
        private bool _disposed = false;

        public DeviceConfig Config { get; private set; }
        public bool IsConnected { get; private set; }

        public event EventHandler<bool> ConnectionChanged;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">设备配置</param>
        public ModbusRtuDevice(DeviceConfig config)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            InitializeSerialPort();
        }

        /// <summary>
        /// 初始化串口
        /// </summary>
        private void InitializeSerialPort()
        {
            _serialPort = new SerialPort()
            {
                PortName = Config.SerialPort,
                BaudRate = Config.BaudRate,
                DataBits = Config.DataBits,
                StopBits = ParseStopBits(Config.StopBits),
                Parity = ParseParity(Config.Parity),
                ReadTimeout = Config.TimeOut,
                WriteTimeout = Config.TimeOut
            };
        }

        /// <summary>
        /// 解析停止位设置
        /// </summary>
        private StopBits ParseStopBits(byte stopBits)
        {
            switch (stopBits)
            {
                case 1:
                    return StopBits.One;
                case 2:
                    return StopBits.Two;
                default:
                    return StopBits.One;
            }
        }

        /// <summary>
        /// 解析奇偶校验设置
        /// </summary>
        private Parity ParseParity(string parity)
        {
            switch (parity?.ToUpper())
            {
                case "ODD":
                    return Parity.Odd;
                case "EVEN":
                    return Parity.Even;
                case "NONE":
                default:
                    return Parity.None;
            }
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                if (_disposed)
                    throw new ObjectDisposedException(nameof(ModbusRtuDevice));

                await Task.Run(() =>
                {
                    if (!_serialPort.IsOpen)
                    {
                        _serialPort.Open();
                    }
                });

                IsConnected = _serialPort.IsOpen;

                if (IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine($"Modbus RTU 连接成功: {Config.SerialPort}({Config.BaudRate},{Config.DataBits},{Config.Parity},{Config.StopBits}), 从站:{Config.SlaveAddress}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Modbus RTU 连接失败: 串口无法打开");
                }

                ConnectionChanged?.Invoke(this, IsConnected);
                return IsConnected;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                System.Diagnostics.Debug.WriteLine($"Modbus RTU 连接异常: {ex.Message}");
                ConnectionChanged?.Invoke(this, IsConnected);
                return false;
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public async Task<bool> DisconnectAsync()
        {
            try
            {
                await Task.Run(() =>
                {
                    if (_serialPort?.IsOpen == true)
                    {
                        _serialPort.Close();
                    }
                });

                IsConnected = false;
                ConnectionChanged?.Invoke(this, IsConnected);
                System.Diagnostics.Debug.WriteLine($"Modbus RTU 已断开连接: {Config.SerialPort}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Modbus RTU 断开连接失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 读取数据 - 基础实现，实际项目中需要根据具体Modbus协议实现
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <returns>读取的数据</returns>
        public async Task<T> ReadAsync<T>(string address)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                // TODO: 这里需要实现具体的Modbus RTU协议
                // 包括：构建Modbus请求帧、发送数据、接收响应、解析数据、CRC校验等

                await Task.Delay(50); // 模拟读取时间

                System.Diagnostics.Debug.WriteLine($"Modbus RTU 读取地址 {address} (模拟)");

                // 暂时返回默认值，实际实现需要根据Modbus协议解析响应数据
                return default(T);
            }
            catch (Exception ex)
            {
                throw new Exception($"Modbus RTU 读取失败 [{address}]: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 写入数据 - 基础实现，实际项目中需要根据具体Modbus协议实现
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>写入结果</returns>
        public async Task<bool> WriteAsync<T>(string address, T value)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                // TODO: 这里需要实现具体的Modbus RTU协议
                // 包括：构建Modbus写入帧、发送数据、接收响应、验证响应等

                await Task.Delay(50); // 模拟写入时间

                System.Diagnostics.Debug.WriteLine($"Modbus RTU 写入地址 {address} 值 {value} (模拟)");

                // 暂时返回成功，实际实现需要根据设备响应判断
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Modbus RTU 写入失败 [{address}]: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 测试连接
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var wasConnected = IsConnected;

                // 如果未连接，先尝试连接
                if (!IsConnected)
                {
                    var connectResult = await ConnectAsync();
                    if (!connectResult)
                        return false;
                }

                // 测试串口是否可用
                try
                {
                    // 简单的串口测试 - 尝试读取缓冲区
                    await Task.Run(() =>
                    {
                        if (_serialPort.IsOpen)
                        {
                            // 清空缓冲区
                            _serialPort.DiscardInBuffer();
                            _serialPort.DiscardOutBuffer();
                        }
                    });

                    System.Diagnostics.Debug.WriteLine("Modbus RTU 测试连接成功");

                    // 如果原本未连接，测试完后断开
                    if (!wasConnected && IsConnected)
                    {
                        await DisconnectAsync();
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Modbus RTU 测试连接异常: {ex.Message}");

                    // 如果原本未连接，测试完后断开
                    if (!wasConnected && IsConnected)
                    {
                        await DisconnectAsync();
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Modbus RTU 测试连接失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 发送Modbus RTU命令 - 辅助方法
        /// </summary>
        private async Task<byte[]> SendModbusCommand(byte[] command)
        {
            if (!_serialPort.IsOpen)
                throw new InvalidOperationException("串口未打开");

            try
            {
                // 清空缓冲区
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();

                // 发送命令
                await Task.Run(() => _serialPort.Write(command, 0, command.Length));

                // 等待响应
                await Task.Delay(100); // 给设备时间响应

                // 读取响应
                byte[] response = new byte[256]; // 假设最大响应长度
                int bytesRead = await Task.Run(() => _serialPort.Read(response, 0, response.Length));

                // 返回实际读取的数据
                byte[] actualResponse = new byte[bytesRead];
                Array.Copy(response, actualResponse, bytesRead);

                return actualResponse;
            }
            catch (Exception ex)
            {
                throw new Exception($"发送Modbus命令失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 计算CRC16校验码
        /// </summary>
        private ushort CalculateCRC16(byte[] data)
        {
            ushort crc = 0xFFFF;
            for (int pos = 0; pos < data.Length; pos++)
            {
                crc ^= (ushort)data[pos];
                for (int i = 8; i != 0; i--)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                        crc >>= 1;
                }
            }
            return crc;
        }

        /// <summary>
        /// 验证CRC16校验码
        /// </summary>
        private bool VerifyCRC16(byte[] data)
        {
            if (data.Length < 3)
                return false;

            // 分离数据和CRC
            byte[] dataWithoutCRC = new byte[data.Length - 2];
            Array.Copy(data, dataWithoutCRC, data.Length - 2);

            // 计算CRC
            ushort calculatedCRC = CalculateCRC16(dataWithoutCRC);

            // 从响应中提取CRC（低字节在前）
            ushort receivedCRC = (ushort)(data[data.Length - 2] | (data[data.Length - 1] << 8));

            return calculatedCRC == receivedCRC;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                try
                {
                    if (_serialPort?.IsOpen == true)
                    {
                        _serialPort.Close();
                    }
                    _serialPort?.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ModbusRtuDevice 释放资源时出错: {ex.Message}");
                }

                IsConnected = false;
                _disposed = true;
            }
        }
    }
}