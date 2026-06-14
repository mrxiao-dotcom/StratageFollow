using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 请求查询保证金监管系统经纪公司资金账户密钥
/// </summary>
public class QryCFMMCTradingAccountKeyField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryCFMMCTradingAccountKeyField GetMapField()
    {
        return new CThostFtdcQryCFMMCTradingAccountKeyField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId
        };
    }
}
