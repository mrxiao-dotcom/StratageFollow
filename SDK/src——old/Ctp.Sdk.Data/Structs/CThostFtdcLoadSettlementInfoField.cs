using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///装载结算信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcLoadSettlementInfoField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
}
