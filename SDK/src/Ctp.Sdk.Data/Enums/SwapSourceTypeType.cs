namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇数据来源类型
/// </summary>
public enum SwapSourceTypeType : byte
{
    /// <summary>
    ///手工
    /// </summary>
    Manual = (byte)'0',
    /// <summary>
    ///自动生成
    /// </summary>
    Automatic = (byte)'1',
}
