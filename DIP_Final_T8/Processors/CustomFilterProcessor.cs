using System.Drawing;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    class CustomFilterProcessor : ImageProcessor
    {
        private readonly float[] _kernel;
        private readonly int _kSize;

        public CustomFilterProcessor(float[] kernel, int kSize)
        {
            _kernel = kernel;
            _kSize  = kSize;
        }

        public override Bitmap Process(Bitmap input)
        {
            float[] k    = _kernel;
            int     size = _kSize;
            return DllProcess(input,
                (ptr, w, h, s) => NativeMethods.ApplyCustomFilter(ptr, w, h, s, k, size));
        }
    }
}
