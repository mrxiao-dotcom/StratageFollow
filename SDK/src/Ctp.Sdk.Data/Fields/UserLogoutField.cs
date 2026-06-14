using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户登出请求
/// </summary>
public class UserLogoutField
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
    /// 构造函数
    /// </summary>
    public UserLogoutField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="userLogout"></param>
    public UserLogoutField(CThostFtdcUserLogoutField userLogout)
    {
        BrokerId = userLogout.BrokerId;
        UserId = userLogout.UserId;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public CThostFtdcUserLogoutField GetMapField()
    {
        return new CThostFtdcUserLogoutField
        {
            BrokerId = BrokerId,
            UserId = UserId
        };
    }
}
