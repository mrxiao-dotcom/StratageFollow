namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期权行权后是否保留期货头寸的标记类型
/// </summary>
public enum ExecOrderPositionFlagType : byte
{
    /// <summary>
    ///保留
    /// </summary>
    Reserve = (byte)'0',
    /// <summary>
    ///不保留
    /// </summary>
    UnReserve = (byte)'1',
}
