# DIP_Final_T8 專案架構

## 目錄結構

```
DIP_Final_T8.sln
├── DIP_Final_T8/          ← C# Windows Forms (.NET 8)
│   ├── Form1.cs/.Designer.cs   ← 主視窗、選單、影像顯示
│   ├── NativeMethods.cs        ← P/Invoke 宣告（呼叫 C++ DLL）
│   │
│   ├── Core/
│   │   ├── ImageProcessor.cs   ← 抽象基底類別；DllProcess() 共用橋接方法
│   │   └── ImageState.cs       ← 持有 Original / Current Bitmap；load / reset / update
│   │
│   ├── Processors/             ← 每個類別繼承 ImageProcessor，實作 Process(Bitmap)
│   │   ├── GrayscaleBitPlaneProcessor   (灰階 / 位元切面)
│   │   ├── BrightnessContrastProcessor  (亮度 / 對比度)
│   │   ├── NegativeProcessor            (負片)
│   │   ├── HistogramProcessor           (直條圖等化)
│   │   ├── FilterProcessor              (Mean / Gaussian / Median / Sharpen)
│   │   ├── CustomFilterProcessor        (自訂卷積核)
│   │   ├── ZoomRotateProcessor          (縮放 / 旋轉，純 GDI+，不走 DLL)
│   │   ├── OtsuProcessor                (OTSU 二值化)
│   │   └── EdgeDetectionProcessor       (Sobel / Prewitt / Laplacian / Canny)
│   │
│   └── Dialogs/
│       ├── PreviewDialog.cs        ← 抽象基底；左側控制面板 + 右側即時預覽
│       │   ├── BitPlaneDialog          (位元切面 TrackBar)
│       │   ├── BrightnessContrastDialog
│       │   ├── RotateDialog            (自訂角度)
│       │   ├── FilterDialog            (濾波器種類 + 核大小)
│       │   ├── EdgeDetectionDialog     (方法選擇 + Canny 閾值)
│       │   ├── OtsuDialog
│       │   └── SimplePreviewDialog     (無參數，直接顯示效果)
│       ├── ZoomDialog.cs           ← 縮放倍率 + 插值方式（非 PreviewDialog）
│       ├── HistogramDialog.cs      ← 直條圖圖表顯示
│       └── ImageResultDialog.cs    ← 全解析度結果彈窗（套用 / 捨棄）
│
└── NativeLib/             ← C++ x64 DLL（像素層級運算）
    ├── NativeLib.h         ← __declspec(dllexport) 函式宣告
    ├── NativeLib.cpp       ← 所有影像演算法實作
    └── pch.h / dllmain.cpp
```

---

## 資料流

```
使用者點選選單
      │
      ▼
  Form1.cs
  ├─ 直接套用類 ──────────────────────────────────► Apply(processor)
  │  (灰階、負片、直條圖等化)                              │
  │                                                       ▼
  ├─ 預覽對話框類 ──► PreviewDialog (含即時預覽)       ImageState.UpdateCurrent()
  │  (亮度、濾波、邊緣偵測…)   │  OK                      │
  │                            └──► Apply(processor)      ▼
  │                                                  pictureBoxProcessed
  └─ 結果彈窗類 ────► ZoomDialog / RotateDialog
     (縮放、旋轉)         │  OK
                          ▼
                   ShowProcessResult()
                          │
                          ▼
                   ImageResultDialog        ← 使用者選擇
                   (全解析度預覽)          套用 ──► ImageState.UpdateCurrent()
                                           捨棄 ──► result.Dispose()
```

---

## Processor → DLL 橋接

```
Processor.Process(Bitmap)
      │
      ▼
ImageProcessor.DllProcess()          ← 複製為 24bpp、LockBits
      │
      ▼  P/Invoke (Cdecl)
NativeMethods.Xxx(IntPtr, w, h, stride, ...)
      │
      ▼
NativeLib.dll (C++ x64)
  ├── 灰階 / 位元切面   ConvertToGrayscale / ApplyBitPlane
  ├── 亮度對比度        AdjustBrightnessContrast
  ├── 直條圖等化        EqualizeHistogram
  ├── 空間濾波          ApplyMeanFilter / ApplyGaussianFilter
  │                     ApplyMedianFilter / ApplySharpen
  ├── 邊緣偵測          ApplySobel / ApplyPrewitt
  │                     ApplyLaplacian / ApplyCanny
  ├── OTSU              ComputeOtsuThreshold / ApplyOtsuBinarize
  ├── 負片              ApplyNegative
  └── 自訂濾波          ApplyCustomFilter(kernel[], kSize)

  ※ ZoomRotateProcessor 不走 DLL，直接使用 GDI+ Graphics 操作
```
