namespace Ctp.Sdk.Data.Enums;
/// <summary>
/// 一个特殊持仓明细标识类型
/// </summary>
public enum SpecPosiTypeType : byte
{
    /// <summary>
    /// 普通持仓明细
    /// </summary>
    Common = (byte)'#',
    /// <summary>
    /// TAS合约成交产生的标的合约持仓明细
    /// </summary>
    Tas = (byte)'0'
}
