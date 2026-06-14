using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS跨品种风险折抵参数查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRCAMSInterParameterField
{
    ///商品群代码
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductGroupId;
    ///产品组合代码1
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProduct1;
    ///产品组合代码2
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProduct2;
}
