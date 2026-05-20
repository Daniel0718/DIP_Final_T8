using System.Drawing;
using System.Globalization;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class FilterDialog : PreviewDialog
    {
        private RadioButton _rbMean     = new();
        private RadioButton _rbGaussian = new();
        private RadioButton _rbMedian   = new();
        private RadioButton _rbSharpen  = new();
        private RadioButton _rbCustom   = new();
        private TrackBar    _tbKernel       = new();
        private Label       _lblKernel      = new();
        private Label       _lblKernelTitle = new();
        private Panel       _pnlCustom   = new();
        private TextBox[,]  _matrixBoxes = new TextBox[3, 3];
        private int         _customKSize = 3;

        protected override int FormHeight => 640;

        public FilterDialog(Bitmap source) : base(source, "濾波器") { }

        protected override void BuildControls(Panel panel)
        {
            var lblType = new Label { Text = "濾波類型：", Location = new Point(10, 15), AutoSize = true };

            _rbMean     = new RadioButton { Text = "均值濾波 (Mean)",     Location = new Point(10, 38),  AutoSize = true, Checked = true };
            _rbGaussian = new RadioButton { Text = "高斯濾波 (Gaussian)", Location = new Point(10, 63),  AutoSize = true };
            _rbMedian   = new RadioButton { Text = "中值濾波 (Median)",   Location = new Point(10, 88),  AutoSize = true };
            _rbSharpen  = new RadioButton { Text = "銳化 (Sharpen)",      Location = new Point(10, 113), AutoSize = true };
            _rbCustom   = new RadioButton { Text = "自訂卷積核",            Location = new Point(10, 138), AutoSize = true };

            _rbMean.CheckedChanged     += (s, e) => { UpdateKernelState(); if (_rbMean.Checked)     UpdatePreview(); };
            _rbGaussian.CheckedChanged += (s, e) => { UpdateKernelState(); if (_rbGaussian.Checked) UpdatePreview(); };
            _rbMedian.CheckedChanged   += (s, e) => { UpdateKernelState(); if (_rbMedian.Checked)   UpdatePreview(); };
            _rbSharpen.CheckedChanged  += (s, e) => { UpdateKernelState(); if (_rbSharpen.Checked)  UpdatePreview(); };
            _rbCustom.CheckedChanged   += (s, e) =>   UpdateKernelState();

            _lblKernelTitle = new Label { Text = "核心大小：", Location = new Point(10, 168), AutoSize = true };

            _tbKernel = new TrackBar
            {
                Minimum = 3, Maximum = 9, Value = 3,
                SmallChange = 2, LargeChange = 2, TickFrequency = 2,
                Location = new Point(10, 188), Size = new Size(200, 45)
            };
            _tbKernel.Scroll += (s, e) =>
            {
                int v = _tbKernel.Value;
                if (v % 2 == 0) v = v + 1 > 9 ? v - 1 : v + 1;
                _tbKernel.Value = v;
                _lblKernel.Text = $"{v}×{v}";
                UpdatePreview();
            };

            _lblKernel = new Label { Text = "3×3", Location = new Point(10, 236), AutoSize = true };

            // ── Custom kernel section ─────────────────────────────────────
            _pnlCustom = new Panel
            {
                Location = new Point(0, 260),
                Size     = new Size(225, 295),
                Visible  = false
            };

            var lblHdr   = new Label { Text = "卷積核大小：",  Location = new Point(10, 5),  AutoSize = true };
            var btn3x3   = new Button { Text = "3×3", Location = new Point(10, 25), Size = new Size(48, 24) };
            var btn5x5   = new Button { Text = "5×5", Location = new Point(63, 25), Size = new Size(48, 24) };

            // Grid panel for TextBox matrix
            var gridPanel = new Panel { Name = "grid", Location = new Point(5, 58), Size = new Size(215, 150) };

            var btnApply = new Button
            {
                Text = "套用預覽", Location = new Point(10, 218), Size = new Size(80, 28)
            };
            var btnReset = new Button
            {
                Text = "重置",    Location = new Point(95,  218), Size = new Size(50, 28)
            };
            var btnNorm = new Button
            {
                Text = "歸一化",  Location = new Point(150, 218), Size = new Size(65, 28)
            };

            btn3x3.Click   += (s, e) => { _customKSize = 3; RebuildMatrix(GetGridPanel()); };
            btn5x5.Click   += (s, e) => { _customKSize = 5; RebuildMatrix(GetGridPanel()); };
            btnApply.Click += (s, e) => ForcePreviewUpdate();
            btnReset.Click += (s, e) => ResetToIdentity();
            btnNorm.Click  += (s, e) => NormalizeKernel();

            _pnlCustom.Controls.AddRange(
                new Control[] { lblHdr, btn3x3, btn5x5, gridPanel, btnApply, btnReset, btnNorm });

            panel.Controls.AddRange(new Control[]
            {
                lblType,
                _rbMean, _rbGaussian, _rbMedian, _rbSharpen, _rbCustom,
                _lblKernelTitle, _tbKernel, _lblKernel,
                _pnlCustom
            });

            RebuildMatrix(gridPanel);
            UpdateKernelState();
        }

        private Panel GetGridPanel()
        {
            foreach (Control c in _pnlCustom.Controls)
                if (c is Panel p && p.Name == "grid") return p;
            return new Panel();
        }

        private void RebuildMatrix(Panel gridPanel)
        {
            gridPanel.Controls.Clear();
            _matrixBoxes = new TextBox[_customKSize, _customKSize];

            const int cellW = 38, cellH = 25, gap = 2;
            int totalW = _customKSize * (cellW + gap) - gap;
            int startX = Math.Max(0, (215 - totalW) / 2);
            int mid    = _customKSize / 2;

            for (int r = 0; r < _customKSize; r++)
                for (int c = 0; c < _customKSize; c++)
                {
                    var tb = new TextBox
                    {
                        Text      = (r == mid && c == mid) ? "1" : "0",
                        Location  = new Point(startX + c * (cellW + gap), r * (cellH + gap)),
                        Size      = new Size(cellW, cellH),
                        TextAlign = HorizontalAlignment.Center,
                        Font      = new Font("Consolas", 8)
                    };
                    _matrixBoxes[r, c] = tb;
                    gridPanel.Controls.Add(tb);
                }
        }

        private void ResetToIdentity()
        {
            int mid = _customKSize / 2;
            for (int r = 0; r < _customKSize; r++)
                for (int c = 0; c < _customKSize; c++)
                    _matrixBoxes[r, c].Text = (r == mid && c == mid) ? "1" : "0";
        }

        private void NormalizeKernel()
        {
            float sum = 0f;
            for (int r = 0; r < _customKSize; r++)
                for (int c = 0; c < _customKSize; c++)
                    if (TryParseCell(r, c, out float v)) sum += v;

            if (Math.Abs(sum) < 1e-6f) return;

            for (int r = 0; r < _customKSize; r++)
                for (int c = 0; c < _customKSize; c++)
                    if (TryParseCell(r, c, out float v))
                        _matrixBoxes[r, c].Text =
                            (v / sum).ToString("F4", CultureInfo.InvariantCulture);
        }

        private bool TryParseCell(int r, int c, out float value) =>
            float.TryParse(_matrixBoxes[r, c].Text,
                NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        private void UpdateKernelState()
        {
            bool useKernel = _rbMean.Checked || _rbMedian.Checked;
            _lblKernelTitle.Enabled = useKernel;
            _tbKernel.Enabled       = useKernel;
            _lblKernel.Enabled      = useKernel;
            _pnlCustom.Visible      = _rbCustom.Checked;
        }

        protected override ImageProcessor GetProcessor()
        {
            int ks = _tbKernel.Value;
            if (_rbMean.Checked)     return new FilterProcessor(FilterType.Mean,     ks);
            if (_rbGaussian.Checked) return new FilterProcessor(FilterType.Gaussian, ks);
            if (_rbMedian.Checked)   return new FilterProcessor(FilterType.Median,   ks);
            if (_rbSharpen.Checked)  return new FilterProcessor(FilterType.Sharpen,  ks);

            // Custom kernel — read matrix values with locale-safe parsing
            float[] kernel = new float[_customKSize * _customKSize];
            for (int r = 0; r < _customKSize; r++)
                for (int c = 0; c < _customKSize; c++)
                    TryParseCell(r, c, out kernel[r * _customKSize + c]);

            return new CustomFilterProcessor(kernel, _customKSize);
        }
    }
}
