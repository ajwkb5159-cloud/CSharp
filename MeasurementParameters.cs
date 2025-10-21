using System;
using System.Collections.Generic;

namespace DeviceCommunication.Core.Models
{
    /// <summary>
    /// 测量参数集合 - 包含所有粗糙度参数（Ra, Rz, Rq等）
    /// </summary>
    public class MeasurementParameters
    {
        #region 基本粗糙度参数（R系列）- 对应txt文件中的8个参数

        /// <summary>Ra - 轮廓算术平均偏差</summary>
        public ParameterItem Ra { get; set; }

        /// <summary>Rz - 轮廓最大高度</summary>
        public ParameterItem Rz { get; set; }

        /// <summary>Rq - 轮廓均方根偏差</summary>
        public ParameterItem Rq { get; set; }

        /// <summary>Rt - 轮廓总高度</summary>
        public ParameterItem Rt { get; set; }

        /// <summary>Rp - 轮廓最大峰高</summary>
        public ParameterItem Rp { get; set; }

        /// <summary>Rv - 轮廓最大谷深</summary>
        public ParameterItem Rv { get; set; }

        /// <summary>Rmax - 最大粗糙度</summary>
        public ParameterItem Rmax { get; set; }

        /// <summary>Wt - 波纹度总高度</summary>
        public ParameterItem Wt { get; set; }

        #endregion

        #region 扩展参数（预留，用于完整的47个参数）

        /// <summary>Rsk - 轮廓偏斜度</summary>
        public ParameterItem Rsk { get; set; }

        /// <summary>Rku - 轮廓峰度</summary>
        public ParameterItem Rku { get; set; }

        /// <summary>Rsm - 轮廓单元的平均宽度</summary>
        public ParameterItem Rsm { get; set; }

        /// <summary>Rδc - 轮廓截面深度差</summary>
        public ParameterItem Rdc { get; set; }

        /// <summary>S - 峰的平均间距</summary>
        public ParameterItem S { get; set; }

        /// <summary>HSC - 高点数</summary>
        public ParameterItem Hsc { get; set; }

        /// <summary>RzJIS - 十点平均粗糙度（JIS标准）</summary>
        public ParameterItem RzJis { get; set; }

        // TODO: 其余32个参数待后续扩展...

        #endregion

        /// <summary>
        /// 默认构造函数 - 初始化所有参数为未启用状态
        /// </summary>
        public MeasurementParameters()
        {
            // 初始化基本8个参数
            Ra = new ParameterItem();
            Rz = new ParameterItem();
            Rq = new ParameterItem();
            Rt = new ParameterItem();
            Rp = new ParameterItem();
            Rv = new ParameterItem();
            Rmax = new ParameterItem();
            Wt = new ParameterItem();

            // 初始化扩展参数
            Rsk = new ParameterItem();
            Rku = new ParameterItem();
            Rsm = new ParameterItem();
            Rdc = new ParameterItem();
            S = new ParameterItem();
            Hsc = new ParameterItem();
            RzJis = new ParameterItem();
        }

        /// <summary>
        /// 从txt格式加载参数（解析 Para_xxx,启用,下限,上限）
        /// </summary>
        /// <param name="paramName">参数名（如 "Para_Ra"）</param>
        /// <param name="paramValue">参数值（如 "1,0.0,6.3"）</param>
        public void LoadFromTxtLine(string paramName, string paramValue)
        {
            var item = ParameterItem.FromTxtFormat(paramValue);

            switch (paramName.ToUpper())
            {
                case "PARA_RA":
                    Ra = item;
                    break;
                case "PARA_RZ":
                    Rz = item;
                    break;
                case "PARA_RQ":
                    Rq = item;
                    break;
                case "PARA_RT":
                    Rt = item;
                    break;
                case "PARA_RP":
                    Rp = item;
                    break;
                case "PARA_RV":
                    Rv = item;
                    break;
                case "PARA_RMAX":
                    Rmax = item;
                    break;
                case "PARA_WT":
                    Wt = item;
                    break;
                case "PARA_RSK":
                    Rsk = item;
                    break;
                case "PARA_RKU":
                    Rku = item;
                    break;
                case "PARA_RSM":
                    Rsm = item;
                    break;
                case "PARA_RDC":
                    Rdc = item;
                    break;
                case "PARA_S":
                    S = item;
                    break;
                case "PARA_HSC":
                    Hsc = item;
                    break;
                case "PARA_RZJIS":
                    RzJis = item;
                    break;
                // TODO: 添加其他参数的case
                default:
                    // 未知参数，忽略或记录日志
                    break;
            }
        }

