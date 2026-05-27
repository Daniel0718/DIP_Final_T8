namespace DIP_Final_T8
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1                      = new MenuStrip();
            fileToolStripMenuItem           = new ToolStripMenuItem();
            灰階ToolStripMenuItem           = new ToolStripMenuItem();
            位元切面ToolStripMenuItem       = new ToolStripMenuItem();
            亮度對比度ToolStripMenuItem     = new ToolStripMenuItem();
            直條圖直條圖ToolStripMenuItem   = new ToolStripMenuItem();
            濾波器ToolStripMenuItem         = new ToolStripMenuItem();
            縮放旋轉ToolStripMenuItem       = new ToolStripMenuItem();
            oTSU分割ToolStripMenuItem       = new ToolStripMenuItem();
            邊緣偵測ToolStripMenuItem       = new ToolStripMenuItem();
            tableLayoutPanel1               = new TableLayoutPanel();
            labelOriginal                   = new Label();
            labelProcessed                  = new Label();
            pictureBoxOriginal              = new PictureBox();
            pictureBoxProcessed             = new PictureBox();
            statusStrip1                    = new StatusStrip();
            toolStripStatusLabel1           = new ToolStripStatusLabel();

            menuStrip1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProcessed).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                fileToolStripMenuItem,
                灰階ToolStripMenuItem,
                位元切面ToolStripMenuItem,
                亮度對比度ToolStripMenuItem,
                直條圖直條圖ToolStripMenuItem,
                濾波器ToolStripMenuItem,
                縮放旋轉ToolStripMenuItem,
                oTSU分割ToolStripMenuItem,
                邊緣偵測ToolStripMenuItem
            });
            menuStrip1.Dock     = DockStyle.Top;
            menuStrip1.Name     = "menuStrip1";
            menuStrip1.Text     = "menuStrip1";

            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Text = "檔案";

            灰階ToolStripMenuItem.Name = "灰階ToolStripMenuItem";
            灰階ToolStripMenuItem.Text = "灰階";

            位元切面ToolStripMenuItem.Name = "位元切面ToolStripMenuItem";
            位元切面ToolStripMenuItem.Text = "位元切面";

            亮度對比度ToolStripMenuItem.Name = "亮度對比度ToolStripMenuItem";
            亮度對比度ToolStripMenuItem.Text = "亮度／對比度";

            直條圖直條圖ToolStripMenuItem.Name = "直條圖直條圖ToolStripMenuItem";
            直條圖直條圖ToolStripMenuItem.Text = "直條圖 / 直條圖等化";

            濾波器ToolStripMenuItem.Name = "濾波器ToolStripMenuItem";
            濾波器ToolStripMenuItem.Text = "濾波器";

            縮放旋轉ToolStripMenuItem.Name = "縮放旋轉ToolStripMenuItem";
            縮放旋轉ToolStripMenuItem.Text = "縮放 / 旋轉";

            oTSU分割ToolStripMenuItem.Name = "oTSU分割ToolStripMenuItem";
            oTSU分割ToolStripMenuItem.Text = "OTSU分割";

            邊緣偵測ToolStripMenuItem.Name = "邊緣偵測ToolStripMenuItem";
            邊緣偵測ToolStripMenuItem.Text = "邊緣偵測";

            // tableLayoutPanel1 — 填滿 Menu 和 Status 之間的空間
            tableLayoutPanel1.Dock        = DockStyle.Fill;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.RowCount    = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(labelOriginal,   0, 0);
            tableLayoutPanel1.Controls.Add(labelProcessed,  1, 0);
            tableLayoutPanel1.Controls.Add(pictureBoxOriginal,  0, 1);
            tableLayoutPanel1.Controls.Add(pictureBoxProcessed, 1, 1);
            tableLayoutPanel1.Name = "tableLayoutPanel1";

            // labelOriginal
            labelOriginal.Dock      = DockStyle.Fill;
            labelOriginal.Text      = "原始影像";
            labelOriginal.TextAlign = ContentAlignment.MiddleCenter;
            labelOriginal.Font      = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);
            labelOriginal.Name      = "labelOriginal";

            // labelProcessed
            labelProcessed.Dock      = DockStyle.Fill;
            labelProcessed.Text      = "處理結果";
            labelProcessed.TextAlign = ContentAlignment.MiddleCenter;
            labelProcessed.Font      = new Font("Microsoft JhengHei", 9F, FontStyle.Bold);
            labelProcessed.Name      = "labelProcessed";

            // pictureBoxOriginal
            pictureBoxOriginal.Dock        = DockStyle.Fill;
            pictureBoxOriginal.SizeMode    = PictureBoxSizeMode.Zoom;
            pictureBoxOriginal.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxOriginal.BackColor   = Color.FromArgb(30, 30, 30);
            pictureBoxOriginal.Name        = "pictureBoxOriginal";

            // pictureBoxProcessed
            pictureBoxProcessed.Dock        = DockStyle.Fill;
            pictureBoxProcessed.SizeMode    = PictureBoxSizeMode.Zoom;
            pictureBoxProcessed.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxProcessed.BackColor   = Color.FromArgb(30, 30, 30);
            pictureBoxProcessed.Name        = "pictureBoxProcessed";

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Dock = DockStyle.Bottom;
            statusStrip1.Name = "statusStrip1";

            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Text = "請從「檔案」選單開啟圖片";

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(1024, 620);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize   = new Size(800, 500);
            Name          = "Form1";
            Text          = "數位影像處理系統";

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProcessed).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem 灰階ToolStripMenuItem;
        private ToolStripMenuItem 位元切面ToolStripMenuItem;
        private ToolStripMenuItem 亮度對比度ToolStripMenuItem;
        private ToolStripMenuItem 直條圖直條圖ToolStripMenuItem;
        private ToolStripMenuItem 濾波器ToolStripMenuItem;
        private ToolStripMenuItem 縮放旋轉ToolStripMenuItem;
        private ToolStripMenuItem oTSU分割ToolStripMenuItem;
        private ToolStripMenuItem 邊緣偵測ToolStripMenuItem;
        private TableLayoutPanel tableLayoutPanel1;
        private Label labelOriginal;
        private Label labelProcessed;
        private PictureBox pictureBoxOriginal;
        private PictureBox pictureBoxProcessed;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
    }
}
