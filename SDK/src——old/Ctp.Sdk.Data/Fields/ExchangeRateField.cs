using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 汇率
/// </summary>
public class ExchangeRateField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 源币种
    /// </summary>
    public string FromCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 源币种单位数量
    /// </summary>
    public double FromCurrencyUnit { get; set; }
    /// <summary>
    /// 目标币种
    /// </summary>
    public string ToCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 汇率
    /// </summary>
    public double ExchangeRate { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public ExchangeRateField()
    {
    }

    /// <summary>
    /// 从CThostFtdcExchangeRateField创建实例
    /// </summary>
    /// <param name="field">CThostFtdcExchangeRateField</param>
    public ExchangeRateField(CThostFtdcExchangeRateField field)
    {
        BrokerId = field.BrokerId;
        FromCurrencyId = field.FromCurrencyId;
        FromCurrencyUnit = field.FromCurrencyUnit;
        ToCurrencyId = field.ToCurrencyId;
        ExchangeRate = field.ExchangeRate;
    }
}
