namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个货币质押方向类型
/// </summary>
public enum FundMortDirectionEnType : byte
{
    /// <summary>
    ///Pledge
    /// </summary>
    In = (byte)'1',
    /// <summary>
    ///Redemption
    /// </summary>
    Out = (byte)'2',
}
