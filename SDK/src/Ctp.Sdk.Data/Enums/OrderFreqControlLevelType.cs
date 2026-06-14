namespace Ctp.Sdk.Data.Enums;
/// <summary>
/// 一个报单频率控制粒度类型
/// </summary>
public enum OrderFreqControlLevelType : byte
{
    /// <summary>
    /// 不控制
    /// </summary>
    None = (byte)'0',
    /// <summary>
    /// 产品级别
    /// </summary>
    Product = (byte)'1',
    /// <summary>
    /// 合约级别
    /// </summary>
    Inst = (byte)'2',
}
