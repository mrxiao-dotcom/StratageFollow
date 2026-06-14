using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.Querys;
using Trade.Client.Core.Processors.QueryTrades;

namespace Trade.Client.Core.Processors;

internal class QueryProcessor(ClientContext context)
{
    private readonly QryRiskSettleInvstPositionProcessor _qryRiskSettleInvstPositionProcessor = new(context);
    private readonly QryRiskSettleProductStatusProcessor _qryRiskSettleProductStatusProcessor = new(context);
    private readonly QryInvestorPortfMarginRatioProcessor _qryInvestorPortfMarginRatioProcessor = new(context);
    private readonly QryEWarrantOffsetProcessor _qryEWarrantOffsetProcessor = new(context);
    private readonly QryExchangeRateProcessor _qryExchangeRateProcessor = new(context);
    private readonly QrySecAgentACIdMapProcessor _qrySecAgentACIdMapProcessor = new(context);
    private readonly QryProductExchRateProcessor _qryProductExchRateProcessor = new(context);
    private readonly QrySecAgentTradeInfoProcessor _qrySecAgentTradeInfoProcessor = new(context);
    private readonly QrySecAgentCheckModeProcessor _qrySecAgentCheckModeProcessor = new(context);
    private readonly QryMMInstrumentCommissionRateProcessor _qryMMInstrumentCommissionRateProcessor = new(context);
    private readonly QryMMOptionInstrCommRateProcessor _qryMMOptionInstrCommRateProcessor = new(context);
    private readonly QryCombInstrumentGuardProcessor _qryCombInstrumentGuardProcessor = new(context);
    private readonly QryInvestorPortfSettingProcessor _qryInvestorPortfSettingProcessor = new(context);
    private readonly QryCombLegProcessor _qryCombLegProcessor = new(context);
    private readonly QryInvestorInfoCommRecProcessor _qryInvestorInfoCommRecProcessor = new(context);

    #region 电子仓单相关
    public int ReqQryEWarrantOffset(QryEWarrantOffsetField qryEWarrantOffset)
    {
        return _qryEWarrantOffsetProcessor.ReqQryEWarrantOffset(qryEWarrantOffset);
    }

    public void OnRspQryEWarrantOffset(CThostFtdcEWarrantOffsetField eWarrantOffset, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryEWarrantOffsetProcessor.OnRspQryEWarrantOffset(eWarrantOffset, rspInfo, requestId, isLast);
    }
    #endregion

    #region 汇率相关
    public int ReqQryExchangeRate(QryExchangeRateField qryExchangeRate)
    {
        return _qryExchangeRateProcessor.ReqQryExchangeRate(qryExchangeRate);
    }

    public void OnRspQryExchangeRate(CThostFtdcExchangeRateField exchangeRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryExchangeRateProcessor.OnRspQryExchangeRate(exchangeRate, rspInfo, requestId, isLast);
    }

    public int ReqQryProductExchRate(QryProductExchRateField qryProductExchRate)
    {
        return _qryProductExchRateProcessor.ReqQryProductExchRate(qryProductExchRate);
    }

    public void OnRspQryProductExchRate(CThostFtdcProductExchRateField productExchRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryProductExchRateProcessor.OnRspQryProductExchRate(productExchRate, rspInfo, requestId, isLast);
    }
    #endregion

    #region 二级代理商相关
    public int ReqQrySecAgentACIdMap(QrySecAgentACIdMapField qrySecAgentACIdMap)
    {
        return _qrySecAgentACIdMapProcessor.ReqQrySecAgentACIdMap(qrySecAgentACIdMap);
    }

    public void OnRspQrySecAgentACIDMap(CThostFtdcSecAgentACIdMapField secAgentACIDMap, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySecAgentACIdMapProcessor.OnRspQrySecAgentACIdMap(secAgentACIDMap, rspInfo, requestId, isLast);
    }

    public int ReqQrySecAgentCheckMode(QrySecAgentCheckModeField qrySecAgentCheckMode)
    {
        return _qrySecAgentCheckModeProcessor.ReqQrySecAgentCheckMode(qrySecAgentCheckMode);
    }

    public void OnRspQrySecAgentCheckMode(CThostFtdcSecAgentCheckModeField secAgentCheckMode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySecAgentCheckModeProcessor.OnRspQrySecAgentCheckMode(secAgentCheckMode, rspInfo, requestId, isLast);
    }

    public int ReqQrySecAgentTradeInfo(QrySecAgentTradeInfoField qrySecAgentTradeInfo)
    {
        return _qrySecAgentTradeInfoProcessor.ReqQrySecAgentTradeInfo(qrySecAgentTradeInfo);
    }

    public void OnRspQrySecAgentTradeInfo(CThostFtdcSecAgentTradeInfoField secAgentTradeInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qrySecAgentTradeInfoProcessor.OnRspQrySecAgentTradeInfo(secAgentTradeInfo, rspInfo, requestId, isLast);
    }
    #endregion

