using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 查询组合优惠比例
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryCombPromotionParamField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;

    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
