using System.Drawing;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class BrightnessContrastDialog : PreviewDialog
    {
        private TrackBar _tbBrightness = new();
        private TrackBar _tbContrast   = new();
        private Label    _lblBright    = new();
        private Label    _lblContrast  = new();

        public BrightnessContrastDialog(Bitmap source) : base(source, "亮度 / 對比度") { }

        protected override void BuildControls(Panel panel)
        {
            var lblB = new Label
            {
                Text     = "亮度：",
                Location = new Point(10, 15),
                AutoSize = true
            };

            _tbBrightness = new TrackBar
            {
                Minimum       = -255,
                Maximum       = 255,
                Value         = 0,
                TickFrequency = 51,
                Location      = new Point(10, 35),
                Size          = new Size(200, 45)
            };
            _tbBrightness.Scroll += (s, e) =>
            {
                _lblBright.Text = _tbBrightness.Value.ToString();
                UpdatePreview();
            };

            _lblBright = new Label
            {
                Text     = "0",
                Location = new Point(10, 83),
                AutoSize = true
            };

            var lblC = new Label
            {
                Text     = "對比度：",
                Location = new Point(10, 105),
                AutoSize = true
            };

            _tbContrast = new TrackBar
            {
                Minimum       = 0,
                Maximum       = 255,
                Value         = 128,
                TickFrequency = 32,
                Location      = new Point(10, 125),
                Size          = new Size(200, 45)
            };
            _tbContrast.Scroll += (s, e) =>
            {
                _lblContrast.Text = _tbContrast.Value.ToString();
                UpdatePreview();
            };

            _lblContrast = new Label
            {
                Text     = "128",
                Location = new Point(10, 173),
                AutoSize = true
            };

            var lblHint = new Label
            {
                Text      = "（128 = 不變）",
                ForeColor = Color.Gray,
                Font      = new Font("Microsoft JhengHei", 8),
                Location  = new Point(10, 193),
                AutoSize  = true
            };

            panel.Controls.AddRange(new Control[]
            {
                lblB, _tbBrightness, _lblBright,
                lblC, _tbContrast, _lblContrast, lblHint
            });
        }

        private double ContrastFactor
        {
            get
            {
                int v = _tbContrast.Value;
                if (v <= 128)
                    return v / 128.0;
                return 1.0 + (v - 128) * 9.0 / 127.0;
            }
        }

        protected override ImageProcessor GetProcessor()
        {
            return new BrightnessContrastProcessor(_tbBrightness.Value, ContrastFactor);
        }
    }
}
