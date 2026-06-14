using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 验证客户信息
/// </summary>
public class VerifyCustInfoField
{
    /// <summary>
    /// 客户姓名
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;
    /// <summary>
    /// 证件类型
    /// </summary>
    public IdCardTypeType IdCardType { get; set; }
    /// <summary>
    /// 证件号码
    /// </summary>
    public string IdentifiedCardNo { get; set; } = string.Empty;
    /// <summary>
    /// 客户类型
    /// </summary>
    public CustTypeType CustType { get; set; }
    /// <summary>
    /// 长客户姓名
    /// </summary>
    public string LongCustomerName { get; set; } = string.Empty;
}
