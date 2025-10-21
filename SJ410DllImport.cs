using System;
using System.Runtime.InteropServices;

namespace DeviceCommunication.Core.Protocols
{
    /// <summary>
    /// SJ410 DLL导入封装类
    /// 封装SJDLL.DLL的所有原生函数调用
    /// </summary>
    public static class SJ410DllImport
    {
        private const string DLL_NAME = "SJDLL.DLL";

        /// <summary>
        /// 打开设备连接
        /// </summary>
        /// <param name="machine">机器类型 (1=SJ201, 2=SJ301, 3=SJ410)</param>
        /// <param name="id">设备ID</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJOpen(int machine, int id);

        /// <summary>
        /// 关闭设备连接
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJClose(int id);

        /// <summary>
        /// 设置B曲线模式
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="onoff">开关状态</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJSetBCurve(int id, int onoff);

        /// <summary>
        /// 获取B曲线模式
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="onoff">开关状态</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJGetBCurve(int id, ref int onoff);

        /// <summary>
        /// 设置测量条件
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">条件索引</param>
        /// <param name="cond1">整数条件参数</param>
        /// <param name="cond2">浮点条件参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJSetMeasCondition(int id, int index, ref int cond1, ref double cond2);

        /// <summary>
        /// 获取测量条件
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">条件索引</param>
        /// <param name="ans1">整数返回参数</param>
        /// <param name="ans2">浮点返回参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJGetMeasCondition(int id, int index, ref int ans1, ref double ans2);

        /// <summary>
        /// 设置评价条件
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">条件索引</param>
        /// <param name="mode">模式</param>
        /// <param name="cond1">整数条件参数</param>
        /// <param name="cond2">浮点条件参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJSetEvaCondition(int id, int index, int mode, ref int cond1, ref double cond2);

        /// <summary>
        /// 获取评价条件
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">条件索引</param>
        /// <param name="mode">模式</param>
        /// <param name="ans1">整数返回参数</param>
        /// <param name="ans2">浮点返回参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJGetEvaCondition(int id, int index, int mode, ref int ans1, ref double ans2);

        /// <summary>
        /// 开始测量
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">测量索引 (0=校准, 1=开始, 2=返回)</param>
        /// <param name="cond1">整数条件参数</param>
        /// <param name="cond2">浮点条件参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJMeasStart(int id, int index, ref int cond1, ref double cond2);

        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">状态索引</param>
        /// <param name="ans1">整数返回参数</param>
        /// <param name="ans2">浮点返回参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJGetStatus(int id, int index, ref int ans1, ref double ans2);

        /// <summary>
        /// 设置参数
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">参数索引</param>
        /// <param name="mode">模式</param>
        /// <param name="cond1">整数条件参数</param>
        /// <param name="cond2">浮点条件参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJSetParameter(int id, int index, int mode, ref int cond1, ref double cond2);

        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">参数索引</param>
        /// <param name="mode">模式</param>
        /// <param name="cond1">整数条件参数</param>
        /// <param name="ans1">整数返回参数</param>
        /// <param name="ans2">浮点返回参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJGetParameter(int id, int index, int mode, ref int cond1, ref int ans1, ref double ans2);

        /// <summary>
        /// 获取参数测量结果
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="index">结果索引</param>
        /// <param name="mode">模式</param>
        /// <param name="cond1">整数条件参数</param>
        /// <param name="ans1">整数返回参数</param>
        /// <param name="ans2">浮点返回参数</param>
        /// <param name="ans3">短整型数组返回参数</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJGetParaResult(int id, int index, int mode, ref int cond1, ref int ans1, ref double ans2, short[] ans3);

        /// <summary>
        /// 获取探头位置
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="ans">位置返回值</param>
        /// <returns>错误码，0表示成功</returns>
        [DllImport(DLL_NAME)]
        public static extern int SJGetPosition(int id, ref double ans);

        /// <summary>
        /// 设置其他参数
        /// </summary>
        [DllImport(DLL_NAME)]
        public static extern int SJSetOther(int id, int index, ref int cond1, ref double cond2);

        /// <summary>
        /// 获取其他参数
        /// </summary>
        [DllImport(DLL_NAME)]
        public static extern int SJGetOther(int id, int index, ref int ans1, ref double ans2);

        /// <summary>
        /// 获取测量数据
        /// </summary>
        [DllImport(DLL_NAME)]
        public static extern int SJGetMeasData(int id, int index, ref int cond1, ref int ans1, ref double ans2);

        /// <summary>
        /// 获取评价数据（关键：用于曲线绘制）
        /// </summary>
        [DllImport(DLL_NAME)]
        public static extern int SJGetEvaData(int id, int index, int mode, ref int cond1, ref int ans1, ref double ans2);

        /// <summary>
        /// 获取分析数据
        /// </summary>
        [DllImport(DLL_NAME)]
        public static extern int SJGetAnalysisData(int id, int index, int mode, ref int cond1, ref int ans1, ref double ans2);
        // ========== 状态标志常量 ==========

        /// <summary>
        /// 设备在原点位置
        /// </summary>
        public const int STATUS_ORIGIN_LIMIT = 1;

        /// <summary>
        /// 探头超出行程
        /// </summary>
        public const int STATUS_RUNAWAY_LIMIT = 2;

        /// <summary>
        /// 正在测量中
        /// </summary>
        public const int STATUS_MEASURING = 4;

        /// <summary>
        /// 正在计算中
        /// </summary>
        public const int STATUS_CALCULATION = 8;

        /// <summary>
        /// 轴正在移动
        /// </summary>
        public const int STATUS_AXIS_MOVING = 16;

        /// <summary>
        /// 测量停止
        /// </summary>
        public const int STATUS_MEAS_STOP = 512;
    }
}