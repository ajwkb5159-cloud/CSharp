using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using DeviceCommunication.Core.Models;

namespace DeviceCommunication.Core.Services
{
    /// <summary>
    /// 任务配置服务 - 负责任务的加载、保存、序列化
    /// 支持JSON和TXT两种格式
    /// </summary>
    public class TaskConfigService
    {
        #region 配置路径

        /// <summary>任务配置文件根目录</summary>
        private readonly string _configDirectory;

        /// <summary>JSON格式的任务存储目录</summary>
        private readonly string _jsonTaskDirectory;

        /// <summary>TXT格式的任务存储目录（兼容旧格式）</summary>
        private readonly string _txtTaskDirectory;

        #endregion

        /// <summary>
        /// 构造函数 - 初始化配置目录
        /// </summary>
        /// <param name="configDirectory">配置根目录，默认为应用程序目录下的Config文件夹</param>
        public TaskConfigService(string configDirectory = null)
        {
            // 如果未指定目录，使用默认目录
            if (string.IsNullOrEmpty(configDirectory))
            {
                _configDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config");
            }
            else
            {
                _configDirectory = configDirectory;
            }

            _jsonTaskDirectory = Path.Combine(_configDirectory, "Tasks");
            _txtTaskDirectory = Path.Combine(_configDirectory, "TasksTxt");

            // 确保目录存在
            EnsureDirectoriesExist();
        }

        /// <summary>
        /// 确保所有必要的目录存在
        /// </summary>
        private void EnsureDirectoriesExist()
        {
            if (!Directory.Exists(_configDirectory))
                Directory.CreateDirectory(_configDirectory);

            if (!Directory.Exists(_jsonTaskDirectory))
                Directory.CreateDirectory(_jsonTaskDirectory);

            if (!Directory.Exists(_txtTaskDirectory))
                Directory.CreateDirectory(_txtTaskDirectory);
        }

        #region JSON格式操作（推荐使用）

