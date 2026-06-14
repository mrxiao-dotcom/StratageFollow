using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///用户发出获取安全安全登陆方法回复
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspUserAuthMethodField
{
    /// <summary>
    /// 当前可以用的认证模式
    /// </summary>
    public int UsableAuthMethod;
}
