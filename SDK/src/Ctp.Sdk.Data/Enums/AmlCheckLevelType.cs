namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个审核级别类型
/// </summary>
public enum AmlCheckLevelType : byte
{
    /// <summary>
    ///零级审核
    /// </summary>
    CheckLevel0 = (byte)'0',
    /// <summary>
    ///一级审核
    /// </summary>
    CheckLevel1 = (byte)'1',
    /// <summary>
    ///二级审核
    /// </summary>
    CheckLevel2 = (byte)'2',
    /// <summary>
    ///三级审核
    /// </summary>
    CheckLevel3 = (byte)'3',
}
