namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个申请状态类型
/// </summary>
public enum ApplyStatusIdType : byte
{
    /// <summary>
    ///未补全
    /// </summary>
    NoComplete = (byte)'1',
    /// <summary>
    ///已提交
    /// </summary>
    Submited = (byte)'2',
    /// <summary>
    ///已审核
    /// </summary>
    Checked = (byte)'3',
    /// <summary>
    ///已拒绝
    /// </summary>
    Refused = (byte)'4',
    /// <summary>
    ///已删除
    /// </summary>
    Deleted = (byte)'5',
}
