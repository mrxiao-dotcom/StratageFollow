using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 撤销对冲设置
/// </summary>
public class CancelOffsetSettingField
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
    /// 商品代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 标的期货合约代码
    /// </summary>
    public string UnderlyingInstrId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 对冲类型
    /// </summary>
    public OffsetTypeType OffsetType { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 是否对冲
    /// </summary>
    public int IsOffset { get; set; }
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
    /// <summary>
    /// MAC地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public CancelOffsetSettingField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcCancelOffsetSettingField结构体</param>
    public CancelOffsetSettingField(CThostFtdcCancelOffsetSettingField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        InstrumentId = field.InstrumentId;
        UnderlyingInstrId = field.UnderlyingInstrId;
        ProductId = field.ProductId;
        OffsetType = field.OffsetType;
        Volume = field.Volume;
        IsOffset = field.IsOffset;
        RequestId = field.RequestId;
        UserId = field.UserId;
        ExchangeId = field.ExchangeId;
        IPAddress = field.IPAddress;
        MacAddress = field.MacAddress;
    }

    /// <summary>
    /// 将当前对象转换为CThostFtdcCancelOffsetSettingField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcCancelOffsetSettingField对象</returns>
    public CThostFtdcCancelOffsetSettingField GetMapField()
    {
        return new CThostFtdcCancelOffsetSettingField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            UnderlyingInstrId = UnderlyingInstrId,
            ProductId = ProductId,
            OffsetType = OffsetType,
            Volume = Volume,
            IsOffset = IsOffset,
            RequestId = RequestId,
            UserId = UserId,
            ExchangeId = ExchangeId,
            IPAddress = IPAddress,
            MacAddress = MacAddress
        };
    }
} 