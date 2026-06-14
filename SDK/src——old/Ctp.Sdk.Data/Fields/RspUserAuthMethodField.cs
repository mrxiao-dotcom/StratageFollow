using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户发出获取安全安全登陆方法回复
/// </summary>
public class RspUserAuthMethodField
{
    /// <summary>
    /// 当前可以用的认证模式
    /// </summary>
    public int UsableAuthMethod { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public RspUserAuthMethodField() { }

    /// <summary>
    /// 构造方法
    /// </summary>
    /// <param name="rspUserAuthMethod"></param>
    public RspUserAuthMethodField(CThostFtdcRspUserAuthMethodField rspUserAuthMethod)
    {
        UsableAuthMethod = rspUserAuthMethod.UsableAuthMethod;
    }
}
