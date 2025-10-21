using ALSON;
using DeviceCommunication.Core.Enums;
using DeviceCommunication.Core.Interfaces;
using DeviceCommunication.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeviceCommunication.Core.Protocols
{
    /// <summary>
    /// ALSON 3D相机设备通讯实现
    /// 基于 ALSON SDK 进行通讯
    /// </summary>
    public class AlsonCameraDevice : IDeviceCommunication
    {
        #region 私有字段

        private bool _disposed = false;

        private ALSON.Client _client;
        private ALSON.ClassicDeviceController _deviceController;
        private ALSON.DeviceParameterManager _parameterManager;

        #endregion

        #region 公共属性

        /// <summary>
        /// 设备配置
        /// </summary>
        public DeviceConfig Config { get; private set; }

        /// <summary>
        /// 是否已连接
        /// </summary>
        public bool IsConnected { get; private set; }

        /// <summary>
        /// 连接状态变化事件
        /// </summary>
        public event EventHandler<bool> ConnectionChanged;

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">设备配置</param>
        public AlsonCameraDevice(DeviceConfig config)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
        }

        #endregion

        #region IDeviceCommunication 接口实现

        /// <summary>
        /// 连接设备
        /// </summary>
        public async Task<bool> ConnectAsync()
        {
            try
            {
                if (_disposed)
                    throw new ObjectDisposedException(nameof(AlsonCameraDevice));

                if (IsConnected)
                    return true; // 已经连接，直接返回

                return await Task.Run(() =>
                {
                    // 添加 DLL 搜索路径

                    SetDllDirectory();

                    // 1. 创建客户端对象
                    _client = new ALSON.Client();


                    // 2. 连接到服务器
                    string serverIp = Config.AlsonServerIp ?? "192.168.1.100";
                    int serverPort = Config.AlsonServerPort;
                    _client.connect(serverIp, serverPort);

                    // 3. 设置心跳超时
                    int heartbeatTimeout = Config.AlsonHeartbeatTimeout;
                    _client.setHeartbeatTimeout(heartbeatTimeout);

                    // 4. 创建设备控制器
                    _deviceController = _client.createDeviceController();

                    // 5. 打开设备
                    _deviceController.open();

                    // 6. 创建参数管理器
                    _parameterManager = _client.createDeviceParameterManager();

                    IsConnected = true;
                    ConnectionChanged?.Invoke(this, IsConnected);
                    return true;
                });
            }
            catch (Exception ex)
            {
                // 连接失败时清理资源
                CleanupResources();
                throw new Exception($"ALSON设备连接失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 设置 ALSON SDK DLL 搜索路径
        /// </summary>
        private void SetDllDirectory()
        {
            try
            {
                // 使用配置文件中的路径
                if (!string.IsNullOrEmpty(Config.AlsonSdkPath) &&
                    System.IO.Directory.Exists(Config.AlsonSdkPath))
                {
                    // 添加到 PATH 环境变量
                    string path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
                    string newPath = Config.AlsonSdkPath + ";" + path;
                    Environment.SetEnvironmentVariable("PATH", newPath);
                    return;
                }

                //自动查找 SDK 目录
                string[] possiblePaths = new[]
                {
            // 相对于当前执行目录
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SDK", "ALSON"),
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory),
            
            // 相对于 Core 项目
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..",
                "DeviceCommunication.Core", "SDK", "ALSON"),
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..",
                "DeviceCommunication.Core", "bin", "Debug")
        };

                foreach (var possiblePath in possiblePaths)
                {
                    string fullPath = System.IO.Path.GetFullPath(possiblePath);
                    if (System.IO.Directory.Exists(fullPath))
                    {
                        string path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
                        string newPath = fullPath + ";" + path;
                        Environment.SetEnvironmentVariable("PATH", newPath);
                        break;
                    }
                }
            }
            catch
            {
                // 如果设置失败，继续尝试加载（可能 DLL 已经在系统路径中）
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public async Task<bool> DisconnectAsync()
        {
            try
            {
                if (_disposed)
                    throw new ObjectDisposedException(nameof(AlsonCameraDevice));

                if (!IsConnected)
                    return true; // 已经断开，直接返回

                return await Task.Run(() =>
                {
                    CleanupResources();
                    IsConnected = false;
                    ConnectionChanged?.Invoke(this, IsConnected);
                    return true;
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"ALSON设备断开失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 读取数据
        /// ALSON设备不使用地址读取，建议使用专用方法如 GrabPointCloud
        /// </summary>
        public async Task<T> ReadAsync<T>(string address)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            await Task.CompletedTask;
            throw new NotSupportedException("ALSON设备请使用 GrabPointCloud、GrabTextureImage 等专用方法获取数据");
        }

        /// <summary>
        /// 写入数据
        /// ALSON设备不使用地址写入，建议使用专用方法如 SetExposureMode
        /// </summary>
        public async Task<bool> WriteAsync<T>(string address, T value)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            await Task.CompletedTask;
            throw new NotSupportedException("ALSON设备请使用参数设置的专用方法");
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

                // 测试：检查设备控制器是否打开
                bool testResult = await Task.Run(() =>
                {
                    return _deviceController != null && _deviceController.isOpen();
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

        #endregion

        #region ALSON 专用方法

        /// <summary>
        /// 采集点云数据
        /// </summary>
        /// <returns>点云数据对象</returns>
        public async Task<object> GrabPointCloudAsync()
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                return await Task.Run<object>(() =>
                {
                    if (_deviceController == null)
                        throw new InvalidOperationException("设备控制器未初始化");

                    // 调用 SDK 采集点云
                    ALSON.PointCloud pointCloud = _deviceController.grabPointCloud();

                    return pointCloud;
                });
            }
            catch (ALSON.ClientException ex)
            {
                throw new Exception($"采集点云失败 (错误码: {ex.code()}): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"采集点云失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 采集纹理图像
        /// </summary>
        /// <returns>纹理图像数据</returns>
        public async Task<object> GrabTextureImageAsync()
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                return await Task.Run<object>(() =>
                {
                    if (_deviceController == null)
                        throw new InvalidOperationException("设备控制器未初始化");

                    // 调用 SDK 采集纹理图像
                    ALSON.AlsonMat textureImage = _deviceController.grabTextureImage();

                    return textureImage;
                });
            }
            catch (ALSON.ClientException ex)
            {
                throw new Exception($"采集纹理图像失败 (错误码: {ex.code()}): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"采集纹理图像失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 采集原始图像（左右相机图像）
        /// </summary>
        /// <returns>原始图像列表</returns>
        public async Task<object> GrabSourceImagesAsync()
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                return await Task.Run<object>(() =>
                {
                    if (_deviceController == null)
                        throw new InvalidOperationException("设备控制器未初始化");

                    // 调用 SDK 采集原始图像
                    List<ALSON.AlsonMat> sourceImages = _deviceController.grabSourceImages();

                    return sourceImages;
                });
            }
            catch (ALSON.ClientException ex)
            {
                throw new Exception($"采集原始图像失败 (错误码: {ex.code()}): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"采集原始图像失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 设置曝光模式
        /// </summary>
        /// <param name="mode">曝光模式（AUTO/IMMUTABLE/FLASH/IN_SCAN等）</param>
        /// <returns>设置结果</returns>
        public async Task<bool> SetExposureModeAsync(string mode)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                return await Task.Run(() =>
                {
                    if (_parameterManager == null)
                        throw new InvalidOperationException("参数管理器未初始化");

                    // 调用 SDK 设置曝光模式
                    // 参数路径: "2dParameters.exposureMode"
                    _parameterManager.updateCurrentEnumerationValue("2dParameters.exposureMode", mode);

                    return true;
                });
            }
            catch (ALSON.ClientException ex)
            {
                throw new Exception($"设置曝光模式失败 (错误码: {ex.code()}): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"设置曝光模式失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 设置2D曝光时间
        /// </summary>
        /// <param name="exposureTime">曝光时间（微秒）</param>
        /// <returns>设置结果</returns>
        public async Task<bool> SetExposureTimeAsync(int exposureTime)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                return await Task.Run(() =>
                {
                    if (_parameterManager == null)
                        throw new InvalidOperationException("参数管理器未初始化");

                    // 调用 SDK 设置曝光时间
                    // 参数路径: "2dParameters.exposureTime"
                    _parameterManager.updateCurrentIntegerValue("2dParameters.exposureTime", exposureTime);

                    return true;
                });
            }
            catch (ALSON.ClientException ex)
            {
                throw new Exception($"设置曝光时间失败 (错误码: {ex.code()}): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"设置曝光时间失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 重置参数到默认值
        /// </summary>
        /// <returns>重置结果</returns>
        public async Task<bool> ResetParametersAsync()
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            try
            {
                return await Task.Run(() =>
                {
                    if (_parameterManager == null)
                        throw new InvalidOperationException("参数管理器未初始化");

                    // 调用 SDK 重置所有参数到默认值
                    _parameterManager.resetCurrentValue();

                    return true;
                });
            }
            catch (ALSON.ClientException ex)
            {
                throw new Exception($"重置参数失败 (错误码: {ex.code()}): {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"重置参数失败: {ex.Message}", ex);
            }
        }

        #endregion

        #region 私有辅助方法

        /// <summary>
        /// 清理 SDK 资源
        /// </summary>
        private void CleanupResources()
        {
            try
            {
                // 关闭设备控制器
                if (_deviceController != null && _deviceController.isOpen())
                {
                    _deviceController.close();
                }

                // 断开客户端连接
                if (_client != null)
                {
                    _client.disconnect();
                }

                // 清空引用
                _deviceController = null;
                _parameterManager = null;
                _client = null;
            }
            catch
            {
                // 清理过程中的异常不向外抛出
            }
        }

        #endregion

        #region 资源释放

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (_disposed) return;

            try
            {
                CleanupResources();
                IsConnected = false;
            }
            finally
            {
                _disposed = true;
            }
        }

        #endregion
    }
}