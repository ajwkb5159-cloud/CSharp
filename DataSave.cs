using System;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SJ410_Manual
{
    public partial class Form1
    {
        // 保存数据时，获取表名
        private string GetTable()
        {
            var table = "sj410_";
            switch (cmbOperationSelect.Text)
            {
                case "AF10": table += "af10"; break;
                case "AF20": table += "af20"; break;
                case "AF50": table += "af50"; break;
                case "AF70": table += "af70"; break;
            }
            return table;
        }

        private void DataSaveMain()
        {
            using (var connection = new MySqlConnection(connectstr))
            {
                try
                {
                    connection.Open();
                    var sql = $@"insert into {GetTable()}(开始时间,上次校准时间,工序号,机床序号,加工轴序号,零件号,零件类型,零件二维码) 
                        values('{ST}','','{cmbOperationSelect.Text}','{cmbOperationSelect.Text}','{cmbAxis.Text}',
                               '{txtMod.Text}','{cmbTypeSelect.Text}','{txtQRCode.Text}')";

                    MySqlCommand command = new MySqlCommand(sql, connection);
                    command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    MessageBox.Show("粗糙度：" + e.Message);
                }
            }
        }

        public void DataSavePoint()
        {
            using (var connection = new MySqlConnection(connectstr))
            {
                try
                {
                    connection.Open();
                    MySqlCommand command = null;
                    switch (read_string_DB903_3584)
                    {
                        //CheckPoint_Condition = standard + "  " + profile + "  " + filter + "  " + Lf + "  " + Lc + "  " + Ls + "  " + length + "  " + speed + "  " + range;
                        case "AF101":
                            {
                                CheckPoint_01R = TestResult = "IO";
                                command = new MySqlCommand(
                                    "update sj410_af10 set 测量项1点位='" + CheckPoint_01String + "',测量项1条件='" +
                                    CheckPoint_Condition + "',测量项1结果2='" + CheckPoint_01R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF102":
                            {
                                CheckPoint_02R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af10 set 测量项2点位='" + CheckPoint_02String + "',测量项2条件='" +
                                    CheckPoint_Condition + "',测量项2结果2='" + CheckPoint_02R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF103":
                            {
                                CheckPoint_03R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af10 set 测量项3点位='" + CheckPoint_03String + "',测量项3条件='" +
                                    CheckPoint_Condition + "',测量项3结果2='" + CheckPoint_03R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF104":
                            {
                                CheckPoint_04R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af10 set 测量项4点位='" + CheckPoint_04String + "',测量项4条件='" +
                                    CheckPoint_Condition + "',测量项4结果2='" + CheckPoint_04R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF201":
                            {
                                CheckPoint_01R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af20 set 测量项1点位='" + CheckPoint_01String + "',测量项1条件='" +
                                    CheckPoint_Condition + "',测量项1结果2='" + CheckPoint_01R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF202":
                            {
                                CheckPoint_02R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af20 set 测量项2点位='" + CheckPoint_02String + "',测量项2条件='" +
                                    CheckPoint_Condition + "',测量项2结果2='" + CheckPoint_02R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF203":
                            {
                                CheckPoint_03R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af20 set 测量项3点位='" + CheckPoint_03String + "',测量项3条件='" +
                                    CheckPoint_Condition + "',测量项3结果2='" + CheckPoint_03R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF204":
                            {
                                CheckPoint_04R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af20 set 测量项4点位='" + CheckPoint_04String + "',测量项4条件='" +
                                    CheckPoint_Condition + "',测量项4结果2='" + CheckPoint_04R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF205":
                            {
                                CheckPoint_05R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af20 set 测量项5点位='" + CheckPoint_05String + "',测量项5条件='" +
                                    CheckPoint_Condition + "',测量项5结果2='" + CheckPoint_05R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF501":
                            {
                                CheckPoint_01R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af50 set 测量项1点位='" + CheckPoint_01String + "',测量项1条件='" +
                                    CheckPoint_Condition + "',测量项1结果2='" + CheckPoint_01R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF502":
                            {
                                CheckPoint_02R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af50 set 测量项2点位='" + CheckPoint_02String + "',测量项2条件='" +
                                    CheckPoint_Condition + "',测量项2结果2='" + CheckPoint_02R + "' where 开始时间='" + ST + "';",
                                    mySqlConnection);
                                break;
                            }
                        case "AF503":
                            {
                                CheckPoint_03R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af50 set 测量项3点位='" + CheckPoint_03String + "',测量项3条件='" +
                                    CheckPoint_Condition + "',测量项3结果2='" + CheckPoint_03R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF504":
                            {
                                CheckPoint_04R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af50 set 测量项4点位='" + CheckPoint_04String + "',测量项4条件='" +
                                    CheckPoint_Condition + "',测量项4结果2='" + CheckPoint_04R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF701":
                            {
                                CheckPoint_01R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项1点位='" + CheckPoint_01String + "',测量项1条件='" +
                                    CheckPoint_Condition + "',测量项1结果2='" + CheckPoint_01R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF702" when m_b_curve == 0:
                            {
                                CheckPoint_02R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项2点位='" + CheckPoint_02String + "',测量项2条件='" +
                                    CheckPoint_Condition + "',测量项2结果2='" + CheckPoint_02R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF702":
                            {
                                CheckPoint_03R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项3点位='" + CheckPoint_03String + "',测量项3条件='" +
                                    CheckPoint_Condition1 + "',测量项3结果2='" + CheckPoint_03R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF703" when m_b_curve == 0:
                            {
                                CheckPoint_04R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项4点位='" + CheckPoint_04String + "',测量项4条件='" +
                                    CheckPoint_Condition + "',测量项4结果2='" + CheckPoint_04R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF703":
                            {
                                CheckPoint_05R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项5点位='" + CheckPoint_05String + "',测量项5条件='" +
                                    CheckPoint_Condition1 + "',测量项5结果2='" + CheckPoint_05R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF704" when m_b_curve == 0:
                            {
                                CheckPoint_06R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项6点位='" + CheckPoint_06String + "',测量项6条件='" +
                                    CheckPoint_Condition + "',测量项6结果2='" + CheckPoint_06R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF704":
                            {
                                CheckPoint_07R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项7点位='" + CheckPoint_07String + "',测量项7条件='" +
                                    CheckPoint_Condition1 + "',测量项7结果2='" + CheckPoint_07R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF705" when m_b_curve == 0:
                            {
                                CheckPoint_08R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项8点位='" + CheckPoint_08String + "',测量项8条件='" +
                                    CheckPoint_Condition + "',测量项8结果2='" + CheckPoint_08R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                        case "AF705":
                            {
                                CheckPoint_09R = TestResult;
                                command = new MySqlCommand(
                                    "update sj410_af70 set 测量项9点位='" + CheckPoint_09String + "',测量项9条件='" +
                                    CheckPoint_Condition1 + "',测量项9结果2='" + CheckPoint_09R + "' where 开始时间='" + ST + "';",
                                    connection);
                                break;
                            }
                    }

                    command?.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    if (!e.Message.Contains("Fatal error encountered during command execution"))
                    {
                        MessageBox.Show("粗糙度：" + e.Message);
                    }
                }
            }
        }
        private void DataSaveET()
        {
            using (var connection = new MySqlConnection(connectstr))
            {
                try
                {
                    connection.Open();
                    var sql = $@"update {GetTable()} set 结束时间='{ET}' where 开始时间='{ST}'";
                    var command = new MySqlCommand(sql, connection);
                    command.ExecuteNonQuery();
                    endtestGoodflag = true;
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("Fatal error encountered during command execution"))
                    {
                        MessageBox.Show("粗糙度：" + ex.Message);
                    }
                    endtestErrorflag = true;
                }
            }
        }
    }
}