using System.Runtime.InteropServices;

namespace SJ410_Manual
{
    public enum MACHINE_NO
    {
        SJ_210,
        SJ_310,
        SJ_410
    }

    public enum B_CURVE_ONOFF_NO
    {
        B_CURVE_OFF,
        B_CURVE_ON
    }

    public enum ACCESS_CODE_NO
    {
        ACCESS_CODE_A,

        ACCESS_CODE_B
        //ACCESS_STATISTICS,							
        //ACCESS_CALIBRATION,							
        //ACCESS_SYSTEM									
    }

    public enum ID_310_410_NO
    {
        ID_O,
        ID_1,
        ID_2,
        ID_3,
        ID_4,
        ID_5,
        ID_6,
        ID_7,
        ID_8,
        ID_9
    }

    public enum MEASURE_INDEX_NO
    {
        MEASURE_INDEX_START,
        MEASURE_INDEX_STOP,
        MEASURE_INDEX_RETURN,
        MEASURE_INDEX_CALIBRATION,
        MEASURE_INDEX_CALIBRATION_UPDATE
    }

    public enum STATUS_NO
    {
        STATUS_MAIN
    }

    public enum MEASURE_SET_CONDITION_NO
    {
        MEASURE_SET_RANGE_INDEX,
        MEASURE_SET_MEAS_SPEED_INDEX,
        MEASURE_SET_RETURN_SPEED_INDEX,
        MEASURE_SET_AUTO_RETURN,
        MEASURE_SET_RUN_AWAY,
        MEASURE_SET_STYLUS
    }

    public enum MEASURE_GET_CONDITION_NO
    {
        MEASURE_GET_TRAVERSE,
        MEASURE_GET_RANGE_INDEX,
        MEASURE_GET_RANGE_MASK,
        MEASURE_GET_SPEED_MASK,
        MEASURE_GET_RANGE_VALUE
    }

    public enum EVALUATION_SET_CONDITION_NO
    {
        EVALUATION_SET_ANY_TRAVERSE,
        EVALUATION_SET_MOTIF_A_LIMIT,
        EVALUATION_SET_MOTIF_B_LIMIT,
        EVALUATION_SET_STANDARD,
        EVALUATION_SET_CURVE,
        EVALUATION_SET_FILTER,
        EVALUATION_SET_FRONT,
        EVALUATION_SET_CUTOFF_S,
        EVALUATION_SET_CUTOFF_C,
        EVALUATION_SET_CUTOFF_MOTIF_A,
        EVALUATION_SET_CUTOFF_MOTIF_B,
        EVALUATION_SET_CUTOFF_F,
        EVALUATION_SET_INTERVAL
    }

    public enum EVALUATION_GET_CONDITION_NO
    {
        EVALUATION_GET_EVA_TRAVERSE,
        EVALUATION_GET_ANY_TRAVERSE,
        EVALUATION_GET_MOTIF_1_TRAVERSE,
        EVALUATION_GET_MOTIF_2_TRAVERSE,
        EVALUATION_GET_MOTIF_3_TRAVERSE,
        EVALUATION_GET_MOTIF_4_TRAVERSE,
        EVALUATION_GET_MOTIF_5_TRAVERSE,
        EVALUATION_GET_MOTIF_A_LIMIT,
        EVALUATION_GET_MOTIF_B_LIMIT,
        EVALUATION_GET_STANDARD,
        EVALUATION_GET_CURVE,
        EVALUATION_GET_FILTER,
        EVALUATION_GET_FRONT,
        EVALUATION_GET_CUTOFF_S,
        EVALUATION_GET_CUTOFF_C,
        EVALUATION_GET_CUTOFF_MOTIF_A,
        EVALUATION_GET_CUTOFF_MOTIF_B,
        EVALUATION_GET_CUTOFF_F,
        EVALUATION_GET_INTERVAL,
        EVALUATION_GET_MEAS_PITCH,
        EVALUATION_GET_STANDARD_MASK,
        EVALUATION_GET_CURVE_MASK,
        EVALUATION_GET_FILTER_MASK,
        EVALUATION_GET_FRONT_MASK,
        EVALUATION_GET_CUTOFF_S_MASK,
        EVALUATION_GET_CUTOFF_C_MASK,
        EVALUATION_GET_CUTOFF_MOTIF_A_MASK,
        EVALUATION_GET_CUTOFF_MOTIF_B_MASK,
        EVALUATION_GET_CUTOFF_F_MASK,
        EVALUATION_GET_INTERVAL_MASK,
        EVALUATION_GET_ANY_TRAVERSE_MASK
    }

    public enum MEASURE_RANGE_NO
    {
        MEASURE_RANGE_AUTO,
        MEASURE_RANGE_LOW,
        MEASURE_RANGE_MID,
        MEASURE_RANGE_HI
    }

    public enum MEASURE_SPEED_NO
    {
        MEASURE_SPEED_0,
        MEASURE_SPEED_1,
        MEASURE_SPEED_2,
        MEASURE_SPEED_3,
        MEASURE_SPEED_4
    }

