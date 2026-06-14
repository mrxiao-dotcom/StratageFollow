namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经济公司是否有在本标示的交易权限
/// </summary>
public class BrokerUserRightAssignField
{
    /// <summary>
    /// 应用单元代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易中心代码
    /// </summary>
    public int DRIdentityId { get; set; }
    /// <summary>
    /// 能否交易
    /// </summary>
    public int Tradeable { get; set; }
}
