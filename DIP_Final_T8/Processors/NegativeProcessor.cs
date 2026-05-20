using System.Drawing;
using DIP_Final_T8.Core;

namespace DIP_Final_T8.Processors
{
    class NegativeProcessor : ImageProcessor
    {
        public override Bitmap Process(Bitmap input)
        {
            return DllProcess(input, NativeMethods.ApplyNegative);
        }
    }
}
