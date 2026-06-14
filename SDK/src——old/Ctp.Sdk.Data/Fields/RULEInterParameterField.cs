using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RULE跨品种抵扣参数
/// </summary>
public class RULEInterParameterField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 优先级
    /// </summary>
    public int SpreadId { get; set; }
    /// <summary>
    /// 品种间对锁仓费率折扣比例
    /// </summary>
    public double InterRate { get; set; }
    /// <summary>
    /// 第一个腿构成品种
    /// </summary>
    public string Leg1ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 第二个腿构成品种
    /// </summary>
    public string Leg2ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 腿1比例系数
    /// </summary>
    public int Leg1PropFactor { get; set; }
    /// <summary>
    /// 腿2比例系数
    /// </summary>
    public int Leg2PropFactor { get; set; }
    /// <summary>
    /// 商品群号
    /// </summary>
    public int CommodityGroupId { get; set; }
    /// <summary>
    /// 商品群名称
    /// </summary>
    public string CommodityGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RULEInterParameterField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRULEInterParameterField结构体</param>
    public RULEInterParameterField(CThostFtdcRULEInterParameterField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        SpreadId = field.SpreadId;
        InterRate = field.InterRate;
        Leg1ProdFamilyCode = field.Leg1ProdFamilyCode;
        Leg2ProdFamilyCode = field.Leg2ProdFamilyCode;
        Leg1PropFactor = field.Leg1PropFactor;
        Leg2PropFactor = field.Leg2PropFactor;
        CommodityGroupId = field.CommodityGroupId;
        CommodityGroupName = field.CommodityGroupName;
    }
}