using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///api给front的验证key的请求
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcReqVerifyApiKeyField
{
    ///<summary>
    ///握手回复数据长度
    ///</summary>
    public int ApiHandshakeDataLen;
    ///<summary>
    ///握手回复数据
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 301)]
    public string ApiHandshakeData;
}
