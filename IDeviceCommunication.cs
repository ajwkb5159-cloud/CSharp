using DeviceCommunication.Core.Models;
using System;
using System.Threading.Tasks;

namespace DeviceCommunication.Core.Interfaces
{
    /// <summary>
    /// 设备通讯统一接口
    /// </summary>
    public interface IDeviceCommunication
    {
        /// <summary>
        /// 设备配置信息
        /// </summary>
        DeviceConfig Config { get; }

        /// <summary>
        /// 是否已连接
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 连接状态变化事件
        /// </summary>
        event EventHandler<bool> ConnectionChanged;

        /// <summary>
        /// 连接设备
        /// </summary>
        /// <returns>连接结果</returns>
        Task<bool> ConnectAsync();

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <returns>断开结果</returns>
        Task<bool> DisconnectAsync();

        /// <summary>
        /// 读取数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <returns>读取的数据</returns>
        Task<T> ReadAsync<T>(string address);

        /// <summary>
        /// 写入数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>写入结果</returns>
        Task<bool> WriteAsync<T>(string address, T value);

        /// <summary>
        /// 测试连接
        /// </summary>
        /// <returns>测试结果</returns>
        Task<bool> TestConnectionAsync();

        /// <summary>
        /// 释放资源
        /// </summary>
        void Dispose();
    }
}