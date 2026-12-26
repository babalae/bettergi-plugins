using System.IO;
using BetterGenshinImpact.Core.Plugins;
using BetterGenshinImpact.Core.Recognition.OCR.Engine;
using BetterGenshinImpact.Core.Recognition.OCR.Engine.data;
using BetterGenshinImpact.Core.Recognition.OCR.Paddle;
using BetterGenshinImpact.Core.Recognition.ONNX;

namespace BetterGI.Plugin.PpOcr;

/// <summary>
/// PP-OCRv6 Tiny 检测与识别模型（ONNX 格式）。实现标识为 ppocr_v6_tiny.model。
/// 模型文件来自 Hugging Face 官方仓库（PaddlePaddle/PP-OCRv6_tiny_det_onnx、PP-OCRv6_tiny_rec_onnx），
/// 随插件打包在 Models\PaddleOCR 下。
/// </summary>
/// <param name="sessions">绑定当前推理运行时的会话工厂，由主程序注入。</param>
/// <param name="plugin">插件上下文，用于定位插件目录中的模型。</param>
[PluggableImpl("model", "PP-OCRv6 Tiny", Description = "PP-OCRv6 超轻量检测与识别模型（约 6 MB），CPU 速度约为内置 V6 Small 的 4~6 倍；字典精简为中英数及符号，不含日文假名，繁体覆盖不全。")]
public sealed class PpOcrV6TinyService(BgiOnnxSessionFactory sessions, IPluginContext plugin)
    : PaddleOcrService(sessions, CreateModelType(plugin))
{
    private const string DetModelRelativePath = @"Models\PaddleOCR\Det\V6\PP-OCRv6_tiny_det_infer\inference.onnx";
    private const string RecModelRelativePath = @"Models\PaddleOCR\Rec\V6\PP-OCRv6_tiny_rec_infer\inference.onnx";

    /// <summary>
    /// 沿用 PP-OCRv6 的预处理参数，未启用 AllowBatchPadding：
    /// 右侧补零批推理在随机输入验证中与单行输出存在明显数值差异（max diff ≈ 0.66），保持逐行/等宽合批更稳妥。
    /// 模型名保留 PpOcrDet / PpOcrRec 前缀，以便硬件加速设置中的 OCR CPU 线程策略识别。
    /// </summary>
    private static readonly OcrVersionConfig TinyVersion = new(
        "PP-OCRv6-tiny",
        OcrImgMode.BGR,
        false,
        new OcrNormalizeImage(1.0f / 255.0f, [0.485f, 0.456f, 0.406f], [0.229f, 0.224f, 0.225f]),
        new OcrShape(3, 320, 48));

    private static PaddleOcrModelType CreateModelType(IPluginContext plugin)
        => PaddleOcrModelType.Create(
            new BgiOnnxModel("PpOcrDetV6Tiny", Path.Combine(plugin.PluginDirectory, DetModelRelativePath)),
            TinyVersion,
            new BgiOnnxModel("PpOcrRecV6Tiny", Path.Combine(plugin.PluginDirectory, RecModelRelativePath)),
            TinyVersion);
}
