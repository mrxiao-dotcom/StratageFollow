using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// SPMM产品参数查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySPMMProductParamField
{
    /// <summary>
    /// 产品代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;
}
