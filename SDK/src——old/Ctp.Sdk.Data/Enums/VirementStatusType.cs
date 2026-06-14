namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银行帐户类型类型
/// </summary>
public enum VirementStatusType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Natural = (byte)'0',
    /// <summary>
    ///销户
    /// </summary>
    Canceled = (byte)'9',
}
