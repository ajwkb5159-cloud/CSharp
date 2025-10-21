using System.Windows.Forms;
using FDMS;
using PdfiumViewer;

namespace SJ410_Manual
{
    public partial class PDFPreview : Form
    {
        private readonly AutoSizeFormClass asc = new AutoSizeFormClass();
        public PDFPreview(string p)
        {
            InitializeComponent();
            PdfDocument pdf = PdfDocument.Load(p);
            pdfViewer1.Document = pdf;
            asc.ControllInitializeSize(this);
        }

        private void PDFPreview_SizeChanged(object sender, System.EventArgs e)
        {
            asc.ControlAutoSize(this);
        }
    }
}