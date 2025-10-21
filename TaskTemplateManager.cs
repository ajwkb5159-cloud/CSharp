using System;
using System.Collections.Generic;
using System.Linq;
using DeviceCommunication.Core.Models;

namespace DeviceCommunication.Core.Services
{
    /// <summary>
    /// 任务模板管理器 - 负责管理任务模板库
    /// 提供内置模板和用户自定义模板的管理
    /// </summary>
    public class TaskTemplateManager
    {
        private readonly TaskConfigService _configService;

        /// <summary>模板存储目录名</summary>
        private const string TemplateDirectoryName = "Templates";

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="configService">任务配置服务</param>
        public TaskTemplateManager(TaskConfigService configService)
        {
            _configService = configService ?? throw new ArgumentNullException(nameof(configService));
        }

        #region 内置模板定义（对应你的program1~6）

        /// <summary>
        /// 获取所有内置模板
        /// </summary>
        public List<MeasurementTask> GetBuiltInTemplates()
        {
            return new List<MeasurementTask>
            {
                CreateProgram1Template(),
                CreateProgram2Template(),
                CreateProgram5Template(),
                CreateProgram6Template()
                // 根据需要添加其他program模板
            };
        }

        /// <summary>
        /// Program1模板 - 粗加工检测（最宽松）
        /// </summary>
        private MeasurementTask CreateProgram1Template()
        {
            var task = new MeasurementTask("Program1-粗加工", true);
            task.Description = "粗加工检测标准，容差范围较大";

            // 设置测量条件
            task.Conditions.Standard = 1;
            task.Conditions.Profile = 0;
            task.Conditions.Filter = 1;
            task.Conditions.CutoffC = 2;
            task.Conditions.CutoffS = -1;
            task.Conditions.CutoffF = -1;
            task.Conditions.Front = 0;
            task.Conditions.MotifA = -1;
            task.Conditions.MotifB = -1;
            task.Conditions.SampleLength = 0;
            task.Conditions.MeasureRange = 0;
            task.Conditions.MeasureSpeed = 4;
            task.Conditions.ReturnSpeed = 7;
            task.Conditions.AutoReturn = 1;
            task.Conditions.ParameterJudgeRule = 0;
            task.Conditions.MeaSpeed = 1.0;
            task.Conditions.ReturnSpeedValue = 5.0;

            // 设置测量参数
            task.Parameters.Ra = new ParameterItem(1, 0.0, 6.3);
            task.Parameters.Rz = new ParameterItem(1, 0.0, 25.0);
            task.Parameters.Rq = new ParameterItem(1, 0.0, 8.0);
            task.Parameters.Rt = new ParameterItem(0, 0.0, 100.0);
            task.Parameters.Rp = new ParameterItem(0, 0.0, 50.0);
            task.Parameters.Rv = new ParameterItem(0, 0.0, 50.0);
            task.Parameters.Rmax = new ParameterItem(1, 0.0, 30.0);
            task.Parameters.Wt = new ParameterItem(1, 0.0, 15.0);

            return task;
        }

        /// <summary>
        /// Program2模板 - 半精加工检测
        /// </summary>
        private MeasurementTask CreateProgram2Template()
        {
            var task = new MeasurementTask("Program2-半精加工", true);
            task.Description = "半精加工检测标准，容差适中";

            // 测量条件
            task.Conditions.Standard = 1;
            task.Conditions.Profile = 0;
            task.Conditions.Filter = 1;
            task.Conditions.CutoffC = 2;
            task.Conditions.CutoffS = -1;
            task.Conditions.CutoffF = -1;
            task.Conditions.Front = 0;
            task.Conditions.MotifA = -1;
            task.Conditions.MotifB = -1;
            task.Conditions.SampleLength = 0;
            task.Conditions.MeasureRange = 0;
            task.Conditions.MeasureSpeed = 2;
            task.Conditions.ReturnSpeed = 3;
            task.Conditions.AutoReturn = 1;
            task.Conditions.ParameterJudgeRule = 0;
            task.Conditions.MeaSpeed = 1.0;
            task.Conditions.ReturnSpeedValue = 5.0;

            // 测量参数
            task.Parameters.Ra = new ParameterItem(1, 0.0, 3.2);
            task.Parameters.Rz = new ParameterItem(1, 0.0, 12.5);
            task.Parameters.Rq = new ParameterItem(1, 0.0, 4.0);
            task.Parameters.Rt = new ParameterItem(0, 0.0, 50.0);
            task.Parameters.Rp = new ParameterItem(0, 0.0, 25.0);
            task.Parameters.Rv = new ParameterItem(0, 0.0, 25.0);
            task.Parameters.Rmax = new ParameterItem(1, 0.0, 16.0);
            task.Parameters.Wt = new ParameterItem(1, 0.0, 10.0);

            return task;
        }

