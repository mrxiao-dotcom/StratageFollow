using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///当前银期所属交易中心
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCurrTransferIdentityField
{
    ///<summary>
    ///交易中心代码
    ///</summary>
    public int IdentityId;
}
