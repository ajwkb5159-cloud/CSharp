namespace DeviceCommunication.Core.Enums
{
    /// <summary>
    /// 设备类型枚举
    /// </summary>
    public enum DeviceType
    {
        /// <summary>
        /// 西门子PLC (S7协议)
        /// </summary>
        SiemensPLC,

        /// <summary>
        /// Modbus TCP设备 (如机械手)
        /// </summary>
        ModbusTcp,

        /// <summary>
        /// Modbus RTU设备
        /// </summary>
        ModbusRtu,

        /// <summary>
        /// SJ410粗糙度测量设备 (基于SJDLL.DLL通讯)
        /// </summary>
        SJ410Roughness,

        /// <summary>
        /// ALSON 3D相机设备 (基于ALSON SDK通讯)
        /// </summary>
        AlsonCamera,  // ← 新增这一行

        /// <summary>
        /// 自定义设备
        /// </summary>
        Custom
    }
}
