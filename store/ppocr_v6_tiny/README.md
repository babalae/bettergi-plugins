# PaddleOCR V6 Tiny

PP-OCRv6 系列最小的一档（det 0.43M + rec 1.1M，总参数约 1.53M），采用 LCNetV4 骨干网络与 RepLKFPN 检测颈，识别端直接投影接 CTC+NRTR 多头解码器（无独立编码器颈）。适合低配 CPU、多开分身或对识别延迟敏感的场景。

## 与内置 PP-OCRv6 Small 的对比

| 指标 | PP-OCRv6 Tiny（本插件） | PP-OCRv6 Small（主程序内置） |
| --- | --- | --- |
| 参数量 | 约 1.53M（det 0.43M + rec 1.1M） | 更高 |
| 模型体积（ONNX） | **约 5.96 MiB**（det 1.70 + rec 4.26） | 约 29.65 MiB（det 9.47 + rec 20.18） |
| 识别字典大小 | **6,904** 字符 | 18,708 条目（17,029 去重） |
| 简体中文 / 英文 / 数字 | 支持（含常用原神符号） | 支持 |
| 日文假名 / 韩文 / 俄文 | **不支持**（0 个假名） | 支持日文假名（180 个） |
| 繁体中文 | **部分缺失**（如 `險`、`階`、`遺`、`鍛` 等） | 完整覆盖 |
| CPU 检测耗时（4 线程） | 352×288: **3.57 ms** / 544×960: **17.49 ms** | 23.24 ms / 111.13 ms |
| CPU 识别耗时（4 线程） | 48×160: **0.93 ms** / 48×320: **1.56 ms** | 3.79 ms / 6.44 ms |

> 官方基准精度（PP-OCRv6 模型卡）：检测 Average Hmean 为 **80.6**（Small 84.1，PP-OCRv5 Mobile 75.2）；识别 W-Avg 为 **73.5**（Small 81.3，PP-OCRv5 Mobile 73.7）。印刷体中文/英文（如游戏 UI）差距较小，手写体/模糊/生僻字/繁中场景建议继续使用内置 Small。

## 使用

1. 在插件页安装并启用本插件；
2. 在本页的“功能 › OCR 模型”中选择“PP-OCRv6 Tiny”，或者到“设置 › OCR 配置 › OCR 模型”中选择。

切换后立即生效，不需要重启。停用插件后自动回到内置的 PP-OCRv6。

## 说明

- 模型直接打包自 Hugging Face 官方 ONNX 仓库（Apache-2.0）：
  - 检测：[PaddlePaddle/PP-OCRv6_tiny_det_onnx](https://huggingface.co/PaddlePaddle/PP-OCRv6_tiny_det_onnx)
  - 识别：[PaddlePaddle/PP-OCRv6_tiny_rec_onnx](https://huggingface.co/PaddlePaddle/PP-OCRv6_tiny_rec_onnx)
- 保持上游文件名 `inference.onnx` + `inference.yml`，不依赖 `BetterGI.Assets.Model`；
- 当前走 **ONNX Runtime** 后端（主程序的 ncnn OCR 路由目前仅绑定内置 PP-OCRv6 Small 的 `det_dyn`/`rec_dyn`）；
- 未启用 `AllowBatchPadding`（实测右补零批推理与单行输出存在约 0.66 的最大数值差异），按逐行或等宽合批推理；
- 硬件加速设置中的 OCR CPU 线程策略同样适用于本插件的模型。
