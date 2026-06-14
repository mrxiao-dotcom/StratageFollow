namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// IP列表
/// </summary>
public class IPListField
{
    /// <summary>
    /// 是否白名单
    /// </summary>
    public int IsWhite { get; set; }
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
}
