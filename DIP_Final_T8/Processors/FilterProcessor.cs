using System.Drawing;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    enum FilterType { Mean, Gaussian, Median, Sharpen }

    class FilterProcessor : ImageProcessor
    {
        private readonly FilterType _type;
        private readonly int _kernelSize;

        public FilterProcessor(FilterType type, int kernelSize = 3)
        {
            _type       = type;
            _kernelSize = kernelSize;
        }

        public override Bitmap Process(Bitmap input)
        {
            int k = _kernelSize;
            return _type switch
            {
                FilterType.Mean     => DllProcess(input, (ptr, w, h, s) => NativeMethods.ApplyMeanFilter    (ptr, w, h, s, k)),
                FilterType.Gaussian => DllProcess(input, NativeMethods.ApplyGaussianFilter),
                FilterType.Median   => DllProcess(input, (ptr, w, h, s) => NativeMethods.ApplyMedianFilter  (ptr, w, h, s, k)),
                FilterType.Sharpen  => DllProcess(input, NativeMethods.ApplySharpen),
                _                   => EnsureFormat24bpp(input)
            };
        }
    }
}
