using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户登录应答
/// </summary>
public class RspUserLoginField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 登录成功时间
    /// </summary>
    public string LoginTime { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 交易系统名称
    /// </summary>
    public string SystemName { get; set; } = string.Empty;
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 最大报单引用
    /// </summary>
    public string MaxOrderRef { get; set; } = string.Empty;
    /// <summary>
    /// 上期所时间
    /// </summary>
    public string SHFETime { get; set; } = string.Empty;
    /// <summary>
    /// 大商所时间
    /// </summary>
    public string DCETime { get; set; } = string.Empty;
    /// <summary>
    /// 郑商所时间
    /// </summary>
    public string CZCETime { get; set; } = string.Empty;
    /// <summary>
    /// 中金所时间
    /// </summary>
    public string FFEXTime { get; set; } = string.Empty;
    /// <summary>
    /// 能源中心时间
    /// </summary>
    public string INETime { get; set; } = string.Empty;
    /// <summary>
    /// 后台版本信息
    /// </summary>
    public string SysVersion { get; set; } = string.Empty;
    /// <summary>
    /// 广期所时间
    /// </summary>
    public string GFEXTime { get; set; } = string.Empty;

    /// <summary>
    ///  构造函数
    /// </summary>
    public RspUserLoginField() { }

    /// <summary>
    /// 构造函数,数据转换
    /// </summary>
    /// <param name="userLogin"></param>
    public RspUserLoginField(CThostFtdcRspUserLoginField userLogin)
    {
        TradingDay = userLogin.TradingDay;
        LoginTime = userLogin.LoginTime;
        BrokerId = userLogin.BrokerId;
        UserId = userLogin.UserId;
        SystemName = userLogin.SystemName;
        FrontId = userLogin.FrontId;
        SessionId = userLogin.SessionId;
        MaxOrderRef = userLogin.MaxOrderRef;
        SHFETime = userLogin.SHFETime;
        DCETime = userLogin.DCETime;
        CZCETime = userLogin.CZCETime;
        FFEXTime = userLogin.FFEXTime;
        INETime = userLogin.INETime;
        SysVersion = userLogin.SysVersion;
        GFEXTime = userLogin.GFEXTime;
    }
}
