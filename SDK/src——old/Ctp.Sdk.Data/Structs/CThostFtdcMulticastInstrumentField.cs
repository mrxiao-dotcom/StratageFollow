using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///MulticastInstrument
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMulticastInstrumentField
{
    ///<summary>
    ///主题号
    ///</summary>
    public int TopicId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///合约编号
    ///</summary>
    public int InstrumentNo;
    ///<summary>
    ///基准价
    ///</summary>
    public double CodePrice;
    ///<summary>
    ///合约数量乘数
    ///</summary>
    public int VolumeMultiple;
    ///<summary>
    ///最小变动价位
    ///</summary>
    public double PriceTick;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
