#include "NativeLib.h"
#include <cmath>
#include <cstring>
#include <vector>
#include <algorithm>

static inline uint8_t Clamp(int v) {
    return (uint8_t)(v < 0 ? 0 : v > 255 ? 255 : v);
}

// BGR order: p[0]=B, p[1]=G, p[2]=R
// BT.601 luminance
static inline float ToGrayF(const uint8_t* p) {
    return 0.299f * p[2] + 0.587f * p[1] + 0.114f * p[0];
}
static inline uint8_t ToGray(const uint8_t* p) {
    return (uint8_t)ToGrayF(p);
}

static void GrayToBuffer(const uint8_t* src, uint8_t* dst, int width, int height, int stride) {
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            const uint8_t* p = src + y * stride + x * 3;
            uint8_t* d = dst + y * stride + x * 3;
            uint8_t g = ToGray(p);
            d[0] = d[1] = d[2] = g;
        }
}

extern "C" {

int Add(int a, int b) {
    return a + b;
}

void ConvertToGrayscale(uint8_t* pixels, int width, int height, int stride) {
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            uint8_t* p = pixels + y * stride + x * 3;
            uint8_t g = ToGray(p);
            p[0] = p[1] = p[2] = g;
        }
}

void ApplyBitPlane(uint8_t* pixels, int width, int height, int stride, int bitPlane) {
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            uint8_t* p = pixels + y * stride + x * 3;
            uint8_t g = ToGray(p);
            uint8_t val = (g & (1 << bitPlane)) ? 255 : 0;
            p[0] = p[1] = p[2] = val;
        }
}

void AdjustBrightnessContrast(uint8_t* pixels, int width, int height, int stride,
                               int brightness, float contrast) {
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            uint8_t* p = pixels + y * stride + x * 3;
            for (int c = 0; c < 3; c++) {
                int v = (int)((p[c] - 128) * contrast + 128 + brightness);
                p[c] = Clamp(v);
            }
        }
}

// Histogram equalization in YCbCr space — preserves colour hue.
void EqualizeHistogram(uint8_t* pixels, int width, int height, int stride) {
    int hist[256] = {};
    int total = width * height;

    // Build histogram on Y (luma) channel
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            const uint8_t* p = pixels + y * stride + x * 3;
            int Yi = (int)ToGrayF(p);
            if (Yi > 255) Yi = 255;
            hist[Yi]++;
        }

    // CDF-min equalization LUT
    uint8_t lut[256];
    int cumSum = 0, cdfMin = 0;
    for (int i = 0; i < 256; i++) {
        if (hist[i] > 0 && cdfMin == 0) cdfMin = hist[i];
        cumSum += hist[i];
        int denom = total - cdfMin;
        lut[i] = denom > 0 ? (uint8_t)(((cumSum - cdfMin) * 255) / denom) : 0;
    }

    // Apply LUT on Y in YCbCr (BT.601), then convert back to BGR
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            uint8_t* p = pixels + y * stride + x * 3;
            float B = (float)p[0], G = (float)p[1], R = (float)p[2];

            // BGR -> YCbCr
            float Y  =  0.299000f * R + 0.587000f * G + 0.114000f * B;
            float Cb = -0.168736f * R - 0.331264f * G + 0.500000f * B + 128.0f;
            float Cr =  0.500000f * R - 0.418688f * G - 0.081312f * B + 128.0f;

            // Equalize Y
            int Yi  = (int)(Y < 0.f ? 0.f : Y > 255.f ? 255.f : Y);
            float Yeq = (float)lut[Yi];

            // YCbCr -> BGR
            float Cbs = Cb - 128.0f;
            float Crs = Cr - 128.0f;
            p[2] = Clamp((int)(Yeq + 1.402000f * Crs));
            p[1] = Clamp((int)(Yeq - 0.344136f * Cbs - 0.714136f * Crs));
            p[0] = Clamp((int)(Yeq + 1.772000f * Cbs));
        }
}

