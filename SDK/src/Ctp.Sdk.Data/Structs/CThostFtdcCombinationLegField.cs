using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///组合交易合约的单腿
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCombinationLegField
{
    ///<summary>
    ///组合合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string CombInstrumentId;
    ///<summary>
    ///单腿编号
    ///</summary>
    public int LegId;
    ///<summary>
    ///单腿合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string LegInstrumentId;
    ///<summary>
    ///买卖方向
    ///</summary>
    public DirectionType Direction;
    ///<summary>
    ///单腿乘数
    ///</summary>
    public int LegMultiple;
    ///<summary>
    ///派生层数
    ///</summary>
    public int ImplyLevel;
}
