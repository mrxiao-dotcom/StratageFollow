namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个大商所结算文件名类型
/// </summary>
public enum DCEUploadFileNameType : byte
{
    /// <summary>
    ///^\d{8}_dl_\d{3}
    /// </summary>
    O = (byte)'O',
    /// <summary>
    ///^\d{8}_成交表
    /// </summary>
    T = (byte)'T',
    /// <summary>
    ///^\d{8}_持仓表
    /// </summary>
    P = (byte)'P',
    /// <summary>
    ///^\d{8}_资金结算表
    /// </summary>
    F = (byte)'F',
    /// <summary>
    ///^\d{8}_优惠组合持仓明细表
    /// </summary>
    C = (byte)'C',
    /// <summary>
    ///^\d{8}_持仓明细表
    /// </summary>
    D = (byte)'D',
    /// <summary>
    ///^\d{8}_保证金参数表
    /// </summary>
    M = (byte)'M',
    /// <summary>
    ///^\d{8}_期权执行表
    /// </summary>
    S = (byte)'S',
}
