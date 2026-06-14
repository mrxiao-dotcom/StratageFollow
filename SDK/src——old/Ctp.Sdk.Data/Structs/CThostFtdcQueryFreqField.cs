using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询频率，每秒查询比数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQueryFreqField
{
    ///<summary>
    ///查询频率
    ///</summary>
    public int QueryFreq;
}
