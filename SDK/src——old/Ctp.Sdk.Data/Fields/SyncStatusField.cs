using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 数据同步状态
/// </summary>
public class SyncStatusField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 数据同步状态
    /// </summary>
    public DataSyncStatusType DataSyncStatus { get; set; }
}