        /// <summary>
        /// 转换为txt格式的行集合（用于保存）
        /// </summary>
        /// <returns>参数行列表</returns>
        public List<string> ToTxtLines()
        {
            var lines = new List<string>();

            // 只保存基本的8个参数
            lines.Add($"Para_Ra,{Ra.ToTxtFormat()}");
            lines.Add($"Para_Rz,{Rz.ToTxtFormat()}");
            lines.Add($"Para_Rq,{Rq.ToTxtFormat()}");
            lines.Add($"Para_Rt,{Rt.ToTxtFormat()}");
            lines.Add($"Para_Rp,{Rp.ToTxtFormat()}");
            lines.Add($"Para_Rv,{Rv.ToTxtFormat()}");
            lines.Add($"Para_Rmax,{Rmax.ToTxtFormat()}");
            lines.Add($"Para_Wt,{Wt.ToTxtFormat()}");

            // 如果需要保存扩展参数，可以在这里添加
            // if (Rsk.IsEnabled) lines.Add($"Para_Rsk,{Rsk.ToTxtFormat()}");
            // ...

            return lines;
        }

        /// <summary>
        /// 获取所有启用的参数数量
        /// </summary>
        public int GetEnabledParameterCount()
        {
            int count = 0;
            if (Ra.IsEnabled) count++;
            if (Rz.IsEnabled) count++;
            if (Rq.IsEnabled) count++;
            if (Rt.IsEnabled) count++;
            if (Rp.IsEnabled) count++;
            if (Rv.IsEnabled) count++;
            if (Rmax.IsEnabled) count++;
            if (Wt.IsEnabled) count++;
            // TODO: 添加其他参数的统计
            return count;
        }

        /// <summary>
        /// 验证所有启用的参数
        /// </summary>
        /// <returns>验证结果和错误信息列表</returns>
        public (bool IsValid, List<string> Errors) Validate()
        {
            var errors = new List<string>();

            // 验证所有参数
            ValidateParameter("Ra", Ra, errors);
            ValidateParameter("Rz", Rz, errors);
            ValidateParameter("Rq", Rq, errors);
            ValidateParameter("Rt", Rt, errors);
            ValidateParameter("Rp", Rp, errors);
            ValidateParameter("Rv", Rv, errors);
            ValidateParameter("Rmax", Rmax, errors);
            ValidateParameter("Wt", Wt, errors);
            // TODO: 添加其他参数的验证

            return (errors.Count == 0, errors);
        }

        /// <summary>
        /// 验证单个参数的辅助方法
        /// </summary>
        private void ValidateParameter(string name, ParameterItem item, List<string> errors)
        {
            if (item.IsEnabled)
            {
                var (isValid, errorMsg) = item.Validate();
                if (!isValid)
                {
                    errors.Add($"{name}: {errorMsg}");
                }
            }
        }

        /// <summary>
        /// 克隆当前参数配置
        /// </summary>
        public MeasurementParameters Clone()
        {
            return new MeasurementParameters
            {
                Ra = Ra.Clone(),
                Rz = Rz.Clone(),
                Rq = Rq.Clone(),
                Rt = Rt.Clone(),
                Rp = Rp.Clone(),
                Rv = Rv.Clone(),
                Rmax = Rmax.Clone(),
                Wt = Wt.Clone(),
                Rsk = Rsk.Clone(),
                Rku = Rku.Clone(),
                Rsm = Rsm.Clone(),
                Rdc = Rdc.Clone(),
                S = S.Clone(),
                Hsc = Hsc.Clone(),
                RzJis = RzJis.Clone()
            };
        }
    }
}