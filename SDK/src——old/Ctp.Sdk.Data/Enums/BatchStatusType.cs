namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个处理状态类型
/// </summary>
public enum BatchStatusType : byte
{
    /// <summary>
    ///未上传
    /// </summary>
    NoUpload = (byte)'1',
    /// <summary>
    ///已上传
    /// </summary>
    Uploaded = (byte)'2',
    /// <summary>
    ///审核失败
    /// </summary>
    Failed = (byte)'3',
}
