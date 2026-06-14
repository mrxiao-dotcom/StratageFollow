using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS品种内风险对冲参数查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRCAMSIntraParameterField
{
    /// <summary>
    /// 产品组合代码
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProductId;
}
