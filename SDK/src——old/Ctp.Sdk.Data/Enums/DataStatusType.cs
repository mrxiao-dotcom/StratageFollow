namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个反洗钱审核表数据状态类型
/// </summary>
public enum DataStatusType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    ///已删除
    /// </summary>
    Deleted = (byte)'1',
}