    #region 做市商相关
    public int ReqQryMMInstrumentCommissionRate(QryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate)
    {
        return _qryMMInstrumentCommissionRateProcessor.ReqQryMMInstrumentCommissionRate(qryMMInstrumentCommissionRate);
    }

    public void OnRspQryMMInstrumentCommissionRate(CThostFtdcMMInstrumentCommissionRateField mmInstrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryMMInstrumentCommissionRateProcessor.OnRspQryMMInstrumentCommissionRate(mmInstrumentCommissionRate, rspInfo, requestId, isLast);
    }

    public int ReqQryMMOptionInstrCommRate(QryMMOptionInstrCommRateField qryMMOptionInstrCommRate)
    {
        return _qryMMOptionInstrCommRateProcessor.ReqQryMMOptionInstrCommRate(qryMMOptionInstrCommRate);
    }

    public void OnRspQryMMOptionInstrCommRate(CThostFtdcMMOptionInstrCommRateField mMOptionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryMMOptionInstrCommRateProcessor.OnRspQryMMOptionInstrCommRate(mMOptionInstrCommRate, rspInfo, requestId, isLast);

    }
    #endregion

    #region 组合合约相关
    public int ReqQryInvestorPortfMarginRatio(QryInvestorPortfMarginRatioField qryInvestorPortfMarginRatio)
    {
        return _qryInvestorPortfMarginRatioProcessor.ReqQryInvestorPortfMarginRatio(qryInvestorPortfMarginRatio);
    }

    public void OnRspQryInvestorPortfMarginRatio(CThostFtdcInvestorPortfMarginRatioField investorPortfMarginRatio, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorPortfMarginRatioProcessor.OnRspQryInvestorPortfMarginRatio(investorPortfMarginRatio, rspInfo, requestId, isLast);
    }

    public int ReqQryCombInstrumentGuard(QryCombInstrumentGuardField qryCombInstrumentGuard)
    {
        return _qryCombInstrumentGuardProcessor.ReqQryCombInstrumentGuard(qryCombInstrumentGuard);
    }

    public void OnRspQryCombInstrumentGuard(CThostFtdcCombInstrumentGuardField combInstrumentGuard, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryCombInstrumentGuardProcessor.OnRspQryCombInstrumentGuard(combInstrumentGuard, rspInfo, requestId, isLast);
    }
    #endregion

    #region 风险结算相关

    public int ReqQryRiskSettleInvstPosition(QryRiskSettleInvstPositionField qryRiskSettleInvstPosition)
    {
        return _qryRiskSettleInvstPositionProcessor.ReqQryRiskSettleInvstPosition(qryRiskSettleInvstPosition);
    }

    public void OnRspQryRiskSettleInvstPosition(CThostFtdcRiskSettleInvstPositionField riskSettleInvstPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRiskSettleInvstPositionProcessor.OnRspQryRiskSettleInvstPosition(riskSettleInvstPosition, rspInfo, requestId, isLast);
    }

    public int ReqQryRiskSettleProductStatus(QryRiskSettleProductStatusField qryRiskSettleProductStatus)
    {
        return _qryRiskSettleProductStatusProcessor.ReqQryRiskSettleProductStatus(qryRiskSettleProductStatus);
    }

    public void OnRspQryRiskSettleProductStatus(CThostFtdcRiskSettleProductStatusField riskSettleProductStatus, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryRiskSettleProductStatusProcessor.OnRspQryRiskSettleProductStatus(riskSettleProductStatus, rspInfo, requestId, isLast);
    }
    #endregion

    public int ReqQryInvestorPortfSetting(QryInvestorPortfSettingField qryInvestorPortfSetting)
    {
        return _qryInvestorPortfSettingProcessor.ReqQryInvestorPortfSetting(qryInvestorPortfSetting);
    }

    public void OnRspQryInvestorPortfSetting(CThostFtdcInvestorPortfSettingField investorPortfSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorPortfSettingProcessor.OnRspQryInvestorPortfSetting(investorPortfSetting, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorInfoCommRec(QryInvestorInfoCommRecField qryInvestorInfoCommRec)
    {
        return _qryInvestorInfoCommRecProcessor.ReqQryInvestorInfoCommRec(qryInvestorInfoCommRec);
    }

    public void OnRspQryInvestorInfoCommRec(CThostFtdcInvestorInfoCommRecField investorInfoCommRec, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorInfoCommRecProcessor.OnRspQryInvestorInfoCommRec(investorInfoCommRec, rspInfo, requestId, isLast);
    }

    public int ReqQryCombLeg(QryCombLegField qryCombLeg)
    {
        return _qryCombLegProcessor.ReqQryCombLeg(qryCombLeg);
    }

    public void OnRspQryCombLeg(CThostFtdcCombLegField combLeg, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryCombLegProcessor.OnRspQryCombLeg(combLeg, rspInfo, requestId, isLast);
    }
}