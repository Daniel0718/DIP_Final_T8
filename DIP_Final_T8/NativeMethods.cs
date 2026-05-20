using System.Runtime.InteropServices;

namespace DIP_Final_T8
{
    internal static class NativeMethods
    {
        private const string DLL = "NativeLib.dll";

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int Add(int a, int b);

        // 灰階 / 位元切面
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ConvertToGrayscale(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyBitPlane(IntPtr pixels, int width, int height, int stride, int bitPlane);

        // 亮度 / 對比度
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void AdjustBrightnessContrast(IntPtr pixels, int width, int height, int stride, int brightness, float contrast);

        // 直條圖等化
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void EqualizeHistogram(IntPtr pixels, int width, int height, int stride);

        // 空間濾波器
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyMeanFilter(IntPtr pixels, int width, int height, int stride, int kSize);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyGaussianFilter(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyMedianFilter(IntPtr pixels, int width, int height, int stride, int kSize);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplySharpen(IntPtr pixels, int width, int height, int stride);

        // 邊緣偵測
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplySobel(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyPrewitt(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyLaplacian(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyCanny(IntPtr pixels, int width, int height, int stride, int lowThresh, int highThresh);

        // OTSU 分割
        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int ComputeOtsuThreshold(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyOtsuBinarize(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyNegative(IntPtr pixels, int width, int height, int stride);

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ApplyCustomFilter(IntPtr pixels, int width, int height, int stride,
            [In] float[] kernel, int kSize);
    }
}
