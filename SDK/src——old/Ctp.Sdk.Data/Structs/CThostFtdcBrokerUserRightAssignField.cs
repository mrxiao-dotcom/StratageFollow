using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经济公司是否有在本标示的交易权限
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerUserRightAssignField
{
    ///<summary>
    ///应用单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///交易中心代码
    ///</summary>
    public int DRIdentityId;
    ///<summary>
    ///能否交易
    ///</summary>
    public int Tradeable;
}
