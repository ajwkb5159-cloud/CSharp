using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using SUPPTECH_SJ410;


namespace SJ410_Manual
{
    public partial class Form1
    {
        
         public static string _DBCheckpoint_1Point;
        public static string _DBCheckpoint_1Condition;
        public static string _DBCheckpoint_1S;
        public static string _DBCheckpoint_1R;
        public static string _DBCheckpoint_1P;
        public static string _DBCheckpoint_2Point;
        public static string _DBCheckpoint_2Condition;
        public static string _DBCheckpoint_2S;
        public static string _DBCheckpoint_2R;
        public static string _DBCheckpoint_2P;
        public static string _DBCheckpoint_3Point;
        public static string _DBCheckpoint_3Condition;
        public static string _DBCheckpoint_3S;
        public static string _DBCheckpoint_3R;
        public static string _DBCheckpoint_3P;
        public static string _DBCheckpoint_4Point;
        public static string _DBCheckpoint_4Condition;
        public static string _DBCheckpoint_4S;
        public static string _DBCheckpoint_4R;
        public static string _DBCheckpoint_4P;
        public static string _DBCheckpoint_5Point;
        public static string _DBCheckpoint_5Condition;
        public static string _DBCheckpoint_5S;
        public static string _DBCheckpoint_5R;
        public static string _DBCheckpoint_5P;
        public static string _DBCheckpoint_6Point;
        public static string _DBCheckpoint_6Condition;
        public static string _DBCheckpoint_6S;
        public static string _DBCheckpoint_6R;
        public static string _DBCheckpoint_6P;
        public static string _DBCheckpoint_7Point;
        public static string _DBCheckpoint_7Condition;
        public static string _DBCheckpoint_7S;
        public static string _DBCheckpoint_7R;
        public static string _DBCheckpoint_7P;
        public static string _DBCheckpoint_8Point;
        public static string _DBCheckpoint_8Condition;
        public static string _DBCheckpoint_8S;
        public static string _DBCheckpoint_8R;
        public static string _DBCheckpoint_8P;
        public static string _DBCheckpoint_9Point;
        public static string _DBCheckpoint_9Condition;
        public static string _DBCheckpoint_9S;
        public static string _DBCheckpoint_9R;
        public static string _DBCheckpoint_9P;
        
        iTextSharp.text.Image imageAF01, imageAF02, imageAF03, imageAF04, imageAF05, imageAF06, imageAF07, imageAF08, imageAF09;
        
        public void CreateReport1()
        {            
            Document document = new Document(PageSize.A4);
            string[] theoreticalV = new string[10];//add in 2021/9/2增加公差
            string[] toleranceZone = new string[10];//add in 2021/9/2增加公差比例
            string[] upperDeviation = new string[10];//add in 2021/9/2增加上公差
            string[] lowerDeviation = new string[10];//add in 2021/9/2增加下公差
            string[] offset = new string[10];//add in 2021/9/2增加偏差

            try
            {
                var path = Directory.GetCurrentDirectory() + "\\PdfFile";
                if (false == Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }                
                DateTime d = DateTime.Now;
                var name = d.ToString("yyyyMMddHHmmss");
                filename ="\\" + txtMod.Text + "-" + cmbOperationSelect.Text + "-" + cmbAxis.Text +"-" + name + ".pdf";
                var path2 = path + filename;
                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(path2, FileMode.Create));
                
                document.Open();
                pdfWriter.PageEvent = new HeaderAndFooterEvent();
                HeaderAndFooterEvent.tpl = pdfWriter.DirectContent.CreateTemplate(100, 100); //模版的宽度和高度
                HeaderAndFooterEvent.PAGE_NUMBER = true;//开始书写页眉页脚
            }
            catch (Exception ex)
            {
                MessageBox.Show("粗糙度：" + ex.Message);
                return;
            }

