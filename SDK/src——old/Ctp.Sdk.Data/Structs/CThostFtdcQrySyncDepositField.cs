using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询出入金流水
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySyncDepositField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///出入金流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 15)]
    public string DepositSeqNo;
}
