namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个手续费收取方式类型
/// </summary>
public enum FeeAcceptStyleType : byte
{
    /// <summary>
    ///按交易收取
    /// </summary>
    ByTrade = (byte)'1',
    /// <summary>
    ///按交割收取
    /// </summary>
    ByDeliv = (byte)'2',
    /// <summary>
    ///不收
    /// </summary>
    None = (byte)'3',
    /// <summary>
    ///按指定手续费收取
    /// </summary>
    FixFee = (byte)'4',
}
