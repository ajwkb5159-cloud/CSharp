using System;
using System.Collections.Generic;

namespace DeviceCommunication.Core.Models
{
    /// <summary>
    /// 测量条件配置
    /// 包含标准、滤波、速度、范围等14个条件
    /// </summary>
    public class MeasurementConditions
    {
        #region 基本测量条件（对应txt中的14个Condition）

        /// <summary>评价标准 (0=JIS1982, 1=JIS2001, 2=ISO1997等)</summary>
        public int Standard { get; set; }

        /// <summary>轮廓类型 (0=R, 1=P, 2=W等)</summary>
        public int Profile { get; set; }

        /// <summary>滤波器类型 (0=无, 1=高斯, 2=2RC等)</summary>
        public int Filter { get; set; }

        /// <summary>截止波长C (-1=未设置, 0=0.08mm, 1=0.25mm, 2=0.8mm, 3=2.5mm, 4=8mm)</summary>
        public int CutoffC { get; set; }

        /// <summary>截止波长S (-1=未设置)</summary>
        public int CutoffS { get; set; }

        /// <summary>截止波长F (-1=未设置)</summary>
        public int CutoffF { get; set; }

        /// <summary>前置长度 (0=无)</summary>
        public int Front { get; set; }

        /// <summary>图案A (-1=未设置)</summary>
        public int MotifA { get; set; }

        /// <summary>图案B (-1=未设置)</summary>
        public int MotifB { get; set; }

        /// <summary>采样长度 (0=自动)</summary>
        public int SampleLength { get; set; }

        /// <summary>测量范围 (0=自动, 1=低, 2=中, 3=高)</summary>
        public int MeasureRange { get; set; }

        /// <summary>测量速度索引 (0~4对应不同速度档位)</summary>
        public int MeasureSpeed { get; set; }

        /// <summary>返回速度索引 (0~7对应不同速度档位)</summary>
        public int ReturnSpeed { get; set; }

        /// <summary>自动返回 (0=关闭, 1=开启)</summary>
        public int AutoReturn { get; set; }

        /// <summary>参数判定规则 (0=无, 1=最大值, 2=16%规则, 3=平均值, 4=S规则)</summary>
        public int ParameterJudgeRule { get; set; }

        #endregion

        #region 速度值（实际速度，非索引）

        /// <summary>实际测量速度值 (mm/s)</summary>
        public double MeaSpeed { get; set; }

        /// <summary>实际返回速度值 (mm/s)</summary>
        public double ReturnSpeedValue { get; set; }

        #endregion

        /// <summary>
        /// 默认构造函数 - 初始化为常用默认值
        /// </summary>
        public MeasurementConditions()
        {
            // 初始化为txt文件中的常见值
            Standard = 1;           // JIS2001
            Profile = 0;            // R轮廓
            Filter = 1;             // 高斯滤波
            CutoffC = 2;            // 0.8mm
            CutoffS = -1;           // 未设置
            CutoffF = -1;           // 未设置
            Front = 0;              // 无前置
            MotifA = -1;            // 未设置
            MotifB = -1;            // 未设置
            SampleLength = 0;       // 自动
            MeasureRange = 0;       // 自动
            MeasureSpeed = 2;       // 中速
            ReturnSpeed = 3;        // 中等返回速度
            AutoReturn = 1;         // 自动返回开启
            ParameterJudgeRule = 0; // 无判定

            MeaSpeed = 1.0;         // 默认测量速度
            ReturnSpeedValue = 5.0; // 默认返回速度
        }

