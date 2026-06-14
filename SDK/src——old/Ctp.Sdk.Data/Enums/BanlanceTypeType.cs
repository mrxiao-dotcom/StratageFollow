namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个余额类型类型
/// </summary>
public enum BanlanceTypeType : byte
{
    /// <summary>
    ///当前余额
    /// </summary>
    CurrentMoney = (byte)'0',
    /// <summary>
    ///可用余额
    /// </summary>
    UsableMoney = (byte)'1',
    /// <summary>
    ///可取余额
    /// </summary>
    FetchableMoney = (byte)'2',
    /// <summary>
    ///冻结余额
    /// </summary>
    FreezeMoney = (byte)'3',
}
