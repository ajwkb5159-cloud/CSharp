using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DeviceCommunication.Core.Models
{
    /// <summary>
    /// 测量任务 - 整合工件信息、测量条件和测量参数的完整任务配置
    /// 这是最核心的数据模型类
    /// </summary>
    public class MeasurementTask
    {
        #region 基本属性

        /// <summary>任务ID（唯一标识）</summary>
        public string TaskId { get; set; }

        /// <summary>任务名称（如："粗加工检测"、"精加工检测"）</summary>
        public string TaskName { get; set; }

        /// <summary>任务描述</summary>
        public string Description { get; set; }

        /// <summary>是否为模板任务</summary>
        public bool IsTemplate { get; set; }

        /// <summary>创建时间</summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>最后修改时间</summary>
        public DateTime ModifiedTime { get; set; }

        #endregion

        #region 核心数据（整合前面的4个类）

        /// <summary>工件信息</summary>
        public WorkpieceInfo WorkpieceInfo { get; set; }

        /// <summary>测量条件</summary>
        public MeasurementConditions Conditions { get; set; }

        /// <summary>测量参数</summary>
        public MeasurementParameters Parameters { get; set; }

        #endregion

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public MeasurementTask()
        {
            TaskId = Guid.NewGuid().ToString();
            TaskName = "新建任务";
            Description = string.Empty;
            IsTemplate = false;
            CreatedTime = DateTime.Now;
            ModifiedTime = DateTime.Now;

            WorkpieceInfo = new WorkpieceInfo();
            Conditions = new MeasurementConditions();
            Parameters = new MeasurementParameters();
        }

        /// <summary>
        /// 带名称的构造函数
        /// </summary>
        public MeasurementTask(string taskName, bool isTemplate = false)
        {
            TaskId = Guid.NewGuid().ToString();
            TaskName = taskName;
            Description = string.Empty;
            IsTemplate = isTemplate;
            CreatedTime = DateTime.Now;
            ModifiedTime = DateTime.Now;

            WorkpieceInfo = new WorkpieceInfo();
            Conditions = new MeasurementConditions();
            Parameters = new MeasurementParameters();
        }

        #region 从TXT文件加载和保存

        /// <summary>
        /// 从txt文件加载任务配置（兼容旧格式）
        /// </summary>
        /// <param name="filePath">txt文件路径</param>
        /// <returns>加载的任务对象</returns>
        public static MeasurementTask LoadFromTxtFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"配置文件不存在: {filePath}");
            }

            var task = new MeasurementTask();

            // 从文件名提取任务名（如：1760509100336_program1.txt -> program1）
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string[] parts = fileName.Split('_');
            if (parts.Length >= 2)
            {
                task.TaskName = parts[1]; // 提取 "program1" 部分
            }

            try
            {
                // 读取所有行
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // 解析格式：Key,Value 或 Key,Value1,Value2,Value3
                    string[] keyValue = line.Split(new[] { ',' }, 2);
                    if (keyValue.Length < 2)
                        continue;

                    string key = keyValue[0].Trim();
                    string value = keyValue[1].Trim();

                    // 判断是条件还是参数
                    if (key.StartsWith("Condition_", StringComparison.OrdinalIgnoreCase) ||
                        key.Equals("Mea_speed", StringComparison.OrdinalIgnoreCase) ||
                        key.Equals("Return_speed", StringComparison.OrdinalIgnoreCase))
                    {
                        // 加载测量条件
                        task.Conditions.LoadFromTxtLine(key, value);
                    }
                    else if (key.StartsWith("Para_", StringComparison.OrdinalIgnoreCase))
                    {
                        // 加载测量参数
                        task.Parameters.LoadFromTxtLine(key, value);
                    }
                }

                task.ModifiedTime = File.GetLastWriteTime(filePath);
            }
            catch (Exception ex)
            {
                throw new Exception($"加载配置文件失败: {ex.Message}", ex);
            }

            return task;
        }

        /// <summary>
        /// 保存任务到txt文件（兼容旧格式）
        /// </summary>
        /// <param name="filePath">保存路径</param>
        public void SaveToTxtFile(string filePath)
        {
            try
            {
                var lines = new List<string>();

                // 添加测量条件行
                lines.AddRange(Conditions.ToTxtLines());

                // 添加测量参数行
                lines.AddRange(Parameters.ToTxtLines());

                // 写入文件
                File.WriteAllLines(filePath, lines);

                ModifiedTime = DateTime.Now;
            }
            catch (Exception ex)
            {
                throw new Exception($"保存配置文件失败: {ex.Message}", ex);
            }
        }

        #endregion

        #region 验证和克隆

        /// <summary>
        /// 验证整个任务的完整性
        /// </summary>
        public (bool IsValid, List<string> Errors) Validate()
        {
            var allErrors = new List<string>();

            // 验证任务基本信息
            if (string.IsNullOrWhiteSpace(TaskName))
                allErrors.Add("任务名称不能为空");

            // 验证工件信息
            var (workpieceValid, workpieceErrors) = WorkpieceInfo.Validate();
            if (!workpieceValid)
            {
                allErrors.Add("工件信息验证失败:");
                allErrors.AddRange(workpieceErrors.Select(e => "  - " + e));
            }

            // 验证测量条件
            var (conditionsValid, conditionsErrors) = Conditions.Validate();
            if (!conditionsValid)
            {
                allErrors.Add("测量条件验证失败:");
                allErrors.AddRange(conditionsErrors.Select(e => "  - " + e));
            }

            // 验证测量参数
            var (parametersValid, parametersErrors) = Parameters.Validate();
            if (!parametersValid)
            {
                allErrors.Add("测量参数验证失败:");
                allErrors.AddRange(parametersErrors.Select(e => "  - " + e));
            }

            // 检查是否至少启用了一个参数
            if (Parameters.GetEnabledParameterCount() == 0)
            {
                allErrors.Add("至少需要启用一个测量参数");
            }

            return (allErrors.Count == 0, allErrors);
        }

        /// <summary>
        /// 克隆任务（用于创建副本或模板）
        /// </summary>
        public MeasurementTask Clone()
        {
            return new MeasurementTask
            {
                TaskId = Guid.NewGuid().ToString(), // 生成新的ID
                TaskName = this.TaskName + "_副本",
                Description = this.Description,
                IsTemplate = this.IsTemplate,
                CreatedTime = DateTime.Now,
                ModifiedTime = DateTime.Now,
                WorkpieceInfo = this.WorkpieceInfo.Clone(),
                Conditions = this.Conditions.Clone(),
                Parameters = this.Parameters.Clone()
            };
        }

        /// <summary>
        /// 创建模板（清空工件信息，保留测量配置）
        /// </summary>
        public MeasurementTask CreateTemplate(string templateName)
        {
            var template = this.Clone();
            template.TaskName = templateName;
            template.IsTemplate = true;
            template.WorkpieceInfo = new WorkpieceInfo(); // 清空工件信息
            return template;
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 获取任务摘要信息（用于列表显示）
        /// </summary>
        public string GetSummary()
        {
            int enabledParams = Parameters.GetEnabledParameterCount();
            return $"{TaskName} - 启用{enabledParams}个参数, 测量速度:{Conditions.MeasureSpeed}";
        }

        /// <summary>
        /// 更新修改时间
        /// </summary>
        public void UpdateModifiedTime()
        {
            ModifiedTime = DateTime.Now;
        }

        /// <summary>
        /// 重写ToString，便于调试
        /// </summary>
        public override string ToString()
        {
            return $"任务:{TaskName}, ID:{TaskId}, 模板:{IsTemplate}, 参数数:{Parameters.GetEnabledParameterCount()}";
        }

        #endregion
    }
}