using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///front发给api的握手回复
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspApiHandshakeField
{
    ///<summary>
    ///握手回复数据长度
    ///</summary>
    public int FrontHandshakeDataLen;
    ///<summary>
    ///握手回复数据
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 301)]
    public string FrontHandshakeData;
    ///<summary>
    ///API认证是否开启
    ///</summary>
    public int IsApiAuthEnabled;
}
