namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个大额单边保证金算法类型
/// </summary>
public enum MaxMarginSideAlgorithmType : byte
{
    /// <summary>
    ///不使用大额单边保证金算法
    /// </summary>
    NO = (byte)'0',
    /// <summary>
    ///使用大额单边保证金算法
    /// </summary>
    YES = (byte)'1',
}