    public enum MEASURE_RETURN_MODE_NO
    {
        MEASURE_RETURN_MODE_RECOVERY,
        MEASURE_RETURN_MODE_RUN_AWAY,
        MEASURE_RETURN_MODE_RETURN,

        MEASURE_RETURN_MODE_TOTAL
    }

    public enum MEASURE_RETURN_SPEED_NO
    {
        MEASURE_RETURN_SPEED_0,
        MEASURE_RETURN_SPEED_1,
        MEASURE_RETURN_SPEED_2,
        MEASURE_RETURN_SPEED_3,
        MEASURE_RETURN_SPEED_4,
        MEASURE_RETURN_SPEED_5,
        MEASURE_RETURN_SPEED_6
    }

    public enum MEASURE_ONOFF
    {
        MEASURE_OFF,
        MEASURE_ON
    }

    public enum EVALUATION_STANDARD_NO
    {
        EVALUATION_STANDARD_JIS1982,
        EVALUATION_STANDARD_JIS1994,
        EVALUATION_STANDARD_JIS2001,
        EVALUATION_STANDARD_ISO1997,
        EVALUATION_STANDARD_ANSI,
        EVALUATION_STANDARD_VDA,
        EVALUATION_STANDARD_FREE
    }

    public enum EVALUATION_CURVE_NO
    {
        EVALUATION_CURVE_P,
        EVALUATION_CURVE_R,
        EVALUATION_CURVE_W,
        EVALUATION_CURVE_DF,
        EVALUATION_CURVE_R_MOTIF,
        EVALUATION_CURVE_W_MOTIF
    }

    public enum EVALUATION_FILTER_NO
    {
        EVALUATION_FILTER_2CR75,
        EVALUATION_FILTER_2CRPC75,
        EVALUATION_FILTER_GAUSS,
        EVALUATION_FILTER_NON
    }

    public enum EVALUATION_ONOFF
    {
        EVALUATION_OFF,
        EVALUATION_ON
    }

    public enum EVALUATION_CUTOFF_S_NO
    {
        EVALUATION_CUTOFF_S_0,
        EVALUATION_CUTOFF_S_1,
        EVALUATION_CUTOFF_S_2,
        EVALUATION_CUTOFF_S_3
    }

    public enum EVALUATION_CUTOFF_C_NO
    {
        EVALUATION_CUTOFF_C_0,
        EVALUATION_CUTOFF_C_1,
        EVALUATION_CUTOFF_C_2,
        EVALUATION_CUTOFF_C_3,
        EVALUATION_CUTOFF_C_4,
        EVALUATION_CUTOFF_C_5
    }

    public enum EVALUATION_CUTOFF_C_MA_NO
    {
        EVALUATION_CUTOFF_C_MA_0,
        EVALUATION_CUTOFF_C_MA_1,
        EVALUATION_CUTOFF_C_MA_2,
        EVALUATION_CUTOFF_C_MA_3,
        EVALUATION_CUTOFF_C_MA_4
    }

    public enum EVALUATION_CUTOFF_C_MB_NO
    {
        EVALUATION_CUTOFF_C_MB_0,
        EVALUATION_CUTOFF_C_MB_1,
        EVALUATION_CUTOFF_C_MB_2,
        EVALUATION_CUTOFF_C_MB_3,
        EVALUATION_CUTOFF_C_MB_4
    }

    public enum EVALUATION_CUTOFF_F_NO
    {
        EVALUATION_CUTOFF_F_0,
        EVALUATION_CUTOFF_F_1,
        EVALUATION_CUTOFF_F_2,
        EVALUATION_CUTOFF_F_3,
        EVALUATION_CUTOFF_F_4
    }

    public enum EVALUATION_INTERVAL_NO
    {
        EVALUATION_INTERVAL_ANY,
        EVALUATION_INTERVAL_01,
        EVALUATION_INTERVAL_02,
        EVALUATION_INTERVAL_03,
        EVALUATION_INTERVAL_04,
        EVALUATION_INTERVAL_05,
        EVALUATION_INTERVAL_06,
        EVALUATION_INTERVAL_07,
        EVALUATION_INTERVAL_08,
        EVALUATION_INTERVAL_09,
        EVALUATION_INTERVAL_10,
        EVALUATION_INTERVAL_11,
        EVALUATION_INTERVAL_12,
        EVALUATION_INTERVAL_13,
        EVALUATION_INTERVAL_14,
        EVALUATION_INTERVAL_15,
        EVALUATION_INTERVAL_16,
        EVALUATION_INTERVAL_17,
        EVALUATION_INTERVAL_18,
        EVALUATION_INTERVAL_19,
        EVALUATION_INTERVAL_20
    }

    public enum EVALUATION_SAMP_NO
    {
        EVALUATION_SAMP_0,
        EVALUATION_SAMP_1,
        EVALUATION_SAMP_2
    }

    public enum MEASURE_DATA_GET_NO_
    {
        MEASURE_DATA_GET_NO,
        MEASURE_DATA_GET_DATA
    }

    public enum EVALUATION_DATA_GET_NO_
    {
        EVALUATION_DATA_GET_NO,
        EVALUATION_DATA_GET_DATA
    }