void ApplyMeanFilter(uint8_t* pixels, int width, int height, int stride, int kSize) {
    int pad = kSize / 2;
    float scale = 1.0f / (float)(kSize * kSize);
    std::vector<uint8_t> temp((size_t)stride * height);
    memcpy(temp.data(), pixels, (size_t)stride * height);

    for (int y = pad; y < height - pad; y++)
        for (int x = pad; x < width - pad; x++) {
            float sumB = 0, sumG = 0, sumR = 0;
            for (int ky = -pad; ky <= pad; ky++)
                for (int kx = -pad; kx <= pad; kx++) {
                    const uint8_t* p = temp.data() + (y + ky) * stride + (x + kx) * 3;
                    sumB += p[0]; sumG += p[1]; sumR += p[2];
                }
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = Clamp((int)(sumB * scale));
            out[1] = Clamp((int)(sumG * scale));
            out[2] = Clamp((int)(sumR * scale));
        }
}

void ApplyGaussianFilter(uint8_t* pixels, int width, int height, int stride) {
    static const int K[3][3] = { {1,2,1},{2,4,2},{1,2,1} };
    std::vector<uint8_t> temp((size_t)stride * height);
    memcpy(temp.data(), pixels, (size_t)stride * height);

    for (int y = 1; y < height - 1; y++)
        for (int x = 1; x < width - 1; x++) {
            float sumB = 0, sumG = 0, sumR = 0;
            for (int ky = -1; ky <= 1; ky++)
                for (int kx = -1; kx <= 1; kx++) {
                    const uint8_t* p = temp.data() + (y + ky) * stride + (x + kx) * 3;
                    int k = K[ky + 1][kx + 1];
                    sumB += p[0] * k; sumG += p[1] * k; sumR += p[2] * k;
                }
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = Clamp((int)(sumB / 16.0f));
            out[1] = Clamp((int)(sumG / 16.0f));
            out[2] = Clamp((int)(sumR / 16.0f));
        }
}

void ApplyMedianFilter(uint8_t* pixels, int width, int height, int stride, int kSize) {
    int pad = kSize / 2;
    int kArea = kSize * kSize;
    std::vector<uint8_t> temp((size_t)stride * height);
    memcpy(temp.data(), pixels, (size_t)stride * height);

    std::vector<uint8_t> bV(kArea), gV(kArea), rV(kArea);
    for (int y = pad; y < height - pad; y++)
        for (int x = pad; x < width - pad; x++) {
            int idx = 0;
            for (int ky = -pad; ky <= pad; ky++)
                for (int kx = -pad; kx <= pad; kx++) {
                    const uint8_t* p = temp.data() + (y + ky) * stride + (x + kx) * 3;
                    bV[idx] = p[0]; gV[idx] = p[1]; rV[idx] = p[2];
                    idx++;
                }
            std::sort(bV.begin(), bV.end());
            std::sort(gV.begin(), gV.end());
            std::sort(rV.begin(), rV.end());
            int mid = kArea / 2;
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = bV[mid]; out[1] = gV[mid]; out[2] = rV[mid];
        }
}

void ApplySharpen(uint8_t* pixels, int width, int height, int stride) {
    static const int K[3][3] = { {0,-1,0},{-1,5,-1},{0,-1,0} };
    std::vector<uint8_t> temp((size_t)stride * height);
    memcpy(temp.data(), pixels, (size_t)stride * height);

    for (int y = 1; y < height - 1; y++)
        for (int x = 1; x < width - 1; x++) {
            int sumB = 0, sumG = 0, sumR = 0;
            for (int ky = -1; ky <= 1; ky++)
                for (int kx = -1; kx <= 1; kx++) {
                    const uint8_t* p = temp.data() + (y + ky) * stride + (x + kx) * 3;
                    int k = K[ky + 1][kx + 1];
                    sumB += p[0] * k; sumG += p[1] * k; sumR += p[2] * k;
                }
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = Clamp(sumB); out[1] = Clamp(sumG); out[2] = Clamp(sumR);
        }
}

static void ApplyGradientEdge(uint8_t* pixels, int width, int height, int stride,
                               const int kx[3][3], const int ky[3][3]) {
    std::vector<uint8_t> gray((size_t)stride * height);
    GrayToBuffer(pixels, gray.data(), width, height, stride);

    for (int y = 1; y < height - 1; y++)
        for (int x = 1; x < width - 1; x++) {
            double gx = 0, gy = 0;
            for (int r = -1; r <= 1; r++)
                for (int c = -1; c <= 1; c++) {
                    uint8_t v = gray[(y + r) * stride + (x + c) * 3];
                    gx += kx[r + 1][c + 1] * v;
                    gy += ky[r + 1][c + 1] * v;
                }
            uint8_t mag = Clamp((int)sqrt(gx * gx + gy * gy));
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = out[1] = out[2] = mag;
        }
}

