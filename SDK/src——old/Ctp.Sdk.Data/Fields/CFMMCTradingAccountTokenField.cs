namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 监控中心用户令牌
/// </summary>
public class CFMMCTradingAccountTokenField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司统一编码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 密钥编号
    /// </summary>
    public int KeyId { get; set; }
    /// <summary>
    /// 动态令牌
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
