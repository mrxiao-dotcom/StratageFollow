namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个平仓处理类型类型
/// </summary>
public enum CloseDealTypeType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    ///投机平仓优先
    /// </summary>
    SpecFirst = (byte)'1',
}
