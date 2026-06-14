using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///管理用户功能权限
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSuperUserFunctionField
{
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///功能代码
    ///</summary>
    public FunctionCodeType FunctionCode;
}
