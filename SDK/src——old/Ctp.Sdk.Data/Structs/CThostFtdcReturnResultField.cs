using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///返回结果
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcReturnResultField
{
    ///<summary>
    ///返回代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string ReturnCode;
    ///<summary>
    ///返回码描述
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
    public string DescrInfoForReturnCode;
}