        /// <summary>
        /// Program5模板 - 精加工检测
        /// </summary>
        private MeasurementTask CreateProgram5Template()
        {
            var task = new MeasurementTask("Program5-精加工", true);
            task.Description = "精加工检测标准，容差较小";

            // 测量条件
            task.Conditions.Standard = 1;
            task.Conditions.Profile = 0;
            task.Conditions.Filter = 1;
            task.Conditions.CutoffC = 2;
            task.Conditions.CutoffS = -1;
            task.Conditions.CutoffF = -1;
            task.Conditions.Front = 0;
            task.Conditions.MotifA = -1;
            task.Conditions.MotifB = -1;
            task.Conditions.SampleLength = 0;
            task.Conditions.MeasureRange = 0;
            task.Conditions.MeasureSpeed = 2;
            task.Conditions.ReturnSpeed = 3;
            task.Conditions.AutoReturn = 1;
            task.Conditions.ParameterJudgeRule = 0;
            task.Conditions.MeaSpeed = 1.0;
            task.Conditions.ReturnSpeedValue = 5.0;

            // 测量参数
            task.Parameters.Ra = new ParameterItem(1, 0.0, 1.6);
            task.Parameters.Rz = new ParameterItem(1, 0.0, 6.3);
            task.Parameters.Rq = new ParameterItem(1, 0.0, 2.0);
            task.Parameters.Rt = new ParameterItem(0, 0.0, 25.0);
            task.Parameters.Rp = new ParameterItem(0, 0.0, 12.5);
            task.Parameters.Rv = new ParameterItem(0, 0.0, 12.5);
            task.Parameters.Rmax = new ParameterItem(1, 0.0, 8.0);
            task.Parameters.Wt = new ParameterItem(1, 0.0, 5.0);

            return task;
        }

        /// <summary>
        /// Program6模板 - 超精加工检测（最严格）
        /// </summary>
        private MeasurementTask CreateProgram6Template()
        {
            var task = new MeasurementTask("Program6-超精加工", true);
            task.Description = "超精加工检测标准，容差最小";

            // 测量条件
            task.Conditions.Standard = 1;
            task.Conditions.Profile = 0;
            task.Conditions.Filter = 1;
            task.Conditions.CutoffC = 2;
            task.Conditions.CutoffS = -1;
            task.Conditions.CutoffF = -1;
            task.Conditions.Front = 0;
            task.Conditions.MotifA = -1;
            task.Conditions.MotifB = -1;
            task.Conditions.SampleLength = 0;
            task.Conditions.MeasureRange = 0;
            task.Conditions.MeasureSpeed = 1;
            task.Conditions.ReturnSpeed = 3;
            task.Conditions.AutoReturn = 1;
            task.Conditions.ParameterJudgeRule = 0;
            task.Conditions.MeaSpeed = 1.0;
            task.Conditions.ReturnSpeedValue = 5.0;

            // 测量参数
            task.Parameters.Ra = new ParameterItem(1, 0.0, 0.8);
            task.Parameters.Rz = new ParameterItem(1, 0.0, 3.2);
            task.Parameters.Rq = new ParameterItem(1, 0.0, 1.0);
            task.Parameters.Rt = new ParameterItem(0, 0.0, 12.5);
            task.Parameters.Rp = new ParameterItem(0, 0.0, 6.3);
            task.Parameters.Rv = new ParameterItem(0, 0.0, 6.3);
            task.Parameters.Rmax = new ParameterItem(1, 0.0, 4.0);
            task.Parameters.Wt = new ParameterItem(1, 0.0, 3.0);

            return task;
        }

        #endregion

        #region 模板操作

