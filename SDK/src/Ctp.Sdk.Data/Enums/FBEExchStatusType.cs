namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇交易状态类型
/// </summary>
public enum FBEExchStatusType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    ///交易重发
    /// </summary>
    ReExchange = (byte)'1',
}
