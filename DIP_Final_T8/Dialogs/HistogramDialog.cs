using System.Drawing;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class HistogramDialog : Form
    {
        private readonly PictureBox _pbImage = new();
        private readonly PictureBox _pbHist  = new();
        public bool ApplyEqualization { get; private set; } = false;

        public HistogramDialog(Bitmap source)
        {
            Text            = "直條圖";
            ClientSize      = new Size(760, 460);
            MinimumSize     = new Size(760, 460);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox     = true;
            MinimizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;

            var lblImg = new Label
            {
                Text     = "原始影像",
                Font     = new Font("Microsoft JhengHei", 9, FontStyle.Bold),
                Location = new Point(10, 8),
                AutoSize = true,
                Anchor   = AnchorStyles.Top | AnchorStyles.Left
            };
            var lblHist = new Label
            {
                Text     = "灰階直條圖",
                Font     = new Font("Microsoft JhengHei", 9, FontStyle.Bold),
                Location = new Point(345, 8),
                AutoSize = true,
                Anchor   = AnchorStyles.Top | AnchorStyles.Left
            };

            _pbImage.Location    = new Point(10, 30);
            _pbImage.Size        = new Size(320, 380);
            _pbImage.SizeMode    = PictureBoxSizeMode.Zoom;
            _pbImage.BorderStyle = BorderStyle.FixedSingle;
            _pbImage.BackColor   = Color.FromArgb(40, 40, 40);
            _pbImage.Anchor      = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            _pbImage.Image       = source;

            _pbHist.Location    = new Point(340, 30);
            _pbHist.Size        = new Size(410, 380);
            _pbHist.SizeMode    = PictureBoxSizeMode.Zoom;
            _pbHist.BorderStyle = BorderStyle.FixedSingle;
            _pbHist.BackColor   = Color.White;
            _pbHist.Anchor      = AnchorStyles.Top | AnchorStyles.Bottom |
                                   AnchorStyles.Left | AnchorStyles.Right;
            _pbHist.Image       = new HistogramProcessor(equalize: false).Process(source);

            var btnApply = new Button
            {
                Text     = "套用等化",
                Location = new Point(10, 420),
                Size     = new Size(100, 28),
                Anchor   = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnApply.Click += (s, e) =>
            {
                ApplyEqualization = true;
                DialogResult      = DialogResult.OK;
                Close();
            };

            var btnClose = new Button
            {
                Text         = "關閉",
                DialogResult = DialogResult.Cancel,
                Location     = new Point(120, 420),
                Size         = new Size(80, 28),
                Anchor       = AnchorStyles.Bottom | AnchorStyles.Left
            };

            Controls.AddRange(new Control[]
            {
                lblImg, lblHist, _pbImage, _pbHist, btnApply, btnClose
            });
            CancelButton = btnClose;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            (_pbHist.Image as Bitmap)?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
