namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个文件状态类型
/// </summary>
public enum FileUploadStatusType : byte
{
    /// <summary>
    ///上传成功
    /// </summary>
    SucceedUpload = (byte)'1',
    /// <summary>
    ///上传失败
    /// </summary>
    FailedUpload = (byte)'2',
    /// <summary>
    ///导入成功
    /// </summary>
    SucceedLoad = (byte)'3',
    /// <summary>
    ///导入部分成功
    /// </summary>
    PartSucceedLoad = (byte)'4',
    /// <summary>
    ///导入失败
    /// </summary>
    FailedLoad = (byte)'5',
}
