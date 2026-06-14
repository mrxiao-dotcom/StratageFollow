namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 返回结果
/// </summary>
public class ReturnResultField
{
    /// <summary>
    /// 返回代码
    /// </summary>
    public string ReturnCode { get; set; } = string.Empty;
    /// <summary>
    /// 返回码描述
    /// </summary>
    public string DescrInfoForReturnCode { get; set; } = string.Empty;
}
