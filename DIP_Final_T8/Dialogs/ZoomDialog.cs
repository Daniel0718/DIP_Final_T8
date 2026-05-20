using System.Drawing;
using System.Drawing.Drawing2D;

namespace DIP_Final_T8.Dialogs
{
    // Compact parameter-selection dialog: zoom % (optional) + interpolation method.
    // Does NOT show a preview — results appear in ImageResultDialog after OK.
    class ZoomDialog : Form
    {
        private TrackBar      _tbZoom  = new();
        private NumericUpDown _nudZoom = new();
        private RadioButton   _rbBilinear = new();
        private RadioButton   _rbNearest  = new();
        private bool          _syncing    = false;
        private readonly bool _hasCustomZoom;
        private readonly double _fixedFactor;

        public double ZoomFactor =>
            _hasCustomZoom ? (double)_nudZoom.Value / 100.0 : _fixedFactor;

        public InterpolationMode SelectedInterpolation =>
            _rbNearest.Checked
                ? InterpolationMode.NearestNeighbor
                : InterpolationMode.Bilinear;

        // fixedFactor = 0 → show zoom % input (custom zoom)
        // fixedFactor > 0 → fixed ratio, only ask for interpolation
        public ZoomDialog(double fixedFactor = 0)
        {
            _fixedFactor   = fixedFactor;
            _hasCustomZoom = fixedFactor <= 0;

            Text            = _hasCustomZoom ? "縮放設定" : (_fixedFactor >= 1.0 ? "放大" : "縮小");
            ClientSize      = new Size(290, _hasCustomZoom ? 250 : 192);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;

            int y = 15;

            if (_hasCustomZoom)
            {
                var lblZoom = new Label { Text = "縮放倍率：", Location = new Point(15, y), AutoSize = true };

                _tbZoom = new TrackBar
                {
                    Minimum = 25, Maximum = 400, Value = 100,
                    TickFrequency = 25,
                    Location = new Point(15, y + 22),
                    Size     = new Size(255, 40)
                };
                _tbZoom.Scroll += (s, e) =>
                {
                    if (_syncing) return;
                    _syncing = true;
                    _nudZoom.Value = _tbZoom.Value;
                    _syncing = false;
                };

                _nudZoom = new NumericUpDown
                {
                    Minimum  = 25,
                    Maximum  = 400,
                    Value    = 100,
                    Location = new Point(15, y + 67),
                    Size     = new Size(65, 25)
                };
                _nudZoom.ValueChanged += (s, e) =>
                {
                    if (_syncing) return;
                    _syncing = true;
                    _tbZoom.Value = (int)_nudZoom.Value;
                    _syncing = false;
                };

                var lblPct = new Label
                {
                    Text     = "%  （100 = 原始大小）",
                    Location = new Point(85, y + 70),
                    AutoSize = true
                };

                Controls.AddRange(new Control[] { lblZoom, _tbZoom, _nudZoom, lblPct });
                y += 102;
            }
            else
            {
                string desc = _fixedFactor >= 2.0 ? $"放大 {_fixedFactor}×"
                                                   : $"縮小至 {_fixedFactor * 100:0}%";
                var lblFixed = new Label
                {
                    Text     = desc,
                    Font     = new Font("Microsoft JhengHei", 11, FontStyle.Bold),
                    Location = new Point(15, y),
                    AutoSize = true
                };
                Controls.Add(lblFixed);
                y += 38;
            }

            var lblInterp = new Label  { Text = "插值方式：",             Location = new Point(15, y),      AutoSize = true };
            _rbBilinear   = new RadioButton { Text = "雙線性插值（較平滑）",   Location = new Point(15, y + 22),  AutoSize = true, Checked = true };
            _rbNearest    = new RadioButton { Text = "最近鄰插值（保留像素感）", Location = new Point(15, y + 48),  AutoSize = true };

            y += 82;

            var btnOK = new Button
            {
                Text         = "確定",
                DialogResult = DialogResult.OK,
                Location     = new Point(100, y),
                Size         = new Size(80, 28)
            };
            var btnCancel = new Button
            {
                Text         = "取消",
                DialogResult = DialogResult.Cancel,
                Location     = new Point(190, y),
                Size         = new Size(80, 28)
            };

            Controls.AddRange(new Control[] { lblInterp, _rbBilinear, _rbNearest, btnOK, btnCancel });
            AcceptButton = btnOK;
            CancelButton = btnCancel;
        }
    }
}
