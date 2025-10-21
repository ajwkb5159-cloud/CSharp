using DeviceCommunication.Core.Enums;
using System;

namespace DeviceCommunication.Core.Models
{
    /// <summary>
    /// 设备配置信息
    /// </summary>
    public class DeviceConfig
    {
        /// <summary>
        /// 设备唯一标识
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public DeviceType Type { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// 端口号
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// 连接超时时间(毫秒)
        /// </summary>
        public int TimeOut { get; set; } = 5000;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 扩展参数(JSON格式存储特殊配置)
        /// </summary>
        public string ExtendedParams { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 从站地址/站号 (Modbus协议用，1-247)
        /// </summary>
        public byte SlaveAddress { get; set; } = 1;

        /// <summary>
        /// 串口名称 (Modbus RTU用，如COM1)
        /// </summary>
        public string SerialPort { get; set; } = "COM1";

        /// <summary>
        /// 波特率 (Modbus RTU用)
        /// </summary>
        public int BaudRate { get; set; } = 9600;

        /// <summary>
        /// 数据位 (Modbus RTU用，5-8)
        /// </summary>
        public byte DataBits { get; set; } = 8;

        /// <summary>
        /// 停止位 (Modbus RTU用，1-2)
        /// </summary>
        public byte StopBits { get; set; } = 1;

        /// <summary>
        /// 奇偶校验 (Modbus RTU用，None/Odd/Even)
        /// </summary>
        public string Parity { get; set; } = "None";

        /// <summary>
        /// SJ410设备ID (SJDLL.DLL通讯用，默认为1)
        /// </summary>
        public int SJ410DeviceId { get; set; } = 0;

        /// <summary>
        /// SJ410机器类型 (默认为SJ_410)
        /// </summary>
        public int SJ410MachineType { get; set; } = 2; //SJ_410 在枚举中的值是 2

        /// <summary>
        /// SJ410 B曲线模式 (默认为ACCESS_CODE_A = 0)
        /// </summary>
        public int SJ410BCurveMode { get; set; } = 0;

        /// <summary>
        /// SJDLL.DLL文件路径 (可选，为空则从程序目录或系统目录查找)
        /// </summary>
        public string SJ410DllPath { get; set; }

        #region ALSON相机配置

        /// <summary>
        /// ALSON服务端IP地址（默认192.168.1.100）
        /// </summary>
        public string AlsonServerIp { get; set; } = "192.168.1.100";

        /// <summary>
        /// ALSON服务端端口号（默认5577）
        /// </summary>
        public int AlsonServerPort { get; set; } = 5577;

        /// <summary>
        /// ALSON心跳超时时间（毫秒，默认3000ms）
        /// </summary>
        public int AlsonHeartbeatTimeout { get; set; } = 3000;

        /// <summary>
        /// ALSON日志配置文件路径（可选，为空则不启用日志）
        /// </summary>
        public string AlsonLogConfigPath { get; set; }

        /// <summary>
        /// ALSON SDK DLL文件路径（可选，为空则从程序目录或系统目录查找）
        /// </summary>
        public string AlsonSdkPath { get; set; }

        #endregion
    }
}