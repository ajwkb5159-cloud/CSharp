using System;
using System.Threading.Tasks;
using DeviceCommunication.Core.Interfaces;
using DeviceCommunication.Core.Models;
using HslCommunication.Profinet.Siemens;
using HslCommunication;

namespace DeviceCommunication.Core.Protocols
{
    /// <summary>
    /// 西门子PLC设备通讯实现
    /// </summary>
    public class SiemensPLCDevice : IDeviceCommunication
    {
        private SiemensS7Net _siemensClient;
        private bool _disposed = false;

        public DeviceConfig Config { get; private set; }
        public bool IsConnected { get; private set; }

        public event EventHandler<bool> ConnectionChanged;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">设备配置</param>
        public SiemensPLCDevice(DeviceConfig config)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            InitializeClient();
        }

        /// <summary>
        /// 初始化客户端
        /// </summary>
        private void InitializeClient()
        {
            _siemensClient = new SiemensS7Net(SiemensPLCS.S1500, Config.IpAddress)
            {
                ConnectTimeOut = Config.TimeOut
            };
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                var result = await Task.Run(() => _siemensClient.ConnectServer());
                IsConnected = result.IsSuccess;
                ConnectionChanged?.Invoke(this, IsConnected);
                return IsConnected;
            }
            catch (Exception)
            {
                IsConnected = false;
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
                await Task.Run(() => _siemensClient.ConnectClose());
                IsConnected = false;
                ConnectionChanged?.Invoke(this, IsConnected);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 读取数据
        /// </summary>
        public async Task<T> ReadAsync<T>(string address)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                if (typeof(T) == typeof(bool))
                {
                    var result = await Task.Run(() => _siemensClient.ReadBool(address));
                    return result.IsSuccess ? (T)(object)result.Content : default(T);
                }
                else if (typeof(T) == typeof(short))
                {
                    var result = await Task.Run(() => _siemensClient.ReadInt16(address));
                    return result.IsSuccess ? (T)(object)result.Content : default(T);
                }
                else if (typeof(T) == typeof(int))
                {
                    var result = await Task.Run(() => _siemensClient.ReadInt32(address));
                    return result.IsSuccess ? (T)(object)result.Content : default(T);
                }
                else if (typeof(T) == typeof(string))
                {
                    var result = await Task.Run(() => _siemensClient.ReadString(address));
                    return result.IsSuccess ? (T)(object)result.Content : default(T);
                }
                else
                {
                    throw new NotSupportedException($"不支持的数据类型: {typeof(T)}");
                }
            }
            catch (Exception)
            {
                return default(T);
            }
        }

        /// <summary>
        /// 写入数据
        /// </summary>
        public async Task<bool> WriteAsync<T>(string address, T value)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                OperateResult result;

                if (typeof(T) == typeof(bool))
                {
                    result = await Task.Run(() => _siemensClient.Write(address, (bool)(object)value));
                }
                else if (typeof(T) == typeof(short))
                {
                    result = await Task.Run(() => _siemensClient.Write(address, (short)(object)value));
                }
                else if (typeof(T) == typeof(int))
                {
                    result = await Task.Run(() => _siemensClient.Write(address, (int)(object)value));
                }
                else if (typeof(T) == typeof(string))
                {
                    result = await Task.Run(() => _siemensClient.Write(address, (string)(object)value));
                }
                else
                {
                    throw new NotSupportedException($"不支持的数据类型: {typeof(T)}");
                }

                return result.IsSuccess;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 测试连接
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            if (IsConnected)
            {
                try
                {
                    // 简单读取测试
                    await ReadAsync<bool>("M0.0");
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                _siemensClient?.ConnectClose();
                _siemensClient?.Dispose();
                _disposed = true;
            }
        }
    }
}