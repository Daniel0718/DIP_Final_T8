#pragma once
#include <cstdint>

extern "C" {
    __declspec(dllexport) int  Add(int a, int b);

    __declspec(dllexport) void ConvertToGrayscale(uint8_t* pixels, int width, int height, int stride);
    __declspec(dllexport) void ApplyBitPlane     (uint8_t* pixels, int width, int height, int stride, int bitPlane);

    __declspec(dllexport) void AdjustBrightnessContrast(uint8_t* pixels, int width, int height, int stride, int brightness, float contrast);

    __declspec(dllexport) void EqualizeHistogram(uint8_t* pixels, int width, int height, int stride);

    __declspec(dllexport) void ApplyMeanFilter    (uint8_t* pixels, int width, int height, int stride, int kSize);
    __declspec(dllexport) void ApplyGaussianFilter(uint8_t* pixels, int width, int height, int stride);
    __declspec(dllexport) void ApplyMedianFilter  (uint8_t* pixels, int width, int height, int stride, int kSize);
    __declspec(dllexport) void ApplySharpen       (uint8_t* pixels, int width, int height, int stride);

    __declspec(dllexport) void ApplySobel    (uint8_t* pixels, int width, int height, int stride);
    __declspec(dllexport) void ApplyPrewitt  (uint8_t* pixels, int width, int height, int stride);
    __declspec(dllexport) void ApplyLaplacian(uint8_t* pixels, int width, int height, int stride);
    __declspec(dllexport) void ApplyCanny    (uint8_t* pixels, int width, int height, int stride, int lowThresh, int highThresh);

    __declspec(dllexport) int  ComputeOtsuThreshold(uint8_t* pixels, int width, int height, int stride);
    __declspec(dllexport) void ApplyOtsuBinarize   (uint8_t* pixels, int width, int height, int stride);

    __declspec(dllexport) void ApplyNegative(uint8_t* pixels, int width, int height, int stride);

    __declspec(dllexport) void ApplyCustomFilter(uint8_t* pixels, int width, int height, int stride,
                                                  float* kernel, int kSize);
}
