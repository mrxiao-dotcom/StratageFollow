namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个更新状态类型
/// </summary>
public enum UpdateFlagType : byte
{
    /// <summary>
    ///未更新
    /// </summary>
    NoUpdate = (byte)'0',
    /// <summary>
    ///更新全部信息成功
    /// </summary>
    Success = (byte)'1',
    /// <summary>
    ///更新全部信息失败
    /// </summary>
    Fail = (byte)'2',
    /// <summary>
    ///更新交易编码成功
    /// </summary>
    TCSuccess = (byte)'3',
    /// <summary>
    ///更新交易编码失败
    /// </summary>
    TCFail = (byte)'4',
    /// <summary>
    ///已丢弃
    /// </summary>
    Cancel = (byte)'5',
}
