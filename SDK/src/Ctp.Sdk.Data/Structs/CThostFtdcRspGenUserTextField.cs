using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 短信验证码生成的回复
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspGenUserTextField
{
    /// <summary>
    /// 短信验证码序号
    /// </summary>
    public int UserTextSeq;
}
