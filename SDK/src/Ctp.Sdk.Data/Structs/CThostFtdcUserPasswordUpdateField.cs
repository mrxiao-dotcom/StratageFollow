using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///用户口令变更
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcUserPasswordUpdateField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///原来的口令
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string OldPassword;
    ///<summary>
    ///新的口令
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string NewPassword;
}
