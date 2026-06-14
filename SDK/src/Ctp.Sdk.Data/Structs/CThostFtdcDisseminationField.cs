using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///信息分发
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcDisseminationField
{
    ///<summary>
    ///序列系列号
    ///</summary>
    public short SequenceSeries;
    ///<summary>
    ///序列号
    ///</summary>
    public int SequenceNo;
}
