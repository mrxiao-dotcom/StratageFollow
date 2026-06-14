using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询转帐银行
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryTransferBankField
{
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
