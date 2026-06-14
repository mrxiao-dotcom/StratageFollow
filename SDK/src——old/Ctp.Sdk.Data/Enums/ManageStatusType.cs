namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个存管状态类型
/// </summary>
public enum ManageStatusType : byte
{
    /// <summary>
    ///指定存管
    /// </summary>
    Point = (byte)'0',
    /// <summary>
    ///预指定
    /// </summary>
    PrePoint = (byte)'1',
    /// <summary>
    ///撤销指定
    /// </summary>
    CancelPoint = (byte)'2',
}
