using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///浮动盈亏算法
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcPositionProfitAlgorithmField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///盈亏算法
    ///</summary>
    public AlgorithmType Algorithm;
    ///<summary>
    ///备注
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 161)]
    public string Memo;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
}
