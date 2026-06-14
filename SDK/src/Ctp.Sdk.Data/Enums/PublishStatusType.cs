namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个发布状态类型
/// </summary>
public enum PublishStatusType : byte
{
    /// <summary>
    ///未发布
    /// </summary>
    None = (byte)'1',
    /// <summary>
    ///正在发布
    /// </summary>
    Publishing = (byte)'2',
    /// <summary>
    ///已发布
    /// </summary>
    Published = (byte)'3',
}
