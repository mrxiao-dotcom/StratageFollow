namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个数据归档状态类型
/// </summary>
public enum SaveStatusType : byte
{
    /// <summary>
    ///归档未完成
    /// </summary>
    UnSaveData = (byte)'0',
    /// <summary>
    ///归档完成
    /// </summary>
    SaveDatad = (byte)'1',
}
