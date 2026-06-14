using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者产品SPBM明细
/// </summary>
public class InvestorProdSPBMDetailField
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
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 合约内对锁保证金
    /// </summary>
    public double IntraInstrMargin { get; set; }
    /// <summary>
    /// 买归集保证金
    /// </summary>
    public double BCollectingMargin { get; set; }
    /// <summary>
    /// 卖归集保证金
    /// </summary>
    public double SCollectingMargin { get; set; }
    /// <summary>
    /// 品种内合约间对锁保证金
    /// </summary>
    public double IntraProdMargin { get; set; }
    /// <summary>
    /// 净保证金
    /// </summary>
    public double NetMargin { get; set; }
    /// <summary>
    /// 产品间对锁保证金
    /// </summary>
    public double InterProdMargin { get; set; }
    /// <summary>
    /// 裸保证金
    /// </summary>
    public double SingleMargin { get; set; }
    /// <summary>
    /// 附加保证金
    /// </summary>
    public double AddOnMargin { get; set; }
    /// <summary>
    /// 交割月保证金
    /// </summary>
    public double DeliveryMargin { get; set; }
    /// <summary>
    /// 看涨期权最低风险
    /// </summary>
    public double CallOptionMinRisk { get; set; }
    /// <summary>
    /// 看跌期权最低风险
    /// </summary>
    public double PutOptionMinRisk { get; set; }
    /// <summary>
    /// 卖方期权最低风险
    /// </summary>
    public double OptionMinRisk { get; set; }
    /// <summary>
    /// 买方期权冲抵价值
    /// </summary>
    public double OptionValueOffset { get; set; }
    /// <summary>
    /// 卖方期权权利金
    /// </summary>
    public double OptionRoyalty { get; set; }
    /// <summary>
    /// 价值冲抵
    /// </summary>
    public double RealOptionValueOffset { get; set; }
    /// <summary>
    /// 保证金
    /// </summary>
    public double Margin { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public InvestorProdSPBMDetailField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="investorProdSPBMDetail"></param>
    public InvestorProdSPBMDetailField(CThostFtdcInvestorProdSPBMDetailField investorProdSPBMDetail)
    {
        ExchangeId = investorProdSPBMDetail.ExchangeId;
        BrokerId = investorProdSPBMDetail.BrokerId;
        InvestorId = investorProdSPBMDetail.InvestorId;
        ProdFamilyCode = investorProdSPBMDetail.ProdFamilyCode;
        IntraInstrMargin = investorProdSPBMDetail.IntraInstrMargin;
        BCollectingMargin = investorProdSPBMDetail.BCollectingMargin;
        SCollectingMargin = investorProdSPBMDetail.SCollectingMargin;
        IntraProdMargin = investorProdSPBMDetail.IntraProdMargin;
        NetMargin = investorProdSPBMDetail.NetMargin;
        InterProdMargin = investorProdSPBMDetail.InterProdMargin;
        SingleMargin = investorProdSPBMDetail.SingleMargin;
        AddOnMargin = investorProdSPBMDetail.AddOnMargin;
        DeliveryMargin = investorProdSPBMDetail.DeliveryMargin;
        CallOptionMinRisk = investorProdSPBMDetail.CallOptionMinRisk;
        PutOptionMinRisk = investorProdSPBMDetail.PutOptionMinRisk;
        OptionMinRisk = investorProdSPBMDetail.OptionMinRisk;
        OptionValueOffset = investorProdSPBMDetail.OptionValueOffset;
        OptionRoyalty = investorProdSPBMDetail.OptionRoyalty;
        RealOptionValueOffset = investorProdSPBMDetail.RealOptionValueOffset;
        Margin = investorProdSPBMDetail.Margin;
        ExchMargin = investorProdSPBMDetail.ExchMargin;
    }
}
