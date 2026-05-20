using System.Drawing;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    class GrayscaleBitPlaneProcessor : ImageProcessor
    {
        private readonly int? _bitPlane; // null = 全灰階；0~7 = 指定位元切面

        public GrayscaleBitPlaneProcessor(int? bitPlane = null)
        {
            _bitPlane = bitPlane;
        }

        public override Bitmap Process(Bitmap input)
        {
            if (_bitPlane.HasValue)
            {
                int bit = _bitPlane.Value;
                return DllProcess(input, (ptr, w, h, s) =>
                    NativeMethods.ApplyBitPlane(ptr, w, h, s, bit));
            }
            return DllProcess(input, NativeMethods.ConvertToGrayscale);
        }
    }
}