            //设置中文字体
            BaseFont bfHei = BaseFont.CreateFont(@"C:\\Windows\\Fonts\\simhei.ttf", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            iTextSharp.text.Font fonttitle = new iTextSharp.text.Font(bfHei, 16);//标题字体
            iTextSharp.text.Font font1 = new iTextSharp.text.Font(bfHei, 9);
            BaseFont bfont = BaseFont.CreateFont(@"C:\\Windows\\Fonts\\simsun.ttc,1", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            iTextSharp.text.Font CellFont = new iTextSharp.text.Font(bfont, 8);//单元格中的字体


            PdfPTable pdfPTable = new PdfPTable(14);//modify in 2021/8/20
            pdfPTable.TotalWidth = 550;
            pdfPTable.LockedWidth = true;//modify in 2020/5/18
            //pdfPTable.SetWidths(new int[5]);//表格每列宽度，参数为数组
            pdfPTable.WidthPercentage = 100;//表格总宽度100%
            float[] widths = new float[] { 23, 20, 65, 32, 115, 5, 30, 30, 30, 30, 30, 50, 45, 45 };//modify in 2021/8/20
            pdfPTable.SetWidths(widths);
            //表头
            #region
            PdfPCell cell1_1;
            //添加标题                    
            cell1_1 = new PdfPCell(new Phrase("长春连杆二线自动测量报告", fonttitle));
            //cell1_1 = new PdfPCell(new Phrase("FAW-VW T-PP-1 MEASURING ROOM", fonttitle));
            //cell1_1 = new PdfPCell(new Phrase("天津泰美科科技有限公司", fonttitle));
            cell1_1.HorizontalAlignment = Element.ALIGN_CENTER;
            cell1_1.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell1_1.MinimumHeight = 40;
            cell1_1.BorderWidthRight = 0;
            cell1_1.Colspan = 13;
            pdfPTable.AddCell(cell1_1);
            //string logopath = Directory.GetCurrentDirectory() + "\\Logo.jpg";
            string logopath = Directory.GetCurrentDirectory() + "\\ICON.png";
            iTextSharp.text.Image img1 = iTextSharp.text.Image.GetInstance(logopath);
            img1.WidthPercentage = 50;
            
            //PdfPCell cell1_7;
            //cell1_7 = new PdfPCell(new Phrase("", fonttitle));
            //cell1_7.BorderWidthLeft = 0;
            //cell1_7.BorderWidthRight = 0;
            //pdfPTable.AddCell(cell1_7);
            //PdfPCell cell1_8;
            //cell1_8 = new PdfPCell(new Phrase("", fonttitle));
            ////cell1_8.Image = img1;
            ////cell1_8.Image.WidthPercentage = 50;
            //cell1_8.BorderWidthLeft = 0;
            //cell1_8.BorderWidthRight = 0;
            //pdfPTable.AddCell(cell1_8);
            PdfPCell cell1_9;
            cell1_9 = new PdfPCell(new Phrase("", fonttitle));
            cell1_9.BorderWidthLeft = 0;
            cell1_9.Image = img1;
            cell1_9.Image.WidthPercentage = 50;
            //cell1_9.Colspan = 2;
            pdfPTable.AddCell(cell1_9);

            PdfPCell cell2_1;
            cell2_1 = new PdfPCell(new Phrase("测量描述", font1));
            cell2_1.HorizontalAlignment = Element.ALIGN_LEFT;
            cell2_1.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell2_1.MinimumHeight = 10;
            cell2_1.BorderWidthBottom = 0;
            cell2_1.BorderWidthRight = 0;
            cell2_1.Colspan = 2;
            pdfPTable.AddCell(cell2_1);
            PdfPCell cell2_2;
            cell2_2 = new PdfPCell(new Phrase("测量设备", font1));
            cell2_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell2_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell2_2.MinimumHeight = 10;
            cell2_2.BorderWidthBottom = 0;
            cell2_2.BorderWidthRight = 0;
            cell2_2.BorderWidthLeft = 0;
            cell2_2.Colspan = 2;
            pdfPTable.AddCell(cell2_2);
            PdfPCell cell2_3;
            cell2_3 = new PdfPCell(new Phrase("三丰粗糙度测量仪", font1));
            cell2_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell2_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell2_3.MinimumHeight = 10;
            cell2_3.BorderWidthBottom = 0;
            cell2_3.BorderWidthLeft = 0;
            cell2_3.Colspan = 2;
            pdfPTable.AddCell(cell2_3);

            PdfPCell cell2_5;
            cell2_5 = new PdfPCell(new Phrase("生产线名称", font1));
            cell2_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell2_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell2_5.MinimumHeight = 10;
            cell2_5.BorderWidthBottom = 0;
            cell2_5.BorderWidthRight = 0;
            cell2_5.Colspan = 2;
            pdfPTable.AddCell(cell2_5);
            PdfPCell cell2_6;
            cell2_6 = new PdfPCell(new Phrase("长春连杆二线", font1));
            cell2_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell2_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell2_6.MinimumHeight = 10;
            cell2_6.BorderWidthLeft = 0;
            cell2_6.BorderWidthRight = 0;
            cell2_6.BorderWidthBottom = 0;
            cell2_6.Colspan = 5;
            pdfPTable.AddCell(cell2_6);

            //零件二维码显示位置
            PdfPCell cell2_7;
            cell2_7 = new PdfPCell(new Phrase("", font1));
            //cell2_7.Image = GetQRCode("123456789");
            string QRcode;
            if(cmbAxis.Text == "0")
            {
                QRcode = txtQRCode.Text + cmbOperationSelect.Text;
            }
            else
            {
                QRcode = txtQRCode.Text + cmbOperationSelect.Text + cmbAxis.Text;
            }            
            // cell2_7.Image = GetQRCode(QRcode);
            // cell2_7.Image.WidthPercentage = 70;
            cell2_7.HorizontalAlignment = Element.ALIGN_RIGHT;
            cell2_7.BorderWidthBottom = 0;
            cell2_7.BorderWidthLeft = 0;
            //cell2_7.Colspan = 2;
            cell2_7.Rowspan = 6;
            pdfPTable.AddCell(cell2_7);

            PdfPCell cell3_1;
            cell3_1 = new PdfPCell(new Phrase("", font1));
            cell3_1.BorderWidthTop = 0;
            cell3_1.BorderWidthBottom = 0;
            cell3_1.BorderWidthRight = 0;
            cell3_1.Colspan = 2;
            pdfPTable.AddCell(cell3_1);
            PdfPCell cell3_2;
            cell3_2 = new PdfPCell(new Phrase("设备型号", font1));
            cell3_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell3_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell3_2.MinimumHeight = 10;
            cell3_2.BorderWidthTop = 0;
            cell3_2.BorderWidthBottom = 0;
            cell3_2.BorderWidthRight = 0;
            cell3_2.BorderWidthLeft = 0;
            cell3_2.Colspan = 2;
            pdfPTable.AddCell(cell3_2);
            PdfPCell cell3_3;
            cell3_3 = new PdfPCell(new Phrase("SJ-410", font1));
            cell3_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell3_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell3_3.MinimumHeight = 10;
            cell3_3.BorderWidthTop = 0;
            cell3_3.BorderWidthBottom = 0;
            cell3_3.BorderWidthLeft = 0;
            cell3_3.Colspan = 2;
            pdfPTable.AddCell(cell3_3);
            PdfPCell cell3_5;
            cell3_5 = new PdfPCell(new Phrase("工序号", font1));
            cell3_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell3_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell3_5.MinimumHeight = 10;
            cell3_5.BorderWidthTop = 0;
            cell3_5.BorderWidthBottom = 0;
            cell3_5.BorderWidthRight = 0;
            cell3_5.Colspan = 2;
            pdfPTable.AddCell(cell3_5);
            PdfPCell cell3_6;
            cell3_6 = new PdfPCell(new Phrase(cmbOperationSelect.Text, font1));
            cell3_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell3_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell3_6.MinimumHeight = 10;
            cell3_6.BorderWidthTop = 0;
            cell3_6.BorderWidthBottom = 0;
            cell3_6.BorderWidthRight = 0;
            cell3_6.BorderWidthLeft = 0;
            cell3_6.Colspan = 6;
            pdfPTable.AddCell(cell3_6);


            PdfPCell cell4_1;
            cell4_1 = new PdfPCell(new Phrase("", font1));
            cell4_1.BorderWidthTop = 0;
            cell4_1.BorderWidthBottom = 0;
            cell4_1.BorderWidthRight = 0;
            pdfPTable.AddCell(cell4_1);
            PdfPCell cell4_2;
            cell4_2 = new PdfPCell(new Phrase("", font1));
            cell4_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell4_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell4_2.MinimumHeight = 10;
            cell4_2.BorderWidthTop = 0;
            cell4_2.BorderWidthBottom = 0;
            cell4_2.BorderWidthRight = 0;
            cell4_2.BorderWidthLeft = 0;
            pdfPTable.AddCell(cell4_2);
            PdfPCell cell4_3;
            cell4_3 = new PdfPCell(new Phrase("", font1));
            cell4_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell4_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell4_3.MinimumHeight = 10;
            cell4_3.BorderWidthTop = 0;
            cell4_3.BorderWidthBottom = 0;
            cell4_3.BorderWidthLeft = 0;
            cell4_3.Colspan = 4;
            pdfPTable.AddCell(cell4_3);
            PdfPCell cell4_5;
            cell4_5 = new PdfPCell(new Phrase("机床序号", font1));
            cell4_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell4_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell4_5.MinimumHeight = 10;
            cell4_5.BorderWidthTop = 0;
            cell4_5.BorderWidthBottom = 0;
            cell4_5.BorderWidthRight = 0;
            cell4_5.Colspan = 2;
            pdfPTable.AddCell(cell4_5);
            PdfPCell cell4_6;
            cell4_6 = new PdfPCell(new Phrase(cmbOperationSelect.Text, font1));
            cell4_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell4_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell4_6.MinimumHeight = 10;
            cell4_6.BorderWidthTop = 0;
            cell4_6.BorderWidthBottom = 0;
            cell4_6.BorderWidthRight = 0;
            cell4_6.BorderWidthLeft = 0;
            cell4_6.Colspan = 6;
            pdfPTable.AddCell(cell4_6);

            PdfPCell cell5_1;
            cell5_1 = new PdfPCell(new Phrase("", font1));
            cell5_1.BorderWidthTop = 0;
            cell5_1.BorderWidthBottom = 0;
            cell5_1.BorderWidthRight = 0;
            cell5_1.Colspan = 2;
            pdfPTable.AddCell(cell5_1);
            PdfPCell cell5_2;
            cell5_2 = new PdfPCell(new Phrase("", font1));
            cell5_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell5_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell5_2.MinimumHeight = 10;
            cell5_2.BorderWidthTop = 0;
            cell5_2.BorderWidthBottom = 0;
            cell5_2.BorderWidthRight = 0;
            cell5_2.BorderWidthLeft = 0;
            cell5_2.Colspan = 2;
            pdfPTable.AddCell(cell5_2);
            PdfPCell cell5_3;
            cell5_3 = new PdfPCell(new Phrase("", font1));
            cell5_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell5_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell5_3.MinimumHeight = 10;
            cell5_3.BorderWidthTop = 0;
            cell5_3.BorderWidthBottom = 0;
            cell5_3.BorderWidthLeft = 0;
            cell5_3.Colspan = 2;
            pdfPTable.AddCell(cell5_3);
            PdfPCell cell5_5;
            cell5_5 = new PdfPCell(new Phrase("加工轴序号", font1));
            cell5_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell5_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell5_5.MinimumHeight = 10;
            cell5_5.BorderWidthTop = 0;
            cell5_5.BorderWidthBottom = 0;
            cell5_5.BorderWidthRight = 0;
            cell5_5.Colspan = 2;
            pdfPTable.AddCell(cell5_5);
            PdfPCell cell5_6;
            if(cmbOperationSelect.Text == "AF10" || cmbOperationSelect.Text == "AF50")
            {
                cell5_6 = new PdfPCell(new Phrase("0", CellFont));
            }
            else
                cell5_6 = new PdfPCell(new Phrase(cmbAxis.Text, font1));
            cell5_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell5_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell5_6.MinimumHeight = 10;
            cell5_6.BorderWidthTop = 0;
            cell5_6.BorderWidthBottom = 0;
            cell5_6.BorderWidthRight = 0;
            cell5_6.BorderWidthLeft = 0;
            cell5_6.Colspan = 6;
            pdfPTable.AddCell(cell5_6);
                        
            PdfPCell cell6_1;
            cell6_1 = new PdfPCell(new Phrase("", font1));
            cell6_1.HorizontalAlignment = Element.ALIGN_LEFT;
            cell6_1.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell6_1.MinimumHeight = 10;
            cell6_1.BorderWidthTop = 0;
            cell6_1.BorderWidthBottom = 0;
            cell6_1.BorderWidthRight = 0;
            cell6_1.Colspan = 2;
            pdfPTable.AddCell(cell6_1);
            PdfPCell cell6_2;
            cell6_2 = new PdfPCell(new Phrase("", font1));
            cell6_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell6_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell6_2.BorderWidthTop = 0;
            cell6_2.BorderWidthBottom = 0;
            cell6_2.BorderWidthRight = 0;
            cell6_2.BorderWidthLeft = 0;
            cell6_2.MinimumHeight = 10;
            cell6_2.Colspan = 2;
            pdfPTable.AddCell(cell6_2);
            PdfPCell cell6_3;
            cell6_3 = new PdfPCell(new Phrase("", font1));
            cell6_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell6_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell6_3.BorderWidthTop = 0;
            cell6_3.BorderWidthBottom = 0;
            cell6_3.BorderWidthLeft = 0;
            cell6_3.MinimumHeight = 10;
            cell6_3.Colspan = 2;
            pdfPTable.AddCell(cell6_3);
            PdfPCell cell6_5;
            cell6_5 = new PdfPCell(new Phrase("", font1));
            cell6_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell6_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell6_5.MinimumHeight = 10;
            cell6_5.BorderWidthTop = 0;
            cell6_5.BorderWidthBottom = 0;
            cell6_5.BorderWidthRight = 0;
            pdfPTable.AddCell(cell6_5);
            PdfPCell cell6_6;
            cell6_6 = new PdfPCell(new Phrase("", font1));
            cell6_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell6_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell6_6.MinimumHeight = 10;
            cell6_6.BorderWidthTop = 0;
            cell6_6.BorderWidthBottom = 0;
            cell6_6.BorderWidthLeft = 0;
            cell6_6.BorderWidthRight = 0;
            cell6_6.Colspan = 7;
            pdfPTable.AddCell(cell6_6);

            PdfPCell cell7_1;
            cell7_1 = new PdfPCell(new Phrase("测量时间", font1));
            cell7_1.BorderWidthTop = 0;
            cell7_1.BorderWidthBottom = 0;
            cell7_1.BorderWidthRight = 0;
            cell7_1.Colspan = 2;
            pdfPTable.AddCell(cell7_1);
            PdfPCell cell7_2;
            cell7_2 = new PdfPCell(new Phrase("开始时间", font1));
            cell7_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell7_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell7_2.MinimumHeight = 10;
            cell7_2.BorderWidthTop = 0;
            cell7_2.BorderWidthBottom = 0;
            cell7_2.BorderWidthRight = 0;
            cell7_2.BorderWidthLeft = 0;
            cell7_2.Colspan = 2;
            pdfPTable.AddCell(cell7_2);
            PdfPCell cell7_3;
            cell7_3 = new PdfPCell(new Phrase(ST, font1));
            cell7_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell7_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell7_3.MinimumHeight = 10;
            cell7_3.BorderWidthTop = 0;
            cell7_3.BorderWidthBottom = 0;
            cell7_3.BorderWidthLeft = 0;
            cell7_3.Colspan = 2;
            pdfPTable.AddCell(cell7_3);
            PdfPCell cell7_5;
            cell7_5 = new PdfPCell(new Phrase("零件号", font1));
            cell7_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell7_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell7_5.MinimumHeight = 10;
            cell7_5.BorderWidthTop = 0;
            cell7_5.BorderWidthBottom = 0;
            cell7_5.BorderWidthRight = 0;
            cell7_5.Colspan = 2;
            pdfPTable.AddCell(cell7_5);
            PdfPCell cell7_6;
            cell7_6 = new PdfPCell(new Phrase("_DBPart_Num", font1));
            cell7_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell7_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell7_6.MinimumHeight = 10;
            cell7_6.BorderWidthTop = 0;
            cell7_6.BorderWidthBottom = 0;
            cell7_6.BorderWidthLeft = 0;
            cell7_6.BorderWidthRight = 0;
            cell7_6.Colspan = 6;
            pdfPTable.AddCell(cell7_6);

            PdfPCell cell8_1;
            cell8_1 = new PdfPCell(new Phrase("", font1));
            cell8_1.HorizontalAlignment = Element.ALIGN_LEFT;
            cell8_1.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell8_1.MinimumHeight = 10;
            cell8_1.BorderWidthTop = 0;
            cell8_1.BorderWidthBottom = 0;
            cell8_1.BorderWidthRight = 0;
            cell8_1.Colspan = 2;
            pdfPTable.AddCell(cell8_1);
            PdfPCell cell8_2;
            cell8_2 = new PdfPCell(new Phrase("结束时间", font1));
            cell8_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell8_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell8_2.BorderWidthTop = 0;
            cell8_2.BorderWidthBottom = 0;
            cell8_2.BorderWidthRight = 0;
            cell8_2.BorderWidthLeft = 0;
            cell8_2.MinimumHeight = 10;
            cell8_2.Colspan = 2;
            pdfPTable.AddCell(cell8_2);
            PdfPCell cell8_3;
            cell8_3 = new PdfPCell(new Phrase(ET, font1));
            cell8_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell8_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell8_3.BorderWidthTop = 0;
            cell8_3.BorderWidthBottom = 0;
            cell8_3.BorderWidthLeft = 0;
            cell8_3.MinimumHeight = 10;
            cell8_3.Colspan = 2;
            pdfPTable.AddCell(cell8_3);
            PdfPCell cell8_5;
            cell8_5 = new PdfPCell(new Phrase("零件类型", font1));
            cell8_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell8_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell8_5.MinimumHeight = 10;
            cell8_5.BorderWidthTop = 0;
            cell8_5.BorderWidthBottom = 0;
            cell8_5.BorderWidthRight = 0;
            cell8_5.Colspan = 2;
            pdfPTable.AddCell(cell8_5);
            PdfPCell cell8_6;
            cell8_6 = new PdfPCell(new Phrase(txtMod.Text, font1));
            cell8_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell8_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell8_6.MinimumHeight = 10;
            cell8_6.BorderWidthLeft = 0;
            cell8_6.BorderWidthTop = 0;
            cell8_6.BorderWidthBottom = 0;
            cell8_6.Colspan = 6;
            pdfPTable.AddCell(cell8_6);


            PdfPCell cell9_1;
            cell9_1 = new PdfPCell(new Phrase("", font1));
            cell9_1.HorizontalAlignment = Element.ALIGN_LEFT;
            cell9_1.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell9_1.BorderWidthTop = 0;
            cell9_1.BorderWidthBottom = 0;
            cell9_1.BorderWidthRight = 0;
            cell9_1.MinimumHeight = 10;
            cell9_1.Colspan = 2;
            pdfPTable.AddCell(cell9_1);
            PdfPCell cell9_2;
            cell9_2 = new PdfPCell(new Phrase("上次校准时间", font1));
            cell9_2.HorizontalAlignment = Element.ALIGN_LEFT;
            cell9_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell9_2.BorderWidthTop = 0;
            cell9_2.BorderWidthBottom = 0;
            cell9_2.BorderWidthRight = 0;
            cell9_2.BorderWidthLeft = 0;
            cell9_2.MinimumHeight = 10;
            cell9_2.Colspan = 2;
            pdfPTable.AddCell(cell9_2);
            PdfPCell cell9_3;
            cell9_3 = new PdfPCell(new Phrase(cmbLine.Text, font1));
            cell9_3.HorizontalAlignment = Element.ALIGN_LEFT;
            cell9_3.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell9_3.MinimumHeight = 10;
            cell9_3.BorderWidthTop = 0;
            cell9_3.BorderWidthBottom = 0;
            cell9_3.BorderWidthLeft = 0;
            cell9_3.Colspan = 2;
            pdfPTable.AddCell(cell9_3);
            PdfPCell cell9_5;
            cell9_5 = new PdfPCell(new Phrase("零件二维码", font1));
            cell9_5.HorizontalAlignment = Element.ALIGN_LEFT;
            cell9_5.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell9_5.MinimumHeight = 10;
            cell9_5.BorderWidthTop = 0;
            cell9_5.BorderWidthBottom = 0;
            cell9_5.BorderWidthRight = 0;
            cell9_5.Colspan = 2;
            pdfPTable.AddCell(cell9_5);
            PdfPCell cell9_6;
            cell9_6 = new PdfPCell(new Phrase(txtQRCode.Text, font1));
            cell9_6.HorizontalAlignment = Element.ALIGN_LEFT;
            cell9_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell9_6.MinimumHeight = 10;
            cell9_6.BorderWidthLeft = 0;
            cell9_6.BorderWidthTop = 0;
            cell9_6.BorderWidthBottom = 0;
            cell9_6.Colspan = 6;
            pdfPTable.AddCell(cell9_6);
            #endregion            

            //测量数据表头
            PdfPCell cell10_1;
            cell10_1 = new PdfPCell(new Phrase("序号", CellFont));
            cell10_1.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_1.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_1.MinimumHeight = 15;
            pdfPTable.AddCell(cell10_1);            
            PdfPCell cell10_2;
            cell10_2 = new PdfPCell(new Phrase("测量点位", CellFont));
            cell10_2.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_2.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_2.MinimumHeight = 10;
            cell10_2.Colspan = 2;//modify in 2021/8/2   3->2
            pdfPTable.AddCell(cell10_2);
            PdfPCell cell10_4;
            cell10_4 = new PdfPCell(new Phrase("测量条件", CellFont));
            cell10_4.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_4.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_4.MinimumHeight = 10;
            cell10_4.Colspan = 3;//modify in 2021/8/2   2->-3
            pdfPTable.AddCell(cell10_4);
            PdfPCell cell10_6;
            cell10_6 = new PdfPCell(new Phrase("测量项", CellFont));///////
            cell10_6.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_6.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_6.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_6);
            PdfPCell cell10_7;
            cell10_7 = new PdfPCell(new Phrase("理论值", CellFont));///////
            cell10_7.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_7.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_7.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_7);
            PdfPCell cell10_8;
            cell10_8 = new PdfPCell(new Phrase("上公差", CellFont));///////
            cell10_8.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_8.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_8.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_8);
            PdfPCell cell10_9;
            cell10_9 = new PdfPCell(new Phrase("下公差", CellFont));///////
            cell10_9.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_9.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_9.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_9);
            PdfPCell cell10_10;
            cell10_10 = new PdfPCell(new Phrase("实测值", CellFont));///////
            cell10_10.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_10.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_10.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_10);
            PdfPCell cell10_11;
            cell10_11 = new PdfPCell(new Phrase("偏差值", CellFont));///////
            cell10_11.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_11.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_11.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_11);
            PdfPCell cell10_12;
            cell10_12 = new PdfPCell(new Phrase("公差比例%", CellFont));///////
            cell10_12.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_12.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_12.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_12);
            PdfPCell cell10_13;
            cell10_13 = new PdfPCell(new Phrase("测量结果", CellFont));///////
            cell10_13.HorizontalAlignment = Element.ALIGN_CENTER;
            cell10_13.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell10_13.MinimumHeight = 10;
            //cell10_6.Colspan = 4;
            pdfPTable.AddCell(cell10_13);

            //测量点信息
            //AF10测量记录表格模板
            if (cmbOperationSelect.Text == "AF10" || cmbOperationSelect.Text == "AF50")
            {
                if (cmbOperationSelect.Text == "AF10")
                {
                    theoreticalV[1] = "0";
                    theoreticalV[2] = "0";
                    theoreticalV[3] = "0";
                    theoreticalV[4] = "0";
                    upperDeviation[1] = "25";
                    upperDeviation[2] = "25";
                    upperDeviation[3] = "25";
                    upperDeviation[4] = "25";
                    lowerDeviation[1] = "0";
                    lowerDeviation[2] = "0";
                    lowerDeviation[3] = "0";
                    lowerDeviation[4] = "0";

                    //theoreticalV[1] = "25";
                    //theoreticalV[2] = "25";
                    //theoreticalV[3] = "25";
                    //theoreticalV[4] = "25";
                    //upperDeviation[1] = "2.5";
                    //upperDeviation[2] = "2.5";
                    //upperDeviation[3] = "2.5";
                    //upperDeviation[4] = "2.5";
                    //lowerDeviation[1] = "-2.5";
                    //lowerDeviation[2] = "-2.5";
                    //lowerDeviation[3] = "-2.5";
                    //lowerDeviation[4] = "-2.5";
                }
                else if (cmbOperationSelect.Text == "AF50")
                {
                    theoreticalV[1] = "0";
                    theoreticalV[2] = "0";
                    theoreticalV[3] = "0";
                    theoreticalV[4] = "0";
                    upperDeviation[1] = "10";
                    upperDeviation[2] = "10";
                    upperDeviation[3] = "10";
                    upperDeviation[4] = "10";
                    lowerDeviation[1] = "0";
                    lowerDeviation[2] = "0";
                    lowerDeviation[3] = "0";
                    lowerDeviation[4] = "0";

                    //theoreticalV[1] = "10";
                    //theoreticalV[2] = "10";
                    //theoreticalV[3] = "10";
                    //theoreticalV[4] = "10";
                    //upperDeviation[1] = "1";
                    //upperDeviation[2] = "1";
                    //upperDeviation[3] = "1";
                    //upperDeviation[4] = "1";
                    //lowerDeviation[1] = "-1";
                    //lowerDeviation[2] = "-1";
                    //lowerDeviation[3] = "-1";
                    //lowerDeviation[4] = "-1";
                }
                int t1, t2, t3, t4;
                int i1, i2, i21, i22, i31, i32, i41, i42;
                string item1 = "", item2 = "", item3 = "", item4 = "", r1 = "", r2 = "", r3 = "", r4 = "";
                if (_DBCheckpoint_1S != "")
                {
                    t1 = _DBCheckpoint_1S.IndexOf(' ');
                    item1 = _DBCheckpoint_1S.Substring(0, t1).Trim();//测量项
                    i1 = _DBCheckpoint_1S.IndexOf('z');
                    i2 = _DBCheckpoint_1S.IndexOf('u');
                    r1 = _DBCheckpoint_1S.Substring(i1 + 1, i2 - i1-1).Trim();//实测值
                    offset[1] = (double.Parse(r1) - double.Parse(theoreticalV[1])).ToString();//偏差
                    if (double.Parse(offset[1]) >= double.Parse(upperDeviation[1]) || double.Parse(offset[1]) < double.Parse(lowerDeviation[1]))
                    {
                        toleranceZone[1] = ">=100";
                    }
                    else if (double.Parse(offset[1]) < double.Parse(upperDeviation[1]) && double.Parse(offset[1]) > double.Parse(lowerDeviation[1]))
                    {
                        if (double.Parse(offset[1]) > 0)
                        {
                            toleranceZone[1] = Convert.ToInt32(double.Parse(offset[1]) / double.Parse(upperDeviation[1]) * 100).ToString();
                        }
                        else if (double.Parse(offset[1]) < 0)
                        {
                            toleranceZone[1] = Convert.ToInt32(double.Parse(offset[1]) / double.Parse(lowerDeviation[1]) * 100).ToString();
                        }
                        else if (double.Parse(offset[1]) == 0)
                        {
                            toleranceZone[1] = "0";
                        }
                    }
                }                
                if (_DBCheckpoint_2S != "")
                {
                    t2 = _DBCheckpoint_2S.IndexOf(' ');
                    item2 = _DBCheckpoint_2S.Substring(0, t2).Trim();//测量项
                    i21 = _DBCheckpoint_2S.IndexOf('z');
                    i22 = _DBCheckpoint_2S.IndexOf('u');
                    r2 = _DBCheckpoint_2S.Substring(i21 + 1, i22 - i21-1).Trim();//实测值
                    offset[2] = (double.Parse(r2) - double.Parse(theoreticalV[2])).ToString();//偏差
                    if (double.Parse(offset[2]) >= double.Parse(upperDeviation[2]) || double.Parse(offset[2]) < double.Parse(lowerDeviation[2]))
                    {
                        toleranceZone[2] = ">=100";
                    }
                    else if (double.Parse(offset[2]) < double.Parse(upperDeviation[2]) && double.Parse(offset[2]) > double.Parse(lowerDeviation[2]))
                    {
                        if (double.Parse(offset[2]) > 0)
                        {
                            toleranceZone[2] = Convert.ToInt32(double.Parse(offset[2]) / double.Parse(upperDeviation[2]) * 100).ToString();
                        }
                        else if (double.Parse(offset[2]) < 0)
                        {
                            toleranceZone[2] = Convert.ToInt32(double.Parse(offset[2]) / double.Parse(lowerDeviation[2]) * 100).ToString();
                        }
                        else if (double.Parse(offset[2]) == 0)
                        {
                            toleranceZone[2] = "0";
                        }
                    }
                }                
                if (_DBCheckpoint_3S != "")
                {
                    t3 = _DBCheckpoint_3S.IndexOf(' ');
                    item3 = _DBCheckpoint_3S.Substring(0, t3).Trim();//测量项
                    i31 = _DBCheckpoint_3S.IndexOf('z');
                    i32 = _DBCheckpoint_3S.IndexOf('u');
                    r3 = _DBCheckpoint_3S.Substring(i31 + 1, i32 - i31-1).Trim();//实测值
                    offset[3] = (double.Parse(r3) - double.Parse(theoreticalV[3])).ToString();//偏差
                    if (double.Parse(offset[3]) >= double.Parse(upperDeviation[3]) || double.Parse(offset[3]) < double.Parse(lowerDeviation[3]))
                    {
                        toleranceZone[3] = ">=100";
                    }
                    else if (double.Parse(offset[3]) < double.Parse(upperDeviation[3]) && double.Parse(offset[3]) > double.Parse(lowerDeviation[3]))
                    {
                        if (double.Parse(offset[3]) > 0)
                        {
                            toleranceZone[3] = Convert.ToInt32(double.Parse(offset[3]) / double.Parse(upperDeviation[3]) * 100).ToString();
                        }
                        else if (double.Parse(offset[3]) < 0)
                        {
                            toleranceZone[3] = Convert.ToInt32(double.Parse(offset[3]) / double.Parse(lowerDeviation[3]) * 100).ToString();
                        }
                        else if (double.Parse(offset[3]) == 0)
                        {
                            toleranceZone[3] = "0";
                        }
                    }
                }                
                if (_DBCheckpoint_4S != "")
                {
                    t4 = _DBCheckpoint_4S.IndexOf(' ');
                    item4 = _DBCheckpoint_4S.Substring(0, t4).Trim();//测量项
                    i41 = _DBCheckpoint_4S.IndexOf('z');
                    i42 = _DBCheckpoint_4S.IndexOf('u');
                    r4 = _DBCheckpoint_4S.Substring(i41 + 1, i42 - i41-1).Trim();//实测值
                    offset[4] = (double.Parse(r4) - double.Parse(theoreticalV[4])).ToString();//偏差
                    if (double.Parse(offset[4]) >= double.Parse(upperDeviation[4]) || double.Parse(offset[4]) < double.Parse(lowerDeviation[4]))
                    {
                        toleranceZone[4] = ">=100";
                    }
                    else if (double.Parse(offset[4]) < double.Parse(upperDeviation[4]) && double.Parse(offset[4]) > double.Parse(lowerDeviation[4]))
                    {
                        if (double.Parse(offset[4]) > 0)
                        {
                            toleranceZone[4] = Convert.ToInt32(double.Parse(offset[4]) / double.Parse(upperDeviation[4]) * 100).ToString();
                        }
                        else if (double.Parse(offset[4]) < 0)
                        {
                            toleranceZone[4] = Convert.ToInt32(double.Parse(offset[4]) / double.Parse(lowerDeviation[4]) * 100).ToString();
                        }
                        else if (double.Parse(offset[4]) == 0)
                        {
                            toleranceZone[4] = "0";
                        }
                    }
                }
                
                #region//数据表格
                //Row11
                PdfPCell cell11_1;
                cell11_1 = new PdfPCell(new Phrase("1", CellFont));
                if (toleranceZone[1] == ">=100")
                {                    
                    cell11_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[1]) > 75)//add in 2021/9/2
                {
                    cell11_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell11_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_1.VerticalAlignment = Element.ALIGN_MIDDLE;                              
                pdfPTable.AddCell(cell11_1);
                PdfPCell cell11_2;
                cell11_2 = new PdfPCell(new Phrase(_DBCheckpoint_1Point, CellFont));
                cell11_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell11_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_2.MinimumHeight = 15;
                cell11_2.Colspan = 2;
                pdfPTable.AddCell(cell11_2);
                PdfPCell cell11_4;
                cell11_4 = new PdfPCell(new Phrase(_DBCheckpoint_1Condition, CellFont));
                cell11_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell11_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_4.MinimumHeight = 10;
                cell11_4.Colspan = 3;
                pdfPTable.AddCell(cell11_4);
                PdfPCell cell11_7;                
                cell11_7 = new PdfPCell(new Phrase(item1, CellFont));//测量项
                cell11_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_7.MinimumHeight = 10;
                //cell11_7.Colspan = 3;
                pdfPTable.AddCell(cell11_7);
                PdfPCell cell11_8;                
                cell11_8 = new PdfPCell(new Phrase(theoreticalV[1], CellFont));//////////
                cell11_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_8.MinimumHeight = 10;
                //cell11_8.Colspan = 3;
                pdfPTable.AddCell(cell11_8);
                PdfPCell cell11_9;
                cell11_9 = new PdfPCell(new Phrase(upperDeviation[1], CellFont));//////////
                cell11_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_9.MinimumHeight = 10;                
                pdfPTable.AddCell(cell11_9);
                PdfPCell cell11_10;
                cell11_10 = new PdfPCell(new Phrase(lowerDeviation[1], CellFont));//////////
                cell11_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_10);
                PdfPCell cell11_11;                
                cell11_11 = new PdfPCell(new Phrase(r1, CellFont));//////////
                cell11_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_11);
                PdfPCell cell11_12;                
                cell11_12 = new PdfPCell(new Phrase(offset[1], CellFont));//////////
                cell11_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_12);
                PdfPCell cell11_13;                
                cell11_13 = new PdfPCell(new Phrase(toleranceZone[1], CellFont));//////////
                if (toleranceZone[1] == ">=100")
                {
                    cell11_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[1]) > 75)//add in 2021/9/2
                {
                    cell11_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell11_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_13);
                PdfPCell cell11_14;
                cell11_14 = new PdfPCell(new Phrase(_DBCheckpoint_1R, CellFont));                
                cell11_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_14);
                //Row12
                PdfPCell cell12_1;
                cell12_1 = new PdfPCell(new Phrase("2", CellFont));
                if (toleranceZone[2] == ">=100")
                {
                    cell12_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[2]) > 75)//add in 2021/9/2
                {
                    cell12_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell12_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfPTable.AddCell(cell12_1);
                PdfPCell cell12_2;
                cell12_2 = new PdfPCell(new Phrase(_DBCheckpoint_2Point, CellFont));
                cell12_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell12_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_2.MinimumHeight = 15;
                cell12_2.Colspan = 2;
                pdfPTable.AddCell(cell12_2);
                PdfPCell cell12_4;
                cell12_4 = new PdfPCell(new Phrase(_DBCheckpoint_2Condition, CellFont));
                cell12_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell12_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_4.MinimumHeight = 10;
                cell12_4.Colspan = 3;
                pdfPTable.AddCell(cell12_4);
                PdfPCell cell12_7;                              
                cell12_7 = new PdfPCell(new Phrase(item2, CellFont));//测量项
                cell12_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_7.MinimumHeight = 10;
                //cell12_7.Colspan = 3;
                pdfPTable.AddCell(cell12_7);
                PdfPCell cell12_8;
                cell12_8 = new PdfPCell(new Phrase(theoreticalV[2], CellFont));//////////
                cell12_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_8.MinimumHeight = 10;
                //cell12_8.Colspan = 3;
                pdfPTable.AddCell(cell12_8);
                PdfPCell cell12_9;
                cell12_9 = new PdfPCell(new Phrase(upperDeviation[2], CellFont));//////////
                cell12_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_9);
                PdfPCell cell12_10;
                cell12_10 = new PdfPCell(new Phrase(lowerDeviation[2], CellFont));//////////
                cell12_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_10);
                PdfPCell cell12_11;                
                cell12_11 = new PdfPCell(new Phrase(r2, CellFont));//////////
                cell12_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_11);
                PdfPCell cell12_12;
                cell12_12 = new PdfPCell(new Phrase(offset[2], CellFont));//////////
                cell12_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_12);
                PdfPCell cell12_13;
                cell12_13 = new PdfPCell(new Phrase(toleranceZone[2], CellFont));//////////
                if (toleranceZone[2] == ">=100")
                {
                    cell12_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[2]) > 75)//add in 2021/9/2
                {
                    cell12_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell12_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_13);
                PdfPCell cell12_14;
                cell12_14 = new PdfPCell(new Phrase(_DBCheckpoint_2R, CellFont));
                cell12_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_14);
                //Row13
                PdfPCell cell13_1;
                cell13_1 = new PdfPCell(new Phrase("3", CellFont));
                if (toleranceZone[3] == ">=100")
                {
                    cell13_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[3]) > 75)//add in 2021/9/2
                {
                    cell13_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell13_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfPTable.AddCell(cell13_1);
                PdfPCell cell13_2;
                cell13_2 = new PdfPCell(new Phrase(_DBCheckpoint_3Point, CellFont));
                cell13_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell13_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_2.MinimumHeight = 15;
                cell13_2.Colspan = 2;
                pdfPTable.AddCell(cell13_2);
                PdfPCell cell13_4;
                cell13_4 = new PdfPCell(new Phrase(_DBCheckpoint_3Condition, CellFont));
                cell13_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell13_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_4.MinimumHeight = 10;
                cell13_4.Colspan = 3;
                pdfPTable.AddCell(cell13_4);
                PdfPCell cell13_7;                
                cell13_7 = new PdfPCell(new Phrase(item3, CellFont));//////////
                cell13_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_7.MinimumHeight = 10;
                //cell13_7.Colspan = 3;
                pdfPTable.AddCell(cell13_7);
                PdfPCell cell13_8;
                cell13_8 = new PdfPCell(new Phrase(theoreticalV[3], CellFont));//////////
                cell13_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_8.MinimumHeight = 10;
                //cell13_8.Colspan = 3;
                pdfPTable.AddCell(cell13_8);
                PdfPCell cell13_9;
                cell13_9 = new PdfPCell(new Phrase(upperDeviation[3], CellFont));//////////
                cell13_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_9);
                PdfPCell cell13_10;
                cell13_10 = new PdfPCell(new Phrase(lowerDeviation[3], CellFont));//////////
                cell13_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_10);
                PdfPCell cell13_11;
                cell13_11 = new PdfPCell(new Phrase(r3, CellFont));//////////
                cell13_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_11);
                PdfPCell cell13_12;
                cell13_12 = new PdfPCell(new Phrase(offset[3], CellFont));//////////
                cell13_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_12);
                PdfPCell cell13_13;
                cell13_13 = new PdfPCell(new Phrase(toleranceZone[3], CellFont));//////////
                if (toleranceZone[3] == ">=100")
                {
                    cell13_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[3]) > 75)//add in 2021/9/2
                {
                    cell13_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell13_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_13);
                PdfPCell cell13_14;
                cell13_14 = new PdfPCell(new Phrase(_DBCheckpoint_3R, CellFont));
                cell13_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_14);
                //Row14
                PdfPCell cell14_1;
                cell14_1 = new PdfPCell(new Phrase("4", CellFont));
                if (toleranceZone[4] == ">=100")
                {
                    cell14_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[4]) > 75)//add in 2021/9/2
                {
                    cell14_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell14_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfPTable.AddCell(cell14_1);
                PdfPCell cell14_2;
                cell14_2 = new PdfPCell(new Phrase(_DBCheckpoint_4Point, CellFont));
                cell14_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell14_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_2.MinimumHeight = 15;
                cell14_2.Colspan = 2;
                pdfPTable.AddCell(cell14_2);
                PdfPCell cell14_4;
                cell14_4 = new PdfPCell(new Phrase(_DBCheckpoint_4Condition, CellFont));
                cell14_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell14_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_4.MinimumHeight = 10;
                cell14_4.Colspan = 3;
                pdfPTable.AddCell(cell14_4);
                PdfPCell cell14_7;                
                cell14_7 = new PdfPCell(new Phrase(item4, CellFont));//////////
                cell14_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_7.MinimumHeight = 10;
                //cell14_7.Colspan = 3;
                pdfPTable.AddCell(cell14_7);
                PdfPCell cell14_8;
                cell14_8 = new PdfPCell(new Phrase(theoreticalV[4], CellFont));//////////
                cell14_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_8.MinimumHeight = 10;
                //cell14_8.Colspan = 3;
                pdfPTable.AddCell(cell14_8);
                PdfPCell cell14_9;
                cell14_9 = new PdfPCell(new Phrase(upperDeviation[4], CellFont));//////////
                cell14_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_9);
                PdfPCell cell14_10;
                cell14_10 = new PdfPCell(new Phrase(lowerDeviation[4], CellFont));//////////
                cell14_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_10);
                PdfPCell cell14_11;
                cell14_11 = new PdfPCell(new Phrase(r4, CellFont));//////////
                cell14_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_11);
                PdfPCell cell14_12;
                cell14_12 = new PdfPCell(new Phrase(offset[4], CellFont));//////////
                cell14_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_12);
                PdfPCell cell14_13;
                cell14_13 = new PdfPCell(new Phrase(toleranceZone[4], CellFont));//////////
                if (toleranceZone[4] == ">=100")
                {
                    cell14_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[4]) > 75)//add in 2021/9/2
                {
                    cell14_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell14_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_13);
                PdfPCell cell14_14;
                cell14_14 = new PdfPCell(new Phrase(_DBCheckpoint_4R, CellFont));
                cell14_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_14);
                #endregion

                //曲线
                PdfPCell cell15_1;
                cell15_1 = new PdfPCell(new Phrase("", CellFont));
                cell15_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if(_DBCheckpoint_1P != "" && _DBCheckpoint_1P != null)
                {
                    cell15_1.Image = imageAF01;
                }                               
                cell15_1.Colspan = 14;
                pdfPTable.AddCell(cell15_1);

                PdfPCell cell16_1;
                cell16_1 = new PdfPCell(new Phrase("", CellFont));
                cell16_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_2P != "" && _DBCheckpoint_2P != null)
                {
                    cell16_1.Image = imageAF02;
                }
                cell16_1.Colspan = 14;
                pdfPTable.AddCell(cell16_1);

                PdfPCell cell17_1;
                cell17_1 = new PdfPCell(new Phrase("", CellFont));
                cell17_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_3P != "" && _DBCheckpoint_3P != null)
                {
                    cell17_1.Image = imageAF03;
                }
                cell17_1.Colspan = 14;
                pdfPTable.AddCell(cell17_1);

                PdfPCell cell18_1;
                cell18_1 = new PdfPCell(new Phrase("", CellFont));
                cell18_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_4P != "" && _DBCheckpoint_4P != null)
                {
                    cell18_1.Image = imageAF04;
                }
                cell18_1.Colspan = 14;
                pdfPTable.AddCell(cell18_1);
            }
            //AF20测量记录表格模板
            else if (cmbOperationSelect.Text == "AF20")
            {
                theoreticalV[1] = "0";
                theoreticalV[2] = "0";
                theoreticalV[3] = "0";
                theoreticalV[4] = "0";
                theoreticalV[5] = "0";
                theoreticalV[6] = "0";
                theoreticalV[7] = "0";
                upperDeviation[1] = "15";
                upperDeviation[2] = "20";
                upperDeviation[3] = "25";
                upperDeviation[4] = "15";
                upperDeviation[5] = "20";
                upperDeviation[6] = "25";
                upperDeviation[7] = "25";
                lowerDeviation[1] = "0";
                lowerDeviation[2] = "0";
                lowerDeviation[3] = "0";
                lowerDeviation[4] = "0";
                lowerDeviation[5] = "0";
                lowerDeviation[6] = "0";
                lowerDeviation[7] = "0";

                //theoreticalV[1] = "15";
                //theoreticalV[2] = "20";
                //theoreticalV[3] = "25";
                //theoreticalV[4] = "15";
                //theoreticalV[5] = "20";
                //theoreticalV[6] = "25";
                //theoreticalV[7] = "25";
                //upperDeviation[1] = "1.5";
                //upperDeviation[2] = "2";
                //upperDeviation[3] = "2.5";
                //upperDeviation[4] = "1.5";
                //upperDeviation[5] = "2";
                //upperDeviation[6] = "2.5";
                //upperDeviation[7] = "2.5";
                //lowerDeviation[1] = "-1.5";
                //lowerDeviation[2] = "-2";
                //lowerDeviation[3] = "-2.5";
                //lowerDeviation[4] = "-1.5";
                //lowerDeviation[5] = "-2";
                //lowerDeviation[6] = "-2.5";
                //lowerDeviation[7] = "-2.5";

                int t1, t2, t3, t4, t5, t6, t7;
                int i1, i2, i21, i22, i31, i32, i41, i42, i51, i52, i61, i62, i71, i72;
                string item1 = "", item2 = "", item3 = "", item4 = "", item5 = "", item6 = "", item7 = "", r1 = "", r2 = "", r3 = "", r4 = "", r5 = "", r6 = "", r7 = "";
                if (_DBCheckpoint_1S != "")
                {
                    t1 = _DBCheckpoint_1S.IndexOf(' ');
                    item1 = _DBCheckpoint_1S.Substring(0, t1).Trim();//测量项
                    i1 = _DBCheckpoint_1S.IndexOf('z');
                    i2 = _DBCheckpoint_1S.IndexOf('u');
                    r1 = _DBCheckpoint_1S.Substring(i1 + 1, i2 - i1 - 1).Trim();//实测值
                    offset[1] = (double.Parse(r1) - double.Parse(theoreticalV[1])).ToString();//偏差
                    if (double.Parse(offset[1]) >= double.Parse(upperDeviation[1]) || double.Parse(offset[1]) < double.Parse(lowerDeviation[1]))
                    {
                        toleranceZone[1] = ">=100";
                    }
                    else if (double.Parse(offset[1]) < double.Parse(upperDeviation[1]) && double.Parse(offset[1]) > double.Parse(lowerDeviation[1]))
                    {
                        if (double.Parse(offset[1]) > 0)
                        {
                            toleranceZone[1] = Convert.ToInt32(double.Parse(offset[1]) / double.Parse(upperDeviation[1]) * 100).ToString();
                        }
                        else if (double.Parse(offset[1]) < 0)
                        {
                            toleranceZone[1] = Convert.ToInt32(double.Parse(offset[1]) / double.Parse(lowerDeviation[1]) * 100).ToString();
                        }
                        else if (double.Parse(offset[1]) == 0)
                        {
                            toleranceZone[1] = "0";
                        }
                    }
                    t2 = _DBCheckpoint_1S.IndexOf(',');
                    item2 = _DBCheckpoint_1S.Substring(t2+1, 6).Trim();//测量项
                    i21 = _DBCheckpoint_1S.IndexOf('x');
                    i22 = _DBCheckpoint_1S.LastIndexOf('u');
                    r2 = _DBCheckpoint_1S.Substring(i21 + 1, i22 - i21 - 1).Trim();//实测值
                    offset[2] = (double.Parse(r2) - double.Parse(theoreticalV[2])).ToString();//偏差
                    if (double.Parse(offset[2]) >= double.Parse(upperDeviation[2]) || double.Parse(offset[2]) < double.Parse(lowerDeviation[2]))
                    {
                        toleranceZone[2] = ">=100";
                    }
                    else if (double.Parse(offset[2]) < double.Parse(upperDeviation[2]) && double.Parse(offset[2]) > double.Parse(lowerDeviation[2]))
                    {
                        if (double.Parse(offset[2]) > 0)
                        {
                            toleranceZone[2] = Convert.ToInt32(double.Parse(offset[2]) / double.Parse(upperDeviation[2]) * 100).ToString();
                        }
                        else if (double.Parse(offset[2]) < 0)
                        {
                            toleranceZone[2] = Convert.ToInt32(double.Parse(offset[2]) / double.Parse(lowerDeviation[2]) * 100).ToString();
                        }
                        else if (double.Parse(offset[2]) == 0)
                        {
                            toleranceZone[2] = "0";
                        }
                    }

                }
                if (_DBCheckpoint_2S != "")
                {
                    t3 = _DBCheckpoint_2S.IndexOf(' ');
                    item3 = _DBCheckpoint_2S.Substring(0, t3).Trim();//测量项
                    i31 = _DBCheckpoint_2S.IndexOf('z');
                    i32 = _DBCheckpoint_2S.IndexOf('u');
                    r3 = _DBCheckpoint_2S.Substring(i31 + 1, i32 - i31 - 1).Trim();//实测值
                    offset[3] = (double.Parse(r3) - double.Parse(theoreticalV[3])).ToString();//偏差
                    if (double.Parse(offset[3]) >= double.Parse(upperDeviation[3]) || double.Parse(offset[3]) < double.Parse(lowerDeviation[3]))
                    {
                        toleranceZone[3] = ">=100";
                    }
                    else if (double.Parse(offset[3]) < double.Parse(upperDeviation[3]) && double.Parse(offset[3]) > double.Parse(lowerDeviation[3]))
                    {
                        if (double.Parse(offset[3]) > 0)
                        {
                            toleranceZone[3] = Convert.ToInt32(double.Parse(offset[3]) / double.Parse(upperDeviation[3]) * 100).ToString();
                        }
                        else if (double.Parse(offset[3]) < 0)
                        {
                            toleranceZone[3] = Convert.ToInt32(double.Parse(offset[3]) / double.Parse(lowerDeviation[3]) * 100).ToString();
                        }
                        else if (double.Parse(offset[3]) == 0)
                        {
                            toleranceZone[3] = "0";
                        }
                    }
                }
                if (_DBCheckpoint_3S != "")
                {
                    t4 = _DBCheckpoint_3S.IndexOf(' ');
                    item4 = _DBCheckpoint_3S.Substring(0, t4).Trim();//测量项
                    i41 = _DBCheckpoint_3S.IndexOf('z');
                    i42 = _DBCheckpoint_3S.IndexOf('u');
                    r4 = _DBCheckpoint_3S.Substring(i41 + 1, i42 - i41 - 1).Trim();//实测值
                    offset[4] = (double.Parse(r4) - double.Parse(theoreticalV[4])).ToString();//偏差
                    if (double.Parse(offset[4]) >= double.Parse(upperDeviation[4]) || double.Parse(offset[4]) < double.Parse(lowerDeviation[4]))
                    {
                        toleranceZone[4] = ">=100";
                    }
                    else if (double.Parse(offset[4]) < double.Parse(upperDeviation[4]) && double.Parse(offset[4]) > double.Parse(lowerDeviation[4]))
                    {
                        if (double.Parse(offset[4]) > 0)
                        {
                            toleranceZone[4] = Convert.ToInt32(double.Parse(offset[4]) / double.Parse(upperDeviation[4]) * 100).ToString();
                        }
                        else if (double.Parse(offset[4]) < 0)
                        {
                            toleranceZone[4] = Convert.ToInt32(double.Parse(offset[4]) / double.Parse(lowerDeviation[4]) * 100).ToString();
                        }
                        else if (double.Parse(offset[4]) == 0)
                        {
                            toleranceZone[4] = "0";
                        }
                    }
                    t5 = _DBCheckpoint_3S.IndexOf(',');
                    item5 = _DBCheckpoint_3S.Substring(t5 + 1, 6).Trim();//测量项
                    i51 = _DBCheckpoint_3S.IndexOf('x');
                    i52 = _DBCheckpoint_3S.LastIndexOf('u');
                    r5 = _DBCheckpoint_3S.Substring(i51 + 1, i52 - i51 - 1).Trim();//实测值
                    offset[5] = (double.Parse(r5) - double.Parse(theoreticalV[5])).ToString();//偏差
                    if (double.Parse(offset[5]) >= double.Parse(upperDeviation[5]) || double.Parse(offset[5]) < double.Parse(lowerDeviation[5]))
                    {
                        toleranceZone[5] = ">=100";
                    }
                    else if (double.Parse(offset[5]) < double.Parse(upperDeviation[5]) && double.Parse(offset[5]) > double.Parse(lowerDeviation[5]))
                    {
                        if (double.Parse(offset[5]) > 0)
                        {
                            toleranceZone[5] = Convert.ToInt32(double.Parse(offset[5]) / double.Parse(upperDeviation[5]) * 100).ToString();
                        }
                        else if (double.Parse(offset[5]) < 0)
                        {
                            toleranceZone[5] = Convert.ToInt32(double.Parse(offset[5]) / double.Parse(lowerDeviation[5]) * 100).ToString();
                        }
                        else if (double.Parse(offset[5]) == 0)
                        {
                            toleranceZone[5] = "0";
                        }
                    }

                }
                if (_DBCheckpoint_4S != "")
                {
                    t6 = _DBCheckpoint_4S.IndexOf(' ');
                    item6 = _DBCheckpoint_4S.Substring(0, t6).Trim();//测量项
                    i61 = _DBCheckpoint_4S.IndexOf('z');
                    i62 = _DBCheckpoint_4S.IndexOf('u');
                    r6 = _DBCheckpoint_4S.Substring(i61 + 1, i62 - i61 - 1).Trim();//实测值
                    offset[6] = (double.Parse(r6) - double.Parse(theoreticalV[6])).ToString();//偏差
                    if (double.Parse(offset[6]) >= double.Parse(upperDeviation[6]) || double.Parse(offset[6]) < double.Parse(lowerDeviation[6]))
                    {
                        toleranceZone[6] = ">=100";
                    }
                    else if (double.Parse(offset[6]) < double.Parse(upperDeviation[6]) && double.Parse(offset[6]) > double.Parse(lowerDeviation[6]))
                    {
                        if (double.Parse(offset[6]) > 0)
                        {
                            toleranceZone[6] = Convert.ToInt32(double.Parse(offset[6]) / double.Parse(upperDeviation[6]) * 100).ToString();
                        }
                        else if (double.Parse(offset[6]) < 0)
                        {
                            toleranceZone[6] = Convert.ToInt32(double.Parse(offset[6]) / double.Parse(lowerDeviation[6]) * 100).ToString();
                        }
                        else if (double.Parse(offset[6]) == 0)
                        {
                            toleranceZone[6] = "0";
                        }
                    }
                }
                if (_DBCheckpoint_5S != "")
                {
                    t7 = _DBCheckpoint_5S.IndexOf(' ');
                    item7 = _DBCheckpoint_5S.Substring(0, t7).Trim();//测量项
                    i71 = _DBCheckpoint_5S.IndexOf('z');
                    i72 = _DBCheckpoint_5S.IndexOf('u');
                    r7 = _DBCheckpoint_5S.Substring(i71 + 1, i72 - i71 - 1).Trim();//实测值
                    offset[7] = (double.Parse(r7) - double.Parse(theoreticalV[7])).ToString();//偏差
                    if (double.Parse(offset[7]) >= double.Parse(upperDeviation[7]) || double.Parse(offset[7]) < double.Parse(lowerDeviation[7]))
                    {
                        toleranceZone[7] = ">=100";
                    }
                    else if (double.Parse(offset[7]) < double.Parse(upperDeviation[7]) && double.Parse(offset[7]) > double.Parse(lowerDeviation[7]))
                    {
                        if (double.Parse(offset[7]) > 0)
                        {
                            toleranceZone[7] = Convert.ToInt32(double.Parse(offset[7]) / double.Parse(upperDeviation[7]) * 100).ToString();
                        }
                        else if (double.Parse(offset[7]) < 0)
                        {
                            toleranceZone[7] = Convert.ToInt32(double.Parse(offset[7]) / double.Parse(lowerDeviation[7]) * 100).ToString();
                        }
                        else if (double.Parse(offset[7]) == 0)
                        {
                            toleranceZone[7] = "0";
                        }
                    }
                }

                #region//数据表格
                //Row11
                PdfPCell cell11_1;
                cell11_1 = new PdfPCell(new Phrase("1", CellFont));
                if (toleranceZone[1] == ">=100" || toleranceZone[2] == ">=100")
                {
                    cell11_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[1]) > 75 || Convert.ToInt32(toleranceZone[2]) > 75)//add in 2021/9/2
                {
                    cell11_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell11_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_1.Rowspan = 2;//add in 2021/9/3
                pdfPTable.AddCell(cell11_1);
                PdfPCell cell11_2;
                cell11_2 = new PdfPCell(new Phrase(_DBCheckpoint_1Point, CellFont));
                cell11_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell11_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_2.MinimumHeight = 15;
                cell11_2.Colspan = 2;
                cell11_2.Rowspan = 2;//add in 2021/9/3
                pdfPTable.AddCell(cell11_2);
                PdfPCell cell11_4;
                cell11_4 = new PdfPCell(new Phrase(_DBCheckpoint_1Condition, CellFont));
                cell11_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell11_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_4.MinimumHeight = 10;
                cell11_4.Colspan = 3;
                cell11_4.Rowspan = 2;//add in 2021/9/3
                pdfPTable.AddCell(cell11_4);
                PdfPCell cell11_7;
                cell11_7 = new PdfPCell(new Phrase(item1, CellFont));//测量项
                cell11_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_7.MinimumHeight = 10;
                //cell11_7.Colspan = 3;
                pdfPTable.AddCell(cell11_7);
                PdfPCell cell11_8;
                cell11_8 = new PdfPCell(new Phrase(theoreticalV[1], CellFont));//////////
                cell11_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_8.MinimumHeight = 10;
                //cell11_8.Colspan = 3;
                pdfPTable.AddCell(cell11_8);
                PdfPCell cell11_9;
                cell11_9 = new PdfPCell(new Phrase(upperDeviation[1], CellFont));//////////
                cell11_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_9);
                PdfPCell cell11_10;
                cell11_10 = new PdfPCell(new Phrase(lowerDeviation[1], CellFont));//////////
                cell11_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_10);
                PdfPCell cell11_11;
                cell11_11 = new PdfPCell(new Phrase(r1, CellFont));//////////
                cell11_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_11);
                PdfPCell cell11_12;
                cell11_12 = new PdfPCell(new Phrase(offset[1], CellFont));//////////
                cell11_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_12);
                PdfPCell cell11_13;
                cell11_13 = new PdfPCell(new Phrase(toleranceZone[1], CellFont));//////////
                if (toleranceZone[1] == ">=100")
                {
                    cell11_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[1]) > 75)//add in 2021/9/2
                {
                    cell11_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell11_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_13);
                PdfPCell cell11_14;
                cell11_14 = new PdfPCell(new Phrase(_DBCheckpoint_1R, CellFont));
                cell11_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_14);
                //Row12
                //PdfPCell cell12_1;
                //cell12_1 = new PdfPCell(new Phrase("2", CellFont));
                //if (_DBCheckpoint_2R == "NIO")
                //{
                //    cell12_1.BackgroundColor = BaseColor.RED;
                //}
                //cell12_1.HorizontalAlignment = Element.ALIGN_CENTER;
                //cell12_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                //pdfPTable.AddCell(cell12_1);
                //PdfPCell cell12_2;
                //cell12_2 = new PdfPCell(new Phrase(_DBCheckpoint_2Point, CellFont));
                //cell12_2.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell12_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell12_2.MinimumHeight = 15;
                //cell12_2.Colspan = 3;
                //pdfPTable.AddCell(cell12_2);
                //PdfPCell cell12_4;
                //cell12_4 = new PdfPCell(new Phrase(_DBCheckpoint_2Condition, CellFont));
                //cell12_4.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell12_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell12_4.MinimumHeight = 10;
                //cell12_4.Colspan = 2;
                //pdfPTable.AddCell(cell12_4);
                PdfPCell cell12_7;
                cell12_7 = new PdfPCell(new Phrase(item2, CellFont));//测量项
                cell12_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_7.MinimumHeight = 10;
                //cell12_7.Colspan = 3;
                pdfPTable.AddCell(cell12_7);
                PdfPCell cell12_8;
                cell12_8 = new PdfPCell(new Phrase(theoreticalV[2], CellFont));//////////
                cell12_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_8.MinimumHeight = 10;
                //cell12_8.Colspan = 3;
                pdfPTable.AddCell(cell12_8);
                PdfPCell cell12_9;
                cell12_9 = new PdfPCell(new Phrase(upperDeviation[2], CellFont));//////////
                cell12_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_9);
                PdfPCell cell12_10;
                cell12_10 = new PdfPCell(new Phrase(lowerDeviation[2], CellFont));//////////
                cell12_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_10);
                PdfPCell cell12_11;
                cell12_11 = new PdfPCell(new Phrase(r2, CellFont));//////////
                cell12_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_11);
                PdfPCell cell12_12;
                cell12_12 = new PdfPCell(new Phrase(offset[2], CellFont));//////////
                cell12_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_12);
                PdfPCell cell12_13;
                cell12_13 = new PdfPCell(new Phrase(toleranceZone[2], CellFont));//////////
                if (toleranceZone[2] == ">=100")
                {
                    cell12_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[2]) > 75)//add in 2021/9/2
                {
                    cell12_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell12_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_13);
                PdfPCell cell12_14;
                cell12_14 = new PdfPCell(new Phrase(_DBCheckpoint_2R, CellFont));
                cell12_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_14);
                //Row13
                PdfPCell cell13_1;
                cell13_1 = new PdfPCell(new Phrase("2", CellFont));
                if (toleranceZone[3] == ">=100")
                {
                    cell13_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[3]) > 75)//add in 2021/9/2
                {
                    cell13_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell13_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfPTable.AddCell(cell13_1);
                PdfPCell cell13_2;
                cell13_2 = new PdfPCell(new Phrase(_DBCheckpoint_2Point, CellFont));
                cell13_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell13_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_2.MinimumHeight = 15;
                cell13_2.Colspan = 2;
                pdfPTable.AddCell(cell13_2);
                PdfPCell cell13_4;
                cell13_4 = new PdfPCell(new Phrase(_DBCheckpoint_2Condition, CellFont));
                cell13_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell13_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_4.MinimumHeight = 10;
                cell13_4.Colspan = 3;
                pdfPTable.AddCell(cell13_4);
                PdfPCell cell13_7;
                cell13_7 = new PdfPCell(new Phrase(item3, CellFont));//////////
                cell13_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_7.MinimumHeight = 10;
                //cell13_7.Colspan = 3;
                pdfPTable.AddCell(cell13_7);
                PdfPCell cell13_8;
                cell13_8 = new PdfPCell(new Phrase(theoreticalV[3], CellFont));//////////
                cell13_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_8.MinimumHeight = 10;
                //cell13_8.Colspan = 3;
                pdfPTable.AddCell(cell13_8);
                PdfPCell cell13_9;
                cell13_9 = new PdfPCell(new Phrase(upperDeviation[3], CellFont));//////////
                cell13_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_9);
                PdfPCell cell13_10;
                cell13_10 = new PdfPCell(new Phrase(lowerDeviation[3], CellFont));//////////
                cell13_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_10);
                PdfPCell cell13_11;
                cell13_11 = new PdfPCell(new Phrase(r3, CellFont));//////////
                cell13_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_11);
                PdfPCell cell13_12;
                cell13_12 = new PdfPCell(new Phrase(offset[3], CellFont));//////////
                cell13_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_12);
                PdfPCell cell13_13;
                cell13_13 = new PdfPCell(new Phrase(toleranceZone[3], CellFont));//////////
                if (toleranceZone[3] == ">=100")
                {
                    cell13_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[3]) > 75)//add in 2021/9/2
                {
                    cell13_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell13_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_13);
                PdfPCell cell13_14;
                cell13_14 = new PdfPCell(new Phrase(_DBCheckpoint_2R, CellFont));
                cell13_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_14);
                //Row14
                PdfPCell cell14_1;
                cell14_1 = new PdfPCell(new Phrase("3", CellFont));
                if (toleranceZone[4] == ">=100" || toleranceZone[5] == ">=100")
                {
                    cell14_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[4]) > 75 || Convert.ToInt32(toleranceZone[5]) > 75)//add in 2021/9/2
                {
                    cell14_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell14_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_1.Rowspan = 2;
                pdfPTable.AddCell(cell14_1);
                PdfPCell cell14_2;
                cell14_2 = new PdfPCell(new Phrase(_DBCheckpoint_3Point, CellFont));
                cell14_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell14_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_2.MinimumHeight = 15;
                cell14_2.Colspan = 2;
                cell14_2.Rowspan = 2;
                pdfPTable.AddCell(cell14_2);
                PdfPCell cell14_4;
                cell14_4 = new PdfPCell(new Phrase(_DBCheckpoint_3Condition, CellFont));
                cell14_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell14_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_4.MinimumHeight = 10;
                cell14_4.Colspan = 3;
                cell14_4.Rowspan = 2;
                pdfPTable.AddCell(cell14_4);
                PdfPCell cell14_7;
                cell14_7 = new PdfPCell(new Phrase(item4, CellFont));//////////
                cell14_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_7.MinimumHeight = 10;
                //cell14_7.Colspan = 3;
                pdfPTable.AddCell(cell14_7);
                PdfPCell cell14_8;
                cell14_8 = new PdfPCell(new Phrase(theoreticalV[4], CellFont));//////////
                cell14_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_8.MinimumHeight = 10;
                //cell14_8.Colspan = 3;
                pdfPTable.AddCell(cell14_8);
                PdfPCell cell14_9;
                cell14_9 = new PdfPCell(new Phrase(upperDeviation[4], CellFont));//////////
                cell14_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_9);
                PdfPCell cell14_10;
                cell14_10 = new PdfPCell(new Phrase(lowerDeviation[4], CellFont));//////////
                cell14_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_10);
                PdfPCell cell14_11;
                cell14_11 = new PdfPCell(new Phrase(r4, CellFont));//////////
                cell14_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_11);
                PdfPCell cell14_12;
                cell14_12 = new PdfPCell(new Phrase(offset[4], CellFont));//////////
                cell14_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_12);
                PdfPCell cell14_13;
                cell14_13 = new PdfPCell(new Phrase(toleranceZone[4], CellFont));//////////
                if (toleranceZone[4] == ">=100")
                {
                    cell14_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[4]) > 75)//add in 2021/9/2
                {
                    cell14_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell14_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_13);
                PdfPCell cell14_14;
                cell14_14 = new PdfPCell(new Phrase(_DBCheckpoint_3R, CellFont));
                cell14_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_14);
                //Row15
                //PdfPCell cell15_1;
                //cell15_1 = new PdfPCell(new Phrase("5", CellFont));
                //if (_DBCheckpoint_5R == "NIO")
                //{
                //    cell15_1.BackgroundColor = BaseColor.RED;
                //}
                //cell15_1.HorizontalAlignment = Element.ALIGN_CENTER;
                //cell15_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                //pdfPTable.AddCell(cell15_1);
                //PdfPCell cell15_2;
                //cell15_2 = new PdfPCell(new Phrase(_DBCheckpoint_5Point, CellFont));
                //cell15_2.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell15_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell15_2.MinimumHeight = 15;
                //cell15_2.Colspan = 3;
                //pdfPTable.AddCell(cell15_2);
                //PdfPCell cell15_4;
                //cell15_4 = new PdfPCell(new Phrase(_DBCheckpoint_5Condition, CellFont));
                //cell15_4.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell15_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell15_4.MinimumHeight = 10;
                //cell15_4.Colspan = 2;
                //pdfPTable.AddCell(cell15_4);
                PdfPCell cell15_7;
                cell15_7 = new PdfPCell(new Phrase(item5, CellFont));//////////
                cell15_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_7.MinimumHeight = 10;
                //cell15_7.Colspan = 3;
                pdfPTable.AddCell(cell15_7);
                PdfPCell cell15_8;
                cell15_8 = new PdfPCell(new Phrase(theoreticalV[5], CellFont));//////////
                cell15_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_8.MinimumHeight = 10;
                //cell15_8.Colspan = 3;
                pdfPTable.AddCell(cell15_8);
                PdfPCell cell15_9;
                cell15_9 = new PdfPCell(new Phrase(upperDeviation[5], CellFont));//////////
                cell15_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_9);
                PdfPCell cell15_10;
                cell15_10 = new PdfPCell(new Phrase(lowerDeviation[5], CellFont));//////////
                cell15_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_10);
                PdfPCell cell15_11;
                cell15_11 = new PdfPCell(new Phrase(r5, CellFont));//////////
                cell15_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_11);
                PdfPCell cell15_12;
                cell15_12 = new PdfPCell(new Phrase(offset[5], CellFont));//////////
                cell15_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_12);
                PdfPCell cell15_13;
                cell15_13 = new PdfPCell(new Phrase(toleranceZone[5], CellFont));//////////
                if (toleranceZone[5] == ">=100")
                {
                    cell15_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[5]) > 75)//add in 2021/9/2
                {
                    cell15_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell15_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_13);
                PdfPCell cell15_14;
                cell15_14 = new PdfPCell(new Phrase(_DBCheckpoint_5R, CellFont));
                cell15_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_14);

                //Row16
                PdfPCell cell16_1;
                cell16_1 = new PdfPCell(new Phrase("4", CellFont));
                if (toleranceZone[6] == ">=100")
                {
                    cell16_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[6]) > 75)//add in 2021/9/2
                {
                    cell16_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell16_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfPTable.AddCell(cell16_1);
                PdfPCell cell16_2;
                cell16_2 = new PdfPCell(new Phrase(_DBCheckpoint_4Point, CellFont));
                cell16_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell16_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_2.MinimumHeight = 15;
                cell16_2.Colspan = 2;
                pdfPTable.AddCell(cell16_2);
                PdfPCell cell16_4;
                cell16_4 = new PdfPCell(new Phrase(_DBCheckpoint_4Condition, CellFont));
                cell16_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell16_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_4.MinimumHeight = 10;
                cell16_4.Colspan = 3;
                pdfPTable.AddCell(cell16_4);
                PdfPCell cell16_7;
                cell16_7 = new PdfPCell(new Phrase(item6, CellFont));//////////
                cell16_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_7.MinimumHeight = 10;
                //cell16_7.Colspan = 3;
                pdfPTable.AddCell(cell16_7);
                PdfPCell cell16_8;
                cell16_8 = new PdfPCell(new Phrase(theoreticalV[6], CellFont));//////////
                cell16_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_8.MinimumHeight = 10;
                //cell16_8.Colspan = 3;
                pdfPTable.AddCell(cell16_8);
                PdfPCell cell16_9;
                cell16_9 = new PdfPCell(new Phrase(upperDeviation[6], CellFont));//////////
                cell16_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_9);
                PdfPCell cell16_10;
                cell16_10 = new PdfPCell(new Phrase(lowerDeviation[6], CellFont));//////////
                cell16_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_10);
                PdfPCell cell16_11;
                cell16_11 = new PdfPCell(new Phrase(r6, CellFont));//////////
                cell16_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_11);
                PdfPCell cell16_12;
                cell16_12 = new PdfPCell(new Phrase(offset[6], CellFont));//////////
                cell16_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_12);
                PdfPCell cell16_13;
                cell16_13 = new PdfPCell(new Phrase(toleranceZone[6], CellFont));//////////
                if (toleranceZone[6] == ">=100")
                {
                    cell16_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[6]) > 75)//add in 2021/9/2
                {
                    cell16_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell16_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_13);
                PdfPCell cell16_14;
                cell16_14 = new PdfPCell(new Phrase(_DBCheckpoint_4R, CellFont));
                cell16_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_14);

                //Row17
                PdfPCell cell17_1;
                cell17_1 = new PdfPCell(new Phrase("5", CellFont));
                if (toleranceZone[7] == ">=100")
                {
                    cell17_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[7]) > 75)//add in 2021/9/2
                {
                    cell17_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell17_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfPTable.AddCell(cell17_1);
                PdfPCell cell17_2;
                cell17_2 = new PdfPCell(new Phrase(_DBCheckpoint_5Point, CellFont));
                cell17_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell17_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_2.MinimumHeight = 15;
                cell17_2.Colspan = 2;
                pdfPTable.AddCell(cell17_2);
                PdfPCell cell17_4;
                cell17_4 = new PdfPCell(new Phrase(_DBCheckpoint_5Condition, CellFont));
                cell17_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell17_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_4.MinimumHeight = 10;
                cell17_4.Colspan = 3;
                pdfPTable.AddCell(cell17_4);
                PdfPCell cell17_7;
                cell17_7 = new PdfPCell(new Phrase(item7, CellFont));//////////
                cell17_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_7.MinimumHeight = 10;
                //cell17_7.Colspan = 3;
                pdfPTable.AddCell(cell17_7);
                PdfPCell cell17_8;
                cell17_8 = new PdfPCell(new Phrase(theoreticalV[7], CellFont));//////////
                cell17_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_8.MinimumHeight = 10;
                //cell17_8.Colspan = 3;
                pdfPTable.AddCell(cell17_8);
                PdfPCell cell17_9;
                cell17_9 = new PdfPCell(new Phrase(upperDeviation[7], CellFont));//////////
                cell17_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_9);
                PdfPCell cell17_10;
                cell17_10 = new PdfPCell(new Phrase(lowerDeviation[7], CellFont));//////////
                cell17_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_10);
                PdfPCell cell17_11;
                cell17_11 = new PdfPCell(new Phrase(r7, CellFont));//////////
                cell17_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_11);
                PdfPCell cell17_12;
                cell17_12 = new PdfPCell(new Phrase(offset[7], CellFont));//////////
                cell17_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_12);
                PdfPCell cell17_13;
                cell17_13 = new PdfPCell(new Phrase(toleranceZone[7], CellFont));//////////
                if (toleranceZone[7] == ">=100")
                {
                    cell17_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[7]) > 75)//add in 2021/9/2
                {
                    cell17_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell17_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_13);
                PdfPCell cell17_14;
                cell17_14 = new PdfPCell(new Phrase(_DBCheckpoint_5R, CellFont));
                cell17_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_14);
                #endregion

                //Curve1
                PdfPCell cell18_1;
                cell18_1 = new PdfPCell(new Phrase("", CellFont));
                cell18_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_1P != "" && _DBCheckpoint_1P != null)
                {
                    cell18_1.Image = imageAF01;
                }
                cell18_1.Colspan = 14;
                pdfPTable.AddCell(cell18_1);
                //Curve2
                PdfPCell cell19_1;
                cell19_1 = new PdfPCell(new Phrase("", CellFont));
                cell19_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_2P != "" && _DBCheckpoint_2P != null)
                {
                    cell19_1.Image = imageAF02;
                }
                cell19_1.Colspan = 14;
                pdfPTable.AddCell(cell19_1);
                //Curve3
                PdfPCell cell20_1;
                cell20_1 = new PdfPCell(new Phrase("", CellFont));
                cell20_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell20_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_3P != "" && _DBCheckpoint_3P != null)
                {
                    cell20_1.Image = imageAF03;
                }
                cell20_1.Colspan = 14;
                pdfPTable.AddCell(cell20_1);
                //Curve4
                PdfPCell cell21_1;
                cell21_1 = new PdfPCell(new Phrase("", CellFont));
                cell21_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell21_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_4P != "" && _DBCheckpoint_4P != null)
                {
                    cell21_1.Image = imageAF04;
                }
                cell21_1.Colspan = 14;
                pdfPTable.AddCell(cell21_1);
                //Curve5
                PdfPCell cell22_1;
                cell22_1 = new PdfPCell(new Phrase("", CellFont));
                cell22_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell22_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_5P != "" && _DBCheckpoint_5P != null)
                {
                    cell22_1.Image = imageAF05;
                }
                cell22_1.Colspan = 14;
                pdfPTable.AddCell(cell22_1);
            }
            //AF70测量记录表格模板
            else if (cmbOperationSelect.Text == "AF70")
            {
                theoreticalV[1] = "0";
                theoreticalV[2] = "0";
                theoreticalV[3] = "0";
                theoreticalV[4] = "0";
                theoreticalV[5] = "0";
                theoreticalV[6] = "0";
                theoreticalV[7] = "0";
                theoreticalV[8] = "0";
                theoreticalV[9] = "0";
                upperDeviation[1] = "10";
                upperDeviation[2] = "1.8";//modify in 2023/6/27 1.2->1.8
                upperDeviation[3] = "1.8";//modify in 2023/6/27 1.2->1.8
                upperDeviation[4] = "1.8";
                upperDeviation[5] = "1.8";
                upperDeviation[6] = "1.2";//modify in 2023/6/27 1.8->1.2
                upperDeviation[7] = "1.2";//modify in 2023/6/27 1.8->1.2
                upperDeviation[8] = "1.8";
                upperDeviation[9] = "1.8";
                lowerDeviation[1] = "0";
                lowerDeviation[2] = "0";
                lowerDeviation[3] = "0";
                lowerDeviation[4] = "0";
                lowerDeviation[5] = "0";
                lowerDeviation[6] = "0";
                lowerDeviation[7] = "0";
                lowerDeviation[8] = "0";
                lowerDeviation[9] = "0";

                //theoreticalV[1] = "10";
                //theoreticalV[2] = "1.2";
                //theoreticalV[3] = "1.2";
                //theoreticalV[4] = "1.8";
                //theoreticalV[5] = "1.8";
                //theoreticalV[6] = "1.8";
                //theoreticalV[7] = "1.8";
                //theoreticalV[8] = "1.8";
                //theoreticalV[9] = "1.8";
                //upperDeviation[1] = "1";
                //upperDeviation[2] = "0.12";
                //upperDeviation[3] = "0.12";
                //upperDeviation[4] = "0.18";
                //upperDeviation[5] = "0.18";
                //upperDeviation[6] = "0.18";
                //upperDeviation[7] = "0.18";
                //upperDeviation[8] = "0.18";
                //upperDeviation[9] = "0.18";
                //lowerDeviation[1] = "-1";
                //lowerDeviation[2] = "-0.12";
                //lowerDeviation[3] = "-0.12";
                //lowerDeviation[4] = "-0.18";
                //lowerDeviation[5] = "-0.18";
                //lowerDeviation[6] = "-0.18";
                //lowerDeviation[7] = "-0.18";
                //lowerDeviation[8] = "-0.18";
                //lowerDeviation[9] = "-0.18";

                int t1, t2, t3, t4, t5, t6, t7, t8, t9;
                int i1, i2, i21, i22, i31, i32, i41, i42, i51, i52, i61, i62, i71, i72, i81, i82, i91, i92;
                string item1 = "", item2 = "", item3 = "", item4 = "", item5 = "", item6 = "", item7 = "", item8 = "", item9 = "", r1 = "", r2 = "", r3 = "", r4 = "", r5 = "", r6 = "", r7 = "", r8 = "", r9 = "";
                if (_DBCheckpoint_1S != "")
                {
                    t1 = _DBCheckpoint_1S.IndexOf(' ');
                    item1 = _DBCheckpoint_1S.Substring(0, t1).Trim();//测量项
                    i1 = _DBCheckpoint_1S.IndexOf('z');
                    i2 = _DBCheckpoint_1S.IndexOf('u');
                    r1 = _DBCheckpoint_1S.Substring(i1 + 1, i2 - i1 - 1).Trim();//实测值
                    offset[1] = (double.Parse(r1) - double.Parse(theoreticalV[1])).ToString();//偏差
                    if (double.Parse(offset[1]) >= double.Parse(upperDeviation[1]) || double.Parse(offset[1]) < double.Parse(lowerDeviation[1]))//////因下公差为0做更改
                    {
                        toleranceZone[1] = ">=100";
                    }
                    else if (double.Parse(offset[1]) < double.Parse(upperDeviation[1]) && double.Parse(offset[1]) > double.Parse(lowerDeviation[1]))
                    {
                        if (double.Parse(offset[1]) > 0)
                        {
                            toleranceZone[1] = Convert.ToInt32(double.Parse(offset[1]) / double.Parse(upperDeviation[1]) * 100).ToString();
                        }
                        else if (double.Parse(offset[1]) < 0)
                        {
                            toleranceZone[1] = Convert.ToInt32(double.Parse(offset[1]) / double.Parse(lowerDeviation[1]) * 100).ToString();
                        }
                        else if (double.Parse(offset[1]) == 0)
                        {
                            toleranceZone[1] = "0";
                        }
                    }
                }
                if (_DBCheckpoint_2S != "")
                {
                    t2 = _DBCheckpoint_2S.IndexOf(' ');
                    item2 = _DBCheckpoint_2S.Substring(0, t2).Trim();//测量项
                    i21 = _DBCheckpoint_2S.IndexOf('z');
                    i22 = _DBCheckpoint_2S.IndexOf('u');
                    r2 = _DBCheckpoint_2S.Substring(i21 + 1, i22 - i21 - 1).Trim();//实测值
                    offset[2] = (double.Parse(r2) - double.Parse(theoreticalV[2])).ToString();//偏差
                    if (double.Parse(offset[2]) >= double.Parse(upperDeviation[2]) || double.Parse(offset[2]) < double.Parse(lowerDeviation[2]))
                    {
                        toleranceZone[2] = ">=100";
                    }
                    else if (double.Parse(offset[2]) < double.Parse(upperDeviation[2]) && double.Parse(offset[2]) > double.Parse(lowerDeviation[2]))
                    {
                        if (double.Parse(offset[2]) > 0)
                        {
                            toleranceZone[2] = Convert.ToInt32(double.Parse(offset[2]) / double.Parse(upperDeviation[2]) * 100).ToString();
                        }
                        else if (double.Parse(offset[2]) < 0)
                        {
                            toleranceZone[2] = Convert.ToInt32(double.Parse(offset[2]) / double.Parse(lowerDeviation[2]) * 100).ToString();
                        }
                        else if (double.Parse(offset[2]) == 0)
                        {
                            toleranceZone[2] = "0";
                        }
                    }

                }
                if (_DBCheckpoint_3S != "")
                {
                    t3 = _DBCheckpoint_3S.IndexOf('t');
                    if (t3 > 0)
                    {
                        item3 = _DBCheckpoint_3S.Substring(t3 - 1, 2).Trim();//测量项
                        i31 = _DBCheckpoint_3S.IndexOf('t');
                        i32 = _DBCheckpoint_3S.IndexOf('u');
                        r3 = _DBCheckpoint_3S.Substring(i31 + 1, i32 - i31 - 1).Trim();//实测值
                        offset[3] = (double.Parse(r3) - double.Parse(theoreticalV[3])).ToString();//偏差
                        if (double.Parse(offset[3]) >= double.Parse(upperDeviation[3]) || double.Parse(offset[3]) < double.Parse(lowerDeviation[3]))
                        {
                            toleranceZone[3] = ">=100";
                        }
                        else if (double.Parse(offset[3]) < double.Parse(upperDeviation[3]) && double.Parse(offset[3]) > double.Parse(lowerDeviation[3]))
                        {
                            if (double.Parse(offset[3]) > 0)
                            {
                                toleranceZone[3] = Convert.ToInt32(double.Parse(offset[3]) / double.Parse(upperDeviation[3]) * 100).ToString();
                            }
                            else if (double.Parse(offset[3]) < 0)
                            {
                                toleranceZone[3] = Convert.ToInt32(double.Parse(offset[3]) / double.Parse(lowerDeviation[3]) * 100).ToString();
                            }
                            else if (double.Parse(offset[3]) == 0)
                            {
                                toleranceZone[3] = "0";
                            }
                        }
                    }
                }
                if (_DBCheckpoint_4S != "")
                {
                    t4 = _DBCheckpoint_4S.IndexOf(' ');
                    item4 = _DBCheckpoint_4S.Substring(0, t4).Trim();//测量项
                    i41 = _DBCheckpoint_4S.IndexOf('z');
                    i42 = _DBCheckpoint_4S.IndexOf('u');
                    r4 = _DBCheckpoint_4S.Substring(i41 + 1, i42 - i41 - 1).Trim();//实测值
                    offset[4] = (double.Parse(r4) - double.Parse(theoreticalV[4])).ToString();//偏差
                    if (double.Parse(offset[4]) >= double.Parse(upperDeviation[4]) || double.Parse(offset[4]) < double.Parse(lowerDeviation[4]))
                    {
                        toleranceZone[4] = ">=100";
                    }
                    else if (double.Parse(offset[4]) < double.Parse(upperDeviation[4]) && double.Parse(offset[4]) > double.Parse(lowerDeviation[4]))
                    {
                        if (double.Parse(offset[4]) > 0)
                        {
                            toleranceZone[4] = Convert.ToInt32(double.Parse(offset[4]) / double.Parse(upperDeviation[4]) * 100).ToString();
                        }
                        else if (double.Parse(offset[4]) < 0)
                        {
                            toleranceZone[4] = Convert.ToInt32(double.Parse(offset[4]) / double.Parse(lowerDeviation[4]) * 100).ToString();
                        }
                        else if (double.Parse(offset[4]) == 0)
                        {
                            toleranceZone[4] = "0";
                        }
                    }
                }
                if (_DBCheckpoint_5S != "")
                {
                    t5 = _DBCheckpoint_5S.IndexOf('t');
                    if (t5 > 0)
                    {
                        item5 = _DBCheckpoint_5S.Substring(t5 - 1, 2).Trim();//测量项
                        i51 = _DBCheckpoint_5S.IndexOf('t');
                        i52 = _DBCheckpoint_5S.IndexOf('u');
                        r5 = _DBCheckpoint_5S.Substring(i51 + 1, i52 - i51 - 1).Trim();//实测值
                        offset[5] = (double.Parse(r5) - double.Parse(theoreticalV[5])).ToString();//偏差
                        if (double.Parse(offset[5]) >= double.Parse(upperDeviation[5]) || double.Parse(offset[5]) < double.Parse(lowerDeviation[5]))
                        {
                            toleranceZone[5] = ">=100";
                        }
                        else if (double.Parse(offset[5]) < double.Parse(upperDeviation[5]) && double.Parse(offset[5]) > double.Parse(lowerDeviation[5]))
                        {
                            if (double.Parse(offset[5]) > 0)
                            {
                                toleranceZone[5] = Convert.ToInt32(double.Parse(offset[5]) / double.Parse(upperDeviation[5]) * 100).ToString();
                            }
                            else if (double.Parse(offset[5]) < 0)
                            {
                                toleranceZone[5] = Convert.ToInt32(double.Parse(offset[5]) / double.Parse(lowerDeviation[5]) * 100).ToString();
                            }
                            else if (double.Parse(offset[5]) == 0)
                            {
                                toleranceZone[5] = "0";
                            }
                        }
                    }
                }
                if (_DBCheckpoint_6S != "")
                {
                    t6 = _DBCheckpoint_6S.IndexOf(' ');
                    item6 = _DBCheckpoint_6S.Substring(0, t6).Trim();//测量项
                    i61 = _DBCheckpoint_6S.IndexOf('z');
                    i62 = _DBCheckpoint_6S.IndexOf('u');
                    r6 = _DBCheckpoint_6S.Substring(i61 + 1, i62 - i61 - 1).Trim();//实测值
                    offset[6] = (double.Parse(r6) - double.Parse(theoreticalV[6])).ToString();//偏差
                    if (double.Parse(offset[6]) >= double.Parse(upperDeviation[6]) || double.Parse(offset[6]) < double.Parse(lowerDeviation[6]))
                    {
                        toleranceZone[6] = ">=100";
                    }
                    else if (double.Parse(offset[6]) < double.Parse(upperDeviation[6]) && double.Parse(offset[6]) > double.Parse(lowerDeviation[6]))
                    {
                        if (double.Parse(offset[6]) > 0)
                        {
                            toleranceZone[6] = Convert.ToInt32(double.Parse(offset[6]) / double.Parse(upperDeviation[6]) * 100).ToString();
                        }
                        else if (double.Parse(offset[6]) < 0)
                        {
                            toleranceZone[6] = Convert.ToInt32(double.Parse(offset[6]) / double.Parse(lowerDeviation[6]) * 100).ToString();
                        }
                        else if (double.Parse(offset[6]) == 0)
                        {
                            toleranceZone[6] = "0";
                        }
                    }
                }
                if (_DBCheckpoint_7S != "")
                {
                    t7 = _DBCheckpoint_7S.IndexOf('t');
                    if (t7 > 0)
                    {
                        item7 = _DBCheckpoint_7S.Substring(t7 - 1, 2).Trim();//测量项
                        i71 = _DBCheckpoint_7S.IndexOf('t');
                        i72 = _DBCheckpoint_7S.IndexOf('u');
                        r7 = _DBCheckpoint_7S.Substring(i71 + 1, i72 - i71 - 1).Trim();//实测值
                        offset[7] = (double.Parse(r7) - double.Parse(theoreticalV[7])).ToString();//偏差
                        if (double.Parse(offset[7]) >= double.Parse(upperDeviation[7]) || double.Parse(offset[7]) < double.Parse(lowerDeviation[7]))
                        {
                            toleranceZone[7] = ">=100";
                        }
                        else if (double.Parse(offset[7]) < double.Parse(upperDeviation[7]) && double.Parse(offset[7]) > double.Parse(lowerDeviation[7]))
                        {
                            if (double.Parse(offset[7]) > 0)
                            {
                                toleranceZone[7] = Convert.ToInt32(double.Parse(offset[7]) / double.Parse(upperDeviation[7]) * 100).ToString();
                            }
                            else if (double.Parse(offset[7]) < 0)
                            {
                                toleranceZone[7] = Convert.ToInt32(double.Parse(offset[7]) / double.Parse(lowerDeviation[7]) * 100).ToString();
                            }
                            else if (double.Parse(offset[7]) == 0)
                            {
                                toleranceZone[7] = "0";
                            }
                        }
                    }
                }
                if (_DBCheckpoint_8S != "")
                {
                    t8 = _DBCheckpoint_8S.IndexOf(' ');
                    item8 = _DBCheckpoint_8S.Substring(0, t8).Trim();//测量项
                    i81 = _DBCheckpoint_8S.IndexOf('z');
                    i82 = _DBCheckpoint_8S.IndexOf('u');
                    r8 = _DBCheckpoint_8S.Substring(i81 + 1, i82 - i81 - 1).Trim();//实测值
                    offset[8] = (double.Parse(r8) - double.Parse(theoreticalV[8])).ToString();//偏差
                    if (double.Parse(offset[8]) >= double.Parse(upperDeviation[8]) || double.Parse(offset[8]) < double.Parse(lowerDeviation[8]))
                    {
                        toleranceZone[8] = ">=100";
                    }
                    else if (double.Parse(offset[8]) < double.Parse(upperDeviation[8]) && double.Parse(offset[8]) > double.Parse(lowerDeviation[8]))
                    {
                        if (double.Parse(offset[8]) > 0)
                        {
                            toleranceZone[8] = Convert.ToInt32(double.Parse(offset[8]) / double.Parse(upperDeviation[8]) * 100).ToString();
                        }
                        else if (double.Parse(offset[8]) < 0)
                        {
                            toleranceZone[8] = Convert.ToInt32(double.Parse(offset[8]) / double.Parse(lowerDeviation[8]) * 100).ToString();
                        }
                        else if (double.Parse(offset[8]) == 0)
                        {
                            toleranceZone[8] = "0";
                        }
                    }
                }
                if (_DBCheckpoint_9S != "")
                {
                    t9 = _DBCheckpoint_9S.IndexOf('t');
                    if (t9 > 0)
                    {
                        item9 = _DBCheckpoint_9S.Substring(t9 - 1, 2).Trim();//测量项
                        i91 = _DBCheckpoint_9S.IndexOf('t');
                        i92 = _DBCheckpoint_9S.IndexOf('u');
                        r9 = _DBCheckpoint_9S.Substring(i91 + 1, i92 - i91 - 1).Trim();//实测值
                        offset[9] = (double.Parse(r9) - double.Parse(theoreticalV[9])).ToString();//偏差
                        if (double.Parse(offset[9]) >= double.Parse(upperDeviation[9]) || double.Parse(offset[9]) < double.Parse(lowerDeviation[9]))
                        {
                            toleranceZone[9] = ">=100";
                        }
                        else if (double.Parse(offset[9]) < double.Parse(upperDeviation[9]) && double.Parse(offset[9]) > double.Parse(lowerDeviation[9]))
                        {
                            if (double.Parse(offset[9]) > 0)
                            {
                                toleranceZone[9] = Convert.ToInt32(double.Parse(offset[9]) / double.Parse(upperDeviation[9]) * 100).ToString();
                            }
                            else if (double.Parse(offset[9]) < 0)
                            {
                                toleranceZone[9] = Convert.ToInt32(double.Parse(offset[9]) / double.Parse(lowerDeviation[9]) * 100).ToString();
                            }
                            else if (double.Parse(offset[9]) == 0)
                            {
                                toleranceZone[9] = "0";
                            }
                        }
                    }
                }

                #region//数据表格
                //Row11
                PdfPCell cell11_1;
                cell11_1 = new PdfPCell(new Phrase("1", CellFont));
                if (toleranceZone[1] == ">=100")
                {
                    cell11_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[1]) > 75)//add in 2021/9/2
                {
                    cell11_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell11_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfPTable.AddCell(cell11_1);
                PdfPCell cell11_2;
                cell11_2 = new PdfPCell(new Phrase(_DBCheckpoint_1Point, CellFont));
                cell11_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell11_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_2.MinimumHeight = 15;
                cell11_2.Colspan = 2;
                pdfPTable.AddCell(cell11_2);
                PdfPCell cell11_4;
                cell11_4 = new PdfPCell(new Phrase(_DBCheckpoint_1Condition, CellFont));
                cell11_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell11_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_4.MinimumHeight = 10;
                cell11_4.Colspan = 3;
                pdfPTable.AddCell(cell11_4);
                PdfPCell cell11_7;
                cell11_7 = new PdfPCell(new Phrase(item1, CellFont));//测量项
                cell11_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_7.MinimumHeight = 10;
                //cell11_7.Colspan = 3;
                pdfPTable.AddCell(cell11_7);
                PdfPCell cell11_8;
                cell11_8 = new PdfPCell(new Phrase(theoreticalV[1], CellFont));//////////
                cell11_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_8.MinimumHeight = 10;
                //cell11_8.Colspan = 3;
                pdfPTable.AddCell(cell11_8);
                PdfPCell cell11_9;
                cell11_9 = new PdfPCell(new Phrase(upperDeviation[1], CellFont));//////////
                cell11_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_9);
                PdfPCell cell11_10;
                cell11_10 = new PdfPCell(new Phrase(lowerDeviation[1], CellFont));//////////
                cell11_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_10);
                PdfPCell cell11_11;
                cell11_11 = new PdfPCell(new Phrase(r1, CellFont));//////////
                cell11_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_11);
                PdfPCell cell11_12;
                cell11_12 = new PdfPCell(new Phrase(offset[1], CellFont));//////////
                cell11_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_12);
                PdfPCell cell11_13;
                cell11_13 = new PdfPCell(new Phrase(toleranceZone[1], CellFont));//////////
                if (toleranceZone[1] == ">=100")
                {
                    cell11_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[1]) > 75)//add in 2021/9/2
                {
                    cell11_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell11_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_13);
                PdfPCell cell11_14;
                cell11_14 = new PdfPCell(new Phrase(_DBCheckpoint_1R, CellFont));
                cell11_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell11_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell11_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell11_14);
                //Row12
                PdfPCell cell12_1;
                cell12_1 = new PdfPCell(new Phrase("2", CellFont));
                if (toleranceZone[2] == ">=100" || toleranceZone[3] == ">=100")
                {
                    cell12_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[2]) > 75 || Convert.ToInt32(toleranceZone[3]) > 75)//add in 2021/9/2
                {
                    cell12_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell12_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_1.Rowspan = 2;
                pdfPTable.AddCell(cell12_1);
                PdfPCell cell12_2;
                cell12_2 = new PdfPCell(new Phrase(_DBCheckpoint_2Point, CellFont));
                cell12_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell12_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_2.MinimumHeight = 15;
                cell12_2.Colspan = 2;
                cell12_2.Rowspan = 2;
                pdfPTable.AddCell(cell12_2);
                PdfPCell cell12_4;
                cell12_4 = new PdfPCell(new Phrase(_DBCheckpoint_2Condition, CellFont));
                cell12_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell12_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_4.MinimumHeight = 10;
                cell12_4.Colspan = 3;
                pdfPTable.AddCell(cell12_4);
                PdfPCell cell12_7;
                cell12_7 = new PdfPCell(new Phrase(item2, CellFont));//测量项
                cell12_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_7.MinimumHeight = 10;
                //cell12_7.Colspan = 3;
                pdfPTable.AddCell(cell12_7);
                PdfPCell cell12_8;
                cell12_8 = new PdfPCell(new Phrase(theoreticalV[2], CellFont));//////////
                cell12_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_8.MinimumHeight = 10;
                //cell12_8.Colspan = 3;
                pdfPTable.AddCell(cell12_8);
                PdfPCell cell12_9;
                cell12_9 = new PdfPCell(new Phrase(upperDeviation[2], CellFont));//////////
                cell12_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_9);
                PdfPCell cell12_10;
                cell12_10 = new PdfPCell(new Phrase(lowerDeviation[2], CellFont));//////////
                cell12_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_10);
                PdfPCell cell12_11;
                cell12_11 = new PdfPCell(new Phrase(r2, CellFont));//////////
                cell12_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_11);
                PdfPCell cell12_12;
                cell12_12 = new PdfPCell(new Phrase(offset[2], CellFont));//////////
                cell12_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_12);
                PdfPCell cell12_13;
                cell12_13 = new PdfPCell(new Phrase(toleranceZone[2], CellFont));//////////
                if (toleranceZone[2] == ">=100")
                {
                    cell12_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[2]) > 75)//add in 2021/9/2
                {
                    cell12_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell12_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_13);
                PdfPCell cell12_14;
                cell12_14 = new PdfPCell(new Phrase(_DBCheckpoint_2R, CellFont));
                cell12_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell12_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell12_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell12_14);
                //Row13
                //PdfPCell cell13_1;
                //cell13_1 = new PdfPCell(new Phrase("3", CellFont));
                //if (toleranceZone[3] == ">=100")
                //{
                //    cell13_1.BackgroundColor = BaseColor.RED;
                //}
                //else if (Convert.ToInt32(toleranceZone[3]) > 75)//add in 2021/9/2
                //{
                //    cell13_1.BackgroundColor = BaseColor.YELLOW;
                //}
                //cell13_1.HorizontalAlignment = Element.ALIGN_CENTER;
                //cell13_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                //pdfPTable.AddCell(cell13_1);
                //PdfPCell cell13_2;
                //cell13_2 = new PdfPCell(new Phrase(_DBCheckpoint_3Point, CellFont));
                //cell13_2.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell13_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell13_2.MinimumHeight = 15;
                //cell13_2.Colspan = 2;
                //pdfPTable.AddCell(cell13_2);
                PdfPCell cell13_4;
                cell13_4 = new PdfPCell(new Phrase(_DBCheckpoint_3Condition, CellFont));
                cell13_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell13_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_4.MinimumHeight = 10;
                cell13_4.Colspan = 3;
                pdfPTable.AddCell(cell13_4);
                PdfPCell cell13_7;
                cell13_7 = new PdfPCell(new Phrase(item3, CellFont));//////////
                cell13_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_7.MinimumHeight = 10;
                //cell13_7.Colspan = 3;
                pdfPTable.AddCell(cell13_7);
                PdfPCell cell13_8;
                cell13_8 = new PdfPCell(new Phrase(theoreticalV[3], CellFont));//////////
                cell13_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_8.MinimumHeight = 10;
                //cell13_8.Colspan = 3;
                pdfPTable.AddCell(cell13_8);
                PdfPCell cell13_9;
                cell13_9 = new PdfPCell(new Phrase(upperDeviation[3], CellFont));//////////
                cell13_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_9);
                PdfPCell cell13_10;
                cell13_10 = new PdfPCell(new Phrase(lowerDeviation[3], CellFont));//////////
                cell13_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_10);
                PdfPCell cell13_11;
                cell13_11 = new PdfPCell(new Phrase(r3, CellFont));//////////
                cell13_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_11);
                PdfPCell cell13_12;
                cell13_12 = new PdfPCell(new Phrase(offset[3], CellFont));//////////
                cell13_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_12);
                PdfPCell cell13_13;
                cell13_13 = new PdfPCell(new Phrase(toleranceZone[3], CellFont));//////////
                if (toleranceZone[3] == ">=100")
                {
                    cell13_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[3]) > 75)//add in 2021/9/2
                {
                    cell13_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell13_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_13);
                PdfPCell cell13_14;
                cell13_14 = new PdfPCell(new Phrase(_DBCheckpoint_3R, CellFont));
                cell13_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell13_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell13_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell13_14);
                //Row14
                PdfPCell cell14_1;
                cell14_1 = new PdfPCell(new Phrase("3", CellFont));
                if (toleranceZone[4] == ">=100" || toleranceZone[5] == ">=100")
                {
                    cell14_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[4]) > 75 || Convert.ToInt32(toleranceZone[5]) > 75)//add in 2021/9/2
                {
                    cell14_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell14_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_1.Rowspan = 2;
                pdfPTable.AddCell(cell14_1);
                PdfPCell cell14_2;
                cell14_2 = new PdfPCell(new Phrase(_DBCheckpoint_4Point, CellFont));
                cell14_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell14_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_2.MinimumHeight = 15;
                cell14_2.Colspan = 2;
                cell14_2.Rowspan = 2;
                pdfPTable.AddCell(cell14_2);
                PdfPCell cell14_4;
                cell14_4 = new PdfPCell(new Phrase(_DBCheckpoint_4Condition, CellFont));
                cell14_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell14_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_4.MinimumHeight = 10;
                cell14_4.Colspan = 3;
                pdfPTable.AddCell(cell14_4);
                PdfPCell cell14_7;
                cell14_7 = new PdfPCell(new Phrase(item4, CellFont));//////////
                cell14_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_7.MinimumHeight = 10;
                //cell14_7.Colspan = 3;
                pdfPTable.AddCell(cell14_7);
                PdfPCell cell14_8;
                cell14_8 = new PdfPCell(new Phrase(theoreticalV[4], CellFont));//////////
                cell14_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_8.MinimumHeight = 10;
                //cell14_8.Colspan = 3;
                pdfPTable.AddCell(cell14_8);
                PdfPCell cell14_9;
                cell14_9 = new PdfPCell(new Phrase(upperDeviation[4], CellFont));//////////
                cell14_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_9);
                PdfPCell cell14_10;
                cell14_10 = new PdfPCell(new Phrase(lowerDeviation[4], CellFont));//////////
                cell14_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_10);
                PdfPCell cell14_11;
                cell14_11 = new PdfPCell(new Phrase(r4, CellFont));//////////
                cell14_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_11);
                PdfPCell cell14_12;
                cell14_12 = new PdfPCell(new Phrase(offset[4], CellFont));//////////
                cell14_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_12);
                PdfPCell cell14_13;
                cell14_13 = new PdfPCell(new Phrase(toleranceZone[4], CellFont));//////////
                if (toleranceZone[4] == ">=100")
                {
                    cell14_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[4]) > 75)//add in 2021/9/2
                {
                    cell14_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell14_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_13);
                PdfPCell cell14_14;
                cell14_14 = new PdfPCell(new Phrase(_DBCheckpoint_4R, CellFont));
                cell14_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell14_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell14_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell14_14);
                //Row15
                //PdfPCell cell15_1;
                //cell15_1 = new PdfPCell(new Phrase("5", CellFont));
                //if (toleranceZone[5] == ">=100")
                //{
                //    cell15_1.BackgroundColor = BaseColor.RED;
                //}
                //else if (Convert.ToInt32(toleranceZone[5]) > 75)//add in 2021/9/2
                //{
                //    cell15_1.BackgroundColor = BaseColor.YELLOW;
                //}
                //cell15_1.HorizontalAlignment = Element.ALIGN_CENTER;
                //cell15_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                //pdfPTable.AddCell(cell15_1);
                //PdfPCell cell15_2;
                //cell15_2 = new PdfPCell(new Phrase(_DBCheckpoint_5Point, CellFont));
                //cell15_2.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell15_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell15_2.MinimumHeight = 15;
                //cell15_2.Colspan = 2;
                //pdfPTable.AddCell(cell15_2);
                PdfPCell cell15_4;
                cell15_4 = new PdfPCell(new Phrase(_DBCheckpoint_5Condition, CellFont));
                cell15_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell15_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_4.MinimumHeight = 10;
                cell15_4.Colspan = 3;
                pdfPTable.AddCell(cell15_4);
                PdfPCell cell15_7;
                cell15_7 = new PdfPCell(new Phrase(item5, CellFont));//////////
                cell15_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_7.MinimumHeight = 10;
                //cell15_7.Colspan = 3;
                pdfPTable.AddCell(cell15_7);
                PdfPCell cell15_8;
                cell15_8 = new PdfPCell(new Phrase(theoreticalV[5], CellFont));//////////
                cell15_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_8.MinimumHeight = 10;
                //cell15_8.Colspan = 3;
                pdfPTable.AddCell(cell15_8);
                PdfPCell cell15_9;
                cell15_9 = new PdfPCell(new Phrase(upperDeviation[5], CellFont));//////////
                cell15_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_9);
                PdfPCell cell15_10;
                cell15_10 = new PdfPCell(new Phrase(lowerDeviation[5], CellFont));//////////
                cell15_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_10);
                PdfPCell cell15_11;
                cell15_11 = new PdfPCell(new Phrase(r5, CellFont));//////////
                cell15_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_11);
                PdfPCell cell15_12;
                cell15_12 = new PdfPCell(new Phrase(offset[5], CellFont));//////////
                cell15_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_12);
                PdfPCell cell15_13;
                cell15_13 = new PdfPCell(new Phrase(toleranceZone[5], CellFont));//////////
                if (toleranceZone[5] == ">=100")
                {
                    cell15_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[5]) > 75)//add in 2021/9/2
                {
                    cell15_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell15_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_13);
                PdfPCell cell15_14;
                cell15_14 = new PdfPCell(new Phrase(_DBCheckpoint_5R, CellFont));
                cell15_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell15_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell15_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell15_14);
                //Row16
                PdfPCell cell16_1;
                cell16_1 = new PdfPCell(new Phrase("4", CellFont));
                if (toleranceZone[6] == ">=100" || toleranceZone[7] == ">=100")
                {
                    cell16_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[6]) > 75 || Convert.ToInt32(toleranceZone[7]) > 75)//add in 2021/9/2
                {
                    cell16_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell16_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_1.Rowspan = 2;
                pdfPTable.AddCell(cell16_1);
                PdfPCell cell16_2;
                cell16_2 = new PdfPCell(new Phrase(_DBCheckpoint_6Point, CellFont));
                cell16_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell16_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_2.MinimumHeight = 15;
                cell16_2.Colspan = 2;
                cell16_2.Rowspan = 2;
                pdfPTable.AddCell(cell16_2);
                PdfPCell cell16_4;
                cell16_4 = new PdfPCell(new Phrase(_DBCheckpoint_6Condition, CellFont));
                cell16_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell16_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_4.MinimumHeight = 10;
                cell16_4.Colspan = 3;
                pdfPTable.AddCell(cell16_4);
                PdfPCell cell16_7;
                cell16_7 = new PdfPCell(new Phrase(item6, CellFont));//////////
                cell16_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_7.MinimumHeight = 10;
                //cell16_7.Colspan = 3;
                pdfPTable.AddCell(cell16_7);
                PdfPCell cell16_8;
                cell16_8 = new PdfPCell(new Phrase(theoreticalV[6], CellFont));//////////
                cell16_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_8.MinimumHeight = 10;
                //cell16_8.Colspan = 3;
                pdfPTable.AddCell(cell16_8);
                PdfPCell cell16_9;
                cell16_9 = new PdfPCell(new Phrase(upperDeviation[6], CellFont));//////////
                cell16_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_9);
                PdfPCell cell16_10;
                cell16_10 = new PdfPCell(new Phrase(lowerDeviation[6], CellFont));//////////
                cell16_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_10);
                PdfPCell cell16_11;
                cell16_11 = new PdfPCell(new Phrase(r6, CellFont));//////////
                cell16_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_11);
                PdfPCell cell16_12;
                cell16_12 = new PdfPCell(new Phrase(offset[6], CellFont));//////////
                cell16_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_12);
                PdfPCell cell16_13;
                cell16_13 = new PdfPCell(new Phrase(toleranceZone[6], CellFont));//////////
                if (toleranceZone[6] == ">=100")
                {
                    cell16_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[6]) > 75)//add in 2021/9/2
                {
                    cell16_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell16_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_13);
                PdfPCell cell16_14;
                cell16_14 = new PdfPCell(new Phrase(_DBCheckpoint_6R, CellFont));
                cell16_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell16_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell16_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell16_14);
                //Row17
                //PdfPCell cell17_1;
                //cell17_1 = new PdfPCell(new Phrase("7", CellFont));
                //if (toleranceZone[7] == ">=100")
                //{
                //    cell17_1.BackgroundColor = BaseColor.RED;
                //}
                //else if (Convert.ToInt32(toleranceZone[7]) > 75)//add in 2021/9/2
                //{
                //    cell17_1.BackgroundColor = BaseColor.YELLOW;
                //}
                //cell17_1.HorizontalAlignment = Element.ALIGN_CENTER;
                //cell17_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                //pdfPTable.AddCell(cell17_1);
                //PdfPCell cell17_2;
                //cell17_2 = new PdfPCell(new Phrase(_DBCheckpoint_7Point, CellFont));
                //cell17_2.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell17_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell17_2.MinimumHeight = 15;
                //cell17_2.Colspan = 2;
                //pdfPTable.AddCell(cell17_2);
                PdfPCell cell17_4;
                cell17_4 = new PdfPCell(new Phrase(_DBCheckpoint_7Condition, CellFont));
                cell17_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell17_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_4.MinimumHeight = 10;
                cell17_4.Colspan = 3;
                pdfPTable.AddCell(cell17_4);
                PdfPCell cell17_7;
                cell17_7 = new PdfPCell(new Phrase(item7, CellFont));//////////
                cell17_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_7.MinimumHeight = 10;
                //cell14_7.Colspan = 3;
                pdfPTable.AddCell(cell17_7);
                PdfPCell cell17_8;
                cell17_8 = new PdfPCell(new Phrase(theoreticalV[7], CellFont));//////////
                cell17_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_8.MinimumHeight = 10;
                //cell17_8.Colspan = 3;
                pdfPTable.AddCell(cell17_8);
                PdfPCell cell17_9;
                cell17_9 = new PdfPCell(new Phrase(upperDeviation[7], CellFont));//////////
                cell17_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_9);
                PdfPCell cell17_10;
                cell17_10 = new PdfPCell(new Phrase(lowerDeviation[7], CellFont));//////////
                cell17_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_10);
                PdfPCell cell17_11;
                cell17_11 = new PdfPCell(new Phrase(r7, CellFont));//////////
                cell17_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_11);
                PdfPCell cell17_12;
                cell17_12 = new PdfPCell(new Phrase(offset[7], CellFont));//////////
                cell17_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_12);
                PdfPCell cell17_13;
                cell17_13 = new PdfPCell(new Phrase(toleranceZone[7], CellFont));//////////
                if (toleranceZone[7] == ">=100")
                {
                    cell17_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[7]) > 75)//add in 2021/9/2
                {
                    cell17_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell17_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_13);
                PdfPCell cell17_14;
                cell17_14 = new PdfPCell(new Phrase(_DBCheckpoint_7R, CellFont));
                cell17_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell17_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell17_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell17_14);
                //Row18
                PdfPCell cell18_1;
                cell18_1 = new PdfPCell(new Phrase("5", CellFont));
                if (toleranceZone[8] == ">=100" || toleranceZone[9] == ">=100")
                {
                    cell18_1.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[8]) > 75 || Convert.ToInt32(toleranceZone[9]) > 75)//add in 2021/9/2
                {
                    cell18_1.BackgroundColor = BaseColor.YELLOW;
                }
                cell18_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_1.Rowspan = 2;
                pdfPTable.AddCell(cell18_1);
                PdfPCell cell18_2;
                cell18_2 = new PdfPCell(new Phrase(_DBCheckpoint_8Point, CellFont));
                cell18_2.HorizontalAlignment = Element.ALIGN_LEFT;
                cell18_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_2.MinimumHeight = 15;
                cell18_2.Colspan = 2;
                cell18_2.Rowspan = 2;
                pdfPTable.AddCell(cell18_2);
                PdfPCell cell18_4;
                cell18_4 = new PdfPCell(new Phrase(_DBCheckpoint_8Condition, CellFont));
                cell18_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell18_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_4.MinimumHeight = 10;
                cell18_4.Colspan = 3;
                pdfPTable.AddCell(cell18_4);
                PdfPCell cell18_7;
                cell18_7 = new PdfPCell(new Phrase(item8, CellFont));//////////
                cell18_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_7.MinimumHeight = 10;
                //cell18_7.Colspan = 3;
                pdfPTable.AddCell(cell18_7);
                PdfPCell cell18_8;
                cell18_8 = new PdfPCell(new Phrase(theoreticalV[8], CellFont));//////////
                cell18_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_8.MinimumHeight = 10;
                //cell14_8.Colspan = 3;
                pdfPTable.AddCell(cell18_8);
                PdfPCell cell18_9;
                cell18_9 = new PdfPCell(new Phrase(upperDeviation[8], CellFont));//////////
                cell18_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell18_9);
                PdfPCell cell18_10;
                cell18_10 = new PdfPCell(new Phrase(lowerDeviation[8], CellFont));//////////
                cell18_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell18_10);
                PdfPCell cell18_11;
                cell18_11 = new PdfPCell(new Phrase(r8, CellFont));//////////
                cell18_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell18_11);
                PdfPCell cell18_12;
                cell18_12 = new PdfPCell(new Phrase(offset[8], CellFont));//////////
                cell18_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell18_12);
                PdfPCell cell18_13;
                cell18_13 = new PdfPCell(new Phrase(toleranceZone[8], CellFont));//////////
                if (toleranceZone[8] == ">=100")
                {
                    cell18_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[8]) > 75)//add in 2021/9/2
                {
                    cell18_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell18_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell18_13);
                PdfPCell cell18_14;
                cell18_14 = new PdfPCell(new Phrase(_DBCheckpoint_8R, CellFont));
                cell18_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell18_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell18_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell18_14);
                //Row19
                //PdfPCell cell19_1;
                //cell19_1 = new PdfPCell(new Phrase("9", CellFont));
                //if (toleranceZone[9] == ">=100")
                //{
                //    cell19_1.BackgroundColor = BaseColor.RED;
                //}
                //else if (Convert.ToInt32(toleranceZone[9]) > 75)//add in 2021/9/2
                //{
                //    cell19_1.BackgroundColor = BaseColor.YELLOW;
                //}
                //cell19_1.HorizontalAlignment = Element.ALIGN_CENTER;
                //cell19_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                //pdfPTable.AddCell(cell19_1);
                //PdfPCell cell19_2;
                //cell19_2 = new PdfPCell(new Phrase(_DBCheckpoint_9Point, CellFont));
                //cell19_2.HorizontalAlignment = Element.ALIGN_LEFT;
                //cell19_2.VerticalAlignment = Element.ALIGN_MIDDLE;
                //cell19_2.MinimumHeight = 15;
                //cell19_2.Colspan = 2;
                //pdfPTable.AddCell(cell19_2);
                PdfPCell cell19_4;
                cell19_4 = new PdfPCell(new Phrase(_DBCheckpoint_9Condition, CellFont));
                cell19_4.HorizontalAlignment = Element.ALIGN_LEFT;
                cell19_4.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_4.MinimumHeight = 10;
                cell19_4.Colspan = 3;
                pdfPTable.AddCell(cell19_4);
                PdfPCell cell19_7;
                cell19_7 = new PdfPCell(new Phrase(item9, CellFont));//////////
                cell19_7.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_7.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_7.MinimumHeight = 10;
                //cell19_7.Colspan = 3;
                pdfPTable.AddCell(cell19_7);
                PdfPCell cell19_8;
                cell19_8 = new PdfPCell(new Phrase(theoreticalV[9], CellFont));//////////
                cell19_8.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_8.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_8.MinimumHeight = 10;
                //cell19_8.Colspan = 3;
                pdfPTable.AddCell(cell19_8);
                PdfPCell cell19_9;
                cell19_9 = new PdfPCell(new Phrase(upperDeviation[9], CellFont));//////////
                cell19_9.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_9.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_9.MinimumHeight = 10;
                pdfPTable.AddCell(cell19_9);
                PdfPCell cell19_10;
                cell19_10 = new PdfPCell(new Phrase(lowerDeviation[9], CellFont));//////////
                cell19_10.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_10.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_10.MinimumHeight = 10;
                pdfPTable.AddCell(cell19_10);
                PdfPCell cell19_11;
                cell19_11 = new PdfPCell(new Phrase(r9, CellFont));//////////
                cell19_11.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_11.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_11.MinimumHeight = 10;
                pdfPTable.AddCell(cell19_11);
                PdfPCell cell19_12;
                cell19_12 = new PdfPCell(new Phrase(offset[9], CellFont));//////////
                cell19_12.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_12.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_12.MinimumHeight = 10;
                pdfPTable.AddCell(cell19_12);
                PdfPCell cell19_13;
                cell19_13 = new PdfPCell(new Phrase(toleranceZone[9], CellFont));//////////
                if (toleranceZone[9] == ">=100")
                {
                    cell19_13.BackgroundColor = BaseColor.RED;
                }
                else if (Convert.ToInt32(toleranceZone[9]) > 75)//add in 2021/9/2
                {
                    cell19_13.BackgroundColor = BaseColor.YELLOW;
                }
                cell19_13.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_13.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_13.MinimumHeight = 10;
                pdfPTable.AddCell(cell19_13);
                PdfPCell cell19_14;
                cell19_14 = new PdfPCell(new Phrase(_DBCheckpoint_9R, CellFont));
                cell19_14.HorizontalAlignment = Element.ALIGN_CENTER;
                cell19_14.VerticalAlignment = Element.ALIGN_MIDDLE;
                cell19_14.MinimumHeight = 10;
                pdfPTable.AddCell(cell19_14);
                #endregion

                //Curve1
                PdfPCell cell21_1;
                cell21_1 = new PdfPCell(new Phrase("", CellFont));
                cell21_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell21_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_1P != "" && _DBCheckpoint_1P != null)
                {
                    cell21_1.Image = imageAF01;
                }
                cell21_1.Colspan = 14;
                pdfPTable.AddCell(cell21_1);
                //Curve2
                PdfPCell cell22_1;
                cell22_1 = new PdfPCell(new Phrase("", CellFont));
                cell22_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell22_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_2P != "" && _DBCheckpoint_2P != null)
                {
                    cell22_1.Image = imageAF02;
                }
                cell22_1.Colspan = 14;
                pdfPTable.AddCell(cell22_1);
                //Curve3
                PdfPCell cell23_1;
                cell23_1 = new PdfPCell(new Phrase("", CellFont));
                cell23_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell23_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_3P != "" && _DBCheckpoint_3P != null)
                {
                    cell23_1.Image = imageAF03;
                }
                cell23_1.Colspan = 14;
                pdfPTable.AddCell(cell23_1);
                //Curve4
                PdfPCell cell24_1;
                cell24_1 = new PdfPCell(new Phrase("", CellFont));
                cell24_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell24_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_4P != "" && _DBCheckpoint_4P != null)
                {
                    cell24_1.Image = imageAF04;
                }
                cell24_1.Colspan = 14;
                pdfPTable.AddCell(cell24_1);
                //Curve5
                PdfPCell cell25_1;
                cell25_1 = new PdfPCell(new Phrase("", CellFont));
                cell25_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell25_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_5P != "" && _DBCheckpoint_5P != null)
                {
                    cell25_1.Image = imageAF05;
                }
                cell25_1.Colspan = 14;
                pdfPTable.AddCell(cell25_1);
                //Curve6
                PdfPCell cell26_1;
                cell26_1 = new PdfPCell(new Phrase("", CellFont));
                cell26_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell26_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_6P != "" && _DBCheckpoint_6P != null)
                {
                    cell26_1.Image = imageAF06;
                }
                cell26_1.Colspan = 14;
                pdfPTable.AddCell(cell26_1);
                //Curve7
                PdfPCell cell27_1;
                cell27_1 = new PdfPCell(new Phrase("", CellFont));
                cell27_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell27_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_7P != "" && _DBCheckpoint_7P != null)
                {
                    cell27_1.Image = imageAF07;
                }
                cell27_1.Colspan = 14;
                pdfPTable.AddCell(cell27_1);
                //Curve8
                PdfPCell cell28_1;
                cell28_1 = new PdfPCell(new Phrase("", CellFont));
                cell28_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell28_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_8P != "" && _DBCheckpoint_8P != null)
                {
                    cell28_1.Image = imageAF08;
                }
                cell28_1.Colspan = 14;
                pdfPTable.AddCell(cell28_1);
                //Curve9
                PdfPCell cell29_1;
                cell29_1 = new PdfPCell(new Phrase("", CellFont));
                cell29_1.HorizontalAlignment = Element.ALIGN_CENTER;
                cell29_1.VerticalAlignment = Element.ALIGN_MIDDLE;
                if (_DBCheckpoint_9P != "" && _DBCheckpoint_9P != null)
                {
                    cell29_1.Image = imageAF09;
                }
                cell29_1.Colspan = 14;
                pdfPTable.AddCell(cell29_1);
            }
            pdfPTable.HeaderRows = 9;            
            document.Add(pdfPTable);
            document.Close();
        }
    }
}