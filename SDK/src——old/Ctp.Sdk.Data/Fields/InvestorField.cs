using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者
/// </summary>
public class InvestorField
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
    /// <summary>
    /// 是否频率控制
    /// </summary>
    public EnumBoolType IsOrderFreq { get; set; }
    /// <summary>
    /// 是否开仓限制
    /// </summary>
    public EnumBoolType IsOpenVolLimit { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public InvestorField() { }

    /// <summary>
    /// 构造函数，转换补全数据
    /// </summary>
    /// <param name="investor">投资者信息</param>
    public InvestorField(CThostFtdcInvestorField investor)
    {
        InvestorId = investor.InvestorId;
        BrokerId = investor.BrokerId;
        InvestorGroupId = investor.InvestorGroupId;
        InvestorName = investor.InvestorName.BytesToString();
        IdentifiedCardType = investor.IdentifiedCardType;
        IdentifiedCardNo = investor.IdentifiedCardNo;
        IsActive = investor.IsActive;
        Telephone = investor.Telephone;
        Address = investor.Address;
        OpenDate = investor.OpenDate;
        Mobile = investor.Mobile;
        CommModelId = investor.CommModelId;
        MarginModelId = investor.MarginModelId;
        IsOrderFreq = investor.IsOrderFreq;
        IsOpenVolLimit = investor.IsOpenVolLimit;
    }
}
