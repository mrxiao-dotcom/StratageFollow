namespace Trade.Client.Core.Enums;

/// <summary>
/// 表示CTP账号的登录状态这些
/// </summary>
public enum TradeClientStatus
{
    /// <summary>
    /// 默认空状态
    /// </summary>
    None = 0,
    /// <summary>
    /// 心跳超时
    /// </summary>
    TimeOut = 1,
    /// <summary>
    ///     账号正在连接
    /// </summary>
    Connecting = 2,
    /// <summary>
    ///     账号连接成功
    /// </summary>
    Connected = 4,
    /// <summary>
    ///     账号断开连接
    /// </summary>
    Disconnected = 8,
    /// <summary>
    ///     账号正在进行认证
    /// </summary>
    Authenticating = 16,
    /// <summary>
    ///     账号认证成功
    /// </summary>
    Authenticated = 32,
    /// <summary>
    ///     账号认证失败
    /// </summary>
    AuthenticateFail = 64,
    /// <summary>
    ///     账号正在进行登录
    /// </summary>
    Logining = 128,
    /// <summary>
    ///     账号登录成功
    /// </summary>
    Logined = 256,
    /// <summary>
    ///     账号登录失败
    /// </summary>
    LoginFail = 512,
    /// <summary>
    ///     账号退出登录
    /// </summary>
    Logout = 1024
}
