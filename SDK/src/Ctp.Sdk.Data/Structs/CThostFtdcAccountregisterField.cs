using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///客户开销户信息表
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcAccountregisterField
{
    ///<summary>
    ///交易日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeDay;
    ///<summary>
    ///银行编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行分支机构编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string BankBranchId;
    ///<summary>
    ///银行帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankAccount;
    ///<summary>
    ///期货公司编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///期货公司分支机构编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string BrokerBranchId;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///证件类型
    ///0:组织机构代码
    ///1:中国公民身份证
    ///2:军官证
    ///3:警官证
    ///4:士兵证
    ///5:户口簿
    ///6:护照
    ///7:台胞证
    ///8:回乡证
    ///9:营业执照号
    ///A:税务登记号/当地纳税Id
    ///B:港澳居民来往内地通行证
    ///C:台湾居民来往大陆通行证
    ///D:驾照
    ///F:当地社保Id
    ///G:当地身份证
    ///H:商业登记证
    ///I:港澳永久性居民身份证
    ///J:人行开户许可证
    ///K:外国人永久居留证
    ///L:资管产品备案函
    ///N:统一社会信用代码
    ///O:机构成立证明文件
    ///x:其他证件
    ///</summary>
    public IdCardTypeType IdCardType;
    ///<summary>
    ///证件号码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 51)]
    public string IdentifiedCardNo;
    ///<summary>
    ///客户姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 51)]
    public string CustomerName;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///开销户类别
    ///0:销户
    ///1:开户
    ///</summary>
    public OpenOrDestroyType OpenOrDestroy;
    ///<summary>
    ///签约日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string RegDate;
    ///<summary>
    ///解约日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OutDate;
    ///<summary>
    ///交易Id
    ///</summary>
    public int TId;
    ///<summary>
    ///客户类型
    ///0:自然人
    ///1:机构户
    ///</summary>
    public CustTypeType CustType;
    ///<summary>
    ///银行帐号类型
    ///1:银行存折
    ///2:储蓄卡
    ///3:信用卡
    ///</summary>
    public BankAccTypeType BankAccType;
    ///<summary>
    ///长客户姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 161)]
    public string LongCustomerName;
}
