using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 管理用户功能权限
/// </summary>
public class SuperUserFunctionField
{
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 功能代码
    /// </summary>
    public FunctionCodeType FunctionCode { get; set; }
}
