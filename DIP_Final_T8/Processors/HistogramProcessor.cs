using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    class HistogramProcessor : ImageProcessor
    {
        private readonly bool _equalize;

        public HistogramProcessor(bool equalize = false)
        {
            _equalize = equalize;
        }

        public override Bitmap Process(Bitmap input)
        {
            return _equalize
                ? DllProcess(input, NativeMethods.EqualizeHistogram)
                : DrawHistogram(input);
        }

        // 繪製灰階直條圖，回傳 512×300 圖表 Bitmap（不呼叫 DLL）
        private static Bitmap DrawHistogram(Bitmap input)
        {
            int[] hist = ComputeGrayscaleHistogram(input);
            int maxVal = hist.Max();

            Bitmap chart = new Bitmap(512, 300);
            using var g = Graphics.FromImage(chart);
            g.Clear(Color.White);

            for (int i = 0; i < 256; i++)
            {
                int barH = maxVal > 0 ? (int)((double)hist[i] / maxVal * 280) : 0;
                g.FillRectangle(Brushes.DarkGray, i * 2, 290 - barH, 2, barH);
            }
            g.DrawRectangle(Pens.Black, 0, 0, 511, 299);
            using var font = new Font("Arial", 8);
            g.DrawString("0", font, Brushes.Black, 0, 290);
            g.DrawString("255", font, Brushes.Black, 492, 290);
            return chart;
        }

        // 供外部查詢直方圖（例如 OTSU 手動計算）
        public static int[] ComputeGrayscaleHistogram(Bitmap input)
        {
            int[] hist = new int[256];
            BitmapData data = input.LockBits(
                new Rectangle(0, 0, input.Width, input.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            byte[] pixels = new byte[data.Stride * input.Height];
            Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
            input.UnlockBits(data);

            for (int y = 0; y < input.Height; y++)
                for (int x = 0; x < input.Width; x++)
                {
                    int idx = y * data.Stride + x * 3;
                    byte gray = (byte)(0.299 * pixels[idx + 2] + 0.587 * pixels[idx + 1] + 0.114 * pixels[idx]);
                    hist[gray]++;
                }
            return hist;
        }
    }
}
