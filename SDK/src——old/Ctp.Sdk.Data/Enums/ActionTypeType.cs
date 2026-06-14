namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个执行类型类型
/// </summary>
public enum ActionTypeType : byte
{
    /// <summary>
    ///执行
    /// </summary>
    Exec = (byte)'1',
    /// <summary>
    ///放弃
    /// </summary>
    Abandon = (byte)'2',
}
