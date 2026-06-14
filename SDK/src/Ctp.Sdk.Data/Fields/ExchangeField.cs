using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所
/// </summary>
public class ExchangeField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所名称
    /// </summary>
    public string ExchangeName { get; set; } = string.Empty;
    /// <summary>
    /// 交易所属性
    /// </summary>
    public ExchangePropertyType ExchangeProperty { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public ExchangeField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public ExchangeField(CThostFtdcExchangeField exchange)
    {
        ExchangeId = exchange.ExchangeId;
        ExchangeName = exchange.ExchangeName;
        ExchangeProperty = exchange.ExchangeProperty;
    }
}
