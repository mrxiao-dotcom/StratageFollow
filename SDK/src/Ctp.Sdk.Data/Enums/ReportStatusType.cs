namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报表数据生成状态类型
/// </summary>
public enum ReportStatusType : byte
{
    /// <summary>
    ///未生成报表数据
    /// </summary>
    NoCreate = (byte)'0',
    /// <summary>
    ///报表数据生成中
    /// </summary>
    Create = (byte)'1',
    /// <summary>
    ///已生成报表数据
    /// </summary>
    Created = (byte)'2',
    /// <summary>
    ///生成报表数据失败
    /// </summary>
    CreateFail = (byte)'3',
}
