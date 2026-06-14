using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 组合腿信息查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryCombLegField
{
    /// <summary>
    /// 单腿合约代码
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string LegInstrumentId;
}
