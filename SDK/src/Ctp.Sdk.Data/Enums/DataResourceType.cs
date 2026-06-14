namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个数据来源类型
/// </summary>
public enum DataResourceType : byte
{
    /// <summary>
    ///本系统
    /// </summary>
    Settle = (byte)'1',
    /// <summary>
    ///交易所
    /// </summary>
    Exchange = (byte)'2',
    /// <summary>
    ///报送数据
    /// </summary>
    CSRC = (byte)'3',
}
