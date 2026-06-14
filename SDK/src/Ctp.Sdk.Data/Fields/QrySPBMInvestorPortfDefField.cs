using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者套餐选择查询
/// </summary>
public class QrySPBMInvestorPortfDefField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQrySPBMInvestorPortfDefField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQrySPBMInvestorPortfDefField对象</returns>
    public CThostFtdcQrySPBMInvestorPortfDefField GetMapField()
    {
        return new CThostFtdcQrySPBMInvestorPortfDefField
        {
            ExchangeId = ExchangeId,
            BrokerId = BrokerId,
            InvestorId = InvestorId
        };
    }
}
