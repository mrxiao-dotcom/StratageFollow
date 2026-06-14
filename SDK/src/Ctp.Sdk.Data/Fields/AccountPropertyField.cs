using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 银行账户属性
/// </summary>
public class AccountPropertyField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 银行统一标识类型
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 银行账户
    /// </summary>
    public string BankAccount { get; set; } = string.Empty;
    /// <summary>
    /// 银行账户的开户人名称
    /// </summary>
    public string OpenName { get; set; } = string.Empty;
    /// <summary>
    /// 银行账户的开户行
    /// </summary>
    public string OpenBank { get; set; } = string.Empty;
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }
    /// <summary>
    /// 账户来源
    /// 0:银期同步
    /// 1:手工录入
    /// </summary>
    public AccountSourceTypeType AccountSourceType { get; set; }
    /// <summary>
    /// 开户日期
    /// </summary>
    public string OpenDate { get; set; } = string.Empty;
    /// <summary>
    /// 注销日期
    /// </summary>
    public string CancelDate { get; set; } = string.Empty;
    /// <summary>
    /// 录入员代码
    /// </summary>
    public string OperatorId { get; set; } = string.Empty;
    /// <summary>
    /// 录入日期
    /// </summary>
    public string OperateDate { get; set; } = string.Empty;
    /// <summary>
    /// 录入时间
    /// </summary>
    public string OperateTime { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
}
