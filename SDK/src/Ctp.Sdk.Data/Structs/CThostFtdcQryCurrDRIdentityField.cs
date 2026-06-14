using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询当前交易中心
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryCurrDRIdentityField
{
    ///<summary>
    ///交易中心代码
    ///</summary>
    public int DRIdentityId;
}
