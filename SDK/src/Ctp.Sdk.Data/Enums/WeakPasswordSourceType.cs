namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个弱密码来源类型
/// </summary>
public enum WeakPasswordSourceType : byte
{
    /// <summary>
    ///弱密码库
    /// </summary>
    Lib = (byte)'1',
    /// <summary>
    ///手工录入
    /// </summary>
    Manual = (byte)'2',
}
