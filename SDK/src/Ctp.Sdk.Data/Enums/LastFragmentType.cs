namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个最后分片标志类型
/// </summary>
public enum LastFragmentType : byte
{
    /// <summary>
    ///是最后分片
    /// </summary>
    Yes = (byte)'0',
    /// <summary>
    ///不是最后分片
    /// </summary>
    No = (byte)'1',
}
