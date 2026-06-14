using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///灾备交易转换报文
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcDRTransferField
{
    ///<summary>
    ///原交易中心代码
    ///</summary>
    public int OrigDRIdentityId;
    ///<summary>
    ///目标交易中心代码
    ///</summary>
    public int DestDRIdentityId;
    ///<summary>
    ///原应用单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string OrigBrokerId;
    ///<summary>
    ///目标易用单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string DestBrokerId;
}
