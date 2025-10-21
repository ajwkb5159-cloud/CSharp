using System;
using System.Collections.Generic;

namespace DeviceCommunication.Core.Models
{
    /// <summary>
    /// 工件信息 - 用于记录被测工件的基本信息
    /// 对应Form1中的工件相关字段（型号、工序、检测人等）
    /// </summary>
    public class WorkpieceInfo
    {
        /// <summary>工件型号/类型</summary>
        public string Type { get; set; }

        /// <summary>工序名称</summary>
        public string Operation { get; set; }

        /// <summary>测量轴</summary>
        public string Axis { get; set; }

        /// <summary>模数</summary>
        public string Mod { get; set; }

        /// <summary>检测人员</summary>
        public string Measurer { get; set; }

        /// <summary>工件二维码/条码</summary>
        public string QRCode { get; set; }

        /// <summary>备注信息</summary>
        public string Remark { get; set; }

        /// <summary>
        /// 默认构造函数 - 初始化为空字符串
        /// </summary>
        public WorkpieceInfo()
        {
            Type = string.Empty;
            Operation = string.Empty;
            Axis = string.Empty;
            Mod = string.Empty;
            Measurer = string.Empty;
            QRCode = string.Empty;
            Remark = string.Empty;
        }

        /// <summary>
        /// 带参数的构造函数
        /// </summary>
        public WorkpieceInfo(string type, string operation, string axis, string mod, string measurer, string qrCode)
        {
            Type = type ?? string.Empty;
            Operation = operation ?? string.Empty;
            Axis = axis ?? string.Empty;
            Mod = mod ?? string.Empty;
            Measurer = measurer ?? string.Empty;
            QRCode = qrCode ?? string.Empty;
            Remark = string.Empty;
        }

        /// <summary>
        /// 验证工件信息的完整性
        /// </summary>
        public (bool IsValid, List<string> Errors) Validate()
        {
            var errors = new List<string>();

            // 检查必填字段
            if (string.IsNullOrWhiteSpace(Type))
                errors.Add("工件型号不能为空");

            if (string.IsNullOrWhiteSpace(Operation))
                errors.Add("工序名称不能为空");

            if (string.IsNullOrWhiteSpace(Measurer))
                errors.Add("检测人员不能为空");

            // 检查字段长度
            if (!string.IsNullOrEmpty(Type) && Type.Length > 100)
                errors.Add("工件型号长度不能超过100字符");

            if (!string.IsNullOrEmpty(Operation) && Operation.Length > 100)
                errors.Add("工序名称长度不能超过100字符");

            if (!string.IsNullOrEmpty(QRCode) && QRCode.Length > 200)
                errors.Add("二维码长度不能超过200字符");

            return (errors.Count == 0, errors);
        }

        /// <summary>
        /// 检查工件信息是否为空
        /// </summary>
        public bool IsEmpty()
        {
            return string.IsNullOrWhiteSpace(Type) &&
                   string.IsNullOrWhiteSpace(Operation) &&
                   string.IsNullOrWhiteSpace(Axis) &&
                   string.IsNullOrWhiteSpace(Mod) &&
                   string.IsNullOrWhiteSpace(Measurer) &&
                   string.IsNullOrWhiteSpace(QRCode);
        }

        /// <summary>
        /// 克隆工件信息
        /// </summary>
        public WorkpieceInfo Clone()
        {
            return new WorkpieceInfo
            {
                Type = this.Type,
                Operation = this.Operation,
                Axis = this.Axis,
                Mod = this.Mod,
                Measurer = this.Measurer,
                QRCode = this.QRCode,
                Remark = this.Remark
            };
        }

        /// <summary>
        /// 转换为字典格式（用于序列化或显示）
        /// </summary>
        public Dictionary<string, string> ToDictionary()
        {
            return new Dictionary<string, string>
            {
                { "型号", Type },
                { "工序", Operation },
                { "轴", Axis },
                { "模数", Mod },
                { "检测人", Measurer },
                { "二维码", QRCode },
                { "备注", Remark }
            };
        }

        /// <summary>
        /// 从字典加载（用于反序列化）
        /// </summary>
        public void LoadFromDictionary(Dictionary<string, string> dict)
        {
            if (dict == null) return;

            if (dict.ContainsKey("型号")) Type = dict["型号"];
            if (dict.ContainsKey("工序")) Operation = dict["工序"];
            if (dict.ContainsKey("轴")) Axis = dict["轴"];
            if (dict.ContainsKey("模数")) Mod = dict["模数"];
            if (dict.ContainsKey("检测人")) Measurer = dict["检测人"];
            if (dict.ContainsKey("二维码")) QRCode = dict["二维码"];
            if (dict.ContainsKey("备注")) Remark = dict["备注"];
        }

        /// <summary>
        /// 重写ToString，便于调试和日志记录
        /// </summary>
        public override string ToString()
        {
            return $"型号:{Type}, 工序:{Operation}, 轴:{Axis}, 模数:{Mod}, 检测人:{Measurer}";
        }

        /// <summary>
        /// 生成工件唯一标识（用于文件命名等）
        /// </summary>
        public string GenerateIdentifier()
        {
            // 格式：型号_工序_时间戳
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string type = string.IsNullOrWhiteSpace(Type) ? "Unknown" : Type.Replace(" ", "_");
            string operation = string.IsNullOrWhiteSpace(Operation) ? "Unknown" : Operation.Replace(" ", "_");

            return $"{type}_{operation}_{timestamp}";
        }
    }
}