        /// <summary>
        /// 从txt格式加载条件行（解析 Condition_xxx,value 或 Mea_speed,value）
        /// </summary>
        /// <param name="conditionName">条件名（如 "Condition_standard"）</param>
        /// <param name="conditionValue">条件值</param>
        public void LoadFromTxtLine(string conditionName, string conditionValue)
        {
            int intValue;
            double doubleValue;

            switch (conditionName.ToUpper())
            {
                case "CONDITION_STANDARD":
                    if (int.TryParse(conditionValue, out intValue))
                        Standard = intValue;
                    break;

                case "CONDITION_PROFILE":
                    if (int.TryParse(conditionValue, out intValue))
                        Profile = intValue;
                    break;

                case "CONDITION_FILTER":
                    if (int.TryParse(conditionValue, out intValue))
                        Filter = intValue;
                    break;

                case "CONDITION_CUTOFF_C":
                    if (int.TryParse(conditionValue, out intValue))
                        CutoffC = intValue;
                    break;

                case "CONDITION_CUTOFF_S":
                    if (int.TryParse(conditionValue, out intValue))
                        CutoffS = intValue;
                    break;

                case "CONDITION_CUTOFF_F":
                    if (int.TryParse(conditionValue, out intValue))
                        CutoffF = intValue;
                    break;

                case "CONDITION_FRONT":
                    if (int.TryParse(conditionValue, out intValue))
                        Front = intValue;
                    break;

                case "CONDITION_MOTIF_A":
                    if (int.TryParse(conditionValue, out intValue))
                        MotifA = intValue;
                    break;

                case "CONDITION_MOTIF_B":
                    if (int.TryParse(conditionValue, out intValue))
                        MotifB = intValue;
                    break;

                case "CONDITION_SAMPLE_LENGTH":
                    if (int.TryParse(conditionValue, out intValue))
                        SampleLength = intValue;
                    break;

                case "CONDITION_MEASURE_RANGE":
                    if (int.TryParse(conditionValue, out intValue))
                        MeasureRange = intValue;
                    break;

                case "CONDITION_MEASURE_SPEED":
                    if (int.TryParse(conditionValue, out intValue))
                        MeasureSpeed = intValue;
                    break;

                case "CONDITION_MEASURE_RETURN_SPEED":
                    if (int.TryParse(conditionValue, out intValue))
                        ReturnSpeed = intValue;
                    break;

                case "CONDITION_MEASURE_AUTORETURN":
                    if (int.TryParse(conditionValue, out intValue))
                        AutoReturn = intValue;
                    break;

                case "CONDITION_PARAMETER_JUDGERULE":
                    if (int.TryParse(conditionValue, out intValue))
                        ParameterJudgeRule = intValue;
                    break;

                case "MEA_SPEED":
                    if (double.TryParse(conditionValue, out doubleValue))
                        MeaSpeed = doubleValue;
                    break;

                case "RETURN_SPEED":
                    if (double.TryParse(conditionValue, out doubleValue))
                        ReturnSpeedValue = doubleValue;
                    break;

                default:
                    // 未知条件，忽略
                    break;
            }
        }

        /// <summary>
        /// 转换为txt格式的行集合（用于保存）
        /// </summary>
        public List<string> ToTxtLines()
        {
            var lines = new List<string>
            {
                $"Condition_standard,{Standard}",
                $"Condition_profile,{Profile}",
                $"Condition_filter,{Filter}",
                $"Condition_cutoff_c,{CutoffC}",
                $"Condition_cutoff_s,{CutoffS}",
                $"Condition_cutoff_f,{CutoffF}",
                $"Condition_front,{Front}",
                $"Condition_motif_a,{MotifA}",
                $"Condition_motif_b,{MotifB}",
                $"Condition_sample_length,{SampleLength}",
                $"Condition_measure_range,{MeasureRange}",
                $"Condition_measure_speed,{MeasureSpeed}",
                $"Condition_measure_return_speed,{ReturnSpeed}",
                $"Condition_measure_autoreturn,{AutoReturn}",
                $"Condition_parameter_judgerule,{ParameterJudgeRule}",
                $"Mea_speed,{MeaSpeed}",
                $"Return_speed,{ReturnSpeedValue}"
            };

            return lines;
        }

        /// <summary>
        /// 验证测量条件的合法性
        /// </summary>
        public (bool IsValid, List<string> Errors) Validate()
        {
            var errors = new List<string>();

            // 验证测量速度索引范围
            if (MeasureSpeed < 0 || MeasureSpeed > 4)
                errors.Add("测量速度索引超出范围(0-4)");

            // 验证返回速度索引范围
            if (ReturnSpeed < 0 || ReturnSpeed > 7)
                errors.Add("返回速度索引超出范围(0-7)");

            // 验证实际速度值
            if (MeaSpeed <= 0)
                errors.Add("测量速度值必须大于0");

            if (ReturnSpeedValue <= 0)
                errors.Add("返回速度值必须大于0");

            // 验证测量范围
            if (MeasureRange < 0 || MeasureRange > 3)
                errors.Add("测量范围超出范围(0-3)");

            return (errors.Count == 0, errors);
        }

        /// <summary>
        /// 克隆当前测量条件
        /// </summary>
        public MeasurementConditions Clone()
        {
            return new MeasurementConditions
            {
                Standard = this.Standard,
                Profile = this.Profile,
                Filter = this.Filter,
                CutoffC = this.CutoffC,
                CutoffS = this.CutoffS,
                CutoffF = this.CutoffF,
                Front = this.Front,
                MotifA = this.MotifA,
                MotifB = this.MotifB,
                SampleLength = this.SampleLength,
                MeasureRange = this.MeasureRange,
                MeasureSpeed = this.MeasureSpeed,
                ReturnSpeed = this.ReturnSpeed,
                AutoReturn = this.AutoReturn,
                ParameterJudgeRule = this.ParameterJudgeRule,
                MeaSpeed = this.MeaSpeed,
                ReturnSpeedValue = this.ReturnSpeedValue
            };
        }
    }
}