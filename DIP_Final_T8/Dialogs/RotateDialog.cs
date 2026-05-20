using System.Drawing;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class RotateDialog : PreviewDialog
    {
        private TrackBar      _tbAngle = new();
        private NumericUpDown _nud     = new();
        private bool          _syncing = false;

        public RotateDialog(Bitmap source) : base(source, "自訂旋轉") { }

        protected override void BuildControls(Panel panel)
        {
            var lblTitle = new Label
            {
                Text     = "旋轉角度",
                Font     = new Font("Microsoft JhengHei", 10, FontStyle.Bold),
                Location = new Point(10, 15),
                AutoSize = true
            };

            _tbAngle = new TrackBar
            {
                Minimum       = -180,
                Maximum       = 180,
                Value         = 0,
                TickFrequency = 45,
                Location      = new Point(8, 38),
                Size          = new Size(200, 45)
            };
            _tbAngle.Scroll += TrackBar_Scroll;

            _nud = new NumericUpDown
            {
                Minimum       = -360,
                Maximum       = 360,
                Value         = 0,
                DecimalPlaces = 1,
                Increment     = 1,
                Location      = new Point(8, 88),
                Size          = new Size(80, 25)
            };
            _nud.ValueChanged += NumericUpDown_Changed;

            var lblDeg = new Label
            {
                Text     = "度",
                Location = new Point(94, 91),
                AutoSize = true
            };

            var lblHint = new Label
            {
                Text      = "正數：順時針\n負數：逆時針",
                ForeColor = Color.Gray,
                Location  = new Point(12, 120),
                AutoSize  = true
            };

            var btnReset = new Button
            {
                Text     = "重置為 0°",
                Location = new Point(12, 165),
                Size     = new Size(90, 28)
            };
            btnReset.Click += (s, e) => SetAngle(0);

            panel.Controls.AddRange(new Control[]
            {
                lblTitle, _tbAngle, _nud, lblDeg, lblHint, btnReset
            });
        }

        private void TrackBar_Scroll(object? sender, EventArgs e)
        {
            if (_syncing) return;
            _syncing = true;
            _nud.Value = _tbAngle.Value;
            _syncing = false;
            UpdatePreview();
        }

        private void NumericUpDown_Changed(object? sender, EventArgs e)
        {
            if (_syncing) return;
            _syncing = true;
            int clamped = (int)Math.Clamp((double)_nud.Value, -180, 180);
            _tbAngle.Value = clamped;
            _syncing = false;
            UpdatePreview();
        }

        private void SetAngle(int angle)
        {
            _syncing = true;
            _tbAngle.Value = angle;
            _nud.Value     = angle;
            _syncing = false;
            UpdatePreview();
        }

        protected override ImageProcessor GetProcessor()
        {
            return new ZoomRotateProcessor((float)_nud.Value);
        }
    }
}
