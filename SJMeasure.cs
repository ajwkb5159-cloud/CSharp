using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using ZedGraph;
using MySql.Data.MySqlClient;
using DeviceCommunication.Core.Models;          
using CoreEnums = DeviceCommunication.Core.Enums;
using DeviceCommunication.Core.Protocols;

namespace SJ410_Manual
{
    public class SJMeasure
    {
        MySqlConnection mySqlConnection;
        //public string connectstr = "Data source=localhost; userID=root; password=123456; Database=ea211_new";//2021-4-19 rename dabasename for equator        
        public string connectstr = "Data source=192.168.12.155; userID=sjcon; password=123456; Database=ea211_new; Allow User Variables=True;";

        int machineNum = 0;
        int m1Checkpoint = 0;
        int m2Checkpoint = 0;
        short[] programNo = new short[2];

        string[] partSerial = new string[2] { "", "" };
        string[] checkPointName = new string[5];
        string[] checkPointResult = new string[2];
        string[] checkPointResultJudge = new string[5];
        string[] checkPointItem = new string[5];
        DateTime[] ST = new DateTime[2];
        DateTime[] ET = new DateTime[2];
        string CalibT="";

        public bool[] readyFlag = new bool[2];
        public bool[] busyFlag = new bool[2];
        public bool[] meaErrorFlag = new bool[2];
        public bool masterInFlag;
        public bool masterOutFlag;
        //int[] result_good = new int[2] { 0, 0 };
        //int[] result_bad = new int[2] { 0, 0 };
        //int[] result_none = new int[2] { 0, 0 };
        //int[] result_error = new int[2] { 0, 0 };
        string savepath;
        string filename;
        int ans;
        int[] onoff = new int[2];
        public bool stopflag;
        public bool[] goodflag = new bool[2];
        public bool[] badflag = new bool[2];
        bool[] retestflag = new bool[2];
        //public bool[] errorflag = new bool[2];
        //bool[] setParaErrorflag = new bool[2];
        bool[] MeaErrorflag = new bool[2];
        //bool[]c = new bool[2];
        bool[] getParaErrorflag = new bool[2];
        bool[] endtestErrorflag = new bool[2];
        bool[] endtestGoodflag = new bool[2];
        

        string fullPicturename;

        string CheckPoint_Condition;
        string CheckPoint_Condition1;//add in 2021/5/27 for B curve
        //string standard;
        //string profile;
        //string filter;
        //string length;
        //string range;
        //string speed;
        //string Lf;
        //string Lc;
        //string Ls;
        string[] TestResult = new string[2];
        int[] measResultNo = new int[2];

