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
                Size     = new Size(225, 185),
                Visible  = false
            };

            // 低閾值 row
            var lblLowTitle = new Label { Text = "低閾值 (Low)：", Location = new Point(10, 8), AutoSize = true };
            _lblLow         = new Label { Text = "30",             Location = new Point(125, 8), AutoSize = true, ForeColor = Color.DodgerBlue };

            _tbLow = new TrackBar
            {
                Minimum = 1, Maximum = 200, Value = 30,
                TickFrequency = 20,
                Location = new Point(8, 26), Size = new Size(205, 40)
            };
            _tbLow.Scroll += (s, e) =>
            {
                _lblLow.Text = _tbLow.Value.ToString();
                if (_tbLow.Value >= _tbHigh.Value)
                    _tbHigh.Value = Math.Min(255, _tbLow.Value + 1);
                _lblHigh.Text = _tbHigh.Value.ToString();
                UpdatePreview();
            };

            // 高閾值 row
            var lblHighTitle = new Label { Text = "高閾值 (High)：", Location = new Point(10, 76), AutoSize = true };
            _lblHigh         = new Label { Text = "100",             Location = new Point(125, 76), AutoSize = true, ForeColor = Color.DodgerBlue };

            _tbHigh = new TrackBar
            {
                Minimum = 2, Maximum = 255, Value = 100,
                TickFrequency = 25,
                Location = new Point(8, 94), Size = new Size(205, 40)
            };
            _tbHigh.Scroll += (s, e) =>
            {
                _lblHigh.Text = _tbHigh.Value.ToString();
                if (_tbHigh.Value <= _tbLow.Value)
                    _tbLow.Value = Math.Max(1, _tbHigh.Value - 1);
                _lblLow.Text = _tbLow.Value.ToString();
                UpdatePreview();
            };

            var lblRatio = new Label
            {
                Text      = "建議比例：High = 2~3 × Low",
                ForeColor = Color.Gray,
                Font      = new Font("Microsoft JhengHei", 8),
                Location  = new Point(10, 144),
                AutoSize  = true
            };

            _pnlCanny.Controls.AddRange(new Control[]
            {
                lblLowTitle, _lblLow, _tbLow,
                lblHighTitle, _lblHigh, _tbHigh,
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
