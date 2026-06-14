using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///合约手续费率
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInstrumentCommissionRateField
{
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///投资者范围
    ///</summary>
    public InvestorRangeType InvestorRange;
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
    ///开仓手续费率
    ///</summary>
    public double OpenRatioByMoney;
    ///<summary>
    ///开仓手续费
    ///</summary>
    public double OpenRatioByVolume;
    ///<summary>
    ///平仓手续费率
    ///</summary>
    public double CloseRatioByMoney;
    ///<summary>
    ///平仓手续费
    ///</summary>
    public double CloseRatioByVolume;
    ///<summary>
    ///平今手续费率
    ///</summary>
    public double CloseTodayRatioByMoney;
    ///<summary>
    ///平今手续费
    ///</summary>
    public double CloseTodayRatioByVolume;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///业务类型
    ///</summary>
    public BizTypeType BizType;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
