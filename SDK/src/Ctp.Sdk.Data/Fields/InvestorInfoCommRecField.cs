using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者申报费阶梯收取记录
/// </summary>
public class InvestorInfoCommRecField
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
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 报单总笔数
    /// </summary>
    public int OrderCount { get; set; }
    /// <summary>
    /// 撤单总笔数
    /// </summary>
    public int OrderActionCount { get; set; }
    /// <summary>
    /// 询价总次数
    /// </summary>
    public int ForQuoteCnt { get; set; }
    /// <summary>
    /// 申报费
    /// </summary>
    public double InfoComm { get; set; }
    /// <summary>
    /// 是否期权系列
    /// </summary>
    public int IsOptSeries { get; set; }
    /// <summary>
    /// 品种代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 信息量总量
    /// </summary>
    public int InfoCnt { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InvestorInfoCommRecField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcInvestorInfoCommRecField结构体</param>
    public InvestorInfoCommRecField(CThostFtdcInvestorInfoCommRecField field)
    {
        ExchangeId = field.ExchangeId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        InstrumentId = field.InstrumentId;
        OrderCount = field.OrderCount;
        OrderActionCount = field.OrderActionCount;
        ForQuoteCnt = field.ForQuoteCnt;
        InfoComm = field.InfoComm;
        IsOptSeries = field.IsOptSeries;
        ProductId = field.ProductId;
        InfoCnt = field.InfoCnt;
    }
} 