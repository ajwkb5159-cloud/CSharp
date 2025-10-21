namespace DeviceCommunication.Core.Enums
{
    /// <summary>
    /// SJ410机器类型
    /// </summary>
    public enum MACHINE_NO
    {
        SJ_201 = 0,
        SJ_301 = 1,
        SJ_410 = 2
    }

    /// <summary>
    /// 访问代码
    /// </summary>
    public enum ACCESS_CODE_NO
    {
        ACCESS_CODE_A = 0,
        ACCESS_CODE_B = 1
    }

    /// <summary>
    /// 测量设置条件
    /// </summary>
    public enum MEASURE_SET_CONDITION_NO
    {
        MEASURE_SET_RANGE = 0,
        MEASURE_SET_RANGE_INDEX = 0,        

        MEASURE_SET_SPEED = 1,
        MEASURE_SET_MEAS_SPEED_INDEX = 1,   

        MEASURE_SET_RETURN_SPEED = 2,
        MEASURE_SET_RETURN_SPEED_INDEX = 2, 

        MEASURE_SET_AUTO_RETURN = 3,
        MEASURE_SET_RUNAWAY = 4
    }

    /// <summary>
    /// 测量索引
    /// </summary>
    public enum MEASURE_INDEX_NO
    {
        MEASURE_INDEX_CALIBRATION = 0,
        MEASURE_INDEX_START = 1,
        MEASURE_INDEX_RETURN = 2
    }

    /// <summary>
    /// 状态编号
    /// </summary>
    public enum STATUS_NO
    {
        STATUS_MAIN = 0
    }

    /// <summary>
    /// 评价标准
    /// </summary>
    public enum EVALUATION_STANDARD_NO
    {
        EVALUATION_STANDARD_JIS1994 = 0,
        EVALUATION_STANDARD_JIS2001 = 1,
        EVALUATION_STANDARD_ISO1997 = 2
    }

    /// <summary>
    /// 评价曲线类型
    /// </summary>
    public enum EVALUATION_CURVE_NO
    {
        EVALUATION_CURVE_R = 0,
        EVALUATION_CURVE_P = 1,
        EVALUATION_CURVE_W = 2
    }

    /// <summary>
    /// 评价滤波器类型
    /// </summary>
    public enum EVALUATION_FILTER_NO
    {
        EVALUATION_FILTER_GAUSS = 0,
        EVALUATION_FILTER_2CR = 1
    }

    /// <summary>
    /// 截止值C
    /// </summary>
    public enum EVALUATION_CUTOFF_C_NO
    {
        EVALUATION_CUTOFF_C_0 = 0,  // 0.25mm
        EVALUATION_CUTOFF_C_1 = 1,  // 0.8mm
        EVALUATION_CUTOFF_C_2 = 2,  // 2.5mm
        EVALUATION_CUTOFF_C_3 = 3,  // 0.8mm (另一种设置)
        EVALUATION_CUTOFF_C_4 = 4   // 8mm
    }

    /// <summary>
    /// 评价设置条件
    /// </summary>
    public enum EVALUATION_SET_CONDITION_NO
    {
        EVALUATION_SET_STANDARD = 0,
        EVALUATION_SET_CURVE = 1,
        EVALUATION_SET_FILTER = 2,
        EVALUATION_SET_CUTOFF_S = 3,
        EVALUATION_SET_CUTOFF_C = 4,
        EVALUATION_SET_CUTOFF_F = 5
    }

    /// <summary>
    /// 参数名称编号
    /// </summary>
    public enum PARAMETER_NAME_NO
    {
        PARAMETER_NAME_RA = 0,
        PARAMETER_NAME_RZ = 1,
        PARAMETER_NAME_RQ = 2,
        PARAMETER_NAME_RT = 3,
        PARAMETER_NAME_RP = 4,
        PARAMETER_NAME_RV = 5,
        PARAMETER_NAME_RSM = 6,
        PARAMETER_NAME_RMAX = 7,
        PARAMETER_NAME_RZ1MAX = 8
    }

    /// <summary>
    /// 参数获取编号
    /// </summary>
    public enum PARAMETER_GET_NO
    {
        PARAMETER_GET_SELECT = 0,
        PARAMETER_GET_ENABLE = 1
    }

    /// <summary>
    /// 参数设置编号
    /// </summary>
    public enum PARAMETER_SET_NO
    {
        PARAMETER_SET_SELECT = 0,
        PARAMETER_SET_RULE = 1,
        PARAMETER_SET_VALUE = 2
    }

    /// <summary>
    /// 参数结果获取编号
    /// </summary>
    public enum PARARESULT_NO
    {
        PARARESULT_GET_NO = 0,
        PARARESULT_GET_RESULT = 1,
        PARARESULT_GET_JUDGE = 2,
        PARARESULT_GET_CUT_FACE = 3
    }

    /// <summary>
    /// 参数判定规则
    /// </summary>
    public enum PARAMETER_RULE_NO
    {
        PARAMETER_RULE_NON = 0,     // 无规则
        PARAMETER_RULE_NONE = 0,    // 无规则（别名）
        PARAMETER_RULE_MAX = 1,     // 最大值规则
        PARAMETER_RULE_16 = 2,      // 16%规则
        PARAMETER_RULE_AVE = 3,     // 平均值规则
        PARAMETER_RULE_AVERAGE = 3, // 平均值规则（别名）
        PARAMETER_RULE_S = 4        // S规则（1s/2s/3s）
    }

    
    /// <summary>
    /// 测量范围
    /// </summary>
    public enum MEASURE_RANGE_NO
    {
        MEASURE_RANGE_AUTO = 0,     // 自动
        MEASURE_RANGE_LOW = 1,      // 低
        MEASURE_RANGE_MID = 2,      // 中
        MEASURE_RANGE_HI = 3        // 高
    }

    /// <summary>
    /// 测量速度
    /// </summary>
    public enum MEASURE_SPEED_NO
    {
        MEASURE_SPEED_0 = 0,    // 极慢
        MEASURE_SPEED_1 = 1,    // 慢
        MEASURE_SPEED_2 = 2,    // 中
        MEASURE_SPEED_3 = 3,    // 快
        MEASURE_SPEED_4 = 4     // 极快
    }

    /// <summary>
    /// 返回速度
    /// </summary>
    public enum MEASURE_RETURN_SPEED_NO
    {
        MEASURE_RETURN_SPEED_0 = 0,
        MEASURE_RETURN_SPEED_1 = 1,
        MEASURE_RETURN_SPEED_2 = 2,
        MEASURE_RETURN_SPEED_3 = 3,
        MEASURE_RETURN_SPEED_4 = 4,
        MEASURE_RETURN_SPEED_5 = 5,
        MEASURE_RETURN_SPEED_6 = 6,
        MEASURE_RETURN_SPEED_7 = 7
    }

    /// <summary>
    /// 测量开关状态
    /// </summary>
    public enum MEASURE_ONOFF
    {
        MEASURE_OFF = 0,    // 关闭
        MEASURE_ON = 1      // 开启
    }
}