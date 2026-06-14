using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS空头期权风险调整参数查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRCAMSShortOptAdjustParamField
{
    /// <summary>
    /// 产品组合代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProductId;
}
