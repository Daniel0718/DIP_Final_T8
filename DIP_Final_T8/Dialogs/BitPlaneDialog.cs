using System.Drawing;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    class BitPlaneDialog : PreviewDialog
    {
        private ListBox _listBox = new();

        public BitPlaneDialog(Bitmap source) : base(source, "灰階 / 位元切面") { }

        protected override void BuildControls(Panel panel)
        {
            var lblEffect = new Label
            {
                Text     = "選擇效果：",
                Location = new Point(10, 15),
                AutoSize = true
            };

            _listBox = new ListBox
            {
                Location = new Point(10, 38),
                Size     = new Size(195, 200)
            };
            _listBox.Items.AddRange(new object[]
            {
                "灰階轉換",
                "位元切面 7 (MSB)",
                "位元切面 6",
                "位元切面 5",
                "位元切面 4",
                "位元切面 3",
                "位元切面 2",
                "位元切面 1",
                "位元切面 0 (LSB)"
            });
            _listBox.SelectedIndex = 0;
            _listBox.SelectedIndexChanged += (s, e) => UpdatePreview();

            panel.Controls.AddRange(new Control[] { lblEffect, _listBox });
        }

        protected override ImageProcessor GetProcessor()
        {
            int index = _listBox.SelectedIndex < 0 ? 0 : _listBox.SelectedIndex;
            if (index == 0)
                return new GrayscaleBitPlaneProcessor();
            // index 1 → bit 7 (MSB), index 8 → bit 0 (LSB)
            return new GrayscaleBitPlaneProcessor(8 - index);
        }
    }
}
