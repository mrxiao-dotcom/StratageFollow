using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 风险结算产品查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRiskSettleProductStatusField
{
    ///<summary>
    ///产品代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;
}
