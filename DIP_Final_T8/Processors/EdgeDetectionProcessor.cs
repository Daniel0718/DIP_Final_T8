using System.Drawing;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    enum EdgeDetectionType { Sobel, Prewitt, Laplacian, Canny }

    class EdgeDetectionProcessor : ImageProcessor
    {
        private readonly EdgeDetectionType _type;
        private readonly int _lowThresh;
        private readonly int _highThresh;

        public EdgeDetectionProcessor(EdgeDetectionType type,
            int lowThresh = 30, int highThresh = 100)
        {
            _type       = type;
            _lowThresh  = lowThresh;
            _highThresh = highThresh;
        }

        public override Bitmap Process(Bitmap input)
        {
            int lo = _lowThresh, hi = _highThresh;
            return _type switch
            {
                EdgeDetectionType.Sobel     => DllProcess(input, NativeMethods.ApplySobel),
                EdgeDetectionType.Prewitt   => DllProcess(input, NativeMethods.ApplyPrewitt),
                EdgeDetectionType.Laplacian => DllProcess(input, NativeMethods.ApplyLaplacian),
                EdgeDetectionType.Canny     => DllProcess(input, (ptr, w, h, s) =>
                                                  NativeMethods.ApplyCanny(ptr, w, h, s, lo, hi)),
                _                           => EnsureFormat24bpp(input)
            };
        }
    }
}
