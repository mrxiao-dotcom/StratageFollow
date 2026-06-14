using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司交易算法
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerTradingAlgosField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///持仓处理算法编号
    ///1:基本
    ///2:大连商品交易所
    ///3:郑州商品交易所
    ///</summary>
    public HandlePositionAlgoIdType HandlePositionAlgoId;
    ///<summary>
    ///寻找保证金率算法编号
    ///1:基本
    ///2:大连商品交易所
    ///3:郑州商品交易所
    ///</summary>
    public FindMarginRateAlgoIdType FindMarginRateAlgoId;
    ///<summary>
    ///资金处理算法编号
    ///1:基本
    ///2:大连商品交易所
    ///3:郑州商品交易所
    ///</summary>
    public HandleTradingAccountAlgoIdType HandleTradingAccountAlgoId;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
