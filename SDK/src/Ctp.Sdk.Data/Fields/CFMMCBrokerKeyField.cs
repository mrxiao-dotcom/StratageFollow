using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 保证金监管系统经纪公司密钥
/// </summary>
public class CFMMCBrokerKeyField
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
    /// 密钥生成日期
    /// </summary>
    public string CreateDate { get; set; } = string.Empty;
    /// <summary>
    /// 密钥生成时间
    /// </summary>
    public string CreateTime { get; set; } = string.Empty;
    /// <summary>
    /// 密钥编号
    /// </summary>
    public int KeyId { get; set; }
    /// <summary>
    /// 动态密钥
    /// </summary>
    public string CurrentKey { get; set; } = string.Empty;
    /// <summary>
    /// 动态密钥类型
    /// </summary>
    public CFMMCKeyKindType KeyKind { get; set; }
}
