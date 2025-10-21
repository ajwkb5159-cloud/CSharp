using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Office.Interop.Excel;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using Application = Microsoft.Office.Interop.Excel.Application;
using BorderStyle = NPOI.SS.UserModel.BorderStyle;
using HorizontalAlignment = NPOI.SS.UserModel.HorizontalAlignment;
using System.Threading;

namespace SJ410_Manual
{
    public partial class Form1
    {
        private readonly string _templatePath = System.Windows.Forms.Application.StartupPath + "\\template.xlsx";
        private string _savePath = $@"{System.Windows.Forms.Application.StartupPath}\output\粗糙度\";
        private IWorkbook _workbook;
        private ISheet _activeSheet;
        public List<Result> _results = new List<Result>();
        private Result _res;

        private ListViews listData;
        // private ICellStyle _cellStyle;

        /// <summary>
        /// 导出报告
        /// </summary>
        /// <returns></returns>
        public bool CreateReport()
        {
            
            FileStream fs = null;
            var datetime = DateTime.Now.ToString("yyyy-MM-dd~hhmmss");
            _savePath = $@"{_savePath}\{datetime}";
            var excelPath = $@"{_savePath}\data.xlsx";
            var pdfPath = $@"{_savePath}\data.pdf";
            // 打开excel
            try
            {
                if (!Directory.Exists(_savePath))
                {
                    
                    Directory.CreateDirectory(_savePath);
                }
                fs = new FileStream(_templatePath, FileMode.Open, FileAccess.ReadWrite);
                _workbook = null;
                _workbook = new XSSFWorkbook(fs);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
            finally
            {
                fs?.Close();
            }
            try
            {
                _activeSheet = _workbook.GetSheet("Sheet1");
                DealSheet();
                _workbook.GetCreationHelper().CreateFormulaEvaluator().EvaluateAll();
                var fs1 = File.OpenWrite(excelPath);
                _workbook.Write(fs1);
                fs1.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(@"报告导出失败！失败原因是：" + ex.Message);
                return false;
            }
            // 
            Thread.Sleep(5000);
            if (!ExcelToPdf(excelPath, pdfPath))
            {
                MessageBox.Show(@"Pdf报告导出失败");
                return false;
            }
            // pdf 预览
            var preview = new PDFPreview(pdfPath);
            preview.ShowDialog();
            return true;
        }
        
        // 单元格处理
        public void DealSheet()
        {
            ICellStyle cellStyle = CellStyle();
            
            #region 设置表头信息
            SetValue(2,7,currentType); // 产品类型
            SetValue(2,9,currentOperation); // 工序号
            SetValue(3,7,txtMod.Text); // 产品号
            SetValue(3,9,"----"); // 图纸号
            SetValue(4,3,"----"); // 测量条件
            SetValue(4,7,currentOperation); // 机床号
            SetValue(4,9,currentAxis); // 轴号
            SetValue(5,7,currentDmi); // 测量程序号
            SetValue(5,9,"----"); // 状态
            SetValue(7,7,$"{starttime:yyyy-MM-dd HH:mm:ss}"); // 开始时间
            SetValue(8,7,$"{DateTime.Now:yyyy-MM-dd HH:mm:ss}"); // 结束时间
            SetValue(9,3,$""); // 是否合格
            #endregion

            #region 遍历测量结果到行
            var index = 1;
            foreach (var result in _results)
            {
                if (result.Items.Count > 1)
                {
                    var rownum = _activeSheet.LastRowNum;
                    for (var i = 1; i <= result.listViews.Count; i++)
                    {
                        var row = _activeSheet.CreateRow(rownum + i);
                        for (var j = 0; j < 10; j++)
                        {
                            row.CreateCell(j).CellStyle = cellStyle;
                        }
                        /*var norm = result.Items[i-1].SubItems[4].Text;
                        var lt = result.Items[i-1].SubItems[5].Text;
                        var up = result.Items[i-1].SubItems[6].Text;
                        var act = result.Items[i-1].SubItems[3].Text;*/ 
                        var norm = result.listViews[i-1].Item.SubItems[4].Text;
                        var lt = result.listViews[i - 1].Item.SubItems[5].Text;
                        var up = result.listViews[i - 1].Item.SubItems[6].Text;
                        var act = result.listViews[i - 1].Item.SubItems[3].Text;
                        row.GetCell(4).SetCellValue(result.listViews[i - 1].Item.SubItems[2].Text);// 测量项
                        row.GetCell(5).SetCellValue(norm); // 标准值
                        row.GetCell(6).SetCellValue(lt); // 下公差
                        row.GetCell(7).SetCellValue(up); // 上公差
                        row.GetCell(8).SetCellValue(act); // 实测值
                        var dev = Convert.ToDouble(act) - Convert.ToDouble(norm); // 偏差
                        row.GetCell(9).SetCellValue(dev.ToString()); // 设置偏差
                    }
                    _activeSheet.AddMergedRegion(new CellRangeAddress(rownum+1, rownum+result.Items.Count, 0, 0));
                    _activeSheet.AddMergedRegion(new CellRangeAddress(rownum+1, rownum+result.Items.Count, 1, 3));
                    var cell = _activeSheet.GetRow(rownum+1).GetCell(0);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(index.ToString()); // 设置序号
                    cell = _activeSheet.GetRow(rownum+1).GetCell(1);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(result.MeasurePoint); // 设置名称
                }
                else
                {
                    var rownum = _activeSheet.LastRowNum + 1;
                    var row = _activeSheet.CreateRow(rownum);
                    var cell = row.CreateCell(0);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(index.ToString()); // 设置序号
                    row.CreateCell(1);
                    row.CreateCell(2);
                    row.CreateCell(3);
                    _activeSheet.AddMergedRegion(new CellRangeAddress(rownum, rownum, 1, 3));
                    cell = row.GetCell(1);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(result.MeasurePoint); // 设置名称
                    /*var norm = result.Items[0].SubItems[4].Text;
                    var lt = result.Items[0].SubItems[5].Text;
                    var up = result.Items[0].SubItems[6].Text;
                    var act = result.Items[0].SubItems[3].Text;*/
                    var norm = result.listViews[0].Item.SubItems[4].Text;
                    var lt = result.listViews[0].Item.SubItems[5].Text;
                    var up = result.listViews[0].Item.SubItems[6].Text;
                    var act = result.listViews[0].Item.SubItems[3].Text;
                    cell = row.CreateCell(4);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(result.listViews[0].Item.SubItems[2].Text);// 测量项
                    cell = row.CreateCell(5);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(norm); // 标准值
                    cell = row.CreateCell(6);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(lt); // 下公差
                    cell = row.CreateCell(7);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(up); // 上公差
                    cell = row.CreateCell(8);
                    cell.CellStyle =cellStyle;
                    cell.SetCellValue(act); // 实测值
                    var dev = Convert.ToDouble(act) - Convert.ToDouble(norm); // 偏差
                    cell = row.CreateCell(9);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(dev.ToString()); // 设置偏差
                }
                index++;
            }

            foreach (var result in _results)
            {
                // if (result.Image != null)
                // {
                //     var row = CreateCell(29, 10, out var cells);
                //     // MergeCell(row, row + 29, 0, 10);
                //     SetImage(result.Image,0,row,10,row+29);
                // }

                foreach (var item in result.listViews)
                {
                    if (item.Image != null)
                    {
                        var row = CreateCell(29, 10, out var cells);
                        // MergeCell(row, row + 29, 0, 10);
                        SetImage(result.Image,0,row,10,row+29);
                    }
                }
            }
            #endregion
        }

        /// <summary>
        /// 设置字体
        /// </summary>
        public ICellStyle CellStyle()
        {
            var _cellStyle = _workbook.CreateCellStyle();
            _cellStyle.BorderBottom = BorderStyle.Thin;
            _cellStyle.BorderTop = BorderStyle.Thin;
            _cellStyle.BorderLeft = BorderStyle.Thin;
            _cellStyle.BorderRight = BorderStyle.Thin;
            _cellStyle.Alignment = HorizontalAlignment.Center;
            _cellStyle.VerticalAlignment = VerticalAlignment.Center;
            var font = _workbook.CreateFont();
            font.FontHeightInPoints = 15;
            _cellStyle.SetFont(font);
            return _cellStyle;
        }

        /// <summary>
        /// 设置单元格值
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="r"></param>
        /// <param name="y"></param>
        /// <param name="value"></param>
        public void SetValue(int r,int c, string value)
        {
            _activeSheet.GetRow(r).GetCell(c).SetCellValue(value);
        }

        /// <summary>
        /// 设置单元格值
        /// </summary>
        /// <param name="row"></param>
        /// <param name="c"></param>
        /// <param name="value"></param>
        public void SetValue(IRow row, int c, string value)
        {
            row.GetCell(c).SetCellValue(value);
        }
        
        /// <summary>
        /// 合并单元格
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="r"></param>
        /// <param name="lastr"></param>
        /// <param name="c"></param>
        /// <param name="lastc"></param>
        public void MergeCell(int r,int lastr, int c,int lastc)
        {
            _activeSheet.AddMergedRegion(new CellRangeAddress(r, lastr, c, lastc));
        }

        /// <summary>
        /// 创建单元格
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="r"></param>
        /// <param name="c"></param>
        public int CreateCell(int r, int c,out List<IRow> rows)
        {
           
            var row = _activeSheet.LastRowNum;
            rows = new List<IRow>();
            // _activeSheet.ShiftRows(row,row,r,true,false);
            for (var i = 1; i < r; i++)
            {
                var inc = _activeSheet.CreateRow(row + i);
                rows.Add(inc);
                for (var j = 0; j < c; j++)
                {
                    inc.CreateCell(j);
                }
            }
            return row+1;
        }

        /// <summary>
        /// 设置图片
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="path"></param>
        public void SetImage( string path,int x,int y,int xc,int yc)
        {
            var bytes = System.IO.File.ReadAllBytes(path);
            var pictureIndex = _workbook.AddPicture(bytes,PictureType.PNG);
            var patriach = _activeSheet.CreateDrawingPatriarch();
            var anchor = patriach.CreateAnchor(0, 0, 0, 0, x, y, xc, yc);
            // anchor.AnchorType = AnchorType.MoveAndResize;
            patriach.CreatePicture(anchor, pictureIndex);
        }
        
        public bool ExcelToPdf(string inputFile,string outputFile)
        {
            Application excelApp = null;
            Workbook excelWorkbook = null;
            var exportSuccessful = true;
            try
            {
                if (string.IsNullOrEmpty(inputFile) || string.IsNullOrEmpty(outputFile)) return false;

                excelApp = new Application
                {
                    Visible = false,
                    DisplayAlerts = false
                };

                excelWorkbook = excelApp.Workbooks.Open(inputFile);
                if (excelWorkbook == null)
                {
                    excelApp.Quit();
                    excelApp = null;
                    return false;
                }

                excelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, outputFile);
              
            }
            catch (Exception ex)
            {
                exportSuccessful = false;
                MessageBox.Show(ex.Message);
            }
            finally
            {
                excelWorkbook?.Close();
                excelApp?.Quit();
            }
            return exportSuccessful;
        }

        public bool ExcelToPdf1(string inputFIle, String outputFile)
        {
            using (FileStream fileStream = new FileStream(outputFile,FileMode.Create,FileAccess.Write))
            {
                Document doc = new Document();
                PdfWriter.GetInstance(doc, fileStream);
                doc.Open();

                // for (int i = 0; i < _workbook.NumberOfSheets; i++)
                // {
                // }
                doc.NewPage();

                var table = new PdfPTable(_activeSheet.GetRow(0).LastCellNum);
                for (var row = 0; row < _activeSheet.LastRowNum; row++)  
                {
                    for (var col = 0; col < _activeSheet.GetRow(row).LastCellNum; col++)
                    {
                        table.AddCell(_activeSheet.GetRow(row).GetCell(col).ToString());
                    }
                }

                doc.Add(table);
                doc.Close();
            }

            return true;
        }
    }
}