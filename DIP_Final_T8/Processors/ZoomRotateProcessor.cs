using System.Drawing;
using System.Drawing.Drawing2D;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    enum ZoomRotateMode { ZoomIn, ZoomOut, Rotate90, Rotate180, Rotate270, Custom, ZoomCustom }

    class ZoomRotateProcessor : ImageProcessor
    {
        private readonly ZoomRotateMode _mode;
        private readonly float _customAngle;
        private readonly double _zoomFactor = 1.0;
        private readonly InterpolationMode _interpolation;

        public ZoomRotateProcessor(ZoomRotateMode mode,
            InterpolationMode interp = InterpolationMode.Bilinear)
        {
            _mode          = mode;
            _interpolation = interp;
        }

        public ZoomRotateProcessor(float customAngle)
        {
            _mode          = ZoomRotateMode.Custom;
            _customAngle   = customAngle;
            _interpolation = InterpolationMode.Bilinear;
        }

        public ZoomRotateProcessor(double zoomFactor,
            InterpolationMode interp = InterpolationMode.Bilinear)
        {
            _mode          = ZoomRotateMode.ZoomCustom;
            _zoomFactor    = zoomFactor;
            _interpolation = interp;
        }

        public override Bitmap Process(Bitmap input)
        {
            return _mode switch
            {
                ZoomRotateMode.ZoomIn     => Zoom(input, 2.0),
                ZoomRotateMode.ZoomOut    => Zoom(input, 0.5),
                ZoomRotateMode.Rotate90   => Rotate(input, 90),
                ZoomRotateMode.Rotate180  => Rotate(input, 180),
                ZoomRotateMode.Rotate270  => Rotate(input, 270),
                ZoomRotateMode.Custom     => Rotate(input, _customAngle),
                ZoomRotateMode.ZoomCustom => Zoom(input, _zoomFactor),
                _                         => new Bitmap(input)
            };
        }

        private Bitmap Zoom(Bitmap input, double factor)
        {
            int w = Math.Max(1, (int)(input.Width  * factor));
            int h = Math.Max(1, (int)(input.Height * factor));
            Bitmap output = new Bitmap(w, h);
            using var g = Graphics.FromImage(output);
            g.InterpolationMode = _interpolation;
            g.PixelOffsetMode   = PixelOffsetMode.HighQuality;
            g.DrawImage(input, 0, 0, w, h);
            return output;
        }

        internal static Bitmap Rotate(Bitmap input, float angle)
        {
            double rad = angle * Math.PI / 180.0;
            double cos = Math.Abs(Math.Cos(rad));
            double sin = Math.Abs(Math.Sin(rad));
            int newW = (int)(input.Width * cos + input.Height * sin);
            int newH = (int)(input.Width * sin + input.Height * cos);

            Bitmap output = new Bitmap(newW, newH);
            using var g = Graphics.FromImage(output);
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.TranslateTransform(newW / 2f, newH / 2f);
            g.RotateTransform(angle);
            g.DrawImage(input, -input.Width / 2f, -input.Height / 2f);
            return output;
        }
    }
}
