using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS产品组合信息查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRCAMSCombProductInfoField
{
    /// <summary>
    /// 产品代码
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductId;
    /// <summary>
    /// 商品组代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProductId;
    /// <summary>
    /// 商品群代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductGroupId;
}