    public enum ANALYSIS_DATA_GET_NO
    {
        ANALYSIS_ADC_GET_NO,
        ANALYSIS_ADC_GET_DATA,
        ANALYSIS_BAC_GET_NO,
        ANALYSIS_BAC_GET_DATA
    }

    public enum PARAMETER_NAME_NO
    {
        PARAMETER_NAME_RA,
        PARAMETER_NAME_RQ,
        PARAMETER_NAME_RZ,
        PARAMETER_NAME_RY,
        PARAMETER_NAME_RP,
        PARAMETER_NAME_RV,
        PARAMETER_NAME_R3Z,
        PARAMETER_NAME_RSK,
        PARAMETER_NAME_RKU,
        PARAMETER_NAME_RC,
        PARAMETER_NAME_RPC,
        PARAMETER_NAME_RSM,
        PARAMETER_NAME_S,
        PARAMETER_NAME_HSC,
        PARAMETER_NAME_RZJIS,
        PARAMETER_NAME_RPPI,
        PARAMETER_NAME_RDA,
        PARAMETER_NAME_RDQ,
        PARAMETER_NAME_RLA,
        PARAMETER_NAME_RLQ,
        PARAMETER_NAME_RLO,
        PARAMETER_NAME_RLR,
        PARAMETER_NAME_RMR,
        PARAMETER_NAME_RMRC,
        PARAMETER_NAME_RDC,
        PARAMETER_NAME_HTP,
        PARAMETER_NAME_TP,
        PARAMETER_NAME_RT,
        PARAMETER_NAME_RZ1MAX,
        PARAMETER_NAME_R3ZM,
        PARAMETER_NAME_RPM,
        PARAMETER_NAME_RK,
        PARAMETER_NAME_RPK,
        PARAMETER_NAME_RVK,
        PARAMETER_NAME_MR1,
        PARAMETER_NAME_MR2,
        PARAMETER_NAME_A1,
        PARAMETER_NAME_A2,
        PARAMETER_NAME_VO,
        PARAMETER_NAME_K,
        PARAMETER_NAME_R,
        PARAMETER_NAME_RX,
        PARAMETER_NAME_AR,
        PARAMETER_NAME_W,
        PARAMETER_NAME_WX,
        PARAMETER_NAME_AW,
        PARAMETER_NAME_WTE
    }

    public enum PARAMETER_RULE_NO
    {
        PARAMETER_RULE_NON,
        PARAMETER_RULE_MAX,
        PARAMETER_RULE_16,
        PARAMETER_RULE_AVE,
        PARAMETER_RULE_S
    }

    public enum PARAMETER_SET_NO
    {
        PARAMETER_SET_SELECT,
        PARAMETER_SET_RULE,
        PARAMETER_SET_VALUE
    }

    public enum PARAMETER_GET_NO
    {
        PARAMETER_GET_SELECT,
        PARAMETER_GET_ENABLE
    }

    public enum PARARESULT_NO
    {
        PARARESULT_GET_NO,
        PARARESULT_GET_RESULT,
        PARARESULT_GET_JUDGE,
        PARARESULT_GET_CUT_FACE
    }

    public enum PARARESULT_JUDGE_NO
    {
        PARARESULT_JUDGE_NG_LOW = -2,
        PARARESULT_JUDGE_NG_UP = -1,
        PARARESULT_JUDGE_NON = 0,
        PARARESULT_JUDGE_OK
    }


    public class DllImport
    {
        [DllImport("SJDLL.DLL")]
        public static extern int SJOpen(int machine, int id);

        [DllImport("SJDLL.DLL")]
        public static extern int SJClose(int id);

        [DllImport("SJDLL.DLL")]
        public static extern int SJSetBCurve(int id, int onoff);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetBCurve(int id, ref int onoff);

        [DllImport("SJDLL.DLL")]
        public static extern int SJSetMeasCondition(int id, int index, ref int cond1, ref double cond2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetMeasCondition(int id, int index, ref int ans1, ref double ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJSetEvaCondition(int id, int index, int mode, ref int cond1, ref double cond2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetEvaCondition(int id, int index, int mode, ref int ans1, ref double ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJSetOther(int id, int index, ref int cond1, ref double cond2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetOther(int id, int index, ref int ansd1, ref double ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetParaResult(int id, int index, int mode, ref int cond1, ref int ans1,
            ref double ans2, short[] ans3);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetMeasData(int id, int index, ref int cond1, ref int ans1, ref double ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetEvaData(int id, int index, int mode, ref int cond1, ref int ans1,
            ref double ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetAnalysisData(int id, int index, int mode, ref int cond1, ref int ans1,
            ref double ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJMeasStart(int id, int index, ref int cnd1, ref double cnd2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetStatus(int id, int index, ref int ans1, ref double ans2);
        //public extern static int SJGetStatus(int id, int index, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] int[] ans1, double[] ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJSetParameter(int id, int index, int mode, ref int cond1, ref double cond2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetParameter(int id, int index, int mode, ref int cond1, ref int ans1,
            ref double ans2);

        [DllImport("SJDLL.DLL")]
        public static extern int SJGetPosition(int id, ref double ans);
    }
}