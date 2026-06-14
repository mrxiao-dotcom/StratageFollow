namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报单来源类型
/// </summary>
public enum OrderSourceType : byte
{
    /// <summary>
    ///来自参与者
    /// </summary>
    Participant = (byte)'0',
    /// <summary>
    ///来自管理员
    /// </summary>
    Administrator = (byte)'1'
}
