using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询签约银行请求
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryContractBankField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///银行代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行分中心代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string BankBrchId;
}
