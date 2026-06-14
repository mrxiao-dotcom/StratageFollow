using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///QryMulticastInstrument
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryMulticastInstrumentField
{
    ///<summary>
    ///主题号
    ///</summary>
    public int TopicId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    /// <summary>
    /// 合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
