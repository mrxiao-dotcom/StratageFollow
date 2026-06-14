namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算配置等级类型
/// </summary>
public enum SettleManagerLevelType : byte
{
    /// <summary>
    ///必要
    /// </summary>
    Must = (byte)'1',
    /// <summary>
    ///警告
    /// </summary>
    Alarm = (byte)'2',
    /// <summary>
    ///提示
    /// </summary>
    Prompt = (byte)'3',
    /// <summary>
    ///不检查
    /// </summary>
    Ignore = (byte)'4',
}