        /// <summary>
        /// 保存模板
        /// </summary>
        /// <param name="template">模板对象</param>
        public void SaveTemplate(MeasurementTask template)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));

            // 标记为模板
            template.IsTemplate = true;

            // 保存为JSON格式
            string fileName = $"Template_{template.TaskName}";
            _configService.SaveTaskAsJson(template, fileName);
        }

        /// <summary>
        /// 加载模板
        /// </summary>
        /// <param name="templateName">模板名称</param>
        /// <returns>模板对象</returns>
        public MeasurementTask LoadTemplate(string templateName)
        {
            string fileName = $"Template_{templateName}";
            return _configService.LoadTaskFromJson(fileName);
        }

        /// <summary>
        /// 获取所有用户自定义模板
        /// </summary>
        public List<MeasurementTask> GetUserTemplates()
        {
            var allTasks = _configService.GetAllJsonTasks();
            return allTasks.Where(t => t.IsTemplate).ToList();
        }

        /// <summary>
        /// 获取所有模板
        /// </summary>
        public List<MeasurementTask> GetAllTemplates()
        {
            var templates = new List<MeasurementTask>();

            // 添加内置模板
            templates.AddRange(GetBuiltInTemplates());

            // 添加用户自定义模板
            try
            {
                templates.AddRange(GetUserTemplates());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载用户模板失败: {ex.Message}");
            }

            return templates;
        }

        /// <summary>
        /// 删除用户模板
        /// </summary>
        /// <param name="templateName">模板名称</param>
        public void DeleteTemplate(string templateName)
        {
            string fileName = $"Template_{templateName}";
            _configService.DeleteJsonTask(fileName);
        }

        /// <summary>
        /// 从模板创建新任务
        /// </summary>
        /// <param name="template">模板对象</param>
        /// <param name="taskName">新任务名称</param>
        /// <returns>新任务</returns>
        public MeasurementTask CreateTaskFromTemplate(MeasurementTask template, string taskName)
        {
            if (template == null)
                throw new ArgumentNullException(nameof(template));

            var newTask = template.Clone();
            newTask.TaskName = taskName;
            newTask.IsTemplate = false;
            newTask.WorkpieceInfo = new WorkpieceInfo(); // 清空工件信息
            newTask.CreatedTime = DateTime.Now;
            newTask.ModifiedTime = DateTime.Now;

            return newTask;
        }

        /// <summary>
        /// 根据模板名称创建任务
        /// </summary>
        /// <param name="templateName">模板名称（如："Program1-粗加工"）</param>
        /// <param name="taskName">新任务名称</param>
        /// <returns>新任务</returns>
        public MeasurementTask CreateTaskFromTemplateName(string templateName, string taskName)
        {
            // 先从内置模板查找
            var builtInTemplate = GetBuiltInTemplates().FirstOrDefault(t => t.TaskName == templateName);
            if (builtInTemplate != null)
            {
                return CreateTaskFromTemplate(builtInTemplate, taskName);
            }

            // 再从用户模板查找
            var userTemplate = LoadTemplate(templateName);
            return CreateTaskFromTemplate(userTemplate, taskName);
        }

        /// <summary>
        /// 检查模板是否存在
        /// </summary>
        /// <param name="templateName">模板名称</param>
        /// <returns>是否存在</returns>
        public bool TemplateExists(string templateName)
        {
            // 检查内置模板
            if (GetBuiltInTemplates().Any(t => t.TaskName == templateName))
                return true;

            // 检查用户模板
            string fileName = $"Template_{templateName}";
            return _configService.TaskExists(fileName, "json");
        }

        /// <summary>
        /// 初始化内置模板（将内置模板保存到文件系统）
        /// </summary>
        public void InitializeBuiltInTemplates()
        {
            var builtInTemplates = GetBuiltInTemplates();

            foreach (var template in builtInTemplates)
            {
                try
                {
                    SaveTemplate(template);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"保存内置模板 {template.TaskName} 失败: {ex.Message}");
                }
            }
        }

        #endregion

        #region 模板验证和比较

        /// <summary>
        /// 验证模板的完整性
        /// </summary>
        /// <param name="template">模板对象</param>
        /// <returns>验证结果</returns>
        public (bool IsValid, List<string> Errors) ValidateTemplate(MeasurementTask template)
        {
            if (template == null)
                return (false, new List<string> { "模板对象为空" });

            var errors = new List<string>();

            // 检查是否标记为模板
            if (!template.IsTemplate)
                errors.Add("未标记为模板");

            // 验证测量条件和参数
            var (condValid, condErrors) = template.Conditions.Validate();
            if (!condValid)
                errors.AddRange(condErrors);

            var (paramValid, paramErrors) = template.Parameters.Validate();
            if (!paramValid)
                errors.AddRange(paramErrors);

            return (errors.Count == 0, errors);
        }

        /// <summary>
        /// 获取模板的简要信息（用于列表显示）
        /// </summary>
        /// <param name="template">模板对象</param>
        /// <returns>简要信息字符串</returns>
        public string GetTemplateSummary(MeasurementTask template)
        {
            if (template == null)
                return "无效模板";

            int enabledParams = template.Parameters.GetEnabledParameterCount();
            string speedDesc = GetSpeedDescription(template.Conditions.MeasureSpeed);

            return $"{template.TaskName} - {enabledParams}个参数, 速度:{speedDesc}";
        }

        /// <summary>
        /// 根据速度索引获取描述
        /// </summary>
        private string GetSpeedDescription(int speedIndex)
        {
            switch (speedIndex)
            {
                case 0: return "极慢";
                case 1: return "慢";
                case 2: return "中";
                case 3: return "快";
                case 4: return "极快";
                default: return "未知";
            }
        }

        #endregion
    }
}