void ApplySobel(uint8_t* pixels, int width, int height, int stride) {
    static const int KX[3][3] = { {-1,0,1},{-2,0,2},{-1,0,1} };
    static const int KY[3][3] = { {-1,-2,-1},{0,0,0},{1,2,1} };
    ApplyGradientEdge(pixels, width, height, stride, KX, KY);
}

void ApplyPrewitt(uint8_t* pixels, int width, int height, int stride) {
    static const int KX[3][3] = { {-1,0,1},{-1,0,1},{-1,0,1} };
    static const int KY[3][3] = { {-1,-1,-1},{0,0,0},{1,1,1} };
    ApplyGradientEdge(pixels, width, height, stride, KX, KY);
}

void ApplyLaplacian(uint8_t* pixels, int width, int height, int stride) {
    static const int K[3][3] = { {0,1,0},{1,-4,1},{0,1,0} };
    std::vector<uint8_t> gray((size_t)stride * height);
    GrayToBuffer(pixels, gray.data(), width, height, stride);

    for (int y = 1; y < height - 1; y++)
        for (int x = 1; x < width - 1; x++) {
            int sum = 0;
            for (int r = -1; r <= 1; r++)
                for (int c = -1; c <= 1; c++)
                    sum += K[r + 1][c + 1] * gray[(y + r) * stride + (x + c) * 3];
            uint8_t val = Clamp(sum + 128);
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = out[1] = out[2] = val;
        }
}

// Full Canny: Gaussian -> Sobel gradients -> NMS -> double threshold -> hysteresis BFS
void ApplyCanny(uint8_t* pixels, int width, int height, int stride,
                int lowThresh, int highThresh) {
    static const float PI = 3.14159265f;

    // Step 1: Gaussian smoothing (in-place)
    ApplyGaussianFilter(pixels, width, height, stride);

    // Step 2: Convert to grayscale float buffer (width*height, no stride padding)
    std::vector<float> gray((size_t)width * height);
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            gray[y * width + x] = ToGrayF(pixels + y * stride + x * 3);

    // Step 3: Sobel gradients — magnitude and direction
    static const float KX[3][3] = { {-1,0,1},{-2,0,2},{-1,0,1} };
    static const float KY[3][3] = { {-1,-2,-1},{0,0,0},{1,2,1} };

    std::vector<float> mag((size_t)width * height, 0.f);
    std::vector<float> dir((size_t)width * height, 0.f);

    for (int y = 1; y < height - 1; y++)
        for (int x = 1; x < width - 1; x++) {
            float gx = 0.f, gy = 0.f;
            for (int r = -1; r <= 1; r++)
                for (int c = -1; c <= 1; c++) {
                    float v = gray[(y + r) * width + (x + c)];
                    gx += KX[r + 1][c + 1] * v;
                    gy += KY[r + 1][c + 1] * v;
                }
            mag[y * width + x] = std::sqrt(gx * gx + gy * gy);
            dir[y * width + x] = std::atan2(gy, gx);
        }

    // Step 4: Non-maximum suppression along gradient direction
    std::vector<float> nms((size_t)width * height, 0.f);
    for (int y = 1; y < height - 1; y++)
        for (int x = 1; x < width - 1; x++) {
            float m = mag[y * width + x];
            float angle = dir[y * width + x] * 180.0f / PI;
            if (angle < 0.f) angle += 180.f;

            float m1, m2;
            if (angle < 22.5f || angle >= 157.5f) {
                // 0° — horizontal edge, compare left/right
                m1 = mag[y * width + (x + 1)];
                m2 = mag[y * width + (x - 1)];
            } else if (angle < 67.5f) {
                // 45° — NE/SW diagonal
                m1 = mag[(y - 1) * width + (x + 1)];
                m2 = mag[(y + 1) * width + (x - 1)];
            } else if (angle < 112.5f) {
                // 90° — vertical edge, compare above/below
                m1 = mag[(y - 1) * width + x];
                m2 = mag[(y + 1) * width + x];
            } else {
                // 135° — NW/SE diagonal
                m1 = mag[(y - 1) * width + (x - 1)];
                m2 = mag[(y + 1) * width + (x + 1)];
            }
            if (m >= m1 && m >= m2)
                nms[y * width + x] = m;
        }

    // Step 5: Double thresholding
    std::vector<uint8_t> edge((size_t)width * height, 0);
    float lo = (float)lowThresh, hi = (float)highThresh;
    for (int i = 0; i < width * height; i++) {
        if      (nms[i] >= hi) edge[i] = 255; // strong
        else if (nms[i] >= lo) edge[i] = 128; // weak
    }

    // Step 6: Hysteresis — BFS from every strong edge pixel
    std::vector<int> queue;
    queue.reserve(width * height / 8);
    for (int i = 0; i < width * height; i++)
        if (edge[i] == 255) queue.push_back(i);

    for (size_t head = 0; head < queue.size(); head++) {
        int idx = queue[head];
        int cy = idx / width, cx = idx % width;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++) {
                if (!dy && !dx) continue;
                int ny = cy + dy, nx = cx + dx;
                if (ny >= 0 && ny < height && nx >= 0 && nx < width) {
                    int ni = ny * width + nx;
                    if (edge[ni] == 128) {
                        edge[ni] = 255;
                        queue.push_back(ni);
                    }
                }
            }
    }
    // Discard isolated weak edges
    for (auto& v : edge) if (v == 128) v = 0;

    // Write result to pixels
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = out[1] = out[2] = edge[y * width + x];
        }
}

