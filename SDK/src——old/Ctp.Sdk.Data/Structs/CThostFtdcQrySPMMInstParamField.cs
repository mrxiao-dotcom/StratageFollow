using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// SPMM合约参数查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySPMMInstParamField
{
    /// <summary>
    /// 合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
