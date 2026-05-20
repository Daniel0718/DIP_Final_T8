using System.Drawing;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    class BrightnessContrastProcessor : ImageProcessor
    {
        private readonly int _brightness;   // -255 ~ 255
        private readonly float _contrast;   // 0.0 ~ 3.0，1.0 = 不變

        public BrightnessContrastProcessor(int brightness, double contrast)
        {
            _brightness = brightness;
            _contrast   = (float)contrast;
        }

        public override Bitmap Process(Bitmap input)
        {
            int b = _brightness;
            float c = _contrast;
            return DllProcess(input, (ptr, w, h, s) =>
                NativeMethods.AdjustBrightnessContrast(ptr, w, h, s, b, c));
        }
    }
}
