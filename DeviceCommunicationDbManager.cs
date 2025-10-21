using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using DeviceCommunication.Core.Models;
using DeviceCommunication.Core.Enums;

namespace DeviceCommunication.Core.Services
{
    /// <summary>
    /// 设备通讯数据库管理类
    /// </summary>
    public class DeviceCommunicationDbManager
    {
        private readonly string _connectionString;

        /// <summary>
        /// 构造函数
        /// </summary>
        public DeviceCommunicationDbManager()
        {
            // 使用指定的连接字符串
            _connectionString = "Data source=localhost; userID=sjcon; password=123456; Database=ea211_new; Allow User Variables=True;";
        }

        /// <summary>
        /// 初始化数据库表结构
        /// </summary>
        public bool InitializeDatabase()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    // 创建设备配置表
                    var createTableSql = @"
                        CREATE TABLE IF NOT EXISTS `device_configs` (
                          `Id` varchar(50) NOT NULL COMMENT '设备唯一标识',
                          `Name` varchar(100) NOT NULL COMMENT '设备名称',
                          `Type` int NOT NULL COMMENT '设备类型(0-西门子PLC,1-ModbusTcp,2-ModbusRtu,3-自定义)',
                          `IpAddress` varchar(50) NOT NULL COMMENT 'IP地址',
                          `Port` int NOT NULL DEFAULT '102' COMMENT '端口号',
                          `SlaveAddress` tinyint(3) UNSIGNED DEFAULT 1 COMMENT '从站地址/站号',
                          `SerialPort` varchar(10) DEFAULT 'COM1' COMMENT '串口名称',
                          `BaudRate` int DEFAULT 9600 COMMENT '波特率',
                          `DataBits` tinyint(1) DEFAULT 8 COMMENT '数据位',
                          `StopBits` tinyint(1) DEFAULT 1 COMMENT '停止位',
                          `Parity` varchar(10) DEFAULT 'None' COMMENT '奇偶校验',
                          `SJ410DeviceId` int DEFAULT 1 COMMENT 'SJ410设备ID',
                          `SJ410MachineType` int DEFAULT 3 COMMENT 'SJ410机器类型',
                          `SJ410BCurveMode` int DEFAULT 0 COMMENT 'SJ410 B曲线模式',
                          `SJ410DllPath` varchar(500) DEFAULT NULL COMMENT 'SJDLL.DLL文件路径',
                        `AlsonServerIp` varchar(50) DEFAULT '192.168.1.100' COMMENT 'ALSON服务端IP地址',
                          `AlsonServerPort` int DEFAULT 5577 COMMENT 'ALSON服务端端口号',
                          `AlsonHeartbeatTimeout` int DEFAULT 3000 COMMENT 'ALSON心跳超时时间(毫秒)',
                          `AlsonLogConfigPath` varchar(500) DEFAULT NULL COMMENT 'ALSON日志配置文件路径',
                          `AlsonSdkPath` varchar(500) DEFAULT NULL COMMENT 'ALSON SDK DLL文件路径',
                          `TimeOut` int NOT NULL DEFAULT '5000' COMMENT '超时时间(毫秒)',
                          `IsEnabled` tinyint(1) NOT NULL DEFAULT '1' COMMENT '是否启用',
                          `ExtendedParams` text COMMENT '扩展参数(JSON格式)',
                          `Description` varchar(500) DEFAULT NULL COMMENT '备注说明',
                          `CreateTime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间',
                          `UpdateTime` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间',
                          PRIMARY KEY (`Id`),
                          UNIQUE KEY `uk_name` (`Name`)
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='设备配置表';";

                    using (var command = new MySqlCommand(createTableSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // 检查是否需要插入默认数据
                    if (GetDeviceCount() == 0)
                    {
                        InsertDefaultConfigs();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"初始化数据库失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 添加设备配置
        /// </summary>
        public bool AddDevice(DeviceConfig config)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = @"
                        INSERT INTO device_configs 
                        (Id, Name, Type, IpAddress, Port, SlaveAddress, SerialPort, BaudRate, DataBits, StopBits, Parity, 
                         SJ410DeviceId, SJ410MachineType, SJ410BCurveMode, SJ410DllPath,
                         AlsonServerIp, AlsonServerPort, AlsonHeartbeatTimeout, AlsonLogConfigPath, AlsonSdkPath,
                         TimeOut, IsEnabled, ExtendedParams, Description, CreateTime)
                        VALUES (@Id, @Name, @Type, @IpAddress, @Port, @SlaveAddress, @SerialPort, @BaudRate, @DataBits, @StopBits, @Parity,
                                @SJ410DeviceId, @SJ410MachineType, @SJ410BCurveMode, @SJ410DllPath,
                                @AlsonServerIp, @AlsonServerPort, @AlsonHeartbeatTimeout, @AlsonLogConfigPath, @AlsonSdkPath,
                                @TimeOut, @IsEnabled, @ExtendedParams, @Description, @CreateTime)";

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", config.Id);
                        command.Parameters.AddWithValue("@Name", config.Name);
                        command.Parameters.AddWithValue("@Type", (int)config.Type);
                        command.Parameters.AddWithValue("@IpAddress", config.IpAddress ?? "");
                        command.Parameters.AddWithValue("@Port", config.Port);
                        command.Parameters.AddWithValue("@SlaveAddress", config.SlaveAddress);
                        command.Parameters.AddWithValue("@SerialPort", config.SerialPort ?? "COM1");
                        command.Parameters.AddWithValue("@BaudRate", config.BaudRate);
                        command.Parameters.AddWithValue("@DataBits", config.DataBits);
                        command.Parameters.AddWithValue("@StopBits", config.StopBits);
                        command.Parameters.AddWithValue("@Parity", config.Parity ?? "None");
                        command.Parameters.AddWithValue("@SJ410DeviceId", config.SJ410DeviceId);
                        command.Parameters.AddWithValue("@SJ410MachineType", config.SJ410MachineType);
                        command.Parameters.AddWithValue("@SJ410BCurveMode", config.SJ410BCurveMode);
                        command.Parameters.AddWithValue("@SJ410DllPath", config.SJ410DllPath ?? "");
                        command.Parameters.AddWithValue("@AlsonServerIp", config.AlsonServerIp ?? "192.168.1.100");
                        command.Parameters.AddWithValue("@AlsonServerPort", config.AlsonServerPort);
                        command.Parameters.AddWithValue("@AlsonHeartbeatTimeout", config.AlsonHeartbeatTimeout);
                        command.Parameters.AddWithValue("@AlsonLogConfigPath", config.AlsonLogConfigPath ?? "");
                        command.Parameters.AddWithValue("@AlsonSdkPath", config.AlsonSdkPath ?? "");
                        command.Parameters.AddWithValue("@TimeOut", config.TimeOut);
                        command.Parameters.AddWithValue("@IsEnabled", config.IsEnabled);
                        command.Parameters.AddWithValue("@ExtendedParams", config.ExtendedParams ?? "");
                        command.Parameters.AddWithValue("@Description", config.Description ?? "");
                        command.Parameters.AddWithValue("@CreateTime", config.CreateTime);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"添加设备配置失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 更新设备配置
        /// </summary>
        public bool UpdateDevice(DeviceConfig config)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = @"
                        UPDATE device_configs SET 
                        Name = @Name, 
                        Type = @Type, 
                        IpAddress = @IpAddress, 
                        Port = @Port, 
                        SlaveAddress = @SlaveAddress,
                        SerialPort = @SerialPort,
                        BaudRate = @BaudRate,
                        DataBits = @DataBits,
                        StopBits = @StopBits,
                        Parity = @Parity,
                        SJ410DeviceId = @SJ410DeviceId,
                        SJ410MachineType = @SJ410MachineType,
                        SJ410BCurveMode = @SJ410BCurveMode,
                        SJ410DllPath = @SJ410DllPath,
                    AlsonServerIp = @AlsonServerIp,
                        AlsonServerPort = @AlsonServerPort,
                        AlsonHeartbeatTimeout = @AlsonHeartbeatTimeout,
                        AlsonLogConfigPath = @AlsonLogConfigPath,
                        AlsonSdkPath = @AlsonSdkPath,
                        TimeOut = @TimeOut, 
                        IsEnabled = @IsEnabled, 
                        ExtendedParams = @ExtendedParams, 
                        Description = @Description,
                        UpdateTime = CURRENT_TIMESTAMP
                        WHERE Id = @Id";

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", config.Id);
                        command.Parameters.AddWithValue("@Name", config.Name);
                        command.Parameters.AddWithValue("@Type", (int)config.Type);
                        command.Parameters.AddWithValue("@IpAddress", config.IpAddress);
                        command.Parameters.AddWithValue("@Port", config.Port);
                        command.Parameters.AddWithValue("@SlaveAddress", config.SlaveAddress);
                        command.Parameters.AddWithValue("@SerialPort", config.SerialPort ?? "COM1");
                        command.Parameters.AddWithValue("@BaudRate", config.BaudRate);
                        command.Parameters.AddWithValue("@DataBits", config.DataBits);
                        command.Parameters.AddWithValue("@StopBits", config.StopBits);
                        command.Parameters.AddWithValue("@Parity", config.Parity ?? "None");
                        command.Parameters.AddWithValue("@SJ410DeviceId", config.SJ410DeviceId);
                        command.Parameters.AddWithValue("@SJ410MachineType", config.SJ410MachineType);
                        command.Parameters.AddWithValue("@SJ410BCurveMode", config.SJ410BCurveMode);
                        command.Parameters.AddWithValue("@SJ410DllPath", config.SJ410DllPath ?? "");
                        command.Parameters.AddWithValue("@AlsonServerIp", config.AlsonServerIp ?? "192.168.1.100");
                        command.Parameters.AddWithValue("@AlsonServerPort", config.AlsonServerPort);
                        command.Parameters.AddWithValue("@AlsonHeartbeatTimeout", config.AlsonHeartbeatTimeout);
                        command.Parameters.AddWithValue("@AlsonLogConfigPath", config.AlsonLogConfigPath ?? "");
                        command.Parameters.AddWithValue("@AlsonSdkPath", config.AlsonSdkPath ?? "");
                        command.Parameters.AddWithValue("@TimeOut", config.TimeOut);
                        command.Parameters.AddWithValue("@IsEnabled", config.IsEnabled);
                        command.Parameters.AddWithValue("@ExtendedParams", config.ExtendedParams ?? "");
                        command.Parameters.AddWithValue("@Description", config.Description ?? "");

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"更新设备配置失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 删除设备配置
        /// </summary>
        public bool DeleteDevice(string deviceId)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = "DELETE FROM device_configs WHERE Id = @Id";

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", deviceId);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"删除设备配置失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 根据ID获取设备配置
        /// </summary>
        public DeviceConfig GetDevice(string deviceId)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = "SELECT * FROM device_configs WHERE Id = @Id";

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", deviceId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return CreateDeviceConfigFromReader(reader);
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"获取设备配置失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取所有设备配置
        /// </summary>
        public List<DeviceConfig> GetAllDevices()
        {
            var devices = new List<DeviceConfig>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = "SELECT * FROM device_configs ORDER BY CreateTime DESC";

                    using (var command = new MySqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            devices.Add(CreateDeviceConfigFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取所有设备配置失败: {ex.Message}", ex);
            }

            return devices;
        }

        /// <summary>
        /// 根据类型获取设备配置
        /// </summary>
        public List<DeviceConfig> GetDevicesByType(DeviceType deviceType)
        {
            var devices = new List<DeviceConfig>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = "SELECT * FROM device_configs WHERE Type = @Type ORDER BY CreateTime DESC";

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Type", (int)deviceType);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                devices.Add(CreateDeviceConfigFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"根据类型获取设备配置失败: {ex.Message}", ex);
            }

            return devices;
        }

        /// <summary>
        /// 检查设备名称是否存在
        /// </summary>
        public bool IsDeviceNameExists(string deviceName, string excludeId = null)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = "SELECT COUNT(*) FROM device_configs WHERE Name = @Name";
                    if (!string.IsNullOrEmpty(excludeId))
                    {
                        sql += " AND Id != @ExcludeId";
                    }

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", deviceName);
                        if (!string.IsNullOrEmpty(excludeId))
                        {
                            command.Parameters.AddWithValue("@ExcludeId", excludeId);
                        }

                        var count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"检查设备名称是否存在失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取设备总数
        /// </summary>
        public int GetDeviceCount()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    var sql = "SELECT COUNT(*) FROM device_configs";
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取设备总数失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 测试数据库连接
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    return connection.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        #region 私有方法

        /// <summary>
        /// 从DataReader创建DeviceConfig对象
        /// </summary>
        private DeviceConfig CreateDeviceConfigFromReader(MySqlDataReader reader)
        {
            var deviceType = (DeviceType)Convert.ToInt32(reader["Type"]);

            // 读取基础数据
            var config = new DeviceConfig
            {
                Id = reader["Id"].ToString(),
                Name = reader["Name"].ToString(),
                Type = deviceType,
                IpAddress = reader["IpAddress"].ToString(),
                Port = Convert.ToInt32(reader["Port"]),
                SlaveAddress = Convert.ToByte(reader["SlaveAddress"]),
                TimeOut = Convert.ToInt32(reader["TimeOut"]),
                IsEnabled = Convert.ToBoolean(reader["IsEnabled"]),
                ExtendedParams = reader["ExtendedParams"].ToString(),
                Description = reader["Description"].ToString(),
                CreateTime = Convert.ToDateTime(reader["CreateTime"])
            };

            // 根据设备类型设置串口参数
            if (deviceType == DeviceType.ModbusRtu)
            {
                // RTU设备：使用数据库中的实际值
                config.SerialPort = reader["SerialPort"].ToString();
                config.BaudRate = Convert.ToInt32(reader["BaudRate"]);

                // 确保DataBits在有效范围内(5-8)
                var dataBits = Convert.ToByte(reader["DataBits"]);
                config.DataBits = Math.Max((byte)5, Math.Min((byte)8, dataBits));

                config.StopBits = Convert.ToByte(reader["StopBits"]);
                config.Parity = reader["Parity"].ToString();
            }
            else
            {
                // 非RTU设备：使用安全的默认值
                config.SerialPort = "COM1";
                config.BaudRate = 9600;
                config.DataBits = 8;  // 安全的默认值
                config.StopBits = 1;
                config.Parity = "None";
            }

            // 读取 SJ410 参数
            if (config.Type == DeviceType.SJ410Roughness)
            {
                config.SJ410DeviceId = reader["SJ410DeviceId"] != DBNull.Value ? Convert.ToInt32(reader["SJ410DeviceId"]) : 1;
                config.SJ410MachineType = reader["SJ410MachineType"] != DBNull.Value ? Convert.ToInt32(reader["SJ410MachineType"]) : 3;
                config.SJ410BCurveMode = reader["SJ410BCurveMode"] != DBNull.Value ? Convert.ToInt32(reader["SJ410BCurveMode"]) : 0;
                config.SJ410DllPath = reader["SJ410DllPath"] != DBNull.Value ? reader["SJ410DllPath"].ToString() : null;
            }
            else
            {
                // 非SJ410设备：使用默认值
                config.SJ410DeviceId = 1;
                config.SJ410MachineType = 3;
                config.SJ410BCurveMode = 0;
                config.SJ410DllPath = null;
            }
            // 读取 ALSON 参数
            if (config.Type == DeviceType.AlsonCamera)
            {
                config.AlsonServerIp = reader["AlsonServerIp"] != DBNull.Value ? reader["AlsonServerIp"].ToString() : "192.168.1.100";
                config.AlsonServerPort = reader["AlsonServerPort"] != DBNull.Value ? Convert.ToInt32(reader["AlsonServerPort"]) : 5577;
                config.AlsonHeartbeatTimeout = reader["AlsonHeartbeatTimeout"] != DBNull.Value ? Convert.ToInt32(reader["AlsonHeartbeatTimeout"]) : 3000;
                config.AlsonLogConfigPath = reader["AlsonLogConfigPath"] != DBNull.Value ? reader["AlsonLogConfigPath"].ToString() : null;
                config.AlsonSdkPath = reader["AlsonSdkPath"] != DBNull.Value ? reader["AlsonSdkPath"].ToString() : null;
            }
            else
            {
                // 非ALSON设备：使用默认值
                config.AlsonServerIp = "192.168.1.100";
                config.AlsonServerPort = 5577;
                config.AlsonHeartbeatTimeout = 3000;
                config.AlsonLogConfigPath = null;
                config.AlsonSdkPath = null;
            }
            return config;
        }

        /// <summary>
        /// 插入默认配置
        /// </summary>
        private void InsertDefaultConfigs()
        {
            try
            {
                // 插入默认的西门子PLC配置
                var plcConfig = new DeviceConfig
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "西门子PLC-主控",
                    Type = DeviceType.SiemensPLC,
                    IpAddress = "192.168.12.10",
                    Port = 102,
                    TimeOut = 5000,
                    Description = "SJ410项目主控PLC",
                    IsEnabled = true,
                    CreateTime = DateTime.Now
                };
                AddDevice(plcConfig);

                // 插入默认的机械手配置
                var robotConfig = new DeviceConfig
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "机械手-ModbusTCP",
                    Type = DeviceType.ModbusTcp,
                    IpAddress = "192.168.12.200",
                    Port = 502,
                    TimeOut = 5000,
                    Description = "SJ410项目机械手设备",
                    IsEnabled = true,
                    CreateTime = DateTime.Now
                };
                AddDevice(robotConfig);

                // 插入默认的SJ410粗糙度设备配置
                var sj410Config = new DeviceConfig
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "SJ410粗糙度测量仪",
                    Type = DeviceType.SJ410Roughness,
                    IpAddress = "",
                    Port = 0,
                    TimeOut = 5000,
                    SJ410DeviceId = 1,
                    SJ410MachineType = 2,  // 3 代表 SJ_410
                    SJ410BCurveMode = 0,   // 0 代表 ACCESS_CODE_A
                    SJ410DllPath = "",
                    Description = "SJ410粗糙度测量设备",
                    IsEnabled = true,
                    CreateTime = DateTime.Now
                };
                AddDevice(sj410Config);
                var alsonConfig = new DeviceConfig
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "ALSON-3D相机",
                    Type = DeviceType.AlsonCamera,
                    IpAddress = "192.168.1.100",  // ALSON服务器IP
                    Port = 5577,                   // ALSON服务器端口
                    TimeOut = 5000,
                    AlsonServerIp = "192.168.1.100",
                    AlsonServerPort = 5577,
                    AlsonHeartbeatTimeout = 3000,
                    AlsonLogConfigPath = "",      // 可选：日志配置文件路径
                    AlsonSdkPath = "",            // 可选：SDK DLL路径
                    Description = "ALSON 3D视觉相机，用于工件扫描和点云采集",
                    IsEnabled = true,
                    CreateTime = DateTime.Now
                };
                AddDevice(alsonConfig);
            }
            catch (Exception ex)
            {
                throw new Exception($"插入默认配置失败: {ex.Message}", ex);
            }
        }

        #endregion
    }
}