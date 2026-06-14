using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 客户端认证响应
/// </summary>
public class RspAuthenticateField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 用户端产品信息
    /// </summary>
    public string UserProductInfo { get; set; } = string.Empty;
    /// <summary>
    /// App代码
    /// </summary>
    public string AppId { get; set; } = string.Empty;
    /// <summary>
    /// App类型
    /// </summary>
    public AppTypeType AppType { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public RspAuthenticateField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="rspAuthenticateField"></param>
    public RspAuthenticateField(CThostFtdcRspAuthenticateField rspAuthenticateField)
    {
        BrokerId = rspAuthenticateField.BrokerId;
        UserId = rspAuthenticateField.UserId;
        UserProductInfo = rspAuthenticateField.UserProductInfo;
        AppId = rspAuthenticateField.AppId;
        AppType = rspAuthenticateField.AppType;
    }
}
