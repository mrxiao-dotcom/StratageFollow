using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 组合腿信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCombLegField
{
    /// <summary>
    /// 组合合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string CombInstrumentId;
    /// <summary>
    /// 单腿编号
    /// </summary>
    public int LegId;
    /// <summary>
    /// 单腿合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string LegInstrumentId;
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction;
    /// <summary>
    /// 单腿乘数
    /// </summary>
    public int LegMultiple;
    /// <summary>
    /// 派生层数
    /// </summary>
    public int ImplyLevel;
}
