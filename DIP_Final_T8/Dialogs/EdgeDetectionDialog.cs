using System.Drawing;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class EdgeDetectionDialog : PreviewDialog
    {
        private RadioButton _rbSobel     = new();
        private RadioButton _rbPrewitt   = new();
        private RadioButton _rbLaplacian = new();
        private RadioButton _rbCanny     = new();
        private Panel       _pnlCanny    = new();
        private TrackBar    _tbLow       = new();
        private TrackBar    _tbHigh      = new();
        private Label       _lblLow      = new();
        private Label       _lblHigh     = new();

        public EdgeDetectionDialog(Bitmap source) : base(source, "邊緣偵測") { }

        protected override void BuildControls(Panel panel)
        {
            var lblMethod = new Label
            {
                Text     = "偵測方法：",
                Location = new Point(10, 15),
                AutoSize = true
            };

            _rbSobel     = new RadioButton { Text = "Sobel",     Location = new Point(10, 38),  AutoSize = true, Checked = true };
            _rbPrewitt   = new RadioButton { Text = "Prewitt",   Location = new Point(10, 63),  AutoSize = true };
            _rbLaplacian = new RadioButton { Text = "Laplacian", Location = new Point(10, 88),  AutoSize = true };
            _rbCanny     = new RadioButton { Text = "Canny",     Location = new Point(10, 113), AutoSize = true };

            _rbSobel.CheckedChanged     += (s, e) => { if (_rbSobel.Checked)     { _pnlCanny.Visible = false; UpdatePreview(); } };
            _rbPrewitt.CheckedChanged   += (s, e) => { if (_rbPrewitt.Checked)   { _pnlCanny.Visible = false; UpdatePreview(); } };
            _rbLaplacian.CheckedChanged += (s, e) => { if (_rbLaplacian.Checked) { _pnlCanny.Visible = false; UpdatePreview(); } };
            _rbCanny.CheckedChanged     += (s, e) => { if (_rbCanny.Checked)     { _pnlCanny.Visible = true;  UpdatePreview(); } };

            // ── Canny threshold section ──────────────────────────────────
            _pnlCanny = new Panel
            {
                Location = new Point(0, 135),
                Size     = new Size(225, 200),
                Visible  = false
            };

            var lblLowTitle  = new Label { Text = "低閾值 (Low)：",  Location = new Point(10, 5),  AutoSize = true };
            var lblHighTitle = new Label { Text = "高閾值 (High)：", Location = new Point(10, 70), AutoSize = true };

            _tbLow = new TrackBar
            {
                Minimum = 1, Maximum = 200, Value = 30,
                TickFrequency = 20,
                Location = new Point(10, 23), Size = new Size(200, 40)
            };
            _tbLow.Scroll += (s, e) =>
            {
                _lblLow.Text = _tbLow.Value.ToString();
                // Ensure low < high
                if (_tbLow.Value >= _tbHigh.Value)
                    _tbHigh.Value = Math.Min(200, _tbLow.Value + 1);
                _lblHigh.Text = _tbHigh.Value.ToString();
                UpdatePreview();
            };

            _lblLow = new Label { Text = "30", Location = new Point(10, 65), AutoSize = true };

            _tbHigh = new TrackBar
            {
                Minimum = 2, Maximum = 255, Value = 100,
                TickFrequency = 25,
                Location = new Point(10, 88), Size = new Size(200, 40)
            };
            _tbHigh.Scroll += (s, e) =>
            {
                _lblHigh.Text = _tbHigh.Value.ToString();
                // Ensure high > low
                if (_tbHigh.Value <= _tbLow.Value)
                    _tbLow.Value = Math.Max(1, _tbHigh.Value - 1);
                _lblLow.Text = _tbLow.Value.ToString();
                UpdatePreview();
            };

            _lblHigh = new Label { Text = "100", Location = new Point(10, 130), AutoSize = true };

            var lblRatio = new Label
            {
                Text      = "建議比例：High = 2~3 × Low",
                ForeColor = Color.Gray,
                Font      = new Font("Microsoft JhengHei", 8),
                Location  = new Point(10, 152),
                AutoSize  = true
            };

            _pnlCanny.Controls.AddRange(new Control[]
            {
                lblLowTitle, _tbLow, _lblLow,
                lblHighTitle, _tbHigh, _lblHigh,
                lblRatio
            });

            panel.Controls.AddRange(new Control[]
            {
                lblMethod, _rbSobel, _rbPrewitt, _rbLaplacian, _rbCanny,
                _pnlCanny
            });
        }

        protected override ImageProcessor GetProcessor()
        {
            if (_rbPrewitt.Checked)
                return new EdgeDetectionProcessor(EdgeDetectionType.Prewitt);
            if (_rbLaplacian.Checked)
                return new EdgeDetectionProcessor(EdgeDetectionType.Laplacian);
            if (_rbCanny.Checked)
                return new EdgeDetectionProcessor(EdgeDetectionType.Canny,
                    _tbLow.Value, _tbHigh.Value);
            return new EdgeDetectionProcessor(EdgeDetectionType.Sobel);
        }
    }
}
