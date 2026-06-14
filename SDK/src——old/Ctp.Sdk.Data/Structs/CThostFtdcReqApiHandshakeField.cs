using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///api握手请求
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcReqApiHandshakeField
{
    ///<summary>
    ///api与front通信密钥版本号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string CryptoKeyVersion;
}
