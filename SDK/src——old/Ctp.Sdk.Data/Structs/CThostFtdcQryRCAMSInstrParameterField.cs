using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS同合约风险对冲参数查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRCAMSInstrParameterField
{
    /// <summary>
    /// 产品代码
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductId;
}
