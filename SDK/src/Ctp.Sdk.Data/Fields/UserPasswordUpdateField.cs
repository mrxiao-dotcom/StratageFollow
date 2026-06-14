using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户口令变更
/// </summary>
public class UserPasswordUpdateField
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
    /// 原来的口令
    /// </summary>
    public string OldPassword { get; set; } = string.Empty;
    /// <summary>
    /// 新的口令
    /// </summary>
    public string NewPassword { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public UserPasswordUpdateField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public UserPasswordUpdateField(CThostFtdcUserPasswordUpdateField userPasswordUpdate)
    {
        BrokerId = userPasswordUpdate.BrokerId;
        UserId = userPasswordUpdate.UserId;
        OldPassword = userPasswordUpdate.OldPassword;
        NewPassword = userPasswordUpdate.NewPassword;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcUserPasswordUpdateField GetMapField()
    {
        return new CThostFtdcUserPasswordUpdateField()
        {
            BrokerId = BrokerId,
            UserId = UserId,
            OldPassword = OldPassword,
            NewPassword = NewPassword,
        };
    }
}
