using System.Drawing;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class OtsuDialog : PreviewDialog
    {
        private Label _lblThreshold = new();

        public OtsuDialog(Bitmap source) : base(source, "OTSU 分割") { }

        protected override void BuildControls(Panel panel)
        {
            var lblTitle = new Label
            {
                Text     = "OTSU 自動閾值分割",
                Location = new Point(10, 15),
                AutoSize = true
            };

            _lblThreshold = new Label
            {
                Text     = "閾值：計算中...",
                Location = new Point(10, 50),
                AutoSize = true
            };

            panel.Controls.AddRange(new Control[] { lblTitle, _lblThreshold });
        }

        protected override void UpdatePreview()
        {
            if (!_ready) return;
            base.UpdatePreview();
            try
            {
                int threshold = ComputeThreshold(_previewSource);
                _lblThreshold.Text = $"自動閾值：{threshold}";
            }
            catch
            {
                _lblThreshold.Text = "閾值：計算失敗";
            }
        }

        protected override ImageProcessor GetProcessor()
        {
            return new OtsuProcessor();
        }

        private static int ComputeThreshold(Bitmap bmp)
        {
            int[] hist  = HistogramProcessor.ComputeGrayscaleHistogram(bmp);
            int   total = bmp.Width * bmp.Height;
            double sum  = 0;
            for (int i = 0; i < 256; i++) sum += i * hist[i];
            double sumB = 0, wB = 0, maxVar = 0;
            int threshold = 0;
            for (int t = 0; t < 256; t++)
            {
                wB += hist[t];
                if (wB == 0) continue;
                double wF = total - wB;
                if (wF == 0) break;
                sumB += t * hist[t];
                double mB = sumB / wB;
                double mF = (sum - sumB) / wF;
                double v  = wB * wF * (mB - mF) * (mB - mF);
                if (v > maxVar) { maxVar = v; threshold = t; }
            }
            return threshold;
        }
    }
}
