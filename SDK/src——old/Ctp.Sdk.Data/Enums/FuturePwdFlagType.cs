namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金密码核对标志类型
/// </summary>
public enum FuturePwdFlagType : byte
{
    /// <summary>
    ///不核对
    /// </summary>
    UnCheck = (byte)'0',
    /// <summary>
    ///核对
    /// </summary>
    Check = (byte)'1',
}
