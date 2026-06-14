using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 客户开销户信息表
/// </summary>
public class AccountregisterField
{
    /// <summary>
    /// 交易日期
    /// </summary>
    public string TradeDay { get; set; } = string.Empty;
    /// <summary>
    /// 银行编码
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 银行分支机构编码
    /// </summary>
    public string BankBranchId { get; set; } = string.Empty;
    /// <summary>
    /// 银行帐号
    /// </summary>
    public string BankAccount { get; set; } = string.Empty;
    /// <summary>
    /// 期货公司编码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 期货公司分支机构编码
    /// </summary>
    public string BrokerBranchId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 证件类型
    /// 0:组织机构代码
    /// 1:中国公民身份证
    /// 2:军官证
    /// 3:警官证
    /// 4:士兵证
    /// 5:户口簿
    /// 6:护照
    /// 7:台胞证
    /// 8:回乡证
    /// 9:营业执照号
    /// A:税务登记号/当地纳税Id
    /// B:港澳居民来往内地通行证
    /// C:台湾居民来往大陆通行证
    /// D:驾照
    /// F:当地社保Id
    /// G:当地身份证
    /// H:商业登记证
    /// I:港澳永久性居民身份证
    /// J:人行开户许可证
    /// K:外国人永久居留证
    /// L:资管产品备案函
    /// N:统一社会信用代码
    /// O:机构成立证明文件
    /// x:其他证件
    /// </summary>
    public IdCardTypeType IdCardType { get; set; }
    /// <summary>
    /// 证件号码
    /// </summary>
    public string IdentifiedCardNo { get; set; } = string.Empty;
    /// <summary>
    /// 客户姓名
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 开销户类别
    /// 0:销户
    /// 1:开户
    /// </summary>
    public OpenOrDestroyType OpenOrDestroy { get; set; }
    /// <summary>
    /// 签约日期
    /// </summary>
    public string RegDate { get; set; } = string.Empty;
    /// <summary>
    /// 解约日期
    /// </summary>
    public string OutDate { get; set; } = string.Empty;
    /// <summary>
    /// 交易Id
    /// </summary>
    public int TId { get; set; }
    /// <summary>
    /// 客户类型
    /// 0:自然人
    /// 1:机构户
    /// </summary>
    public CustTypeType CustType { get; set; }
    /// <summary>
    /// 银行帐号类型
    /// 1:银行存折
    /// 2:储蓄卡
    /// 3:信用卡
    /// </summary>
    public BankAccTypeType BankAccType { get; set; }
    /// <summary>
    /// 长客户姓名
    /// </summary>
    public string LongCustomerName { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public AccountregisterField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public AccountregisterField(CThostFtdcAccountregisterField field)
    {
        TradeDay = field.TradeDay;
        BankId = field.BankId;
        BankBranchId = field.BankBranchId;
        BankAccount = field.BankAccount;
        BrokerId = field.BrokerId;
        BrokerBranchId = field.BrokerBranchId;
        AccountId = field.AccountId;
        IdCardType = field.IdCardType;
        IdentifiedCardNo = field.IdentifiedCardNo;
        CustomerName = field.CustomerName;
        CurrencyId = field.CurrencyId;
        OpenOrDestroy = field.OpenOrDestroy;
        RegDate = field.RegDate;
        OutDate = field.OutDate;
        TId = field.TId;
        CustType = field.CustType;
        BankAccType = field.BankAccType;
        LongCustomerName = field.LongCustomerName;
    }

}
