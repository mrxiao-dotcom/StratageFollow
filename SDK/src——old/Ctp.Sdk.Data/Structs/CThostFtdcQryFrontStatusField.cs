using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询前置状态
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryFrontStatusField
{
    ///<summary>
    ///前置编号
    ///</summary>
    public int FrontId;
}
