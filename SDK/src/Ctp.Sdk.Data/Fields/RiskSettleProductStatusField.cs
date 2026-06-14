using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 风险品种
/// </summary>
public class RiskSettleProductStatusField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 产品编号
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 产品结算状态
    /// </summary>
    public ProductStatusType ProductStatus { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public RiskSettleProductStatusField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="riskSettleProductStatus"></param>
    public RiskSettleProductStatusField(CThostFtdcRiskSettleProductStatusField riskSettleProductStatus)
    {
        ExchangeId = riskSettleProductStatus.ExchangeId;
        ProductId = riskSettleProductStatus.ProductId;
        ProductStatus = riskSettleProductStatus.ProductStatus;
    }
}
