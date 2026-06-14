using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 正在同步中的投资者
/// </summary>
public class SyncingInvestorField
{
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者分组代码
    /// </summary>
    public string InvestorGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者名称
    /// </summary>
    public string InvestorName { get; set; } = string.Empty;
    /// <summary>
    /// 证件类型
    /// </summary>
    public IdCardTypeType IdentifiedCardType { get; set; }
    /// <summary>
    /// 证件号码
    /// </summary>
    public string IdentifiedCardNo { get; set; } = string.Empty;
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }
    /// <summary>
    /// 联系电话
    /// </summary>
    public string Telephone { get; set; } = string.Empty;
    /// <summary>
    /// 通讯地址
    /// </summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>
    /// 开户日期
    /// </summary>
    public string OpenDate { get; set; } = string.Empty;
    /// <summary>
    /// 手机
    /// </summary>
    public string Mobile { get; set; } = string.Empty;
    /// <summary>
    /// 手续费率模板代码
    /// </summary>
    public string CommModelId { get; set; } = string.Empty;
    /// <summary>
    /// 保证金率模板代码
    /// </summary>
    public string MarginModelId { get; set; } = string.Empty;
}
