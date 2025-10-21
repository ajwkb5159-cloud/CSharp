using System;

namespace DeviceCommunication.Core.Models
{
    /// <summary>
    /// 单个测量参数项
    /// </summary>
    public class ParameterItem
    {
        /// <summary>
        /// 参数是否启用
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 参数下限值
        /// </summary>
        public double LowerLimit { get; set; }

        /// <summary>
        /// 参数上限值
        /// </summary>
        public double UpperLimit { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ParameterItem()
        {
            IsEnabled = false;
            LowerLimit = 0.0;
            UpperLimit = 0.0;
        }

        /// <summary>
        /// 带参数的构造函数
        /// </summary>
        /// <param name="isEnabled">是否启用（0或1）</param>
        /// <param name="lowerLimit">下限值</param>
        /// <param name="upperLimit">上限值</param>
        public ParameterItem(int isEnabled, double lowerLimit, double upperLimit)
        {
            IsEnabled = isEnabled == 1;
            LowerLimit = lowerLimit;
            UpperLimit = upperLimit;
        }

        /// <summary>
        /// 带参数的构造函数
        /// </summary>
        public ParameterItem(bool isEnabled, double lowerLimit, double upperLimit)
        {
            IsEnabled = isEnabled;
            LowerLimit = lowerLimit;
            UpperLimit = upperLimit;
        }

        /// <summary>
        /// 从txt格式字符串解析
        /// </summary>
        /// <param name="txtLine">txt格式的参数行</param>
        /// <returns>解析后的参数项</returns>
        public static ParameterItem FromTxtFormat(string txtLine)
        {
            if (string.IsNullOrWhiteSpace(txtLine))
            {
                return new ParameterItem();
            }

            try
            {
                string[] parts = txtLine.Split(',');
                if (parts.Length >= 3)
                {
                    int enabled = int.Parse(parts[0].Trim());
                    double lower = double.Parse(parts[1].Trim());
                    double upper = double.Parse(parts[2].Trim());

                    return new ParameterItem(enabled, lower, upper);
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"参数格式错误: {txtLine}", ex);
            }

            return new ParameterItem();
        }

        /// <summary>
        /// 转换为txt格式字符串
        /// </summary>
        public string ToTxtFormat()
        {
            int enabledValue = IsEnabled ? 1 : 0;
            return $"{enabledValue},{LowerLimit},{UpperLimit}";
        }

        /// <summary>
        /// 验证参数是否有效
        /// </summary>
        /// <returns>验证结果和错误信息</returns>
        public (bool IsValid, string ErrorMessage) Validate()
        {
            // 如果未启用，不需要验证
            if (!IsEnabled)
            {
                return (true, string.Empty);
            }

            // 检查上限是否大于下限
            if (UpperLimit <= LowerLimit)
            {
                return (false, "上限值必须大于下限值");
            }

            // 检查是否为负数（粗糙度参数通常为正）
            if (LowerLimit < 0 || UpperLimit < 0)
            {
                return (false, "参数值不能为负数");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// 克隆当前参数项
        /// </summary>
        public ParameterItem Clone()
        {
            return new ParameterItem(IsEnabled, LowerLimit, UpperLimit);
        }

        /// <summary>
        /// 重写ToString方法
        /// </summary>
        public override string ToString()
        {
            if (IsEnabled)
            {
                return $"启用, 下限:{LowerLimit}, 上限:{UpperLimit}";
            }
            return "未启用";
        }
    }
}