        int machine = (int)MACHINE_NO.SJ_410;
        int id1 = (int)ID_310_410_NO.ID_O;
        int id2 = (int)ID_310_410_NO.ID_1;
        int m_b_curve = (int)ACCESS_CODE_NO.ACCESS_CODE_A;
        int measure_index = (int)MEASURE_INDEX_NO.MEASURE_INDEX_CALIBRATION;
        int status_index = (int)STATUS_NO.STATUS_MAIN;
        int evaluation_index = (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE;
        int evaluation_standard = -1;
        int evaluation_curve = -1;
        int evaluation_filter = -1;
        int evaluation_front = -1;
        int evaluation_cutoff_s = -1;
        int evaluation_cutoff_c = -1;
        int evaluation_cutoff_f = -1;
        int evaluation_motif_a = -1;
        double motif_a_any;
        double motif_b_any;
        int evaluation_motif_b = -1;
        double evaluation_interval_any;
        double sample_length_any;
        int[] parameter_onoff = new int[50];
        int parameter_judgerule = -1;
        double[] parameter_up = new double[50];
        double[] parameter_down = new double[50];
        int parameter_item_index;
        int measure_item_index;
        int measure_range = -1;
        int measure_speed = -1;
        int measure_return_speed = -1;
        int measure_autoreturn = -1;
        int measure_runaway = -1;
        //int[] conditionInt = new int[15] { -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1 };

        public const int STATUS_ORIGIN_LIMIT = 1;
        const int STATUS_RUNAWAY_LIMIT = 2;
        const int STATUS_MEASURING = 4;
        const int STATUS_CALUCLATION = 8;
        const int STATUS_AXIS_MOVING = 16;
        const int STATUS_PRINTING = 32;
        const int STATUS_CARD_ACCESS = 64;
        const int STATUS_INITLIZING = 128;
        const int STATUS_SDC_OUT = 256;
        const int STATUS_MEAS_STOP = 512;
        const int STATUS_KEY_DISEBLED = 1024;

        const int SJ_NO_ERROR = 0;
        const int SJ_INVALID_ID_NO = -1;
        const int SJ_INVALID_PARAMETER = -2;
        const int SJ_INVALID_OPEN = -3;
        const int SJ_INVALID_CLOSE = -4;
        const int SJ_INVALID_TIME = -5;
        const int SJ_INVALID_WRITE = -6;
        const int SJ_INVALID_READ = -7;
        const int SJ_INVALID_NO_OPEN = -8;
        const int SJ_NOT_SUPPORT_FUNCTION = -9;
        const int SJ_BUSY = -10;
        const int SJ_INVALID_CONDITION = -11;

        //打开设备
        public bool SJ_Open(int id)
        {
                int rtn;
                try
                {
                    rtn = DllImport.SJOpen(machine, id);
                    if (rtn != 0)
                    {
                        //Error
                        MessageBox.Show("SJOpen Error(" + rtn.ToString() + ")");

                        return false;
                    }
                    else
                        return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("SJOpen:" + ex.ToString());
                    return false;
                }
        }
        //校准测量
        public bool Calibration_Measure(int id, string sampleRa)
        {
            //bool MeaErrorflag = false;
            int rtn;
            int[] cond1 = new int[2];
            double[] cond2 = new double[2];
            int[] ans1 = new int[2];
            double[] ans2 = new double[2];

            meaErrorFlag[0] = false;
            readyFlag[0] = true;

            double co;
            string s;
            s = sampleRa;//2.94标准值                        
            bool b = double.TryParse(s, out co);
            cond2[0] = co;
            rtn = DllImport.SJMeasStart(id, measure_index, ref cond1[0], ref cond2[0]);
            if (rtn != 0)
            {
                meaErrorFlag[0] = true;
                readyFlag[0] = false;
                busyFlag[0] = false;
                //MeaErrorflag = true;
                //Error
                MessageBox.Show("SJMeasStart Error(Calib: " + rtn.ToString() + ")");
                SJ_Return(id1);//检出器回原点
                return false;
            }
            else
            {
                //siemensTcpNet.Write("DB903.4100.0", false);//Ready
                //siemensTcpNet.Write("DB903.4100.5", true);//Busy
                readyFlag[0] = false;
                busyFlag[0] = true;
                do
                {
                    rtn = DllImport.SJGetStatus(id, status_index, ref ans1[0], ref ans2[0]);
                    if (rtn != 0)
                    {
                        meaErrorFlag[0] = true;
                        readyFlag[0] = false;
                        busyFlag[0] = false;
                        //MeaErrorflag = true;
                        //Error
                        MessageBox.Show("SJGetStatus Error(" + rtn.ToString() + ")");
                        SJ_Return(id1);//检出器回原点

                        return false;
                    }

                    if ((ans1[0] & STATUS_MEAS_STOP) == STATUS_MEAS_STOP)
                    {
                        break;
                    }
                    ans = 0;
                    if ((ans1[0] & STATUS_MEASURING) == STATUS_MEASURING)
                    {
                        ans = 1;
                    }


                } while (ans == 0);

                do
                {
                    Thread.Sleep(2000);
                    rtn = DllImport.SJGetStatus(id, status_index, ref ans1[0], ref ans2[0]);
                    if (rtn != 0)
                    {
                        meaErrorFlag[0] = true;
                        readyFlag[0] = false;
                        busyFlag[0] = false;
                        //MeaErrorflag = true;
                        //Error
                        MessageBox.Show("SJGetStatus Error(" + rtn.ToString() + ")");
                        SJ_Return(id1);//检出器回原点
                        return false;
                    }
                    ans = 0;
                    if ((ans1[0] & STATUS_MEASURING) == STATUS_MEASURING || (ans1[0] & STATUS_CALUCLATION) == STATUS_CALUCLATION || (ans1[0] & STATUS_AXIS_MOVING) == STATUS_AXIS_MOVING)
                    {
                        ans = 1;
                    }
                } while (ans == 1);

                rtn = DllImport.SJMeasStart(id, (int)MEASURE_INDEX_NO.MEASURE_INDEX_CALIBRATION_UPDATE, ref cond1[0], ref cond2[0]);
                if (rtn != 0)
                {
                    SJ_Return(id1);//检出器回原点
                    //siemensTcpNet.Write("DB903.4100.4", true);//Error
                    //siemensTcpNet.Write("DB903.4100.0", false);//Ready
                    //siemensTcpNet.Write("DB903.4100.5", false);//Busy
                    meaErrorFlag[0] = true;
                    readyFlag[0] = false;
                    busyFlag[0] = false;
                    //MeaErrorflag = true;
                    //ReAliceForm f = new ReAliceForm();
                    //f.setFormTextValue += new setTextValue(reAline_setFormTextValue);
                    //f.ShowDialog();//弹出校准异常提示    
                    return false;
                }
                else
                {
                    SJ_Return(id1);//检出器回原点
                    while (true)
                    {
                        Thread.Sleep(500);
                        rtn = DllImport.SJGetStatus(id, status_index, ref ans1[0], ref ans2[0]);//test in 2022/4/13
                        if (rtn != 0)
                        {
                            meaErrorFlag[0] = true;
                            readyFlag[0] = false;
                            busyFlag[0] = false;
                            //MeaErrorflag = true;
                            //Error
                            MessageBox.Show("SJGetStatus Error(" + rtn.ToString() + ")");
                            SJ_Return(id1);//检出器回原点
                            return false;
                        }
                        else
                        {
                            if (ans1[0] == STATUS_ORIGIN_LIMIT)
                            {
                                break;
                            }
                        }
                    }
                    

                    DateTime dt = DateTime.Now;
                    //siemensTcpNet.Write("DB903.4100.1", true);//MasterOut
                    //siemensTcpNet.Write("DB903.4100.0", true);//Ready
                    //siemensTcpNet.Write("DB903.4100.5", false);//Busy
                    masterOutFlag = true;
                    readyFlag[0] = true;
                    busyFlag[0] = false;
                    //CalibT = dt.ToString();
                    //siemensTcpNet.Write("DB903.4140.0", CalibT);
                    //string CalibTime = dt.ToString() + " 校准完成";
                    //Calibration_Log(CalibTime);
                    //MeaErrorflag = false;
                    return true;
                }
            }

        }
        //校准记录文件
        private void Calibration_Log(string msg)
        {

            try
            {
                FileStream fs = null;
                string filename = Directory.GetCurrentDirectory() + "\\log.txt";
                FileInfo fileInfo = new FileInfo(filename);
                if (!fileInfo.Exists)
                {
                    fs = new FileStream(filename, FileMode.Create);
                }
                else
                {
                    fs = new FileStream(filename, FileMode.Append);
                }
                StreamWriter sw = new StreamWriter(fs);
                sw.WriteLine(msg);
                sw.Flush();
                sw.Close();
                fs.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("粗糙度：" + ex.Message);
            }
        }

        /// <summary>
        /// 从MeasurementTask对象设置测量参数和条件（新方法）
        /// </summary>
        /// <param name="id">设备ID</param>
        /// <param name="task">测量任务对象</param>
        /// <returns>设置是否成功</returns>
        public bool SJ_SetParametersFromTask(int id, MeasurementTask task)
        {
            if (task == null)
            {
                MessageBox.Show("任务对象为空！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                // 设置B曲线模式
                int rtn = SJ410DllImport.SJSetBCurve(id, m_b_curve);
                if (rtn != 0)
                {
                    MessageBox.Show($"设置B曲线失败，错误码：{rtn}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // 设置评价条件
                if (!SetEvaluationConditionsFromTask(id, task.Conditions))
                {
                    MessageBox.Show("设置评价条件失败！", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // 设置测量条件
                if (!SetMeasurementConditionsFromTask(id, task.Conditions))
                {
                    MessageBox.Show("设置测量条件失败！", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // 设置测量参数
                if (!SetMeasurementParametersFromTask(id, task.Parameters))
                {
                    MessageBox.Show("设置测量参数失败！", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置任务参数异常: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 从任务对象设置评价条件
        /// </summary>
        private bool SetEvaluationConditionsFromTask(int id, MeasurementConditions conditions)
        {
            try
            {
                int cond1 = 0;
                double cond2 = 0.0;
                int rtn;

                // 设置标准
                cond1 = conditions.Standard;
                rtn = SJ410DllImport.SJSetEvaCondition(id,
                    (int)CoreEnums.EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD,
                    m_b_curve, ref cond1, ref cond2);
                if (rtn != 0) return false;

                // 设置曲线类型
                cond1 = conditions.Profile;
                rtn = SJ410DllImport.SJSetEvaCondition(id,
                    (int)CoreEnums.EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE,
                    m_b_curve, ref cond1, ref cond2);
                if (rtn != 0) return false;

                // 设置滤波器
                cond1 = conditions.Filter;
                rtn = SJ410DllImport.SJSetEvaCondition(id,
                    (int)CoreEnums.EVALUATION_SET_CONDITION_NO.EVALUATION_SET_FILTER,
                    m_b_curve, ref cond1, ref cond2);
                if (rtn != 0) return false;

                // 设置截止波长C
                if (conditions.CutoffC >= 0)
                {
                    cond1 = conditions.CutoffC;
                    rtn = SJ410DllImport.SJSetEvaCondition(id,
                        (int)CoreEnums.EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_C,
                        m_b_curve, ref cond1, ref cond2);
                    if (rtn != 0) return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置评价条件异常: {ex.Message}", "错误");
                return false;
            }
        }

        /// <summary>
        /// 从任务对象设置测量条件
        /// </summary>
        private bool SetMeasurementConditionsFromTask(int id, MeasurementConditions conditions)
        {
            try
            {
                int cond1 = 0;
                double cond2 = 0.0;
                int rtn;

                // 设置测量范围
                cond1 = conditions.MeasureRange;
                rtn = SJ410DllImport.SJSetMeasCondition(id,
                    (int)CoreEnums.MEASURE_SET_CONDITION_NO.MEASURE_SET_RANGE_INDEX,
                    ref cond1, ref cond2);
                if (rtn != 0) return false;

                // 设置测量速度
                cond1 = conditions.MeasureSpeed;
                rtn = SJ410DllImport.SJSetMeasCondition(id,
                    (int)CoreEnums.MEASURE_SET_CONDITION_NO.MEASURE_SET_MEAS_SPEED_INDEX,
                    ref cond1, ref cond2);
                if (rtn != 0) return false;

                // 设置返回速度
                cond1 = conditions.ReturnSpeed;
                rtn = SJ410DllImport.SJSetMeasCondition(id,
                    (int)CoreEnums.MEASURE_SET_CONDITION_NO.MEASURE_SET_RETURN_SPEED_INDEX,
                    ref cond1, ref cond2);
                if (rtn != 0) return false;

                // 设置自动返回
                cond1 = conditions.AutoReturn;
                rtn = SJ410DllImport.SJSetMeasCondition(id,
                    (int)CoreEnums.MEASURE_SET_CONDITION_NO.MEASURE_SET_AUTO_RETURN,
                    ref cond1, ref cond2);
                if (rtn != 0) return false;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置测量条件异常: {ex.Message}", "错误");
                return false;
            }
        }

        /// <summary>
        /// 从任务对象设置测量参数
        /// </summary>
        private bool SetMeasurementParametersFromTask(int id, MeasurementParameters parameters)
        {
            try
            {
                int cond1 = 0;
                double cond2 = 0.0;
                int rtn;

                // 设置参数判定规则
                cond1 = 0;
                rtn = SJ410DllImport.SJSetParameter(id,
                    (int)CoreEnums.PARAMETER_SET_NO.PARAMETER_SET_RULE,
                    (int)CoreEnums.PARAMETER_RULE_NO.PARAMETER_RULE_NON,
                    ref cond1, ref cond2);
                if (rtn != 0) return false;

                // 使用Core的枚举设置参数
                if (!SetSingleParameterCore(id, CoreEnums.PARAMETER_NAME_NO.PARAMETER_NAME_RA, parameters.Ra))
                    return false;

                if (!SetSingleParameterCore(id, CoreEnums.PARAMETER_NAME_NO.PARAMETER_NAME_RZ, parameters.Rz))
                    return false;

                if (!SetSingleParameterCore(id, CoreEnums.PARAMETER_NAME_NO.PARAMETER_NAME_RQ, parameters.Rq))
                    return false;

                if (!SetSingleParameterCore(id, CoreEnums.PARAMETER_NAME_NO.PARAMETER_NAME_RT, parameters.Rt))
                    return false;

                if (!SetSingleParameterCore(id, CoreEnums.PARAMETER_NAME_NO.PARAMETER_NAME_RP, parameters.Rp))
                    return false;

                if (!SetSingleParameterCore(id, CoreEnums.PARAMETER_NAME_NO.PARAMETER_NAME_RV, parameters.Rv))
                    return false;

                if (!SetSingleParameterCore(id, CoreEnums.PARAMETER_NAME_NO.PARAMETER_NAME_RMAX, parameters.Rmax))
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置测量参数异常: {ex.Message}", "错误");
                return false;
            }
        }

        /// <summary>
        /// 设置单个参数（使用Core枚举）
        /// </summary>
        private bool SetSingleParameterCore(int id, CoreEnums.PARAMETER_NAME_NO paramName, ParameterItem paramItem)
        {
            try
            {
                int cond1 = 0;
                double cond2 = 0.0;
                int rtn;

                // 检查当前状态
                int ans1 = 0;
                double ans2 = 0.0;
                rtn = SJ410DllImport.SJGetParameter(id,
                    (int)CoreEnums.PARAMETER_GET_NO.PARAMETER_GET_SELECT,
                    (int)paramName, ref cond1, ref ans1, ref ans2);

                if (paramItem.IsEnabled)
                {
                    // 启用参数
                    cond1 = 1;
                    rtn = SJ410DllImport.SJSetParameter(id,
                        (int)CoreEnums.PARAMETER_SET_NO.PARAMETER_SET_SELECT,
                        (int)paramName, ref cond1, ref cond2);
                    if (rtn != 0) return false;

                    // 设置上限
                    cond1 = 0;
                    cond2 = paramItem.UpperLimit;
                    rtn = SJ410DllImport.SJSetParameter(id,
                        (int)CoreEnums.PARAMETER_SET_NO.PARAMETER_SET_VALUE,
                        (int)paramName, ref cond1, ref cond2);
                    if (rtn != 0) return false;
                }
                else
                {
                    // 禁用参数
                    if (ans1 == 1)
                    {
                        cond1 = 0;
                        rtn = SJ410DllImport.SJSetParameter(id,
                            (int)CoreEnums.PARAMETER_SET_NO.PARAMETER_SET_SELECT,
                            (int)paramName, ref cond1, ref cond2);
                        if (rtn != 0) return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置参数 {paramName} 失败: {ex.Message}", "错误");
                return false;
            }
        }

        /// <summary>
        /// 设置单个测量参数
        /// </summary>
        private bool SetSingleParameter(int id, PARAMETER_NAME_NO paramName, ParameterItem paramItem)
        {
            try
            {
                int cond1 = 0;
                double cond2 = 0.0;
                int rtn;

                // 先检查参数当前是否启用
                int ans1 = 0;
                double ans2 = 0.0;
                rtn = SJ410DllImport.SJGetParameter(id,
                    (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT,
                    (int)paramName, ref cond1, ref ans1, ref ans2);

                if (paramItem.IsEnabled)
                {
                    // 启用参数
                    cond1 = 1; // 启用
                    rtn = SJ410DllImport.SJSetParameter(id,
                        (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT,
                        (int)paramName, ref cond1, ref cond2);
                    if (rtn != 0) return false;

                    // 设置上下限
                    cond1 = 0;
                    cond2 = paramItem.UpperLimit; // 上限
                    double lowerLimit = paramItem.LowerLimit; // 下限

                    rtn = SJ410DllImport.SJSetParameter(id,
                        (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE,
                        (int)paramName, ref cond1, ref cond2);
                    if (rtn != 0) return false;
                }
                else
                {
                    // 如果参数当前是启用的，需要禁用它
                    if (ans1 == 1)
                    {
                        cond1 = 0; // 禁用
                        rtn = SJ410DllImport.SJSetParameter(id,
                            (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT,
                            (int)paramName, ref cond1, ref cond2);
                        if (rtn != 0) return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"设置参数 {paramName} 失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        //配方参数调用
        public bool Import_Para(string DMI,  out int[] conditionInt,  out double[] conditionDouble, out string[] conditionStr, out int[] parameter_onoff, out double[] parameter_up, out double[] parameter_down)
        {
            mySqlConnection = new MySqlConnection(connectstr);
            bool ImportErrorFlag = false;
            conditionInt = new int[15] { -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1 };
            conditionDouble = new double[10];
            conditionStr = new string[15];
            parameter_onoff = new int[50];
            parameter_up = new double[50];
            parameter_down = new double[50];
            //condition[] 0- 1-standard 2-profile 3-filter 4-Lf 5-Lc 6-Ls 7-motif_a_any 8-motif_b_any 9-sample_length_any 10-measure_front 11-measure_speed 12-measure_range 13-parameter_judgerule 

            //Int16 DMI = read_int_DB903_4098;//modify in 2021/5/27

            try
            {
                mySqlConnection.Open();
                string sql = "select * from sjprogram where program_num='" + DMI + "'";

                MySqlCommand command = new MySqlCommand(sql, mySqlConnection);
                MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    savepath = reader.GetString(reader.GetOrdinal("file_path"));
                    //savepath.Replace("/", "\\");
                }
                reader.Dispose();
            }
            catch (Exception ex)
            {
                ImportErrorFlag = true;
                MessageBox.Show("粗糙度：" + ex.Message);
                return ImportErrorFlag;
            }
            finally
            {
                mySqlConnection.Close();
                mySqlConnection.Dispose();
            }
            if (savepath != null)
            {
                FileStream fs1 = new FileStream(savepath, FileMode.Open, FileAccess.Read);
                StreamReader sr1 = new StreamReader(fs1, Encoding.Default);
                string allstr = sr1.ReadToEnd();//modify in 2020/5/21
                if (allstr.Contains("cutoff_f"))
                {
                    conditionStr[4] = "";
                }
                else
                {
                    conditionStr[4] = null;
                    conditionInt[4] = -1;
                }
                if (allstr.Contains("cutoff_c"))
                    conditionStr[5] = "";
                else
                {
                    conditionStr[5] = null;
                    conditionInt[5] = -1;
                }
                fs1.Close();
                sr1.Close();
                FileStream fs = new FileStream(savepath, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs, Encoding.Default);
                while (true)
                {
                    string strLine = sr.ReadLine();
                    if (strLine == null)
                    {
                        break;
                    }
                    string[] eachLine = strLine.Split(',');
                    string[] str = new string[10];
                    for (int j = 0; j < eachLine.Length; j++)
                    {
                        str[j] = eachLine[j];
                    }
                    if (strLine.Contains("BCurve"))
                    {
                        if (str[1].Contains("OFF"))
                        {
                            conditionInt[0] = 0;
                        }
                        else
                        {
                            conditionInt[0] = 1;
                        }
                    }
                    else if (strLine.Contains("standard"))
                    {
                        if (str[1].Contains("1982"))
                        {
                            conditionInt[1] = 0;
                            conditionStr[1] = "JIS1982";
                        }
                        else if (str[1].Contains("1994"))
                        {
                            conditionInt[1] = 1;
                            conditionStr[1] = "JIS1994";
                        }
                        else if (str[1].Contains("2001"))
                        {
                            conditionInt[1] = 2;
                            conditionStr[1] = "JIS2001";
                        }
                        else if (str[1].Contains("1997"))
                        {
                            conditionInt[1] = 3;
                            conditionStr[1] = "ISO1997";
                        }
                        else if (str[1].Contains("ANSI"))
                        {
                            conditionInt[1] = 4;
                            conditionStr[1] = "ANSI";
                        }
                        else if (str[1].Contains("VDA"))
                        {
                            conditionInt[1] = 5;
                            conditionStr[1] = "VDA";
                        }
                        else if (str[1].Contains("Free"))
                        {
                            conditionInt[1] = 6;
                            conditionStr[1] = "Free";
                        }
                    }
                    else if (strLine.Contains("profile"))
                    {
                        if (str[1] == "P")
                        {
                            conditionInt[2] = 0;
                            conditionStr[2] = "P";
                        }
                        else if (str[1] == "R")
                        {
                            conditionInt[2] = 1;
                            conditionStr[2] = "R";
                        }
                        else if (str[1] == "W")
                        {
                            conditionInt[2] = 5;
                            conditionStr[2] = "W";
                        }
                        else if (str[1].Contains("DF"))
                        {
                            conditionInt[2] = 2;
                            conditionStr[2] = "DF";
                        }
                        else if (str[1].Contains("R-Motif"))
                        {
                            conditionInt[2] = 3;
                            conditionStr[2] = "R-Motif";
                        }
                        else if (str[1].Contains("W-Motif"))
                        {
                            conditionInt[2] = 4;
                            conditionStr[2] = "W-Motif";
                        }

                    }
                    else if (strLine.Contains("filter"))
                    {
                        if (str[1].Contains("2CR75"))
                        {
                            conditionInt[3] = 0;
                            conditionStr[3] = "2CR75";
                        }
                        else if (str[1].Contains("PC75"))
                        {
                            conditionInt[3] = 1;
                            conditionStr[3] = "PC75";
                        }
                        else if (str[1].Contains("GAUSS"))
                        {
                            conditionInt[3] = 2;
                            conditionStr[3] = "GAUSS";
                        }
                        else if (str[1].Contains("NONE"))
                        {
                            conditionInt[3] = 3;
                            conditionStr[3] = "NONE";
                        }

                    }
                    else if (strLine.Contains("cutoff_f"))
                    {
                        if (str[1] == "0.25")
                        {
                            conditionInt[4] = 0;
                            conditionStr[4] = "Lf=0.25mm";
                        }
                        else if (str[1] == "0.8")
                        {
                            conditionInt[4] = 1;
                            conditionStr[4] = "Lf=0.8mm";
                        }
                        else if (str[1] == "2.5")
                        {
                            conditionInt[4] = 2;
                            conditionStr[4] = "Lf=2.5mm";
                        }
                        else if (str[1] == "8")
                        {
                            conditionInt[4] = 3;
                            conditionStr[4] = "Lf=8mm";
                        }
                        else if (str[1] == "NONE")
                        {
                            conditionInt[4] = 4;
                            conditionStr[4] = "Lf=NONE";
                        }
                    }
                    else if (strLine.Contains("cutoff_c"))
                    {
                        if (str[1] == "0.08")
                        {
                            conditionInt[5] = 0;
                            conditionStr[5] = "Lc=0.08mm";
                        }
                        else if (str[1] == "0.25")
                        {
                            conditionInt[5] = 1;
                            conditionStr[5] = "Lc=0.25mm";

                        }
                        else if (str[1] == "0.8")
                        {
                            conditionInt[5] = 2;
                            conditionStr[5] = "Lc=0.8mm";
                        }
                        else if (str[1] == "2.5")
                        {
                            conditionInt[5] = 3;
                            conditionStr[5] = "Lc=2.5mm";
                        }
                        else if (str[1] == "8")
                        {
                            conditionInt[5] = 4;
                            conditionStr[5] = "Lc=8mm";
                        }
                        else if (str[1] == "25")
                        {
                            conditionInt[5] = 5;
                            conditionStr[5] = "Lc=25mm";
                        }
                    }
                    else if (strLine.Contains("cutoff_s"))
                    {
                        if (str[1].Contains("2.5"))
                        {
                            conditionInt[6] = 0;
                            conditionStr[6] = "Ls=2.5um";
                        }
                        else if (str[1].Contains("8"))
                        {
                            conditionInt[6] = 1;
                            conditionStr[6] = "Ls=8um";
                        }
                        else if (str[1].Contains("25"))
                        {
                            conditionInt[6] = 2;
                            conditionStr[6] = "Ls=25um";
                        }
                        else if (str[1].Contains("NONE"))
                        {
                            conditionInt[6] = 3;
                            conditionStr[6] = "Ls=NONE";
                        }
                    }
                    else if (strLine.Contains("MotifA"))
                    {
                        if (str[0].Contains("MotifA_any"))
                        {
                            conditionDouble[0] = double.Parse(str[1]);
                            conditionInt[7] = 0;// (int)motif_a_any;
                        }
                        else
                        {
                            if (str[1].Contains("0.02"))
                            {
                                conditionInt[7] = 1;
                            }
                            else if (str[1].Contains("0.1"))
                            {
                                conditionInt[7] = 2;
                            }
                            else if (str[1].Contains("0.5"))
                            {
                                conditionInt[7] = 3;
                            }
                            else if (str[1].Contains("2.5"))
                            {
                                conditionInt[7] = 4;
                            }
                        }

                    }
                    else if (strLine.Contains("MotifB"))
                    {
                        if (str[0].Contains("MotifB_any"))
                        {
                            conditionDouble[1] = double.Parse(str[1]);
                            conditionInt[8] = 4;//(int)motif_a_any;
                        }
                        else
                        {
                            if (str[1].Contains("0.1"))
                            {
                                conditionInt[8] = 1;
                            }
                            else if (str[1].Contains("0.5"))
                            {
                                conditionInt[8] = 2;
                            }
                            else if (str[1] == "2.5")
                            {
                                conditionInt[8] = 3;
                            }
                            else if (str[1].Contains("12.5"))
                            {
                                conditionInt[8] = 4;
                            }
                        }

                    }
                    else if (strLine.Contains("sample_any"))
                    {
                        conditionDouble[2] = double.Parse(str[1]);
                        //evaluation_interval_any = sample_length_any;
                        conditionStr[9] = "Lt=" + conditionDouble[2].ToString() + "mm";
                    }
                    else if (strLine.Contains("front"))
                    {
                        if (str[1].Contains("OFF"))
                        {
                            conditionInt[10] = 0;
                        }
                        else if (str[1].Contains("ON"))
                        {
                            conditionInt[10] = 1;
                        }
                    }

                    else if (strLine.Contains("Mea_speed"))
                    {
                        if (str[1] == "0.05")
                        {
                            conditionInt[11] = 0;
                            conditionStr[11] = "Vt=0.05mm/s";
                        }
                        else if (str[1] == "0.1")
                        {
                            conditionInt[11] = 1;
                            conditionStr[11] = "Vt=0.1mm/s";
                        }
                        else if (str[1] == "0.2")
                        {
                            conditionInt[11] = 2;
                            conditionStr[11] = "Vt=0.2mm/s";
                        }
                        else if (str[1] == "0.5")
                        {
                            conditionInt[11] = 3;
                            conditionStr[11] = "Vt=0.5mm/s";
                        }
                        else if (str[1] == "1.0")
                        {
                            conditionInt[11] = 4;
                            conditionStr[11] = "Vt=1.0mm/s";
                        }

                    }
                    else if (strLine.Contains("Mea_range"))
                    {
                        if (str[1] == "AUTO")
                        {
                            conditionInt[12] = 0;
                            conditionStr[12] = "AUTO";
                        }
                        else if (str[1] == "800")
                        {
                            conditionInt[12] = 1;
                            conditionStr[12] = "800um";
                        }
                        else if (str[1] == "80")
                        {
                            conditionInt[12] = 2;
                            conditionStr[12] = "80um";
                        }
                        else if (str[1] == "8")
                        {
                            conditionInt[12] = 3;
                            conditionStr[12] = "8um";
                        }
                    }

                    //参数
                    #region
                    else if (strLine.Contains("judgerule"))
                    {
                        if (str[1] == "NONE")
                        {
                            conditionInt[13] = 0;
                        }
                        else if (str[1] == "MAX")
                        {
                            conditionInt[13] = 1;
                        }
                        else if (str[1] == "16%")
                        {
                            conditionInt[13] = 2;
                        }
                        else if (str[1] == "AVERAGE")
                        {
                            conditionInt[13] = 3;
                        }
                        else if (str[1] == "1s" || str[1] == "2s" || str[1] == "3s")
                        {
                            conditionInt[13] = 4;
                        }
                    }
                    else if (str[0] == "Para_Ra")
                    {
                        parameter_onoff[0] = int.Parse(str[1]);
                        parameter_down[0] = double.Parse(str[2]);
                        parameter_up[0] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_Rq")
                    {
                        parameter_onoff[1] = int.Parse(str[1]);
                        parameter_down[1] = double.Parse(str[2]);
                        parameter_up[1] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_Rz")
                    {
                        parameter_onoff[2] = int.Parse(str[1]);
                        parameter_down[2] = double.Parse(str[2]);
                        parameter_up[2] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_Ry")
                    {
                        parameter_onoff[3] = int.Parse(str[1]);
                        parameter_down[3] = double.Parse(str[2]);
                        parameter_up[3] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_Rp")
                    {
                        parameter_onoff[4] = int.Parse(str[1]);
                        parameter_down[4] = double.Parse(str[2]);
                        parameter_up[4] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_Rv")
                    {
                        parameter_onoff[5] = int.Parse(str[1]);
                        parameter_down[5] = double.Parse(str[2]);
                        parameter_up[5] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_R3z")
                    {
                        parameter_onoff[6] = int.Parse(str[1]);
                        parameter_down[6] = double.Parse(str[2]);
                        parameter_up[6] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rsk"))
                    {
                        parameter_onoff[7] = int.Parse(str[1]);
                        parameter_down[7] = double.Parse(str[2]);
                        parameter_up[7] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rku"))
                    {
                        parameter_onoff[8] = int.Parse(str[1]);
                        parameter_down[8] = double.Parse(str[2]);
                        parameter_up[8] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rc"))
                    {
                        parameter_onoff[9] = int.Parse(str[1]);
                        parameter_down[9] = double.Parse(str[2]);
                        parameter_up[9] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RPc"))
                    {
                        parameter_onoff[10] = int.Parse(str[1]);
                        parameter_down[10] = double.Parse(str[2]);
                        parameter_up[10] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RSm"))
                    {
                        parameter_onoff[11] = int.Parse(str[1]);
                        parameter_down[11] = double.Parse(str[2]);
                        parameter_up[11] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_S"))
                    {
                        parameter_onoff[12] = int.Parse(str[1]);
                        parameter_down[12] = double.Parse(str[2]);
                        parameter_up[12] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_HSC"))
                    {
                        parameter_onoff[13] = int.Parse(str[1]);
                        parameter_down[13] = double.Parse(str[2]);
                        parameter_up[13] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RzJIS"))
                    {
                        parameter_onoff[14] = int.Parse(str[1]);
                        parameter_down[14] = double.Parse(str[2]);
                        parameter_up[14] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rppi"))
                    {
                        parameter_onoff[15] = int.Parse(str[1]);
                        parameter_down[15] = double.Parse(str[2]);
                        parameter_up[15] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RDa"))
                    {
                        parameter_onoff[16] = int.Parse(str[1]);
                        parameter_down[16] = double.Parse(str[2]);
                        parameter_up[16] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RDq"))
                    {
                        parameter_onoff[17] = int.Parse(str[1]);
                        parameter_down[17] = double.Parse(str[2]);
                        parameter_up[17] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RLa"))
                    {
                        parameter_onoff[18] = int.Parse(str[1]);
                        parameter_down[18] = double.Parse(str[2]);
                        parameter_up[18] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RLq"))
                    {
                        parameter_onoff[19] = int.Parse(str[1]);
                        parameter_down[19] = double.Parse(str[2]);
                        parameter_up[19] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RLo"))
                    {
                        parameter_onoff[20] = int.Parse(str[1]);
                        parameter_down[20] = double.Parse(str[2]);
                        parameter_up[20] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_RLr"))
                    {
                        parameter_onoff[21] = int.Parse(str[1]);
                        parameter_down[21] = double.Parse(str[2]);
                        parameter_up[21] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_Rmr")
                    {
                        parameter_onoff[22] = int.Parse(str[1]);
                        parameter_down[22] = double.Parse(str[2]);
                        parameter_up[22] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rmrc"))
                    {
                        parameter_onoff[23] = int.Parse(str[1]);
                        parameter_down[23] = double.Parse(str[2]);
                        parameter_up[23] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rdc"))
                    {
                        parameter_onoff[24] = int.Parse(str[1]);
                        parameter_down[24] = double.Parse(str[2]);
                        parameter_up[24] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Htp"))
                    {
                        parameter_onoff[25] = int.Parse(str[1]);
                        parameter_down[25] = double.Parse(str[2]);
                        parameter_up[25] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_tp"))
                    {
                        parameter_onoff[26] = int.Parse(str[1]);
                        parameter_down[26] = double.Parse(str[2]);
                        parameter_up[26] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rt"))
                    {
                        parameter_onoff[27] = int.Parse(str[1]);
                        parameter_down[27] = double.Parse(str[2]);
                        parameter_up[27] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rmax"))
                    {
                        parameter_onoff[28] = int.Parse(str[1]);
                        parameter_down[28] = double.Parse(str[2]);
                        parameter_up[28] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_R3zm"))
                    {
                        parameter_onoff[29] = int.Parse(str[1]);
                        parameter_down[29] = double.Parse(str[2]);
                        parameter_up[29] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rpm"))
                    {
                        parameter_onoff[30] = int.Parse(str[1]);
                        parameter_down[30] = double.Parse(str[2]);
                        parameter_up[30] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_Rk")
                    {
                        parameter_onoff[31] = int.Parse(str[1]);
                        parameter_down[31] = double.Parse(str[2]);
                        parameter_up[31] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rpk"))
                    {
                        parameter_onoff[32] = int.Parse(str[1]);
                        parameter_down[32] = double.Parse(str[2]);
                        parameter_up[32] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rvk"))
                    {
                        parameter_onoff[33] = int.Parse(str[1]);
                        parameter_down[33] = double.Parse(str[2]);
                        parameter_up[33] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Mr1"))
                    {
                        parameter_onoff[34] = int.Parse(str[1]);
                        parameter_down[34] = double.Parse(str[2]);
                        parameter_up[34] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Mr2"))
                    {
                        parameter_onoff[35] = int.Parse(str[1]);
                        parameter_down[35] = double.Parse(str[2]);
                        parameter_up[35] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_A1"))
                    {
                        parameter_onoff[36] = int.Parse(str[1]);
                        parameter_down[36] = double.Parse(str[2]);
                        parameter_up[36] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_A2"))
                    {
                        parameter_onoff[37] = int.Parse(str[1]);
                        parameter_down[37] = double.Parse(str[2]);
                        parameter_up[37] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Vo"))
                    {
                        parameter_onoff[38] = int.Parse(str[1]);
                        parameter_down[38] = double.Parse(str[2]);
                        parameter_up[38] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_K")
                    {
                        parameter_onoff[39] = int.Parse(str[1]);
                        parameter_down[39] = double.Parse(str[2]);
                        parameter_up[39] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_R")
                    {
                        parameter_onoff[40] = int.Parse(str[1]);
                        parameter_down[40] = double.Parse(str[2]);
                        parameter_up[40] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Rx"))
                    {
                        parameter_onoff[41] = int.Parse(str[1]);
                        parameter_down[41] = double.Parse(str[2]);
                        parameter_up[41] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_AR"))
                    {
                        parameter_onoff[42] = int.Parse(str[1]);
                        parameter_down[42] = double.Parse(str[2]);
                        parameter_up[42] = double.Parse(str[3]);

                    }
                    else if (str[0] == "Para_W")
                    {
                        parameter_onoff[43] = int.Parse(str[1]);
                        parameter_down[43] = double.Parse(str[2]);
                        parameter_up[43] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Wx"))
                    {
                        parameter_onoff[44] = int.Parse(str[1]);
                        parameter_down[44] = double.Parse(str[2]);
                        parameter_up[44] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_AW"))
                    {
                        parameter_onoff[45] = int.Parse(str[1]);
                        parameter_down[45] = double.Parse(str[2]);
                        parameter_up[45] = double.Parse(str[3]);

                    }
                    else if (strLine.Contains("Para_Wte"))
                    {
                        parameter_onoff[46] = int.Parse(str[1]);
                        parameter_down[46] = double.Parse(str[2]);
                        parameter_up[46] = double.Parse(str[3]);

                    }
                    #endregion
                }

                fs.Close();
                sr.Close();
                return ImportErrorFlag;
            }
            else
            {
                ImportErrorFlag = true;
                MessageBox.Show("粗糙度程序文件不存在，请重新确认程序文件绑定路径！");
                return ImportErrorFlag;
            }

        }
        //设置B曲线开关
        public bool SJ_SetBCurve(int id, int onoff)
        {
            bool SetBcurveErrorflag = false;
            int rtn;
            rtn = DllImport.SJSetBCurve(id, onoff);
            if (rtn != 0)
            {
                SetBcurveErrorflag = true;//modify in 2020/7/1
                                          //Error
                MessageBox.Show("SJSetBCurve Error(" + rtn.ToString() + ")");

            }
            return SetBcurveErrorflag;
        }
        //参数设置
        public bool SJ_CondSet(int id, int m_b_curve, int[] conditionInt, double[] conditionDouble, int[] parameter_onoff, double[] parameter_up, double[] parameter_down)
        {           

            bool setParaErrorflag = false;
            int rtn;
            int[] cond1 = new int[2];
            double[] cond2 = new double[2];
            //evaluation condition setting for profile A
            #region
            //m_b_curve = (int)ACCESS_CODE_NO.ACCESS_CODE_A;
            
            if (conditionInt[1] == 0)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD, m_b_curve, (int)EVALUATION_STANDARD_NO.EVALUATION_STANDARD_JIS1982);
            }
            else if (conditionInt[1] == 1)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD, m_b_curve, (int)EVALUATION_STANDARD_NO.EVALUATION_STANDARD_JIS1994);
            }
            else if (conditionInt[1] == 2)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD, m_b_curve, (int)EVALUATION_STANDARD_NO.EVALUATION_STANDARD_JIS2001);
            }
            else if (conditionInt[1] == 3)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD, m_b_curve, (int)EVALUATION_STANDARD_NO.EVALUATION_STANDARD_ISO1997);
            }
            else if (conditionInt[1] == 4)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD, m_b_curve, (int)EVALUATION_STANDARD_NO.EVALUATION_STANDARD_ANSI);
            }
            else if (conditionInt[1] == 5)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD, m_b_curve, (int)EVALUATION_STANDARD_NO.EVALUATION_STANDARD_VDA);
            }
            else if (conditionInt[1] == 6)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_STANDARD, m_b_curve, (int)EVALUATION_STANDARD_NO.EVALUATION_STANDARD_FREE);
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }
                        
            if (conditionInt[2] == 0)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE, m_b_curve, (int)EVALUATION_CURVE_NO.EVALUATION_CURVE_P);
            }
            else if (conditionInt[2] == 1)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE, m_b_curve, (int)EVALUATION_CURVE_NO.EVALUATION_CURVE_R);
            }
            else if (conditionInt[2] == 2)//设备实际设置值为DF
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE, m_b_curve, (int)EVALUATION_CURVE_NO.EVALUATION_CURVE_W);
            }
            else if (conditionInt[2] == 3)//设备实际设置值为R-Motif
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE, m_b_curve, (int)EVALUATION_CURVE_NO.EVALUATION_CURVE_DF);
            }
            else if (conditionInt[2] == 4)//设备实际设置值为W-Motif
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE, m_b_curve, (int)EVALUATION_CURVE_NO.EVALUATION_CURVE_R_MOTIF);
            }
            else if (conditionInt[2] == 5)//设备实际设置值为W
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CURVE, m_b_curve, (int)EVALUATION_CURVE_NO.EVALUATION_CURVE_W_MOTIF);
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }
                        
            if (conditionInt[3] == 0)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_FILTER, m_b_curve, (int)EVALUATION_FILTER_NO.EVALUATION_FILTER_2CR75);
            }
            else if (conditionInt[3] == 1)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_FILTER, m_b_curve, (int)EVALUATION_FILTER_NO.EVALUATION_FILTER_2CRPC75);
            }
            else if (conditionInt[3] == 2)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_FILTER, m_b_curve, (int)EVALUATION_FILTER_NO.EVALUATION_FILTER_GAUSS);
            }
            else if (conditionInt[3] == 3)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_FILTER, m_b_curve, (int)EVALUATION_FILTER_NO.EVALUATION_FILTER_NON);
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }

            if (conditionInt[4] != -1)//modify in 2020/5/21
            {
                
                if (conditionInt[4] == 0)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_F, m_b_curve, (int)EVALUATION_CUTOFF_F_NO.EVALUATION_CUTOFF_F_0);
                    if (m_b_curve == 0)
                        conditionInt[4] = -1;
                }
                else if (conditionInt[4] == 1)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_F, m_b_curve, (int)EVALUATION_CUTOFF_F_NO.EVALUATION_CUTOFF_F_1);
                    if (m_b_curve == 0)
                        conditionInt[4] = -1;
                }
                else if (conditionInt[4] == 2)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_F, m_b_curve, (int)EVALUATION_CUTOFF_F_NO.EVALUATION_CUTOFF_F_2);
                    if (m_b_curve == 0)
                        conditionInt[4] = -1;
                }
                else if (conditionInt[4] == 3)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_F, m_b_curve, (int)EVALUATION_CUTOFF_F_NO.EVALUATION_CUTOFF_F_3);
                    if (m_b_curve == 0)
                        conditionInt[4] = -1;
                }
                else if (conditionInt[4] == 4)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_F, m_b_curve, (int)EVALUATION_CUTOFF_F_NO.EVALUATION_CUTOFF_F_4);
                    if (m_b_curve == 0)
                        conditionInt[4] = -1;
                }
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }

            if (conditionInt[5] != -1)
            {
                
                if (conditionInt[5] == 0)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_C, m_b_curve, (int)EVALUATION_CUTOFF_C_NO.EVALUATION_CUTOFF_C_0);
                    if (m_b_curve == 0)
                        conditionInt[5] = -1;
                }
                else if (conditionInt[5] == 1)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_C, m_b_curve, (int)EVALUATION_CUTOFF_C_NO.EVALUATION_CUTOFF_C_1);
                    if (m_b_curve == 0)
                        conditionInt[5] = -1;
                }
                else if (conditionInt[5] == 2)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_C, m_b_curve, (int)EVALUATION_CUTOFF_C_NO.EVALUATION_CUTOFF_C_2);
                    if (m_b_curve == 0)
                        conditionInt[5] = -1;
                }
                else if (conditionInt[5] == 3)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_C, m_b_curve, (int)EVALUATION_CUTOFF_C_NO.EVALUATION_CUTOFF_C_3);
                    if (m_b_curve == 0)
                        conditionInt[5] = -1;
                }
                else if (conditionInt[5] == 4)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_C, m_b_curve, (int)EVALUATION_CUTOFF_C_NO.EVALUATION_CUTOFF_C_4);
                    if (m_b_curve == 0)
                        conditionInt[5] = -1;
                }
                else if (conditionInt[5] == 5)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_C, m_b_curve, (int)EVALUATION_CUTOFF_C_NO.EVALUATION_CUTOFF_C_5);
                    if (m_b_curve == 0)
                        conditionInt[5] = -1;
                }
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }

            if (conditionInt[6] != -1)
            {
                
                if (conditionInt[6] == 0)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_S, m_b_curve, (int)EVALUATION_CUTOFF_S_NO.EVALUATION_CUTOFF_S_0);
                    if (m_b_curve == 0)
                        conditionInt[6] = -1;
                }
                else if (conditionInt[6] == 1)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_S, m_b_curve, (int)EVALUATION_CUTOFF_S_NO.EVALUATION_CUTOFF_S_1);
                    if (m_b_curve == 0)
                        conditionInt[6] = -1;
                }
                else if (conditionInt[6] == 2)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_S, m_b_curve, (int)EVALUATION_CUTOFF_S_NO.EVALUATION_CUTOFF_S_2);
                    if (m_b_curve == 0)
                        conditionInt[6] = -1;
                }
                else if (conditionInt[6] == 3)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_S, m_b_curve, (int)EVALUATION_CUTOFF_S_NO.EVALUATION_CUTOFF_S_3);
                    if (m_b_curve == 0)
                        conditionInt[6] = -1;
                }
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }

            if (conditionInt[7] != -1)
            {
                
                if (conditionInt[7] == 0)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_MOTIF_A, m_b_curve, (int)EVALUATION_CUTOFF_C_MA_NO.EVALUATION_CUTOFF_C_MA_0);
                    conditionInt[7] = -1;
                }
                else if (conditionInt[7] == 1)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_MOTIF_A, m_b_curve, (int)EVALUATION_CUTOFF_C_MA_NO.EVALUATION_CUTOFF_C_MA_1);
                    conditionInt[7] = -1;
                }
                else if (conditionInt[7] == 2)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_MOTIF_A, m_b_curve, (int)EVALUATION_CUTOFF_C_MA_NO.EVALUATION_CUTOFF_C_MA_2);
                    conditionInt[7] = -1;
                }
                else if (conditionInt[7] == 3)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_MOTIF_A, m_b_curve, (int)EVALUATION_CUTOFF_C_MA_NO.EVALUATION_CUTOFF_C_MA_3);
                    conditionInt[7] = -1;
                }
                else if (conditionInt[7] == 4)
                {
                    SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_CUTOFF_MOTIF_A, m_b_curve, (int)EVALUATION_CUTOFF_C_MA_NO.EVALUATION_CUTOFF_C_MA_4);
                    conditionInt[7] = -1;
                }
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }

            if (conditionInt[10] == 0)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_FRONT, m_b_curve, (int)EVALUATION_ONOFF.EVALUATION_OFF);
            }
            else if (conditionInt[10] == 1)
            {
                SJ_SetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_FRONT, m_b_curve, (int)EVALUATION_ONOFF.EVALUATION_ON);
            }
            if (setParaErrorflag == true)
            {
                goto labelSetError;
            }
            #endregion            
            cond1[0] = (int)EVALUATION_INTERVAL_NO.EVALUATION_INTERVAL_ANY;
            rtn = DllImport.SJSetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_INTERVAL, m_b_curve, ref cond1[0], ref cond2[0]);
            if (rtn != 0)
            {
                // ✅ 忽略 -11 错误
                if (rtn != -11)
                {
                    setParaErrorflag = true;
                    MessageBox.Show("SJSetEvaCondition Error(" + rtn.ToString() + ")");
                    goto labelSetError;
                }
            }
            else
            {                
                cond2[0] = conditionDouble[2];
                rtn = DllImport.SJSetEvaCondition(id, (int)EVALUATION_SET_CONDITION_NO.EVALUATION_SET_ANY_TRAVERSE, m_b_curve, ref cond1[0], ref cond2[0]);
                if (rtn != 0)
                {
                    if (rtn != -11)
                    {
                        setParaErrorflag = true;
                        MessageBox.Show("SJSetEvaCondition Error(" + rtn.ToString() + ")");
                        goto labelSetError;
                    }
                }
                else
                {


                    //OFF--set measurement condition
                    #region
                    //measure_item_index = (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_RANGE_INDEX;
                    if (conditionInt[12] == 0)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_RANGE_INDEX, (int)MEASURE_RANGE_NO.MEASURE_RANGE_AUTO, 0);
                    }
                    else if (conditionInt[12] == 1)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_RANGE_INDEX, (int)MEASURE_RANGE_NO.MEASURE_RANGE_LOW, 0);
                    }
                    else if (conditionInt[12] == 2)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_RANGE_INDEX, (int)MEASURE_RANGE_NO.MEASURE_RANGE_MID, 0);
                    }
                    else if (conditionInt[12] == 3)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_RANGE_INDEX, (int)MEASURE_RANGE_NO.MEASURE_RANGE_HI, 0);
                    }
                    if (setParaErrorflag == true)
                    {
                        goto labelSetError;
                    }

                    //measure_item_index = (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_MEAS_SPEED_INDEX;
                    if (conditionInt[11] == 0)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_MEAS_SPEED_INDEX, (int)MEASURE_SPEED_NO.MEASURE_SPEED_0, 0);
                    }
                    else if (conditionInt[11] == 1)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_MEAS_SPEED_INDEX, (int)MEASURE_SPEED_NO.MEASURE_SPEED_1, 0);
                    }
                    else if (conditionInt[11] == 2)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_MEAS_SPEED_INDEX, (int)MEASURE_SPEED_NO.MEASURE_SPEED_2, 0);
                    }
                    else if (conditionInt[11] == 3)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_MEAS_SPEED_INDEX, (int)MEASURE_SPEED_NO.MEASURE_SPEED_3, 0);
                    }
                    else if (conditionInt[11] == 4)
                    {
                        SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_MEAS_SPEED_INDEX, (int)MEASURE_SPEED_NO.MEASURE_SPEED_4, 0);
                    }
                    if (setParaErrorflag == true)
                    {
                        goto labelSetError;
                    }
                    #endregion
                    //参数设置            
                    //parameter_item_index = (int)PARAMETER_SET_NO.PARAMETER_SET_RULE;
                    if (conditionInt[13] == 0)
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_RULE, (int)PARAMETER_RULE_NO.PARAMETER_RULE_NON, 0, 0, 0);
                    }
                    else if (conditionInt[13] == 1)
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_RULE, (int)PARAMETER_RULE_NO.PARAMETER_RULE_MAX, 0, 0, 0);
                    }
                    else if (conditionInt[13] == 2)
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_RULE, (int)PARAMETER_RULE_NO.PARAMETER_RULE_16, 0, 0, 0);
                    }
                    else if (conditionInt[13] == 3)
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_RULE, (int)PARAMETER_RULE_NO.PARAMETER_RULE_AVE, 0, 0, 0);
                    }
                    else if (conditionInt[13] == 4)
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_RULE, (int)PARAMETER_RULE_NO.PARAMETER_RULE_S, 0, 0, 0);
                    }
                    if (setParaErrorflag == true)
                    {
                        goto labelSetError;
                    }

                    #region//47个参数
                    //parameter_item_index = (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT;
                    if (parameter_onoff[27] == 1)//Rt.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RT, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RT, 0, parameter_up[27], parameter_down[27]);
                        parameter_onoff[27] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RT);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RT, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[2] == 1)//Rz.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZ, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZ, 0, parameter_up[2], parameter_down[2]);
                        parameter_onoff[2] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZ);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZ, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[3] == 1)//Ry.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RY, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RY, 0, parameter_up[3], parameter_down[3]);
                        parameter_onoff[3] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RY);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RY, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[4] == 1)//Rp.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RP, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RP, 0, parameter_up[4], parameter_down[4]);
                        parameter_onoff[4] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RP);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RP, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[5] == 1)//Rv.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RV, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RV, 0, parameter_up[5], parameter_down[5]);
                        parameter_onoff[5] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RV);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RV, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[6] == 1)//R3z.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3Z, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3Z, 0, parameter_up[6], parameter_down[6]);
                        parameter_onoff[6] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3Z);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3Z, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[7] == 1)//Rsk.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSK, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSK, 0, parameter_up[7], parameter_down[7]);
                        parameter_onoff[7] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSK);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSK, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[8] == 1)//Rku.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RKU, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RKU, 0, parameter_up[8], parameter_down[8]);
                        parameter_onoff[8] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RKU);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RKU, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[9] == 1)//Rc.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RC, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RC, 0, parameter_up[9], parameter_down[9]);
                        parameter_onoff[9] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RC);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RC, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[10] == 1)//Rpc.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPC, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPC, 0, parameter_up[10], parameter_down[10]);
                        parameter_onoff[10] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPC);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPC, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[11] == 1)//Rsm.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSM, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSM, 0, parameter_up[11], parameter_down[11]);
                        parameter_onoff[11] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSM);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RSM, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[12] == 1)//S.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_S, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_S, 0, parameter_up[12], parameter_down[12]);
                        parameter_onoff[12] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_S);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_S, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[13] == 1)//HSC.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HSC, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HSC, 0, parameter_up[13], parameter_down[13]);
                        parameter_onoff[13] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HSC);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HSC, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[14] == 1)//Rzjis.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZJIS, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZJIS, 0, parameter_up[14], parameter_down[14]);
                        parameter_onoff[14] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZJIS);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZJIS, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[15] == 1)//Rppi.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPPI, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPPI, 0, parameter_up[15], parameter_down[15]);
                        parameter_onoff[15] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPPI);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPPI, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[16] == 1)//RDa.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDA, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDA, 0, parameter_up[16], parameter_down[16]);
                        parameter_onoff[16] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDA);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDA, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[17] == 1)//RDq.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDQ, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDQ, 0, parameter_up[17], parameter_down[17]);
                        parameter_onoff[17] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDQ);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDQ, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[18] == 1)//RLa.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLA, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLA, 0, parameter_up[18], parameter_down[18]);
                        parameter_onoff[18] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLA);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLA, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[19] == 1)//RLq.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLQ, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLQ, 0, parameter_up[19], parameter_down[19]);
                        parameter_onoff[19] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLQ);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLQ, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[20] == 1)//Rlo.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLO, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLO, 0, parameter_up[20], parameter_down[20]);
                        parameter_onoff[20] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLO);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLO, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[21] == 1)//Rlr.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLR, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLR, 0, parameter_up[21], parameter_down[21]);
                        parameter_onoff[21] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLR);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RLR, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[22] == 1)//Rmr.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMR, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMR, 0, parameter_up[22], parameter_down[22]);
                        parameter_onoff[22] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMR);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMR, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[23] == 1)//Rmrc.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMRC, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMRC, 0, parameter_up[23], parameter_down[23]);
                        parameter_onoff[23] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMRC);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RMRC, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[24] == 1)//RDc.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDC, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDC, 0, parameter_up[24], parameter_down[24]);
                        parameter_onoff[24] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDC);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RDC, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[25] == 1)//Htp.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HTP, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HTP, 0, parameter_up[25], parameter_down[25]);
                        parameter_onoff[25] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HTP);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_HTP, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[26] == 1)//tp.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_TP, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_TP, 0, parameter_up[26], parameter_down[26]);
                        parameter_onoff[26] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_TP);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_TP, 0, 0, 0);
                        }
                    }


                    if (parameter_onoff[28] == 1)//Rmax.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZ1MAX, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZ1MAX, 0, parameter_up[28], parameter_down[28]);
                        parameter_onoff[28] = 0;
                    }
                    else if (parameter_onoff[28] == 0)
                    {//modify in 2020/6/26
                        int rtn1;
                        int[] cond = new int[2];
                        int[] ans1 = new int[2];
                        double[] ans2 = new double[2];
                        cond[0] = 28;
                        rtn1 = DllImport.SJGetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, m_b_curve, ref cond[0], ref ans1[0], ref ans2[0]);
                        if (rtn1 != 0)
                        {
                            setParaErrorflag = true;//modify in 2021/10/8
                            //Error
                            MessageBox.Show("SJGetParameter Error(" + rtn.ToString() + ")");

                            goto labelSetError;
                        }
                        else if (ans1[0] == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RZ1MAX, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[29] == 1)//R3zm.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3ZM, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3ZM, 0, parameter_up[29], parameter_down[29]);
                        parameter_onoff[29] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3ZM);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R3ZM, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[30] == 1)//Rpm.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPM, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPM, 0, parameter_up[30], parameter_down[30]);
                        parameter_onoff[30] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPM);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPM, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[31] == 1)//Rk.check//////////////
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RK, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RK, 0, parameter_up[31], parameter_down[31]);
                        parameter_onoff[31] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RK);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RK, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[32] == 1)//Rpk.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPK, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPK, 0, parameter_up[32], parameter_down[32]);
                        parameter_onoff[32] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPK);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RPK, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[33] == 1)//Rvk.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RVK, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RVK, 0, parameter_up[33], parameter_down[33]);
                        parameter_onoff[33] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RVK);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RVK, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[34] == 1)//Mr1.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR1, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR1, 0, parameter_up[34], parameter_down[34]);
                        parameter_onoff[34] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR1);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR1, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[35] == 1)//Mr2.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR2, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR2, 0, parameter_up[35], parameter_down[35]);
                        parameter_onoff[35] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR2);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_MR2, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[36] == 1)//A1.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A1, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A1, 0, parameter_up[36], parameter_down[36]);
                        parameter_onoff[36] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A1);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A1, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[37] == 1)//A2.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A2, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A2, 0, parameter_up[37], parameter_down[37]);
                        parameter_onoff[37] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A2);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_A2, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[38] == 1)//Vo.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_VO, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_VO, 0, parameter_up[38], parameter_down[38]);
                        parameter_onoff[38] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_VO);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_VO, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[39] == 1)//K.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_K, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_K, 0, parameter_up[39], parameter_down[39]);
                        parameter_onoff[39] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_K);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_K, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[40] == 1)//R.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R, 0, parameter_up[40], parameter_down[40]);
                        parameter_onoff[40] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_R, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[41] == 1)//Rx.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RX, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RX, 0, parameter_up[41], parameter_down[41]);
                        parameter_onoff[41] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RX);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RX, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[42] == 1)//Ar.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AR, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AR, 0, parameter_up[42], parameter_down[42]);
                        parameter_onoff[42] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AR);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AR, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[43] == 1)//W.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_W, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_W, 0, parameter_up[43], parameter_down[43]);
                        parameter_onoff[43] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_W);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_W, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[44] == 1)//Wx.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WX, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WX, 0, parameter_up[44], parameter_down[44]);
                        parameter_onoff[44] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WX);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WX, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[45] == 1)//Aw.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AW, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AW, 0, parameter_up[45], parameter_down[45]);
                        parameter_onoff[45] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AW);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_AW, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[46] == 1)//Wte.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WTE, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WTE, 0, parameter_up[46], parameter_down[46]);
                        parameter_onoff[46] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WTE);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_WTE, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[0] == 1)//Ra.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RA, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RA, 0, parameter_up[0], parameter_down[0]);
                        parameter_onoff[0] = 0;//modify in 2020/5/21
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RA);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RA, 0, 0, 0);
                        }
                    }

                    if (parameter_onoff[1] == 1)//Rq.check
                    {
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RQ, 1, 0, 0);
                        SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_VALUE, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RQ, 0, parameter_up[1], parameter_down[1]);
                        parameter_onoff[1] = 0;
                    }
                    else
                    {
                        int r = SJ_GetParameter(id, (int)PARAMETER_GET_NO.PARAMETER_GET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RQ);
                        if (r == 1)
                        {
                            SJ_SetParameter(id, (int)PARAMETER_SET_NO.PARAMETER_SET_SELECT, (int)PARAMETER_NAME_NO.PARAMETER_NAME_RQ, 0, 0, 0);
                        }
                    }

                    if (setParaErrorflag == true)
                    {
                        goto labelSetError;
                    }
                    #endregion                    

                }

            }
        labelSetError: return setParaErrorflag; ;
        }
        //测量开始
        public bool SJ_MeaStart(int id)
        {
            bool MeaErrorflag = false;
            int rtn;
            int[] cond1 = new int[2];
            double[] cond2 = new double[2];
            int ans1 = 0;
            double ans2 = 0;

            meaErrorFlag[0] = false;//add in 2022/4/12
            readyFlag[0] = true;

            //2021/4/25 增加自动关闭自动返回功能，测量完成后针头自动回到原位
            bool r = SJ_SetMeasCondition(id, (int)MEASURE_SET_CONDITION_NO.MEASURE_SET_AUTO_RETURN,
                                 (int)MEASURE_ONOFF.MEASURE_ON, 0);
            if (!r)//add in 2022/4/15
                return true;
            int rtn1 = 0;
            int[] ans11 = new int[2];
            double[] ans21 = new double[2];
            while (true)//add in 2022/4/16
            {
                Thread.Sleep(500);
                rtn1 = DllImport.SJGetStatus(id, 0, ref ans11[0], ref ans21[0]);//test in 2022/4/16
                if (rtn1 != 0)
                {

                    //MeaErrorflag = true;
                    //Error
                    MessageBox.Show("SJGetStatus Error(" + rtn1.ToString() + ")");
                    SJ_Return(id);//检出器回原点
                    return false;
                }
                else
                {                    
                    if (ans11[0] == 1)
                    {
                        break;
                    }
                    else if (ans11[0] != 16)
                    {
                        SJ_Return(id);//检出器回原点
                    }
                }
            }

            Thread.Sleep(100);
            L1: rtn = DllImport.SJMeasStart(id, (int)MEASURE_INDEX_NO.MEASURE_INDEX_START, ref cond1[0], ref cond2[0]);
            if (rtn != 0)
            {
                if (rtn == 43)//add in 2022/4/16
                {
                    Thread.Sleep(500);
                    goto L1;
                }
                meaErrorFlag[0] = true;
                readyFlag[0] = false;
                busyFlag[0] = false;

                MeaErrorflag = true;
                                    //Error
                MessageBox.Show("SJMeasStart Error(Start " + rtn.ToString() + ")");
                return MeaErrorflag;
            }
            else
            {
                readyFlag[0] = false;
                busyFlag[0] = true;
                do
                {
                    Thread.Sleep(200);
                    rtn = DllImport.SJGetStatus(id, status_index, ref ans1, ref ans2);
                    if (rtn != 0)
                    {
                        meaErrorFlag[0] = true;
                        readyFlag[0] = false;
                        busyFlag[0] = false;

                        MeaErrorflag = true;
                        //Error
                        MessageBox.Show("SJGetStatus Error(" + rtn.ToString() + ")");

                        return MeaErrorflag;
                    }

                    if ((ans1 & STATUS_MEAS_STOP) == STATUS_MEAS_STOP)
                    {
                        break;
                    }
                    ans = 0;
                    if ((ans1 & STATUS_MEASURING) == STATUS_MEASURING)
                    {
                        ans = 1;
                    }

                } while (ans == 0);

                do
                {
                    Thread.Sleep(1000);
                    rtn = DllImport.SJGetStatus(id, status_index, ref ans1, ref ans2);
                    if (rtn != 0)
                    {
                        meaErrorFlag[0] = true;
                        readyFlag[0] = false;
                        busyFlag[0] = false;

                        MeaErrorflag = true;
                        //Error
                        MessageBox.Show("SJGetStatus Error(" + rtn.ToString() + ")");

                        return MeaErrorflag;
                    }
                    ans = 0;
                    if ((ans1 & STATUS_MEASURING) == STATUS_MEASURING || (ans1 & STATUS_CALUCLATION) == STATUS_CALUCLATION || (ans1 & STATUS_AXIS_MOVING) == STATUS_AXIS_MOVING)
                    {
                        ans = 1;
                    }
                } while (ans == 1);

                readyFlag[0] = true;
                busyFlag[0] = false;
            }
            return MeaErrorflag;
        }
        //获取参数结果
        public bool SJ_GetParaResult(int id, int mode, out int result_good, out int result_bad, out int result_error, out int result_none, out string str2)
        {
            bool getParaErrorflag = false;
            int rtn;
            int[] cond1 = new int[2];
            int[] ans1 = new int[2];
            double[] ans2 = new double[2];
            string[] judge = new string[50];
            int no;
            int cut;
            int i, j, k;
            short[] s = new short[31];
            string[] str1;
            str2 = "";//测量结果字符串

            //int result_good = 0;
            //int result_bad = 0;
            //int result_error = 0;
            //int result_none = 0;

            result_good = 0;
            result_bad = 0;
            result_error = 0;
            result_none = 0;

            if (mode != 0)
            {
                mode = 1;
            }
            else
            {
                mode = 0;
            }

            rtn = DllImport.SJGetParaResult(id, (int)PARARESULT_NO.PARARESULT_GET_NO, mode, ref cond1[0], ref ans1[0], ref ans2[0], s);
            if (rtn != 0)
            {
                getParaErrorflag = true;
                //Error
                MessageBox.Show("SJGetParaResult Error(" + rtn.ToString() + ")");
                
                return getParaErrorflag;
            }
            else
            {
                no = ans1[0];
                str1 = new string[no];
                for (i = 0; i < no; i++)
                {
                    cond1[0] = i;

                    rtn = DllImport.SJGetParaResult(id, (int)PARARESULT_NO.PARARESULT_GET_CUT_FACE, mode, ref cond1[0], ref ans1[0], ref ans2[0], s);
                    if (rtn != 0)
                    {
                        getParaErrorflag = true;
                        //Error
                        MessageBox.Show("SJGetParaResult Error(" + rtn.ToString() + ")");
                        
                        return getParaErrorflag;
                    }
                    else
                    {
                        cut = ans1[0];
                        if (cut > 0)
                        {
                            cut -= 1;
                        }
                        for (k = 0; k <= cut; k++)
                        {
                            cond1[1] = k;
                            rtn = DllImport.SJGetParaResult(id, (int)PARARESULT_NO.PARARESULT_GET_RESULT, mode, ref cond1[0], ref ans1[0], ref ans2[0], s);
                            if (rtn != 0)
                            {
                                getParaErrorflag = true;
                                //Error
                                MessageBox.Show("SJGetEvaCondition Error(" + rtn.ToString() + ")");
                                return getParaErrorflag;
                            }
                            rtn = DllImport.SJGetParaResult(id, (int)PARARESULT_NO.PARARESULT_GET_JUDGE, mode, ref cond1[0], ref ans1[0], ref ans2[0], s);
                            if (rtn != 0)
                            {
                                getParaErrorflag = true;
                                //Error
                                MessageBox.Show("SJGetEvaCondition Error(" + rtn.ToString() + ")");
                                return getParaErrorflag;
                            }

                            for (j = 0; j <= 17; j++)
                            {
                                if (s[j] == 0)
                                    break;
                                else
                                    str1[i] += (char)s[j];
                            }

                            if (str1[i].Contains("**"))
                            {
                                getParaErrorflag = true;
                                //Error
                                result_error++;
                                MessageBox.Show("粗糙度测量设备异常！");

                                goto label_error;
                            }
                            else
                            {
                                judge[i] = "";
                                if (ans1[0] == (int)PARARESULT_JUDGE_NO.PARARESULT_JUDGE_NG_LOW)
                                {
                                    judge[i] = "NG(Lower)";

                                }
                                if (ans1[0] == (int)PARARESULT_JUDGE_NO.PARARESULT_JUDGE_NG_UP)
                                {
                                    judge[i] = "NG(Upper)";
                                }
                                if (ans1[0] == (int)PARARESULT_JUDGE_NO.PARARESULT_JUDGE_NON)
                                {
                                    judge[i] = "";
                                }
                                if (ans1[0] == (int)PARARESULT_JUDGE_NO.PARARESULT_JUDGE_OK)
                                {
                                    judge[i] = "OK";

                                }

                            }

                        }
                    }

                }

                foreach (string a in judge)
                {
                    if (a == "NG(Lower)" || a == "NG(Upper)")
                        result_bad++;
                    else if (a == "")
                        result_none++;
                    else if (a == "OK")
                        result_good++;
                }
                str2 = "";
                foreach (string b in str1)
                {
                    str2 += b + ",";
                }
                str2 = str2.TrimEnd(',');
                
                                
            label_error: return getParaErrorflag;
            }
        }
        

        //获取测量数据
        public bool SJ_GetEvaData(int id, int mode, out int no, out double[,] data)
        {
            bool getDataErrorFlag = false;
            int rtn;
            int i, j, k;
            int[] cond1 = new int[2];
            int[] ans1 = new int[2];
            double[] ans2 = new double[110];
            
            data = new double[100, 100];
            no = 0;

            if (mode != 0)
                mode = 1;
            else
                mode = 0;

            rtn = DllImport.SJGetEvaData(id, (int)EVALUATION_DATA_GET_NO_.EVALUATION_DATA_GET_NO, mode, ref cond1[0], ref ans1[0], ref ans2[0]);
            if (rtn != 0)
            {
                getDataErrorFlag = true;
                //Error
                MessageBox.Show("SJGetEvaData Error(" + rtn.ToString() + ")");
                return getDataErrorFlag;
            }
            no = ans1[0];

            data = new double[no / 100 + 1, 100];
            cond1[0] = 100;
            j = 0;
            k = 0;
            do
            {
                rtn = DllImport.SJGetEvaData(id, (int)EVALUATION_DATA_GET_NO_.EVALUATION_DATA_GET_DATA, mode, ref cond1[0], ref ans1[0], ref ans2[0]);
                if (rtn != 0)
                {
                    getDataErrorFlag = true;
                    //Error
                    MessageBox.Show("SJGetEvaData Error(" + rtn.ToString() + ")");
                    return getDataErrorFlag;
                }
                for (i = 0; i <= (ans1[0] - 1); i++)
                {
                    data[k, i] = ans2[i];
                    j += 1;
                }
                k += 1;


            } while (ans1[0] != 0);

            return getDataErrorFlag;
        }
        public void SJ_SetEvaCondition(int id, int item, int m_b_curve, int index)
        {
            int rtn;
            int[] cond1 = new int[2];
            double[] cond2 = new double[2];
            cond1[0] = index;
            rtn = DllImport.SJSetEvaCondition(id, item, m_b_curve, ref cond1[0], ref cond2[0]);
            if (rtn != 0)
            {
                //捕获并忽略 -11 错误（无效条件设置）
                if (rtn == -11)
                {
                    // -11 表示无效的条件设置，这通常不影响测量功能，只记录日志
                    System.Diagnostics.Debug.WriteLine($"SJSetEvaCondition 警告: 无效条件设置 (item={item}, index={index}, m_b_curve={m_b_curve})");
                    return; // 忽略此错误，不弹窗，继续执行
                }

                //setParaErrorflag = true;//modify in 2020/7/1
                //Error
                // 其他错误仍然弹窗提示
                MessageBox.Show("SJSetEvaCondition Error(" + rtn.ToString() + ")");

            }
        }
        //获取当前参数状态
        public int SJ_GetParameter(int id, int item, int no)
        {
            int rtn;
            int[] cond1 = new int[2];
            int[] ans1 = new int[2];
            double[] ans2 = new double[2];
            int onoff;
            cond1[0] = no;
            rtn = DllImport.SJGetParameter(id, item, m_b_curve, ref cond1[0], ref ans1[0], ref ans2[0]);
            if (rtn != 0)
            {
                //getParaErrorflag = true;
                //Error
                MessageBox.Show("SJGetParaResult Error(" + rtn.ToString() + ")");

                return 0;
            }
            else
            {
                onoff = ans1[0];
                return onoff;
            }
        }
        public void SJ_SetParameter(int id, int item, int index, int onoff, double up, double down)
        {
            int rtn;
            int[] cond1 = new int[2];
            double[] cond2 = new double[2];
            cond1[0] = index;
            if (onoff == 1)
            {
                cond1[1] = 1;
            }
            else
            {
                cond1[1] = 0;
            }

            cond2[0] = up;
            cond2[1] = down;
            rtn = DllImport.SJSetParameter(id, item, m_b_curve, ref cond1[0], ref cond2[0]);
            if (rtn != 0)
            {
                //setParaErrorflag = true;
                //Error
                MessageBox.Show("SJSetParameter Error(" + rtn.ToString() + ")");

            }
        }
        public bool SJ_SetMeasCondition(int id, int item, int index, double value)
        {
            int rtn;
            int[] cond1 = new int[2];
            double[] cond2 = new double[2];
            cond1[0] = index;
            cond2[0] = value;

            rtn = DllImport.SJSetMeasCondition(id, item, ref cond1[0], ref cond2[0]);
            if (rtn != 0)
            {
                //setParaErrorflag = true;
                //Error
                MessageBox.Show("SJSetMeasCondition Error(" + rtn.ToString() + ")");
                return false;
            }
            else
                return true;//modify in 2022/4/15
        }
        public bool SJ_Return(int id)
        {
            //2021-5-16 调整检出器回原点功能的位置
            int rtn;
            int[] cond1 = new int[2];
            double[] cond2 = new double[2];
            cond1[0] = 2;
            cond1[1] = 6;//3-0.5mm/s 4-1mm/s 5-2mm/s 6-5mm/s
        L1: rtn = DllImport.SJMeasStart(id, (int)MEASURE_INDEX_NO.MEASURE_INDEX_RETURN, ref cond1[0], ref cond2[0]);
            if (rtn != 0)
            {
                if (rtn == -10)//add in 2022/4/15
                {
                    Thread.Sleep(500);
                    goto L1;
                }
                else if (rtn == 43)//add in 2022/4/16
                {
                    Thread.Sleep(500);
                    goto L1;
                }
                //Error
                MessageBox.Show("SJMeasStart Error(Return " + rtn.ToString() + ")");
                return false;
            }
            else
                return true;
        }


        public string XScaleFormatEvent(GraphPane pane, ZedGraph.Axis axis, double val, int index)
        {
            return ((val - 1.0) / 2000.0).ToString();
        }

    }
}
