namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个上期所结算文件名类型
/// </summary>
public enum SHFEUploadFileNameType : byte
{
    /// <summary>
    ///^\d{4}_\d{8}_\d{8}_DailyFundChg
    /// </summary>
    O = (byte)'O',
    /// <summary>
    ///^\d{4}_\d{8}_\d{8}_Trade
    /// </summary>
    T = (byte)'T',
    /// <summary>
    ///^\d{4}_\d{8}_\d{8}_SettlementDetail
    /// </summary>
    P = (byte)'P',
    /// <summary>
    ///^\d{4}_\d{8}_\d{8}_Capital
    /// </summary>
    F = (byte)'F',
}
