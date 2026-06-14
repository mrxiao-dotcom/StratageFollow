using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 风险品种
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRiskSettleProductStatusField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 产品编号
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;
    /// <summary>
    /// 产品结算状态
    /// </summary>
    public ProductStatusType ProductStatus;
}
