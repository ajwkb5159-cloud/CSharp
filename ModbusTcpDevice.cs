using System;
using System.Threading.Tasks;
using DeviceCommunication.Core.Interfaces;
using DeviceCommunication.Core.Models;
using HslCommunication.ModBus;
using HslCommunication;

namespace DeviceCommunication.Core.Protocols
{
    /// <summary>
    /// Modbus TCP 设备通讯实现
    /// </summary>
    public class ModbusTcpDevice : IDeviceCommunication
    {
        private ModbusTcpNet _modbusClient;
        private bool _disposed = false;

        public DeviceConfig Config { get; private set; }
        public bool IsConnected { get; private set; }

        public event EventHandler<bool> ConnectionChanged;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">设备配置</param>
        public ModbusTcpDevice(DeviceConfig config)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            InitializeClient();
        }

        /// <summary>
        /// 初始化Modbus客户端
        /// </summary>
        private void InitializeClient()
        {
            _modbusClient = new ModbusTcpNet(Config.IpAddress, Config.Port, Config.SlaveAddress)
            {
                ConnectTimeOut = Config.TimeOut,
                ReceiveTimeOut = Config.TimeOut
            };
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                if (_disposed)
                    throw new ObjectDisposedException(nameof(ModbusTcpDevice));

                var result = await Task.Run(() => _modbusClient.ConnectServer());
                IsConnected = result.IsSuccess;

                if (IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine($"Modbus TCP 连接成功: {Config.IpAddress}:{Config.Port}, 从站:{Config.SlaveAddress}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Modbus TCP 连接失败: {result.Message}");
                }

                ConnectionChanged?.Invoke(this, IsConnected);
                return IsConnected;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                System.Diagnostics.Debug.WriteLine($"Modbus TCP 连接异常: {ex.Message}");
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
                await Task.Run(() => _modbusClient?.ConnectClose());
                IsConnected = false;
                ConnectionChanged?.Invoke(this, IsConnected);
                System.Diagnostics.Debug.WriteLine($"Modbus TCP 已断开连接: {Config.IpAddress}:{Config.Port}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Modbus TCP 断开连接失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 读取数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="address">地址 (例如: "100", "40001", "3x100")</param>
        /// <returns>读取的数据</returns>
        public async Task<T> ReadAsync<T>(string address)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                var type = typeof(T);

                // 根据不同的数据类型调用不同的读取方法
                if (type == typeof(bool))
                {
                    var result = await Task.Run(() => _modbusClient.ReadCoil(address));
                    if (!result.IsSuccess)
                        throw new Exception($"读取线圈失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(bool[]))
                {
                    // 解析地址和数量，格式如: "100[10]" 表示从地址100开始读取10个线圈
                    var (addr, length) = ParseAddressWithLength(address, 1);
                    var result = await Task.Run(() => _modbusClient.ReadCoil(addr, (ushort)length));
                    if (!result.IsSuccess)
                        throw new Exception($"读取线圈数组失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(short))
                {
                    var result = await Task.Run(() => _modbusClient.ReadInt16(address));
                    if (!result.IsSuccess)
                        throw new Exception($"读取Int16失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(short[]))
                {
                    var (addr, length) = ParseAddressWithLength(address, 1);
                    var result = await Task.Run(() => _modbusClient.ReadInt16(addr, (ushort)length));
                    if (!result.IsSuccess)
                        throw new Exception($"读取Int16数组失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(ushort))
                {
                    var result = await Task.Run(() => _modbusClient.ReadUInt16(address));
                    if (!result.IsSuccess)
                        throw new Exception($"读取UInt16失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(ushort[]))
                {
                    var (addr, length) = ParseAddressWithLength(address, 1);
                    var result = await Task.Run(() => _modbusClient.ReadUInt16(addr, (ushort)length));
                    if (!result.IsSuccess)
                        throw new Exception($"读取UInt16数组失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(int))
                {
                    var result = await Task.Run(() => _modbusClient.ReadInt32(address));
                    if (!result.IsSuccess)
                        throw new Exception($"读取Int32失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(int[]))
                {
                    var (addr, length) = ParseAddressWithLength(address, 1);
                    var result = await Task.Run(() => _modbusClient.ReadInt32(addr, (ushort)length));
                    if (!result.IsSuccess)
                        throw new Exception($"读取Int32数组失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(float))
                {
                    var result = await Task.Run(() => _modbusClient.ReadFloat(address));
                    if (!result.IsSuccess)
                        throw new Exception($"读取Float失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(float[]))
                {
                    var (addr, length) = ParseAddressWithLength(address, 1);
                    var result = await Task.Run(() => _modbusClient.ReadFloat(addr, (ushort)length));
                    if (!result.IsSuccess)
                        throw new Exception($"读取Float数组失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else if (type == typeof(string))
                {
                    var (addr, length) = ParseAddressWithLength(address, 10); // 默认读取10个字符
                    var result = await Task.Run(() => _modbusClient.ReadString(addr, (ushort)length));
                    if (!result.IsSuccess)
                        throw new Exception($"读取字符串失败: {result.Message}");
                    return (T)(object)result.Content;
                }
                else
                {
                    throw new NotSupportedException($"不支持的数据类型: {type.Name}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Modbus TCP 读取失败 [{address}]: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 写入数据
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
                var type = typeof(T);

                if (type == typeof(bool))
                {
                    var result = await Task.Run(() => _modbusClient.WriteCoil(address, (bool)(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入线圈失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(bool[]))
                {
                    var result = await Task.Run(() => _modbusClient.WriteCoil(address, (bool[])(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入线圈数组失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(short))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (short)(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入Int16失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(short[]))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (short[])(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入Int16数组失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(ushort))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (ushort)(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入UInt16失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(ushort[]))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (ushort[])(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入UInt16数组失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(int))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (int)(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入Int32失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(int[]))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (int[])(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入Int32数组失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(float))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (float)(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入Float失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(float[]))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, (float[])(object)value));
                    if (!result.IsSuccess)
                        throw new Exception($"写入Float数组失败: {result.Message}");
                    return true;
                }
                else if (type == typeof(string))
                {
                    var result = await Task.Run(() => _modbusClient.Write(address, value.ToString()));
                    if (!result.IsSuccess)
                        throw new Exception($"写入字符串失败: {result.Message}");
                    return true;
                }
                else
                {
                    throw new NotSupportedException($"不支持的数据类型: {type.Name}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Modbus TCP 写入失败 [{address}]: {ex.Message}", ex);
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

                // 尝试读取一个寄存器来测试通讯
                try
                {
                    // 尝试读取40001寄存器（保持寄存器起始地址）
                    var testResult = await Task.Run(() => _modbusClient.ReadUInt16("40001"));
                    var success = testResult.IsSuccess;

                    System.Diagnostics.Debug.WriteLine($"Modbus TCP 测试连接结果: {(success ? "成功" : "失败")} - {testResult.Message}");

                    // 如果原本未连接，测试完后断开
                    if (!wasConnected && IsConnected)
                    {
                        await DisconnectAsync();
                    }

                    return success;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Modbus TCP 测试连接异常: {ex.Message}");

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
                System.Diagnostics.Debug.WriteLine($"Modbus TCP 测试连接失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 解析带长度的地址 (例如: "100[10]" 或 "100")
        /// </summary>
        private (string address, int length) ParseAddressWithLength(string address, int defaultLength)
        {
            if (string.IsNullOrEmpty(address))
                return (address, defaultLength);

            var bracketStart = address.IndexOf('[');
            var bracketEnd = address.IndexOf(']');

            if (bracketStart > 0 && bracketEnd > bracketStart)
            {
                var addr = address.Substring(0, bracketStart);
                var lengthStr = address.Substring(bracketStart + 1, bracketEnd - bracketStart - 1);

                if (int.TryParse(lengthStr, out int length))
                {
                    return (addr, length);
                }
            }

            return (address, defaultLength);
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
                    if (IsConnected)
                    {
                        _modbusClient?.ConnectClose();
                    }
                    _modbusClient?.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ModbusTcpDevice 释放资源时出错: {ex.Message}");
                }

                IsConnected = false;
                _disposed = true;
            }
        }
    }
}