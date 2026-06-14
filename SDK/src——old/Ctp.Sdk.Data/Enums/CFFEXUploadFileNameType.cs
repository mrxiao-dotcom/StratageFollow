namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个中金所结算文件名类型
/// </summary>
public enum CFFEXUploadFileNameType : byte
{
    /// <summary>
    ///^\d{4}_SG\d{1}_\d{8}_\d{1}_Trade
    /// </summary>
    T = (byte)'T',
    /// <summary>
    ///^\d{4}_SG\d{1}_\d{8}_\d{1}_SettlementDetail
    /// </summary>
    P = (byte)'P',
    /// <summary>
    ///^\d{4}_SG\d{1}_\d{8}_\d{1}_Capital
    /// </summary>
    F = (byte)'F',
    /// <summary>
    ///^\d{4}_SG\d{1}_\d{8}_\d{1}_OptionExec
    /// </summary>
    S = (byte)'S',
}
