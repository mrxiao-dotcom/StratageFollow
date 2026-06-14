namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 前置状态
/// </summary>
public class FrontStatusField
{
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 上次报告日期
    /// </summary>
    public string LastReportDate { get; set; } = string.Empty;
    /// <summary>
    /// 上次报告时间
    /// </summary>
    public string LastReportTime { get; set; } = string.Empty;
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }
}
