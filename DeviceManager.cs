using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DeviceCommunication.Core.Interfaces;
using DeviceCommunication.Core.Models;
using DeviceCommunication.Core.Enums;
using DeviceCommunication.Core.Protocols;

namespace DeviceCommunication.Core.Services
{
    /// <summary>
    /// 设备管理服务（使用数据库存储）
    /// </summary>
    public class DeviceManager
    {
        private readonly Dictionary<string, IDeviceCommunication> _devices;
        private readonly DeviceCommunicationDbManager _dbManager;

        public DeviceManager()
        {
            _devices = new Dictionary<string, IDeviceCommunication>();
            _dbManager = new DeviceCommunicationDbManager();

            // 初始化数据库
            try
            {
                _dbManager.InitializeDatabase();
                LoadDevicesFromDatabase();
            }
            catch (Exception ex)
            {
                throw new Exception($"初始化设备管理器失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 添加设备配置
        /// </summary>
        /// <param name="config">设备配置</param>
        /// <returns>添加结果</returns>
        public bool AddDevice(DeviceConfig config)
        {
            try
            {
                if (string.IsNullOrEmpty(config.Id))
                    config.Id = Guid.NewGuid().ToString();

                // 检查设备名称是否重复
                if (_dbManager.IsDeviceNameExists(config.Name))
                {
                    throw new Exception($"设备名称 '{config.Name}' 已存在");
                }

                // 保存到数据库
                if (!_dbManager.AddDevice(config))
                {
                    return false;
                }

                // 创建设备实例但不自动连接
                var device = CreateDeviceInstance(config);
                if (device != null)
                {
                    _devices[config.Id] = device;
                    return true;
                }
                else
                {
                    // 如果创建设备实例失败，从数据库中删除记录
                    _dbManager.DeleteDevice(config.Id);
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"添加设备失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 更新设备配置
        /// </summary>
        /// <param name="config">设备配置</param>
        /// <returns>更新结果</returns>
        public bool UpdateDevice(DeviceConfig config)
        {
            try
            {
                // 检查设备名称是否重复（排除当前设备）
                if (_dbManager.IsDeviceNameExists(config.Name, config.Id))
                {
                    throw new Exception($"设备名称 '{config.Name}' 已存在");
                }

                // 先断开旧连接
                if (_devices.ContainsKey(config.Id))
                {
                    _devices[config.Id]?.Dispose();
                    _devices.Remove(config.Id);
                }

                // 更新数据库
                if (!_dbManager.UpdateDevice(config))
                {
                    return false;
                }

                // 重新创建设备实例
                var device = CreateDeviceInstance(config);
                if (device != null)
                {
                    _devices[config.Id] = device;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"更新设备失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 根据配置创建设备实例
        /// </summary>
        /// <param name="config">设备配置</param>
        /// <returns>设备实例</returns>
        private IDeviceCommunication CreateDeviceInstance(DeviceConfig config)
        {
            switch (config.Type)
            {
                case DeviceType.SiemensPLC:
                    return new SiemensPLCDevice(config);
                case DeviceType.ModbusTcp:
                    return new ModbusTcpDevice(config);
                case DeviceType.ModbusRtu:
                    return new ModbusRtuDevice(config);
                case DeviceType.SJ410Roughness:
                    return new SJ410RoughnessDevice(config);
                case DeviceType.AlsonCamera:
                    return new AlsonCameraDevice(config);
                default:
                    return null;
            }
        }

        /// <summary>
        /// 获取所有设备配置
        /// </summary>
        /// <returns>设备配置列表</returns>
        public List<DeviceConfig> GetAllDevices()
        {
            try
            {
                return _dbManager.GetAllDevices();
            }
            catch (Exception ex)
            {
                throw new Exception($"获取设备列表失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 根据类型获取设备配置
        /// </summary>
        /// <param name="deviceType">设备类型</param>
        /// <returns>设备配置列表</returns>
        public List<DeviceConfig> GetDevicesByType(DeviceType deviceType)
        {
            try
            {
                return _dbManager.GetDevicesByType(deviceType);
            }
            catch (Exception ex)
            {
                throw new Exception($"根据类型获取设备失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 根据ID获取设备实例
        /// </summary>
        /// <param name="deviceId">设备ID</param>
        /// <returns>设备实例</returns>
        public IDeviceCommunication GetDevice(string deviceId)
        {
            return _devices.ContainsKey(deviceId) ? _devices[deviceId] : null;
        }

        /// <summary>
        /// 根据名称获取设备实例
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        /// <returns>设备实例</returns>
        public IDeviceCommunication GetDeviceByName(string deviceName)
        {
            var configs = GetAllDevices();
            var config = configs.FirstOrDefault(c => c.Name == deviceName);
            return config != null ? GetDevice(config.Id) : null;
        }

        /// <summary>
        /// 连接设备
        /// </summary>
        /// <param name="deviceId">设备ID</param>
        /// <returns>连接结果</returns>
        public async Task<bool> ConnectDeviceAsync(string deviceId)
        {
            var device = GetDevice(deviceId);
            if (device != null)
            {
                return await device.ConnectAsync();
            }
            return false;
        }

        /// <summary>
        /// 断开设备连接
        /// </summary>
        /// <param name="deviceId">设备ID</param>
        /// <returns>断开结果</returns>
        public async Task<bool> DisconnectDeviceAsync(string deviceId)
        {
            var device = GetDevice(deviceId);
            if (device != null)
            {
                return await device.DisconnectAsync();
            }
            return false;
        }

        /// <summary>
        /// 删除设备
        /// </summary>
        /// <param name="deviceId">设备ID</param>
        /// <returns>删除结果</returns>
        public bool RemoveDevice(string deviceId)
        {
            try
            {
                // 先断开连接并释放资源
                if (_devices.ContainsKey(deviceId))
                {
                    _devices[deviceId]?.Dispose();
                    _devices.Remove(deviceId);
                }

                // 从数据库中删除
                return _dbManager.DeleteDevice(deviceId);
            }
            catch (Exception ex)
            {
                throw new Exception($"删除设备失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取设备统计信息
        /// </summary>
        /// <returns>统计信息</returns>
        public (int Total, int Connected, int Enabled) GetDeviceStatistics()
        {
            var configs = GetAllDevices();
            var total = configs.Count;
            var connected = 0;
            var enabled = configs.Count(c => c.IsEnabled);

            foreach (var config in configs)
            {
                var device = GetDevice(config.Id);
                if (device?.IsConnected == true)
                {
                    connected++;
                }
            }

            return (total, connected, enabled);
        }

        /// <summary>
        /// 测试数据库连接
        /// </summary>
        /// <returns>连接测试结果</returns>
        public bool TestDatabaseConnection()
        {
            try
            {
                return _dbManager.TestConnection();
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 从数据库加载设备配置并创建实例
        /// </summary>
        private void LoadDevicesFromDatabase()
        {
            try
            {
                var configs = _dbManager.GetAllDevices();
                foreach (var config in configs)
                {
                    var device = CreateDeviceInstance(config);
                    if (device != null)
                    {
                        _devices[config.Id] = device;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"从数据库加载设备配置失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 刷新设备列表（重新从数据库加载）
        /// </summary>
        public void RefreshFromDatabase()
        {
            try
            {
                // 清理现有设备实例
                foreach (var device in _devices.Values)
                {
                    device?.Dispose();
                }
                _devices.Clear();

                // 重新从数据库加载
                LoadDevicesFromDatabase();
            }
            catch (Exception ex)
            {
                throw new Exception($"刷新设备列表失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 释放所有资源
        /// </summary>
        public void Dispose()
        {
            foreach (var device in _devices.Values)
            {
                device?.Dispose();
            }
            _devices.Clear();
        }
    }
}