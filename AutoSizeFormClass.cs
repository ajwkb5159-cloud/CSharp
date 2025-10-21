using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FDMS
{
    internal class AutoSizeFormClass
    {
        private int ctrlNo;

        public List<controlRect> oldCtrl = new List<controlRect>();

        public void ControllInitializeSize(Form mForm)
        {
            controlRect cR;
            cR.Left = mForm.Left;
            cR.Top = mForm.Top;
            cR.Width = mForm.Width;
            cR.Height = mForm.Height;
            cR.FontSize = mForm.Font.Size;
            cR.FontFamily = mForm.Font.FontFamily;
            oldCtrl.Add(cR);
            AddControl(mForm);
        }

        private void AddControl(Control ctl)
        {
            foreach (Control c in ctl.Controls)
            {
                controlRect objCtrl;
                objCtrl.Left = c.Left;
                objCtrl.Top = c.Top;
                objCtrl.Width = c.Width;
                objCtrl.Height = c.Height;
                objCtrl.FontSize = c.Font.Size;
                objCtrl.FontFamily = c.Font.FontFamily;
                oldCtrl.Add(objCtrl);
                if (c.Controls.Count > 0)
                    AddControl(c);
            }

            ctrlNo = 1;
        }

        public void ControlAutoSize(Form mForm)
        {
            if (ctrlNo == 0)
            {
                controlRect cR;
                cR.Left = 0;
                cR.Top = 0;
                cR.Width = mForm.PreferredSize.Width;
                cR.Height = mForm.PreferredSize.Height;
                cR.FontSize = mForm.Font.Size;
                cR.FontFamily = mForm.Font.FontFamily;
                oldCtrl.Add(cR);
                AddControl(mForm);
            }

            var wScale = mForm.Width / (float)oldCtrl[0].Width; //新旧窗体之间的比例，与最早的旧窗体  
            var hScale = mForm.Height / (float)oldCtrl[0].Height; //.Height;      
            var fontSizeScale = mForm.Font.Size / oldCtrl[0].FontSize;

            ctrlNo = 1; //第1个是窗体自身的 Left,Top,Width,Height，所以窗体控件从ctrlNo=1开始  

            AutoScaleControl(mForm, wScale, hScale, fontSizeScale);
        }

        private void AutoScaleControl(Control ctl, float wScale, float hScale, float fontSizeScale)
        {
            int ctrLeft0, ctrTop0, ctrWidth0, ctrHeight0;
            float fontSize;
            FontFamily fontFamily;
            foreach (Control c in ctl.Controls)
            {
                ctrLeft0 = oldCtrl[ctrlNo].Left;
                ctrTop0 = oldCtrl[ctrlNo].Top;
                ctrWidth0 = oldCtrl[ctrlNo].Width;
                ctrHeight0 = oldCtrl[ctrlNo].Height;
                fontSize = oldCtrl[ctrlNo].FontSize;
                fontFamily = oldCtrl[ctrlNo].FontFamily;

                c.Left = (int)(ctrLeft0 * wScale); //新旧控件之间的线性比例。控件位置只相对于窗体，所以不能加 + wLeft1  
                c.Top = (int)(ctrTop0 * hScale); //  
                c.Width = (int)(ctrWidth0 * wScale); //只与最初的大小相关，所以不能与现在的宽度相乘 (int)(c.Width * w);  
                c.Height = (int)(ctrHeight0 * hScale); //  
                c.Font = new Font(fontFamily, fontSize * fontSizeScale);
                ctrlNo++;
                if (c.Controls.Count > 0)
                    AutoScaleControl(c, wScale, hScale, fontSizeScale);
            }
        }

        public struct controlRect
        {
            public int Left;
            public int Top;
            public int Width;
            public int Height;
            public float FontSize;
            public FontFamily FontFamily;
        }
    }
}