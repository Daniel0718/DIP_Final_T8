using System.Drawing;
using DIP_Final_T8.Core;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8.Dialogs
{
    abstract class PreviewDialog : Form
    {
        protected readonly Bitmap _previewSource;
        private readonly PictureBox _previewBox = new();
        protected bool _ready = false;

        // Subclasses override to request a taller form (e.g. FilterDialog needs 640)
        protected virtual int FormHeight => 480;

        protected PreviewDialog(Bitmap source, string title)
        {
            double scale = Math.Min(1.0,
                Math.Min(430.0 / source.Width, 340.0 / source.Height));
            _previewSource = new Bitmap(source,
                Math.Max(1, (int)(source.Width  * scale)),
                Math.Max(1, (int)(source.Height * scale)));

            Text            = title;
            ClientSize      = new Size(730, FormHeight);
            MinimumSize     = new Size(730, FormHeight);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox     = true;
            MinimizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;

            var leftPanel = new Panel
            {
                Location   = new Point(0, 0),
                Size       = new Size(225, FormHeight - 55),
                Anchor     = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor  = Color.FromArgb(240, 240, 240),
                AutoScroll = true
            };

            BuildControls(leftPanel);

            var btnOK = new Button
            {
                Text         = "確定",
                DialogResult = DialogResult.OK,
                Location     = new Point(10, FormHeight - 45),
                Size         = new Size(95, 28),
                Anchor       = AnchorStyles.Bottom | AnchorStyles.Left
            };
            var btnCancel = new Button
            {
                Text         = "取消",
                DialogResult = DialogResult.Cancel,
                Location     = new Point(115, FormHeight - 45),
                Size         = new Size(95, 28),
                Anchor       = AnchorStyles.Bottom | AnchorStyles.Left
            };

            var lblPreview = new Label
            {
                Text     = "即時預覽",
                Font     = new Font("Microsoft JhengHei", 10, FontStyle.Bold),
                Location = new Point(230, 8),
                AutoSize = true,
                Anchor   = AnchorStyles.Top | AnchorStyles.Left
            };

            _previewBox.Location    = new Point(230, 30);
            _previewBox.Size        = new Size(488, FormHeight - 90);
            _previewBox.SizeMode    = PictureBoxSizeMode.Zoom;
            _previewBox.BorderStyle = BorderStyle.FixedSingle;
            _previewBox.BackColor   = Color.FromArgb(30, 30, 30);
            _previewBox.Anchor      = AnchorStyles.Top | AnchorStyles.Bottom |
                                      AnchorStyles.Left | AnchorStyles.Right;

            Controls.AddRange(new Control[]
            {
                leftPanel, btnOK, btnCancel, lblPreview, _previewBox
            });
            AcceptButton = btnOK;
            CancelButton = btnCancel;

            _ready = true;
            UpdatePreview();
        }

        protected abstract ImageProcessor GetProcessor();

        protected virtual void BuildControls(Panel panel) { }

        // Always performs the preview update regardless of any override.
        // Call this from a manual "Preview" button in subclasses.
        protected void ForcePreviewUpdate()
        {
            if (!_ready) return;
            try
            {
                Bitmap result = GetProcessor().Process(_previewSource);
                Bitmap? old   = _previewBox.Image as Bitmap;
                _previewBox.Image = result;
                old?.Dispose();
            }
            catch { }
        }

        // Override to suppress automatic live preview (e.g. ZoomDialog).
        protected virtual void UpdatePreview() => ForcePreviewUpdate();

        public ImageProcessor CreateProcessor() => GetProcessor();

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _previewSource.Dispose();
            (_previewBox.Image as Bitmap)?.Dispose();
            base.OnFormClosed(e);
        }
    }

    // Zero-parameter dialog: shows the effect immediately with no extra controls.
    class SimplePreviewDialog : PreviewDialog
    {
        private readonly ImageProcessor _processor;

        public SimplePreviewDialog(string title, Bitmap source, ImageProcessor processor)
            : base(source, title)
        {
            _processor = processor;
        }

        protected override ImageProcessor GetProcessor() => _processor;
    }
}
