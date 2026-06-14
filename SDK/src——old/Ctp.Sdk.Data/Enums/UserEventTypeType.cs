namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个用户事件类型类型
/// </summary>
public enum UserEventTypeType : byte
{
    /// <summary>
    ///登录
    /// </summary>
    Login = (byte)'1',
    /// <summary>
    ///登出
    /// </summary>
    Logout = (byte)'2',
    /// <summary>
    ///交易成功
    /// </summary>
    Trading = (byte)'3',
    /// <summary>
    ///交易失败
    /// </summary>
    TradingError = (byte)'4',
    /// <summary>
    ///修改密码
    /// </summary>
    UpdatePassword = (byte)'5',
    /// <summary>
    ///客户端认证
    /// </summary>
    Authenticate = (byte)'6',
    /// <summary>
    ///其他
    /// </summary>
    Other = (byte)'9',
}
