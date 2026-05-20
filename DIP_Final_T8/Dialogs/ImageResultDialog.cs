using System.Drawing;

namespace DIP_Final_T8.Dialogs
{
    // Shows a processed Bitmap in a resizable popup.
    // Caller owns the Bitmap; this dialog only displays it.
    class ImageResultDialog : Form
    {
        public bool Applied { get; private set; } = false;

        public ImageResultDialog(Bitmap result, string title)
        {
            int winW = Math.Clamp(result.Width  + 40, 600, 1400);
            int winH = Math.Clamp(result.Height + 80, 420, 900);

            Text            = title;
            ClientSize      = new Size(winW, winH);
            MinimumSize     = new Size(500, 380);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox     = true;
            MinimizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;

            var pb = new PictureBox
            {
                Location    = new Point(0, 0),
                Size        = new Size(winW, winH - 46),
                SizeMode    = PictureBoxSizeMode.Zoom,
                BackColor   = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None,
                Anchor      = AnchorStyles.Top | AnchorStyles.Bottom |
                              AnchorStyles.Left | AnchorStyles.Right,
                Image       = result
            };

            var lblInfo = new Label
            {
                Text     = $"{result.Width} × {result.Height} px",
                Location = new Point(10, winH - 37),
                AutoSize = true,
                Anchor   = AnchorStyles.Bottom | AnchorStyles.Left
            };

            var btnApply = new Button
            {
                Text     = "套用此結果",
                Location = new Point(winW - 205, winH - 42),
                Size     = new Size(100, 28),
                Anchor   = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnApply.Click += (s, e) =>
            {
                Applied      = true;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnDiscard = new Button
            {
                Text         = "捨棄",
                DialogResult = DialogResult.Cancel,
                Location     = new Point(winW - 95, winH - 42),
                Size         = new Size(80, 28),
                Anchor       = AnchorStyles.Bottom | AnchorStyles.Right
            };

            Controls.AddRange(new Control[] { pb, lblInfo, btnApply, btnDiscard });
            AcceptButton = btnApply;
            CancelButton = btnDiscard;
        }
    }
}
