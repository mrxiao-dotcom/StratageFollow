using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// SPBM期权合约保证金参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSPBMOptionParameterField
{
    /// <summary>
    /// 交易日
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    /// <summary>
    /// 品种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProdFamilyCode;
    /// <summary>
    /// 期货合约因子
    /// </summary>
    public int Cvf;
    /// <summary>
    /// 期权冲抵价格
    /// </summary>
    public double DownPrice;
    /// <summary>
    /// Delta值
    /// </summary>
    public double Delta;
    /// <summary>
    /// 卖方期权风险转换最低值
    /// </summary>
    public double SlimiDelta;
    /// <summary>
    /// 昨结算价
    /// </summary>
    public double PreSettlementPrice;
}
