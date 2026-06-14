namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个特有信息类型类型
/// </summary>
public enum QuestionTypeType : byte
{
    /// <summary>
    ///单选
    /// </summary>
    Radio = (byte)'1',
    /// <summary>
    ///多选
    /// </summary>
    Option = (byte)'2',
    /// <summary>
    ///填空
    /// </summary>
    Blank = (byte)'3',
}
