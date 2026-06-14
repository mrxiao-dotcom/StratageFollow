using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// RULE品种内对锁仓折扣参数查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRULEIntraParameterField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 品种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProdFamilyCode;
}
