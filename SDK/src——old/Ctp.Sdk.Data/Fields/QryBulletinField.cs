namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询交易所公告
/// </summary>
public class QryBulletinField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 公告编号
    /// </summary>
    public int BulletinId { get; set; }
    /// <summary>
    /// 序列号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 公告类型
    /// </summary>
    public string NewsType { get; set; } = string.Empty;
    /// <summary>
    /// 紧急程度
    /// </summary>
    public char NewsUrgency { get; set; }
}