int ComputeOtsuThreshold(uint8_t* pixels, int width, int height, int stride) {
    int hist[256] = {};
    int total = width * height;

    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            hist[ToGray(pixels + y * stride + x * 3)]++;

    double sum = 0;
    for (int i = 0; i < 256; i++) sum += i * hist[i];

    double sumB = 0, wB = 0, maxVar = 0;
    int threshold = 0;
    for (int t = 0; t < 256; t++) {
        wB += hist[t];
        if (wB == 0) continue;
        double wF = total - wB;
        if (wF == 0) break;
        sumB += t * hist[t];
        double mB = sumB / wB;
        double mF = (sum - sumB) / wF;
        double varBetween = wB * wF * (mB - mF) * (mB - mF);
        if (varBetween > maxVar) {
            maxVar = varBetween;
            threshold = t;
        }
    }
    return threshold;
}

void ApplyOtsuBinarize(uint8_t* pixels, int width, int height, int stride) {
    int threshold = ComputeOtsuThreshold(pixels, width, height, stride);
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            uint8_t* p = pixels + y * stride + x * 3;
            uint8_t val = ToGray(p) >= (uint8_t)threshold ? 255 : 0;
            p[0] = p[1] = p[2] = val;
        }
}

void ApplyNegative(uint8_t* pixels, int width, int height, int stride) {
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++) {
            uint8_t* p = pixels + y * stride + x * 3;
            p[0] = 255 - p[0];
            p[1] = 255 - p[1];
            p[2] = 255 - p[2];
        }
}

void ApplyCustomFilter(uint8_t* pixels, int width, int height, int stride,
                       float* kernel, int kSize) {
    int pad = kSize / 2;
    std::vector<uint8_t> temp((size_t)stride * height);
    memcpy(temp.data(), pixels, (size_t)stride * height);

    for (int y = pad; y < height - pad; y++)
        for (int x = pad; x < width - pad; x++) {
            float sumB = 0, sumG = 0, sumR = 0;
            for (int ky = -pad; ky <= pad; ky++)
                for (int kx = -pad; kx <= pad; kx++) {
                    const uint8_t* p = temp.data() + (y + ky) * stride + (x + kx) * 3;
                    float k = kernel[(ky + pad) * kSize + (kx + pad)];
                    sumB += p[0] * k;
                    sumG += p[1] * k;
                    sumR += p[2] * k;
                }
            uint8_t* out = pixels + y * stride + x * 3;
            out[0] = Clamp((int)sumB);
            out[1] = Clamp((int)sumG);
            out[2] = Clamp((int)sumR);
        }
}

} // extern "C"
