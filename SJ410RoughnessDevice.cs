using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DeviceCommunication.Core.Interfaces;
using DeviceCommunication.Core.Models;
using DeviceCommunication.Core.Enums;

namespace DeviceCommunication.Core.Protocols
{
    /// <summary>
    /// SJ410粗糙度测量设备通讯实现
    /// 基于SJDLL.DLL进行通讯
    /// </summary>
    public class SJ410RoughnessDevice : IDeviceCommunication
    {
        private bool _disposed = false;
        private int _deviceId;
        private int _machineType;
        private int _bCurveMode;

        public DeviceConfig Config { get; private set; }
        public bool IsConnected { get; private set; }

        public event EventHandler<bool> ConnectionChanged;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">设备配置</param>
        public SJ410RoughnessDevice(DeviceConfig config)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            _deviceId = Config.SJ410DeviceId;
            _machineType = Config.SJ410MachineType;
            _bCurveMode = Config.SJ410BCurveMode;
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                if (_disposed)
                    throw new ObjectDisposedException(nameof(SJ410RoughnessDevice));

                // 检查DLL文件是否存在
                if (!CheckDllExists())
                {
                    throw new FileNotFoundException("找不到SJDLL.DLL文件，请确保DLL文件在程序目录或系统目录中");
                }

                // 在后台线程执行连接操作
                bool result = await Task.Run(() =>
                {
                    // 调用SJOpen打开设备
                    int rtn = SJ410DllImport.SJOpen(_machineType, _deviceId);
                    if (rtn != 0)
                    {
                        throw new Exception($"SJ410设备打开失败，错误码: {rtn}");
                    }

                    // 设置B曲线模式
                    rtn = SJ410DllImport.SJSetBCurve(_deviceId, _bCurveMode);
                    if (rtn != 0)
                    {
                        throw new Exception($"设置B曲线失败，错误码: {rtn}");
                    }

                    // 检查设备状态
                    int[] ans1 = new int[2];
                    double[] ans2 = new double[2];
                    rtn = SJ410DllImport.SJGetStatus(_deviceId, (int)STATUS_NO.STATUS_MAIN, ref ans1[0], ref ans2[0]);
                    if (rtn != 0)
                    {
                        throw new Exception($"获取设备状态失败，错误码: {rtn}");
                    }

                    // 检查设备是否在原点位置
                    if ((ans1[0] & SJ410DllImport.STATUS_ORIGIN_LIMIT) != SJ410DllImport.STATUS_ORIGIN_LIMIT)
                    {
                        throw new Exception($"设备状态异常，状态码: {ans1[0]}，请检查设备是否在原点位置");
                    }

                    return true;
                });

                IsConnected = result;

                if (IsConnected)
                {
                    ConnectionChanged?.Invoke(this, true);
                }

                return result;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                ConnectionChanged?.Invoke(this, false);
                throw new Exception($"SJ410设备连接失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 断开设备连接
        /// </summary>
        public async Task<bool> DisconnectAsync()
        {
            try
            {
                if (!IsConnected)
                    return true;

                bool result = await Task.Run(() =>
                {
                    int rtn = SJ410DllImport.SJClose(_deviceId);
                    return rtn == 0;
                });

                IsConnected = false;
                ConnectionChanged?.Invoke(this, false);

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"SJ410设备断开失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 读取数据（SJ410设备使用专用方法获取测量结果）
        /// </summary>
        public async Task<T> ReadAsync<T>(string address)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            // SJ410设备不使用地址读取，建议使用GetMeasurementResult方法
            throw new NotSupportedException("SJ410设备请使用GetMeasurementResult等专用方法获取数据");
        }

        /// <summary>
        /// 写入数据（SJ410设备使用专用方法设置参数）
        /// </summary>
        public async Task<bool> WriteAsync<T>(string address, T value)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            // SJ410设备不使用地址写入，建议使用SetMeasureCondition等专用方法
            throw new NotSupportedException("SJ410设备请使用SetMeasureCondition等专用方法设置参数");
        }

        /// <summary>
        /// 测试连接
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var wasConnected = IsConnected;

                if (!IsConnected)
                {
                    var connectResult = await ConnectAsync();
                    if (!connectResult)
                        return false;
                }

                // 测试获取设备状态
                bool testResult = await Task.Run(() =>
                {
                    int[] ans1 = new int[2];
                    double[] ans2 = new double[2];
                    int rtn = SJ410DllImport.SJGetStatus(_deviceId, (int)STATUS_NO.STATUS_MAIN, ref ans1[0], ref ans2[0]);
                    return rtn == 0;
                });

                // 如果原来未连接，测试后断开
                if (!wasConnected && testResult)
                {
                    await DisconnectAsync();
                }

                return testResult;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 检查SJDLL.DLL是否存在
        /// </summary>
        private bool CheckDllExists()
        {
            try
            {
                // 检查自定义路径
                if (!string.IsNullOrEmpty(Config.SJ410DllPath) && File.Exists(Config.SJ410DllPath))
                {
                    return true;
                }

                // 检查程序目录
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(appPath, "SJDLL.DLL");
                if (File.Exists(dllPath))
                {
                    return true;
                }

                // 检查系统目录
                string systemPath = Environment.SystemDirectory;
                string systemDllPath = Path.Combine(systemPath, "SJDLL.DLL");
                if (File.Exists(systemDllPath))
                {
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                if (IsConnected)
                {
                    DisconnectAsync().Wait();
                }
                _disposed = true;
            }
        }
    }
}