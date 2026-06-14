namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算单生成状态类型
/// </summary>
public enum BillGenStatusType : byte
{
    /// <summary>
    ///未生成
    /// </summary>
    None = (byte)'0',
    /// <summary>
    ///生成中
    /// </summary>
    NoGenerated = (byte)'1',
    /// <summary>
    ///已生成
    /// </summary>
    Generated = (byte)'2',
}
