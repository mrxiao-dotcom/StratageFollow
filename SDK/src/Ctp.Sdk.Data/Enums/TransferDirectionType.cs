namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个移仓方向类型
/// </summary>
public enum TransferDirectionType : byte
{
    /// <summary>
    ///移出
    /// </summary>
    Out = (byte)'0',
    /// <summary>
    ///移入
    /// </summary>
    In = (byte)'1',
}