        /// <summary>
        /// 保存任务为JSON格式
        /// </summary>
        /// <param name="task">任务对象</param>
        /// <param name="fileName">文件名（不含扩展名），为空则使用TaskId</param>
        public void SaveTaskAsJson(MeasurementTask task, string fileName = null)
        {
            try
            {
                if (task == null)
                    throw new ArgumentNullException(nameof(task));

                // 更新修改时间
                task.UpdateModifiedTime();

                // 生成文件名
                if (string.IsNullOrEmpty(fileName))
                    fileName = task.TaskId;

                string filePath = Path.Combine(_jsonTaskDirectory, $"{fileName}.json");

                // 序列化为JSON（带格式化）
                string json = JsonConvert.SerializeObject(task, Formatting.Indented, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DefaultValueHandling = DefaultValueHandling.Include
                });

                // 写入文件
                File.WriteAllText(filePath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                throw new Exception($"保存任务失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 从JSON文件加载任务
        /// </summary>
        /// <param name="fileName">文件名（不含扩展名）</param>
        /// <returns>任务对象</returns>
        public MeasurementTask LoadTaskFromJson(string fileName)
        {
            try
            {
                string filePath = Path.Combine(_jsonTaskDirectory, $"{fileName}.json");

                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"任务文件不存在: {fileName}");

                // 读取JSON内容
                string json = File.ReadAllText(filePath, Encoding.UTF8);

                // 反序列化
                var task = JsonConvert.DeserializeObject<MeasurementTask>(json);

                if (task == null)
                    throw new Exception("反序列化任务失败");

                return task;
            }
            catch (Exception ex)
            {
                throw new Exception($"加载任务失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取所有JSON格式的任务列表
        /// </summary>
        /// <returns>任务列表</returns>
        public List<MeasurementTask> GetAllJsonTasks()
        {
            var tasks = new List<MeasurementTask>();

            try
            {
                if (!Directory.Exists(_jsonTaskDirectory))
                    return tasks;

                var files = Directory.GetFiles(_jsonTaskDirectory, "*.json");

                foreach (var file in files)
                {
                    try
                    {
                        string fileName = Path.GetFileNameWithoutExtension(file);
                        var task = LoadTaskFromJson(fileName);
                        tasks.Add(task);
                    }
                    catch (Exception ex)
                    {
                        // 记录错误但继续加载其他任务
                        Console.WriteLine($"加载任务文件失败 {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取任务列表失败: {ex.Message}", ex);
            }

            return tasks;
        }

        /// <summary>
        /// 删除JSON任务
        /// </summary>
        /// <param name="fileName">文件名（不含扩展名）</param>
        public void DeleteJsonTask(string fileName)
        {
            try
            {
                string filePath = Path.Combine(_jsonTaskDirectory, $"{fileName}.json");

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"删除任务失败: {ex.Message}", ex);
            }
        }

        #endregion

        #region TXT格式操作（向后兼容）

        /// <summary>
        /// 保存任务为TXT格式（兼容旧格式）
        /// </summary>
        /// <param name="task">任务对象</param>
        /// <param name="fileName">文件名（不含扩展名）</param>
        public void SaveTaskAsTxt(MeasurementTask task, string fileName)
        {
            try
            {
                if (task == null)
                    throw new ArgumentNullException(nameof(task));

                if (string.IsNullOrEmpty(fileName))
                    throw new ArgumentException("文件名不能为空", nameof(fileName));

                string filePath = Path.Combine(_txtTaskDirectory, $"{fileName}.txt");

                // 使用MeasurementTask的SaveToTxtFile方法
                task.SaveToTxtFile(filePath);
            }
            catch (Exception ex)
            {
                throw new Exception($"保存TXT任务失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 从TXT文件加载任务（兼容旧格式）
        /// </summary>
        /// <param name="fileName">文件名（不含扩展名）</param>
        /// <returns>任务对象</returns>
        public MeasurementTask LoadTaskFromTxt(string fileName)
        {
            try
            {
                string filePath = Path.Combine(_txtTaskDirectory, $"{fileName}.txt");

                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"TXT任务文件不存在: {fileName}");

                // 使用MeasurementTask的LoadFromTxtFile方法
                return MeasurementTask.LoadFromTxtFile(filePath);
            }
            catch (Exception ex)
            {
                throw new Exception($"加载TXT任务失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 从指定路径加载TXT任务（支持自定义路径）
        /// </summary>
        /// <param name="fullPath">完整文件路径</param>
        /// <returns>任务对象</returns>
        public MeasurementTask LoadTaskFromTxtPath(string fullPath)
        {
            try
            {
                if (!File.Exists(fullPath))
                    throw new FileNotFoundException($"文件不存在: {fullPath}");

                return MeasurementTask.LoadFromTxtFile(fullPath);
            }
            catch (Exception ex)
            {
                throw new Exception($"加载TXT任务失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 获取所有TXT格式的任务文件列表
        /// </summary>
        /// <returns>文件名列表（不含扩展名）</returns>
        public List<string> GetAllTxtTaskNames()
        {
            var taskNames = new List<string>();

            try
            {
                if (!Directory.Exists(_txtTaskDirectory))
                    return taskNames;

                var files = Directory.GetFiles(_txtTaskDirectory, "*.txt");

                foreach (var file in files)
                {
                    taskNames.Add(Path.GetFileNameWithoutExtension(file));
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取TXT任务列表失败: {ex.Message}", ex);
            }

            return taskNames;
        }

        #endregion

        #region 格式转换

        /// <summary>
        /// 将TXT任务转换为JSON格式
        /// </summary>
        /// <param name="txtFileName">TXT文件名（不含扩展名）</param>
        /// <param name="jsonFileName">JSON文件名（不含扩展名），为空则使用相同名称</param>
        public void ConvertTxtToJson(string txtFileName, string jsonFileName = null)
        {
            try
            {
                // 加载TXT任务
                var task = LoadTaskFromTxt(txtFileName);

                // 保存为JSON
                if (string.IsNullOrEmpty(jsonFileName))
                    jsonFileName = txtFileName;

                SaveTaskAsJson(task, jsonFileName);
            }
            catch (Exception ex)
            {
                throw new Exception($"转换任务格式失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 批量转换所有TXT任务为JSON格式
        /// </summary>
        /// <returns>转换成功的数量</returns>
        public int ConvertAllTxtToJson()
        {
            int successCount = 0;

            try
            {
                var txtTaskNames = GetAllTxtTaskNames();

                foreach (var taskName in txtTaskNames)
                {
                    try
                    {
                        ConvertTxtToJson(taskName);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"转换任务 {taskName} 失败: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"批量转换失败: {ex.Message}", ex);
            }

            return successCount;
        }

        #endregion

        #region 任务管理

        /// <summary>
        /// 检查任务是否存在
        /// </summary>
        /// <param name="fileName">文件名（不含扩展名）</param>
        /// <param name="format">格式（json/txt）</param>
        public bool TaskExists(string fileName, string format = "json")
        {
            string directory = format.ToLower() == "json" ? _jsonTaskDirectory : _txtTaskDirectory;
            string extension = format.ToLower() == "json" ? ".json" : ".txt";
            string filePath = Path.Combine(directory, $"{fileName}{extension}");

            return File.Exists(filePath);
        }

        /// <summary>
        /// 重命名任务
        /// </summary>
        /// <param name="oldFileName">旧文件名</param>
        /// <param name="newFileName">新文件名</param>
        /// <param name="format">格式（json/txt）</param>
        public void RenameTask(string oldFileName, string newFileName, string format = "json")
        {
            try
            {
                string directory = format.ToLower() == "json" ? _jsonTaskDirectory : _txtTaskDirectory;
                string extension = format.ToLower() == "json" ? ".json" : ".txt";

                string oldPath = Path.Combine(directory, $"{oldFileName}{extension}");
                string newPath = Path.Combine(directory, $"{newFileName}{extension}");

                if (!File.Exists(oldPath))
                    throw new FileNotFoundException($"任务文件不存在: {oldFileName}");

                if (File.Exists(newPath))
                    throw new Exception($"目标文件已存在: {newFileName}");

                File.Move(oldPath, newPath);
            }
            catch (Exception ex)
            {
                throw new Exception($"重命名任务失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 导出任务到指定路径
        /// </summary>
        /// <param name="task">任务对象</param>
        /// <param name="exportPath">导出路径</param>
        /// <param name="format">导出格式（json/txt）</param>
        public void ExportTask(MeasurementTask task, string exportPath, string format = "json")
        {
            try
            {
                if (format.ToLower() == "json")
                {
                    string json = JsonConvert.SerializeObject(task, Formatting.Indented);
                    File.WriteAllText(exportPath, json, Encoding.UTF8);
                }
                else
                {
                    task.SaveToTxtFile(exportPath);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"导出任务失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 从指定路径导入任务
        /// </summary>
        /// <param name="importPath">导入路径</param>
        /// <returns>任务对象</returns>
        public MeasurementTask ImportTask(string importPath)
        {
            try
            {
                if (!File.Exists(importPath))
                    throw new FileNotFoundException($"文件不存在: {importPath}");

                string extension = Path.GetExtension(importPath).ToLower();

                if (extension == ".json")
                {
                    string json = File.ReadAllText(importPath, Encoding.UTF8);
                    return JsonConvert.DeserializeObject<MeasurementTask>(json);
                }
                else if (extension == ".txt")
                {
                    return MeasurementTask.LoadFromTxtFile(importPath);
                }
                else
                {
                    throw new Exception($"不支持的文件格式: {extension}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"导入任务失败: {ex.Message}", ex);
            }
        }

        #endregion
    }
}