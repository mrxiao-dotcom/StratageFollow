namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个产品类型类型
/// </summary>
public enum ProductClassType : byte
{
    /// <summary>
    ///期货
    /// </summary>
    Futures = (byte)'1',
    /// <summary>
    ///期货期权
    /// </summary>
    Options = (byte)'2',
    /// <summary>
    ///组合
    /// </summary>
    Combination = (byte)'3',
    /// <summary>
    ///即期
    /// </summary>
    Spot = (byte)'4',
    /// <summary>
    ///期转现
    /// </summary>
    EFP = (byte)'5',
    /// <summary>
    ///现货期权
    /// </summary>
    SpotOption = (byte)'6',
    /// <summary>
    /// TAS合约
    /// </summary>
    Tas = (byte)'7',
    /// <summary>
    /// 金属指数
    /// </summary>
    MI = (byte)'I',
}
