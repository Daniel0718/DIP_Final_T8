using System.Drawing;
using System.Drawing.Imaging;

namespace DIP_Final_T8.Core
{
    class ImageState
    {
        public Bitmap? Original { get; private set; }
        public Bitmap? Current { get; private set; }
        public bool HasImage => Original != null;

        public void Load(Bitmap bmp)
        {
            Original?.Dispose();
            Current?.Dispose();
            Original = EnsureFormat24bpp(bmp);
            Current = EnsureFormat24bpp(bmp);
        }

        public void UpdateCurrent(Bitmap processed)
        {
            Current?.Dispose();
            Current = processed;
        }

        public void Reset()
        {
            if (Original != null)
                UpdateCurrent(new Bitmap(Original));
        }

        private static Bitmap EnsureFormat24bpp(Bitmap src)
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
