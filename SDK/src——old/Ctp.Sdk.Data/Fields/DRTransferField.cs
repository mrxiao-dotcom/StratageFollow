namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 灾备交易转换报文
/// </summary>
public class DRTransferField
{
    /// <summary>
    /// 原交易中心代码
    /// </summary>
    public int OrigDRIdentityId { get; set; }
    /// <summary>
    /// 目标交易中心代码
    /// </summary>
    public int DestDRIdentityId { get; set; }
    /// <summary>
    /// 原应用单元代码
    /// </summary>
    public string OrigBrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 目标易用单元代码
    /// </summary>
    public string DestBrokerId { get; set; } = string.Empty;
}
