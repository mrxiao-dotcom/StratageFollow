using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///转帐银行
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferBankField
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
    ///<summary>
    ///银行名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 101)]
    public string BankName;
    ///<summary>
    ///是否活跃
    ///</summary>
    public int IsActive;
}
