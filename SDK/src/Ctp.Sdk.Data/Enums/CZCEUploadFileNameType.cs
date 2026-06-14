namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个郑商所结算文件名类型
/// </summary>
public enum CZCEUploadFileNameType : byte
{
    /// <summary>
    ///^\d{8}_zz_\d{4}
    /// </summary>
    O = (byte)'O',
    /// <summary>
    ///^\d{8}成交表
    /// </summary>
    T = (byte)'T',
    /// <summary>
    ///^\d{8}单腿持仓表new
    /// </summary>
    P = (byte)'P',
    /// <summary>
    ///^\d{8}非平仓了结表
    /// </summary>
    N = (byte)'N',
    /// <summary>
    ///^\d{8}平仓表
    /// </summary>
    L = (byte)'L',
    /// <summary>
    ///^\d{8}资金表
    /// </summary>
    F = (byte)'F',
    /// <summary>
    ///^\d{8}组合持仓表
    /// </summary>
    C = (byte)'C',
    /// <summary>
    ///^\d{8}保证金参数表
    /// </summary>
    M = (byte)'M',
}
