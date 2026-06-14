using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Processors.QueryTrades;

namespace Trade.Client.Core.Processors;

internal class QueryTradeProcessor(ClientContext context)
{
    private readonly QryTradingCodeProcessor _qryTradingCodeProcessor = new(context);
    private readonly QryInstrumentCommissionRateProcessor _qryInstrumentCommissionRateProcessor = new(context);
    private readonly QryInstrumentMarginRateProcessor _qryInstrumentMarginRateProcessor = new(context);
    private readonly QryExchangeProcessor _qryExchangeProcessor = new(context);
    private readonly QryProductProcessor _qryProductProcessor = new(context);
    private readonly QryInstrumentProcessor _qryInstrumentProcessor = new(context);
    private readonly QryDepthMarketDataProcessor _qryDepthMarketDataProcessor = new(context);
    private readonly QryClassifiedInstrumentProcessor _qryClassifiedInstrumentProcessor = new(context);
    private readonly QryInvestorProductGroupMarginProcessor _qryInvestorProductGroupMarginProcessor = new(context);
    private readonly QryExchangeMarginRateProcessor _qryExchangeMarginRateProcessor = new(context);
    private readonly QryExchangeMarginRateAdjustProcessor _qryExchangeMarginRateAdjustProcessor = new(context);
    private readonly QryProductGroupProcessor _qryProductGroupProcessor = new(context);
    private readonly QryInstrumentOrderCommRateProcessor _qryInstrumentOrderCommRateProcessor = new(context);
    private readonly QryInvestUnitProcessor _qryInvestUnitProcessor = new(context);
    private readonly QryMaxOrderVolumeProcessor _qryMaxOrderVolumeProcessor = new(context);
    private readonly QryBrokerTradingParamsProcessor _qryBrokerTradingParamsProcessor = new(context);
    private readonly QryBrokerTradingAlgosProcessor _qryBrokerTradingAlgosProcessor = new(context);
    private readonly OnRtnInstrumentStatusProcessor _onRtnInstrumentStatusProcessor = new(context);

    public int ReqQryTradingCode(QryTradingCodeField qryTradingCode)
    {
        return _qryTradingCodeProcessor.ReqQryTradingCode(qryTradingCode);
    }

    public void OnRspQryTradingCode(CThostFtdcTradingCodeField tradingCode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryTradingCodeProcessor.OnRspQryTradingCode(tradingCode, rspInfo, requestId, isLast);
    }

    public int ReqQryInstrumentMarginRate(QryInstrumentMarginRateField qryInstrumentMarginRate)
    {
        return _qryInstrumentMarginRateProcessor.ReqQryInstrumentMarginRate(qryInstrumentMarginRate);
    }

    public void OnRspQryInstrumentMarginRate(CThostFtdcInstrumentMarginRateField instrumentMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInstrumentMarginRateProcessor.OnRspQryInstrumentMarginRate(instrumentMarginRate, rspInfo, requestId, isLast);
    }

    public int ReqQryInstrumentCommissionRate(QryInstrumentCommissionRateField qryInstrumentCommissionRate)
    {
        return _qryInstrumentCommissionRateProcessor.ReqQryInstrumentCommissionRate(qryInstrumentCommissionRate);
    }

    public void OnRspQryInstrumentCommissionRate(CThostFtdcInstrumentCommissionRateField instrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInstrumentCommissionRateProcessor.OnRspQryInstrumentCommissionRate(instrumentCommissionRate, rspInfo, requestId, isLast);
    }

    public int ReqQryExchange(QryExchangeField qryExchange)
    {
        return _qryExchangeProcessor.ReqQryExchange(qryExchange);
    }

    public void OnRspQryExchange(CThostFtdcExchangeField exchange, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryExchangeProcessor.OnRspQryExchange(exchange, rspInfo, requestId, isLast);
    }

    public int ReqQryProduct(QryProductField qryProduct)
    {
        return _qryProductProcessor.ReqQryProduct(qryProduct);
    }

    public void OnRspQryProduct(CThostFtdcProductField product, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryProductProcessor.OnRspQryProduct(product, rspInfo, requestId, isLast);
    }

    public int ReqQryInstrument(QryInstrumentField qryInstrument)
    {
        return _qryInstrumentProcessor.ReqQryInstrument(qryInstrument);
    }

    public void OnRspQryInstrument(CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInstrumentProcessor.OnRspQryInstrument(instrument, rspInfo, requestId, isLast);
    }

    public int ReqQryDepthMarketData(QryDepthMarketDataField qryDepthMarketData)
    {
        return _qryDepthMarketDataProcessor.ReqQryDepthMarketData(qryDepthMarketData);
    }

    public void OnRspQryDepthMarketData(CThostFtdcDepthMarketDataField depthMarketData, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryDepthMarketDataProcessor.OnRspQryDepthMarketData(depthMarketData, rspInfo, requestId, isLast);
    }

