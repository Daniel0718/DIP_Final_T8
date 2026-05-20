using System.Drawing;
using System.Drawing.Imaging;

namespace DIP_Final_T8.Core
{
    abstract class ImageProcessor
    {
        public abstract Bitmap Process(Bitmap input);

        /// <summary>
        /// 複製一份 24bpp 格式的 Bitmap，鎖定像素後呼叫 DLL 函式（原地修改），解鎖後回傳。
        /// </summary>
        protected static Bitmap DllProcess(Bitmap input, Action<IntPtr, int, int, int> dllCall)
        {
            Bitmap result = EnsureFormat24bpp(input);
            BitmapData data = result.LockBits(
                new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.ReadWrite,
                PixelFormat.Format24bppRgb);
            try
            {
                dllCall(data.Scan0, result.Width, result.Height, data.Stride);
            }
            finally
            {
                result.UnlockBits(data);
            }
            return result;
        }

        protected static Bitmap EnsureFormat24bpp(Bitmap src)
        {
            if (src.PixelFormat == PixelFormat.Format24bppRgb)
                return new Bitmap(src);
            var bmp = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);
            using var g = Graphics.FromImage(bmp);
            g.DrawImage(src, 0, 0);
            return bmp;
        }
    }
}
