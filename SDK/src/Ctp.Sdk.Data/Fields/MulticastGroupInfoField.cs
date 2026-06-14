namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// UDP组播组信息
/// </summary>
public class MulticastGroupInfoField
{
    /// <summary>
    /// 组播组IP地址
    /// </summary>
    public string GroupIP { get; set; } = string.Empty;
    /// <summary>
    /// 组播组IP端口
    /// </summary>
    public int GroupPort { get; set; }
    /// <summary>
    /// 源地址
    /// </summary>
    public string SourceIP { get; set; } = string.Empty;
}
