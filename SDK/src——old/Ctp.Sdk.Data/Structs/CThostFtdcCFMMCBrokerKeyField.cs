using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///保证金监管系统经纪公司密钥
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCFMMCBrokerKeyField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///经纪公司统一编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ParticipantId;
    ///<summary>
    ///密钥生成日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CreateDate;
    ///<summary>
    ///密钥生成时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CreateTime;
    ///<summary>
    ///密钥编号
    ///</summary>
    public int KeyId;
    ///<summary>
    ///动态密钥
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string CurrentKey;
    ///<summary>
    ///动态密钥类型
    ///</summary>
    public CFMMCKeyKindType KeyKind;
}
