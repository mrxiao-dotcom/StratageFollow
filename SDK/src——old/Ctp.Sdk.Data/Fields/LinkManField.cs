using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 联系人
/// </summary>
public class LinkManField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 联系人类型
    /// </summary>
    public PersonTypeType PersonType { get; set; }
    /// <summary>
    /// 证件类型
    /// </summary>
    public IdCardTypeType IdentifiedCardType { get; set; }
    /// <summary>
    /// 证件号码
    /// </summary>
    public string IdentifiedCardNo { get; set; } = string.Empty;
    /// <summary>
    /// 名称
    /// </summary>
    public string PersonName { get; set; } = string.Empty;
    /// <summary>
    /// 联系电话
    /// </summary>
    public string Telephone { get; set; } = string.Empty;
    /// <summary>
    /// 通讯地址
    /// </summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>
    /// 邮政编码
    /// </summary>
    public string ZipCode { get; set; } = string.Empty;
    /// <summary>
    /// 优先级
    /// </summary>
    public int Priority { get; set; }
    /// <summary>
    /// 开户邮政编码
    /// </summary>
    public string UOAZipCode { get; set; } = string.Empty;
    /// <summary>
    /// 全称
    /// </summary>
    public string PersonFullName { get; set; } = string.Empty;
}
