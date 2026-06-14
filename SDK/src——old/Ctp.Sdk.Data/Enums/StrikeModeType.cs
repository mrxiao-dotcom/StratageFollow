namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个执行方式类型
/// </summary>
public enum StrikeModeType : byte
{
    /// <summary>
    ///欧式
    /// </summary>
    Continental = (byte)'0',
    /// <summary>
    ///美式
    /// </summary>
    American = (byte)'1',
    /// <summary>
    ///百慕大
    /// </summary>
    Bermuda = (byte)'2',
}
