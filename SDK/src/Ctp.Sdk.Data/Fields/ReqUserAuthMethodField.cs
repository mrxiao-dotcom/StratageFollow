using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户发出获取安全安全登陆方法请求
/// </summary>
public class ReqUserAuthMethodField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public CThostFtdcReqUserAuthMethodField GetMapField()
    {
        return new CThostFtdcReqUserAuthMethodField
        {
            TradingDay = TradingDay,
            BrokerId = BrokerId,
            UserId = UserId
        };
    }
}