    public int ReqQryClassifiedInstrument(QryClassifiedInstrumentField qryClassifiedInstrument)
    {
        return _qryClassifiedInstrumentProcessor.ReqQryClassifiedInstrument(qryClassifiedInstrument);
    }

    public void OnRspQryClassifiedInstrument(CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryClassifiedInstrumentProcessor.OnRspQryClassifiedInstrument(instrument, rspInfo, requestId, isLast);
    }

    public int ReqQryMaxOrderVolume(QryMaxOrderVolumeField qryMaxOrderVolume)
    {
        return _qryMaxOrderVolumeProcessor.ReqQryMaxOrderVolume(qryMaxOrderVolume);
    }

    public void OnRspQryMaxOrderVolume(CThostFtdcQryMaxOrderVolumeField maxOrderVolume, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryMaxOrderVolumeProcessor.OnRspQryMaxOrderVolume(maxOrderVolume, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorProductGroupMargin(QryInvestorProductGroupMarginField qryInvestorProductGroupMargin)
    {
        return _qryInvestorProductGroupMarginProcessor.ReqQryInvestorProductGroupMargin(qryInvestorProductGroupMargin);
    }

    public void OnRspQryInvestorProductGroupMargin(CThostFtdcInvestorProductGroupMarginField investorProductGroupMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestorProductGroupMarginProcessor.OnRspQryInvestorProductGroupMargin(investorProductGroupMargin, rspInfo, requestId, isLast);
    }

    public int ReqQryExchangeMarginRate(QryExchangeMarginRateField qryExchangeMarginRate)
    {
        return _qryExchangeMarginRateProcessor.ReqQryExchangeMarginRate(qryExchangeMarginRate);
    }

    public void OnRspQryExchangeMarginRate(CThostFtdcExchangeMarginRateField exchangeMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryExchangeMarginRateProcessor.OnRspQryExchangeMarginRate(exchangeMarginRate, rspInfo, requestId, isLast);
    }

    public int ReqQryInstrumentOrderCommRate(QryInstrumentOrderCommRateField qryInstrumentOrderCommRate)
    {
        return _qryInstrumentOrderCommRateProcessor.ReqQryInstrumentOrderCommRate(qryInstrumentOrderCommRate);
    }

    public void OnRspQryInstrumentOrderCommRate(CThostFtdcInstrumentOrderCommRateField instrumentOrderCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInstrumentOrderCommRateProcessor.OnRspQryInstrumentOrderCommRate(instrumentOrderCommRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryExchangeMarginRateAdjust(CThostFtdcExchangeMarginRateAdjustField exchangeMarginRateAdjust, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryExchangeMarginRateAdjustProcessor.OnRspQryExchangeMarginRateAdjust(exchangeMarginRateAdjust, rspInfo, requestId, isLast);
    }

    public int ReqQryExchangeMarginRateAdjust(QryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust)
    {
        return _qryExchangeMarginRateAdjustProcessor.ReqQryExchangeMarginRateAdjust(qryExchangeMarginRateAdjust);
    }

    public int ReqQryProductGroup(QryProductGroupField qryProductGroup)
    {
        return _qryProductGroupProcessor.ReqQryProductGroup(qryProductGroup);
    }

    public void OnRspQryProductGroup(CThostFtdcProductGroupField productGroup, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryProductGroupProcessor.OnRspQryProductGroup(productGroup, rspInfo, requestId, isLast);
    }

    public void OnRtnInstrumentStatus(CThostFtdcInstrumentStatusField instrumentStatus)
    {
        _onRtnInstrumentStatusProcessor.OnRtnInstrumentStatus(instrumentStatus);
    }

    public int ReqQryBrokerTradingParams(QryBrokerTradingParamsField qryBrokerTradingParams)
    {
        return _qryBrokerTradingParamsProcessor.ReqQryBrokerTradingParams(qryBrokerTradingParams);
    }

    public void OnRspQryBrokerTradingParams(CThostFtdcBrokerTradingParamsField brokerTradingParams, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryBrokerTradingParamsProcessor.OnRspQryBrokerTradingParams(brokerTradingParams, rspInfo, requestId, isLast);
    }

    public void OnRspQryBrokerTradingAlgos(CThostFtdcBrokerTradingAlgosField brokerTradingAlgos, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryBrokerTradingAlgosProcessor.OnRspQryBrokerTradingAlgos(brokerTradingAlgos, rspInfo, requestId, isLast);
    }

    public int ReqQryBrokerTradingAlgos(QryBrokerTradingAlgosField qryBrokerTradingAlgos)
    {
        return _qryBrokerTradingAlgosProcessor.ReqQryBrokerTradingAlgos(qryBrokerTradingAlgos);
    }

    public void OnRspQryInvestUnit(CThostFtdcInvestUnitField investUnit, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _qryInvestUnitProcessor.OnRspQryInvestUnit(investUnit, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestUnit(QryInvestUnitField qryInvestUnit)
    {
        return _qryInvestUnitProcessor.ReqQryInvestUnit(qryInvestUnit);
    }
}