namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 当前时间
/// </summary>
public class CurrentTimeField
{
    /// <summary>
    /// 当前日期
    /// </summary>
    public string CurrDate { get; set; } = string.Empty;
    /// <summary>
    /// 当前时间
    /// </summary>
    public string CurrTime { get; set; } = string.Empty;
    /// <summary>
    /// 当前时间（毫秒）
    /// </summary>
    public int CurrMillisec { get; set; }
    /// <summary>
    /// 业务日期
    /// </summary>
    public string ActionDay { get; set; } = string.Empty;
}
