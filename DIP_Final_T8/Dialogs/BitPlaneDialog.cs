using System.Drawing;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class BitPlaneDialog : PreviewDialog
    {
        private TrackBar _tbBit  = new();
        private Label    _lblBit = new();

        public BitPlaneDialog(Bitmap source) : base(source, "位元切面") { }

        protected override void BuildControls(Panel panel)
        {
            var lblTitle = new Label
            {
                Text     = "位元切面選擇",
                Font     = new Font("Microsoft JhengHei", 10, FontStyle.Bold),
                Location = new Point(10, 15),
                AutoSize = true
            };

            _tbBit = new TrackBar
            {
                Minimum       = 0,
                Maximum       = 7,
                Value         = 7,
                TickFrequency = 1,
                Location      = new Point(8, 40),
                Size          = new Size(205, 45)
            };
            _tbBit.Scroll += (s, e) => { RefreshBitLabel(); UpdatePreview(); };

            _lblBit = new Label
            {
                Text     = "位元 7（MSB）",
                Font     = new Font("Microsoft JhengHei", 9, FontStyle.Bold),
                Location = new Point(10, 88),
                AutoSize = true
            };

            var lblLow  = new Label { Text = "0\n(LSB)", Location = new Point(8,   112), AutoSize = true, ForeColor = Color.Gray };
            var lblHigh = new Label { Text = "7\n(MSB)", Location = new Point(183, 112), AutoSize = true, ForeColor = Color.Gray };

            panel.Controls.AddRange(new Control[] { lblTitle, _tbBit, _lblBit, lblLow, lblHigh });
        }

        private void RefreshBitLabel()
        {
            int bit = _tbBit.Value;
            string suffix = bit == 7 ? "（MSB）" : bit == 0 ? "（LSB）" : "";
            _lblBit.Text = $"位元 {bit}{suffix}";
        }

        protected override ImageProcessor GetProcessor() =>
            new GrayscaleBitPlaneProcessor(_tbBit.Value);
    }
}
