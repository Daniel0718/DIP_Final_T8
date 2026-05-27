using System.Drawing.Drawing2D;
using DIP_Final_T8.Core;
using DIP_Final_T8.Dialogs;
using DIP_Final_T8.Processors;

namespace DIP_Final_T8
{
    public partial class Form1 : Form
    {
        private readonly ImageState _state = new();

        public Form1()
        {
            InitializeComponent();
            InitializeSubMenus();
        }

        // ---------------------------------------------------------------
        // 子選單動態建立
        // ---------------------------------------------------------------
        private void InitializeSubMenus()
        {
            // 檔案
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("開啟圖片(&O)", null, OpenImage_Click)    { ShortcutKeys = Keys.Control | Keys.O },
                new ToolStripMenuItem("儲存結果(&S)", null, SaveImage_Click)    { ShortcutKeys = Keys.Control | Keys.S },
                new ToolStripMenuItem("還原原始影像(&R)", null, ResetImage_Click),
                new ToolStripSeparator(),
                new ToolStripMenuItem("離開(&X)", null, (s, e) => Application.Exit())
            });

            // 灰階
            灰階ToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem("灰階轉換", null,
                    (s, e) => { if (!EnsureImageLoaded()) return; Apply(new GrayscaleBitPlaneProcessor()); }));

            // 位元切面
            位元切面ToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem("位元切面設定...", null,
                    (s, e) => ShowAndApply(src => new BitPlaneDialog(src))));

            // 亮度／對比度
            亮度對比度ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("調整亮度 / 對比度...", null,
                    (s, e) => ShowAndApply(src => new BrightnessContrastDialog(src))),
                new ToolStripMenuItem("負片效果", null,
                    (s, e) => { if (!EnsureImageLoaded()) return; Apply(new NegativeProcessor()); })
            });

            // 直條圖 / 等化
            直條圖直條圖ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("顯示直條圖...", null, ShowHistogram_Click),
                new ToolStripMenuItem("直條圖等化", null,
                    (s, e) => { if (!EnsureImageLoaded()) return; Apply(new HistogramProcessor(equalize: true)); })
            });

            // 濾波器
            濾波器ToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem("濾波器設定...", null,
                    (s, e) => ShowAndApply(src => new FilterDialog(src))));

            // 縮放 / 旋轉
            縮放旋轉ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("放大 2×",    null, (s, e) => ZoomAndShow(2.0, "放大 2×")),
                new ToolStripMenuItem("縮小 0.5×",  null, (s, e) => ZoomAndShow(0.5, "縮小 0.5×")),
                new ToolStripMenuItem("自訂縮放...", null, (s, e) => CustomZoomAndShow()),
                new ToolStripSeparator(),
                new ToolStripMenuItem("旋轉 90°", null,
                    (s, e) => { if (!EnsureImageLoaded()) return; ShowProcessResult(new ZoomRotateProcessor(ZoomRotateMode.Rotate90),  "旋轉 90°");  }),
                new ToolStripMenuItem("旋轉 180°", null,
                    (s, e) => { if (!EnsureImageLoaded()) return; ShowProcessResult(new ZoomRotateProcessor(ZoomRotateMode.Rotate180), "旋轉 180°"); }),
                new ToolStripMenuItem("旋轉 270°", null,
                    (s, e) => { if (!EnsureImageLoaded()) return; ShowProcessResult(new ZoomRotateProcessor(ZoomRotateMode.Rotate270), "旋轉 270°"); }),
                new ToolStripSeparator(),
                new ToolStripMenuItem("自訂旋轉...", null,
                    (s, e) => CustomRotateAndShow())
            });

            // OTSU 分割
            oTSU分割ToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem("OTSU 分割...", null,
                    (s, e) => ShowAndApply(src => new OtsuDialog(src))));

            // 邊緣偵測
            邊緣偵測ToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem("邊緣偵測...", null,
                    (s, e) => ShowAndApply(src => new EdgeDetectionDialog(src))));
        }

        // ---------------------------------------------------------------
        // 核心處理入口：所有濾波操作都經由這裡
        // ---------------------------------------------------------------
        private void Apply(ImageProcessor processor)
        {
            if (!EnsureImageLoaded()) return;

            try
            {
                Bitmap result = processor.Process(_state.Current!);
                _state.UpdateCurrent(result);
                pictureBoxProcessed.Image = _state.Current;
                toolStripStatusLabel1.Text =
                    $"完成  |  大小：{result.Width} × {result.Height} px";
            }
            catch (EntryPointNotFoundException ex)
            {
                MessageBox.Show(
                    $"DLL 函式不存在：{ex.Message}\n\n請先在 Visual Studio 重新 Build C++ 的 NativeLib 專案（x64）。",
                    "DLL 未更新", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"處理失敗：{ex.GetType().Name}\n{ex.Message}",
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // 統一的 dialog 顯示 + 套用流程
        // ---------------------------------------------------------------
        private void ShowAndApply(Func<Bitmap, PreviewDialog> createDlg)
        {
            if (!EnsureImageLoaded()) return;
            using var dlg = createDlg(_state.Current!);
            if (dlg.ShowDialog() != DialogResult.OK) return;
            Apply(dlg.CreateProcessor());
        }

        // ---------------------------------------------------------------
        // 檔案操作
        // ---------------------------------------------------------------
        private void OpenImage_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "圖片檔案|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff|所有檔案|*.*",
                Title  = "開啟圖片"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            using var bmp = new Bitmap(dlg.FileName);
            _state.Load(bmp);
            pictureBoxOriginal.Image  = _state.Original;
            pictureBoxProcessed.Image = null;
            toolStripStatusLabel1.Text =
                $"已開啟：{Path.GetFileName(dlg.FileName)}  |  {bmp.Width} × {bmp.Height} px";
        }

        private void SaveImage_Click(object? sender, EventArgs e)
        {
            if (!EnsureImageLoaded()) return;

            using var dlg = new SaveFileDialog
            {
                Filter = "PNG 圖片|*.png|JPEG 圖片|*.jpg|BMP 圖片|*.bmp",
                Title  = "儲存結果影像"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            _state.Current!.Save(dlg.FileName);
            toolStripStatusLabel1.Text = $"已儲存：{Path.GetFileName(dlg.FileName)}";
        }

        private void ResetImage_Click(object? sender, EventArgs e)
        {
            if (!EnsureImageLoaded()) return;
            _state.Reset();
            pictureBoxProcessed.Image = _state.Current;
            toolStripStatusLabel1.Text = "已還原為原始影像";
        }

        // ---------------------------------------------------------------
        // 顯示直條圖：只顯示圖表，不更新 _state.Current
        // ---------------------------------------------------------------
        private void ShowHistogram_Click(object? sender, EventArgs e)
        {
            if (!EnsureImageLoaded()) return;
            using var dlg = new HistogramDialog(_state.Current!);
            dlg.ShowDialog();
            if (dlg.ApplyEqualization)
                Apply(new HistogramProcessor(equalize: true));
        }

        // ---------------------------------------------------------------
        // 縮放流程：選擇插值方式 → 處理 → 結果彈窗
        // ---------------------------------------------------------------
        private void ZoomAndShow(double factor, string title)
        {
            if (!EnsureImageLoaded()) return;
            using var paramDlg = new ZoomDialog(fixedFactor: factor);
            if (paramDlg.ShowDialog() != DialogResult.OK) return;
            ShowProcessResult(
                new ZoomRotateProcessor(factor, paramDlg.SelectedInterpolation),
                title);
        }

        private void CustomZoomAndShow()
        {
            if (!EnsureImageLoaded()) return;
            using var paramDlg = new ZoomDialog();
            if (paramDlg.ShowDialog() != DialogResult.OK) return;
            ShowProcessResult(
                new ZoomRotateProcessor(paramDlg.ZoomFactor, paramDlg.SelectedInterpolation),
                $"縮放 {(int)(paramDlg.ZoomFactor * 100)}%");
        }

        private void CustomRotateAndShow()
        {
            if (!EnsureImageLoaded()) return;
            using var paramDlg = new RotateDialog(_state.Current!);
            if (paramDlg.ShowDialog() != DialogResult.OK) return;
            ShowProcessResult(paramDlg.CreateProcessor(), "自訂旋轉");
        }

        private void ShowProcessResult(ImageProcessor processor, string title)
        {
            try
            {
                Bitmap result = processor.Process(_state.Current!);
                using var resultDlg = new ImageResultDialog(result, title);
                if (resultDlg.ShowDialog() == DialogResult.OK)
                {
                    _state.UpdateCurrent(result);
                    pictureBoxProcessed.Image  = _state.Current;
                    toolStripStatusLabel1.Text =
                        $"完成  |  大小：{result.Width} × {result.Height} px";
                }
                else
                    result.Dispose();
            }
            catch (EntryPointNotFoundException ex)
            {
                MessageBox.Show(
                    $"DLL 函式不存在：{ex.Message}\n\n請先在 Visual Studio 重新 Build C++ 的 NativeLib 專案（x64）。",
                    "DLL 未更新", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"處理失敗：{ex.GetType().Name}\n{ex.Message}",
                    "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // 輔助
        // ---------------------------------------------------------------
        private bool EnsureImageLoaded()
        {
            if (_state.HasImage) return true;
            MessageBox.Show("請先從「檔案」選單開啟圖片。", "尚未載入影像",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
    }
}
