using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///换汇可提冻结
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSyncDelaySwapFrozenField
{
    ///<summary>
    ///换汇流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 15)]
    public string DelaySwapSeqNo;
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///源币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string FromCurrencyId;
    ///<summary>
    ///源剩余换汇额度(可提冻结)
    ///</summary>
    public double FromRemainSwap;
    ///<summary>
    ///是否手工换汇
    ///</summary>
    public int IsManualSwap;
}
