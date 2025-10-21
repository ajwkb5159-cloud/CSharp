using iTextSharp.text;
using iTextSharp.text.pdf;

namespace SUPPTECH_SJ410
{
    public class HeaderAndFooterEvent : PdfPageEventHelper, IPdfPageEvent
    {
        public static PdfTemplate tpl = null;//模版       
        public static bool PAGE_NUMBER = false;//为True时就生成 页眉和页脚     
        iTextSharp.text.Font font = BaseFontAndSize("黑体", 10, Font.NORMAL, BaseColor.BLACK);
        //重写 关闭一个页面时      
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            if (PAGE_NUMBER)
            {
                Phrase header = new Phrase(" ", font);
                //Phrase footer = new Phrase("导出日期：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "   第" + (writer.PageNumber) + "页", font);
                Phrase footer = new Phrase("此系统由【SUPPTECH助造】提供技术支持！电话：022-87931765                                                  " + (writer.PageNumber) + "/  ", font);

                PdfContentByte cb = writer.DirectContent;
                //模版 显示总共页数           
                cb.AddTemplate(tpl, document.Right - 32 + document.LeftMargin, document.Bottom - 10);//调节模版显示的位置       20200212
                //页眉显示的位置            
                ColumnText.ShowTextAligned(cb, Element.ALIGN_CENTER, header,
                    document.Right - 140 + document.LeftMargin, document.Top + 10, 0);
                //页脚显示的位置              
                ColumnText.ShowTextAligned(cb, Element.ALIGN_LEFT, footer,
                    document.Left - 13, document.Bottom - 10, 0);
                cb.SetLineWidth(1.0f);//modify in 2020/5/12
                cb.MoveTo(document.Left - 13, document.Bottom);
                cb.LineTo(document.Right + 13, document.Bottom);
                cb.Stroke();
                cb.SetColorStroke(BaseColor.BLACK);
            }
        }
        //重写 打开一个新页面时  
        public override void OnStartPage(PdfWriter writer, Document document)
        {
            if (PAGE_NUMBER)
            {
                writer.PageCount = writer.PageNumber;
            }
        }
        //关闭PDF文档时发生该事件      
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            BaseFont bf = BaseFont.CreateFont(@"c:\windows\fonts\SIMHEI.TTF", BaseFont.IDENTITY_H, false); //调用的字体  
            tpl.BeginText();
            tpl.SetFontAndSize(bf, 10);//生成的模版的字体、颜色    
            tpl.ShowText((writer.PageNumber).ToString());//模版显示的内容     
            tpl.EndText();
            tpl.ClosePath();
        }
        //定义字体 颜色      
        public static Font BaseFontAndSize(string font_name, int size, int style, BaseColor baseColor)
        {
            BaseFont baseFont;
            //BaseFont.AddToResourceSearch("iTextAsian.dll");   
            //BaseFont.AddToResourceSearch("iTextAsianCmaps.dll");    
            Font font = null;
            string file_name = "";
            int fontStyle;
            switch (font_name)
            {
                case "黑体":
                    file_name = "SIMHEI.TTF";
                    break;
                case "华文中宋":
                    file_name = "STZHONGS.TTF";
                    break;
                case "宋体":
                    file_name = "SIMYOU.TTF";
                    break;
                default:
                    file_name = "SIMYOU.TTF";
                    break;
            }
            baseFont = BaseFont.CreateFont(@"c:/windows/fonts/" + file_name, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);//字体：黑体   
            if (style < -1)
            {
                fontStyle = Font.NORMAL;
            }
            else
            {
                fontStyle = style;
            }
            font = new Font(baseFont, size, fontStyle, baseColor);
            return font;
        }
        //定义输出文本    
        public static Paragraph InsertTitleContent(string text)
        {
            iTextSharp.text.Font font = BaseFontAndSize("华文中宋", 16, Font.BOLD, BaseColor.BLACK);
            //BaseFont bfSun = BaseFont.CreateFont(@"c:\windows\fonts\STZHONGS.TTF", BaseFont.IDENTITY_H, false); //调用的字体       
            //Font font = new Font(bfSun, 15);         
            Paragraph paragraph = new Paragraph(text, font);//新建一行        
            paragraph.Alignment = Element.ALIGN_CENTER;//居中          
            paragraph.SpacingBefore = 5;
            paragraph.SpacingAfter = 5;
            paragraph.SetLeading(1, 2);//每行间的间隔     
            return paragraph;
        }
    }
}
