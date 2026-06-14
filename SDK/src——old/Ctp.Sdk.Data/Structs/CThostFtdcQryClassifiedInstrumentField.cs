using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 查询分类合约
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryClassifiedInstrumentField
{
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;

    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;

    ///<summary>
    /// 合约在交易所的代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeInstId;

    ///<summary>
    /// 产品代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;

    ///<summary>
    /// 合约交易状态
    /// </summary>
    public TradingTypeType TradingType;

    ///<summary>
    /// 合约分类类型
    /// </summary>
    public ClassTypeType ClassType;
}
