using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///延时换汇同步
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSyncDelaySwapField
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
    ///源金额
    ///</summary>
    public double FromAmount;
    ///<summary>
    ///源换汇冻结金额(可用冻结)
    ///</summary>
    public double FromFrozenSwap;
    ///<summary>
    ///源剩余换汇额度(可提冻结)
    ///</summary>
    public double FromRemainSwap;
    ///<summary>
    ///目标币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string ToCurrencyId;
    ///<summary>
    ///目标金额
    ///</summary>
    public double ToAmount;
    ///<summary>
    ///是否手工换汇
    ///</summary>
    public int IsManualSwap;
    ///<summary>
    ///是否将所有外币的剩余换汇额度设置为0
    ///</summary>
    public int IsAllRemainSetZero;
}
