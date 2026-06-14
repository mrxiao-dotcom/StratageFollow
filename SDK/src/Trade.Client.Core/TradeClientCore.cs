using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Ctp.Sdk.Trade;
using Ctp.Sdk.Trade.TradeApis;
using Microsoft.Extensions.Logging;
using Trade.Client.Core.Abstracts;
using Trade.Client.Core.Extensions;
using Trade.Client.Core.Processors;
using Trade.Client.Core.Settings;

namespace Trade.Client.Core;

internal class TradeClientCore : ITradeSpi
{
    #region 认证相关
    public void OnFrontConnected(ITradeApi api)
    {
        _authProcessor.OnFrontConnected();
    }

    public void OnFrontDisconnected(ITradeApi api, int reason)
    {
        _authProcessor.OnFrontDisconnected(reason);
    }

    public void OnHeartBeatWarning(ITradeApi api, int timeLapse)
    {
        _authProcessor.OnHeartBeatWarning(timeLapse);
    }

    public void OnRspAuthenticate(ITradeApi api, CThostFtdcRspAuthenticateField rspAuthenticateField, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _authProcessor.OnRspAuthenticate(rspAuthenticateField, rspInfo, requestId, isLast);
    }

    public void OnRspUserLogin(ITradeApi api, CThostFtdcRspUserLoginField rspUserLogin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _authProcessor.OnRspUserLogin(rspUserLogin, rspInfo, requestId, isLast);
    }

    public void OnRspUserLogout(ITradeApi api, CThostFtdcUserLogoutField userLogout, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _authProcessor.OnRspUserLogout(userLogout, rspInfo, requestId, isLast);
    }

    public void OnRspUserAuthMethod(ITradeApi api, CThostFtdcRspUserAuthMethodField rspUserAuthMethod, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _authProcessor.OnRspUserAuthMethod(rspUserAuthMethod, rspInfo, requestId, isLast);
    }

    public void OnRspGenUserCaptcha(ITradeApi api, CThostFtdcRspGenUserCaptchaField rspGenUserCaptcha, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _authProcessor.OnRspGenUserCaptcha(rspGenUserCaptcha, rspInfo, requestId, isLast);
    }

    public void OnRspGenUserText(ITradeApi api, CThostFtdcRspGenUserTextField rspGenUserText, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _authProcessor.OnRspGenUserText(rspGenUserText, rspInfo, requestId, isLast);
    }
    #endregion

    #region 账户相关
    public void OnRspQryTradingAccount(ITradeApi api, CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _accountProcessor.OnRspQryTradingAccount(tradingAccount, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestor(ITradeApi api, CThostFtdcInvestorField investor, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _accountProcessor.OnRspQryInvestor(investor, rspInfo, requestId, isLast);
    }

    public void OnRspUserPasswordUpdate(ITradeApi api, CThostFtdcUserPasswordUpdateField userPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _accountProcessor.OnRspUserPasswordUpdate(userPasswordUpdate, rspInfo, requestId, isLast);
    }

    public void OnRspTradingAccountPasswordUpdate(ITradeApi api, CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _accountProcessor.OnRspTradingAccountPasswordUpdate(tradingAccountPasswordUpdate, rspInfo, requestId, isLast);
    }

    public void OnRspQrySecAgentTradingAccount(ITradeApi api, CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _accountProcessor.OnRspQrySecAgentTradingAccount(tradingAccount, rspInfo, requestId, isLast);
    }
    #endregion

    #region 普通单

    public void OnRspQryOrder(ITradeApi api, CThostFtdcOrderField order, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderProcessor.OnRspQryOrder(order, rspInfo, requestId, isLast);
    }

    public void OnRspQryTrade(ITradeApi api, CThostFtdcTradeField trade, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderProcessor.OnRspQryTrade(trade, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorPosition(ITradeApi api, CThostFtdcInvestorPositionField investorPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderProcessor.OnRspQryInvestorPosition(investorPosition, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorPositionDetail(ITradeApi api, CThostFtdcInvestorPositionDetailField investorPositionDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderProcessor.OnRspQryInvestorPositionDetail(investorPositionDetail, rspInfo, requestId, isLast);
    }

    public void OnRspOrderInsert(ITradeApi api, CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderProcessor.OnRspOrderInsert(inputOrder, rspInfo, requestId, isLast);
    }

    public void OnRspOrderAction(ITradeApi api, CThostFtdcInputOrderActionField inputOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderProcessor.OnRspOrderAction(inputOrderAction, rspInfo, requestId, isLast);
    }

    public void OnRtnOrder(ITradeApi api, CThostFtdcOrderField order)
    {
        _orderProcessor.OnRtnOrder(order);
    }

    public void OnRtnTrade(ITradeApi api, CThostFtdcTradeField trade)
    {
        _orderProcessor.OnRtnTrade(trade);
    }

    public void OnErrRtnOrderInsert(ITradeApi api, CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo)
    {
        _orderProcessor.OnErrRtnOrderInsert(inputOrder, rspInfo);
    }

    public void OnErrRtnOrderAction(ITradeApi api, CThostFtdcOrderActionField orderAction, CThostFtdcRspInfoField rspInfo)
    {
        _orderProcessor.OnErrRtnOrderAction(orderAction, rspInfo);
    }

    public void OnRspBatchOrderAction(ITradeApi api, CThostFtdcInputBatchOrderActionField inputBatchOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _orderProcessor.OnRspBatchOrderAction(inputBatchOrderAction, rspInfo, requestId, isLast);
    }

    public void OnErrRtnBatchOrderAction(ITradeApi api, CThostFtdcBatchOrderActionField batchOrderAction, CThostFtdcRspInfoField rspInfo)
    {
        _orderProcessor.OnErrRtnBatchOrderAction(batchOrderAction, rspInfo);
    }

    public void OnRtnErrorConditionalOrder(ITradeApi api, CThostFtdcErrorConditionalOrderField errorConditionalOrder)
    {
        _orderProcessor.OnRtnErrorConditionalOrder(errorConditionalOrder);
    }
    #endregion

    #region 组合单
    public void OnRspCombActionInsert(ITradeApi api, CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _combActionProcessor.OnRspCombActionInsert(inputCombAction, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorPositionCombineDetail(ITradeApi api, CThostFtdcInvestorPositionCombineDetailField investorPositionCombineDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _combActionProcessor.OnRspQryInvestorPositionCombineDetail(investorPositionCombineDetail, rspInfo, requestId, isLast);
    }

    public void OnRtnCombAction(ITradeApi api, CThostFtdcCombActionField combAction)
    {
        _combActionProcessor.OnRtnCombAction(combAction);
    }

    public void OnErrRtnCombActionInsert(ITradeApi api, CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo)
    {
        _combActionProcessor.OnErrRtnCombActionInsert(inputCombAction, rspInfo);
    }

    public void OnRspQryCombAction(ITradeApi api, CThostFtdcCombActionField combAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _combActionProcessor.OnRspQryCombAction(combAction, rspInfo, requestId, isLast);
    }

    public void OnRspQryCombPromotionParam(ITradeApi api, CThostFtdcCombPromotionParamField combPromotionParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _combActionProcessor.OnRspQryCombPromotionParam(combPromotionParam, rspInfo, requestId, isLast);
    }
    #endregion

    #region 预埋单
    public void OnRspParkedOrderInsert(ITradeApi api, CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderProcessor.OnRspParkedOrderInsert(parkedOrder, rspInfo, requestId, isLast);
    }

    public void OnRspParkedOrderAction(ITradeApi api, CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderProcessor.OnRspParkedOrderAction(parkedOrderAction, rspInfo, requestId, isLast);
    }

    public void OnRspRemoveParkedOrder(ITradeApi api, CThostFtdcRemoveParkedOrderField removeParkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderProcessor.OnRspRemoveParkedOrder(removeParkedOrder, rspInfo, requestId, isLast);
    }

    public void OnRspRemoveParkedOrderAction(ITradeApi api, CThostFtdcRemoveParkedOrderActionField removeParkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderProcessor.OnRspRemoveParkedOrderAction(removeParkedOrderAction, rspInfo, requestId, isLast);
    }
    public void OnRspQryParkedOrder(ITradeApi api, CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderProcessor.OnRspQryParkedOrder(parkedOrder, rspInfo, requestId, isLast);
    }

    public void OnRspQryParkedOrderAction(ITradeApi api, CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _parkedOrderProcessor.OnRspQryParkedOrderAction(parkedOrderAction, rspInfo, requestId, isLast);
    }
    #endregion

    #region 交易相关的数据查询
    public void OnRspQryMaxOrderVolume(ITradeApi api, CThostFtdcQryMaxOrderVolumeField qryMaxOrderVolume, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryMaxOrderVolume(qryMaxOrderVolume, rspInfo, requestId, isLast);
    }

    public void OnRspQryTradingCode(ITradeApi api, CThostFtdcTradingCodeField tradingCode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryTradingCode(tradingCode, rspInfo, requestId, isLast);
    }

    public void OnRspQryInstrumentMarginRate(ITradeApi api, CThostFtdcInstrumentMarginRateField instrumentMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryInstrumentMarginRate(instrumentMarginRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryInstrumentCommissionRate(ITradeApi api, CThostFtdcInstrumentCommissionRateField instrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryInstrumentCommissionRate(instrumentCommissionRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryExchange(ITradeApi api, CThostFtdcExchangeField exchange, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryExchange(exchange, rspInfo, requestId, isLast);
    }

    public void OnRspQryProduct(ITradeApi api, CThostFtdcProductField product, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryProduct(product, rspInfo, requestId, isLast);
    }

    public void OnRspQryInstrument(ITradeApi api, CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryInstrument(instrument, rspInfo, requestId, isLast);
    }

    public void OnRspQryDepthMarketData(ITradeApi api, CThostFtdcDepthMarketDataField depthMarketData, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryDepthMarketData(depthMarketData, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorProductGroupMargin(ITradeApi api, CThostFtdcInvestorProductGroupMarginField investorProductGroupMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryInvestorProductGroupMargin(investorProductGroupMargin, rspInfo, requestId, isLast);
    }

    public void OnRspQryExchangeMarginRate(ITradeApi api, CThostFtdcExchangeMarginRateField exchangeMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryExchangeMarginRate(exchangeMarginRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryInstrumentOrderCommRate(ITradeApi api, CThostFtdcInstrumentOrderCommRateField instrumentOrderCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryInstrumentOrderCommRate(instrumentOrderCommRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryExchangeMarginRateAdjust(ITradeApi api, CThostFtdcExchangeMarginRateAdjustField exchangeMarginRateAdjust, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryExchangeMarginRateAdjust(exchangeMarginRateAdjust, rspInfo, requestId, isLast);
    }

    public void OnRspQryProductGroup(ITradeApi api, CThostFtdcProductGroupField productGroup, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryProductGroup(productGroup, rspInfo, requestId, isLast);
    }

    public void OnRtnInstrumentStatus(ITradeApi api, CThostFtdcInstrumentStatusField instrumentStatus)
    {
        _queryTradeProcessor.OnRtnInstrumentStatus(instrumentStatus);
    }

    public void OnRspQryBrokerTradingParams(ITradeApi api, CThostFtdcBrokerTradingParamsField brokerTradingParams, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryBrokerTradingParams(brokerTradingParams, rspInfo, requestId, isLast);
    }

    public void OnRspQryBrokerTradingAlgos(ITradeApi api, CThostFtdcBrokerTradingAlgosField brokerTradingAlgos, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryBrokerTradingAlgos(brokerTradingAlgos, rspInfo, requestId, isLast);
    }

    public void OnRspQryClassifiedInstrument(ITradeApi api, CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryClassifiedInstrument(instrument, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestUnit(ITradeApi api, CThostFtdcInvestUnitField investUnit, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryTradeProcessor.OnRspQryInvestUnit(investUnit, rspInfo, requestId, isLast);
    }
    #endregion

    #region 结算单的操作
    public void OnRspSettlementInfoConfirm(ITradeApi api, CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _settlementProcessor.OnRspSettlementInfoConfirm(settlementInfoConfirm, rspInfo, requestId, isLast);
    }

    public void OnRspQrySettlementInfoConfirm(ITradeApi api, CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _settlementProcessor.OnRspQrySettlementInfoConfirm(settlementInfoConfirm, rspInfo, requestId, isLast);
    }

    public void OnRspQrySettlementInfo(ITradeApi api, CThostFtdcSettlementInfoField settlementInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _settlementProcessor.OnRspQrySettlementInfo(settlementInfo, rspInfo, requestId, isLast);
    }
    #endregion

    #region 执行宣告
    public void OnRspExecOrderInsert(ITradeApi api, CThostFtdcInputExecOrderField inputExecOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _execOrderProcessor.OnRspExecOrderInsert(inputExecOrder, rspInfo, requestId, isLast);
    }

    public void OnRspExecOrderAction(ITradeApi api, CThostFtdcInputExecOrderActionField inputExecOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _execOrderProcessor.OnRspExecOrderAction(inputExecOrderAction, rspInfo, requestId, isLast);
    }

    public void OnRspQryExecOrder(ITradeApi api, CThostFtdcExecOrderField execOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _execOrderProcessor.OnRspQryExecOrder(execOrder, rspInfo, requestId, isLast);
    }

    public void OnRtnExecOrder(ITradeApi api, CThostFtdcExecOrderField execOrder)
    {
        _execOrderProcessor.OnRtnExecOrder(execOrder);
    }

    public void OnErrRtnExecOrderInsert(ITradeApi api, CThostFtdcInputExecOrderField inputExecOrder, CThostFtdcRspInfoField rspInfo)
    {
        _execOrderProcessor.OnErrRtnExecOrderInsert(inputExecOrder, rspInfo);
    }

    public void OnErrRtnExecOrderAction(ITradeApi api, CThostFtdcExecOrderActionField execOrderAction, CThostFtdcRspInfoField rspInfo)
    {
        _execOrderProcessor.OnErrRtnExecOrderAction(execOrderAction, rspInfo);
    }
    #endregion

    #region 询价报价
    public void OnRspForQuoteInsert(ITradeApi api, CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _quoteProcessor.OnRspForQuoteInsert(inputForQuote, rspInfo, requestId, isLast);
    }

    public void OnRspQuoteInsert(ITradeApi api, CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _quoteProcessor.OnRspQuoteInsert(inputQuote, rspInfo, requestId, isLast);
    }

    public void OnRspQuoteAction(ITradeApi api, CThostFtdcInputQuoteActionField inputQuoteAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _quoteProcessor.OnRspQuoteAction(inputQuoteAction, rspInfo, requestId, isLast);
    }

    public void OnRspQryForQuote(ITradeApi api, CThostFtdcForQuoteField forQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _quoteProcessor.OnRspQryForQuote(forQuote, rspInfo, requestId, isLast);
    }

    public void OnRspQryQuote(ITradeApi api, CThostFtdcQuoteField quote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _quoteProcessor.OnRspQryQuote(quote, rspInfo, requestId, isLast);
    }

    public void OnErrRtnForQuoteInsert(ITradeApi api, CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo)
    {
        _quoteProcessor.OnErrRtnForQuoteInsert(inputForQuote, rspInfo);
    }

    public void OnRtnQuote(ITradeApi api, CThostFtdcQuoteField quote)
    {
        _quoteProcessor.OnRtnQuote(quote);
    }

    public void OnErrRtnQuoteInsert(ITradeApi api, CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo)
    {
        _quoteProcessor.OnErrRtnQuoteInsert(inputQuote, rspInfo);
    }

    public void OnErrRtnQuoteAction(ITradeApi api, CThostFtdcQuoteActionField quoteAction, CThostFtdcRspInfoField rspInfo)
    {
        _quoteProcessor.OnErrRtnQuoteAction(quoteAction, rspInfo);
    }

    public void OnRtnForQuoteRsp(ITradeApi api, CThostFtdcForQuoteRspField forQuoteRsp)
    {
        _quoteProcessor.OnRtnForQuoteRsp(forQuoteRsp);
    }
    #endregion

    #region 期权对冲
    public void OnRspOptionSelfCloseInsert(ITradeApi api, CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _optionSelfCloseProcessor.OnRspOptionSelfCloseInsert(inputOptionSelfClose, rspInfo, requestId, isLast);
    }

    public void OnRspOptionSelfCloseAction(ITradeApi api, CThostFtdcInputOptionSelfCloseActionField inputOptionSelfCloseAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _optionSelfCloseProcessor.OnRspOptionSelfCloseAction(inputOptionSelfCloseAction, rspInfo, requestId, isLast);
    }

    public void OnRspQryOptionInstrTradeCost(ITradeApi api, CThostFtdcOptionInstrTradeCostField optionInstrTradeCost, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _optionSelfCloseProcessor.OnRspQryOptionInstrTradeCost(optionInstrTradeCost, rspInfo, requestId, isLast);
    }

    public void OnRspQryOptionInstrCommRate(ITradeApi api, CThostFtdcOptionInstrCommRateField optionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _optionSelfCloseProcessor.OnRspQryOptionInstrCommRate(optionInstrCommRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryOptionSelfClose(ITradeApi api, CThostFtdcOptionSelfCloseField optionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _optionSelfCloseProcessor.OnRspQryOptionSelfClose(optionSelfClose, rspInfo, requestId, isLast);
    }

    public void OnRtnOptionSelfClose(ITradeApi api, CThostFtdcOptionSelfCloseField optionSelfClose)
    {
        _optionSelfCloseProcessor.OnRtnOptionSelfClose(optionSelfClose);
    }

    public void OnErrRtnOptionSelfCloseInsert(ITradeApi api, CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, CThostFtdcRspInfoField rspInfo)
    {
        _optionSelfCloseProcessor.OnErrRtnOptionSelfCloseInsert(inputOptionSelfClose, rspInfo);
    }

    public void OnErrRtnOptionSelfCloseAction(ITradeApi api, CThostFtdcOptionSelfCloseActionField optionSelfCloseAction, CThostFtdcRspInfoField rspInfo)
    {
        _optionSelfCloseProcessor.OnErrRtnOptionSelfCloseAction(optionSelfCloseAction, rspInfo);
    }

    public void OnRspOffsetSetting(ITradeApi api, CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _offsetSettingProcessor.OnRspOffsetSetting(inputOffsetSetting, rspInfo, requestId, isLast);
    }

    public void OnRspCancelOffsetSetting(ITradeApi api, CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _offsetSettingProcessor.OnRspCancelOffsetSetting(inputOffsetSetting, rspInfo, requestId, isLast);
    }

    public void OnRtnOffsetSetting(ITradeApi api, CThostFtdcOffsetSettingField offsetSetting)
    {
        _offsetSettingProcessor.OnRtnOffsetSetting(offsetSetting);
    }

    public void OnErrRtnOffsetSetting(ITradeApi api, CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo)
    {
        _offsetSettingProcessor.OnErrRtnOffsetSetting(inputOffsetSetting, rspInfo);
    }

    public void OnErrRtnCancelOffsetSetting(ITradeApi api, CThostFtdcCancelOffsetSettingField cancelOffsetSetting, CThostFtdcRspInfoField rspInfo)
    {
        _offsetSettingProcessor.OnErrRtnCancelOffsetSetting(cancelOffsetSetting, rspInfo);
    }

    public void OnRspQryOffsetSetting(ITradeApi api, CThostFtdcOffsetSettingField offsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _offsetSettingProcessor.OnRspQryOffsetSetting(offsetSetting, rspInfo, requestId, isLast);
    }
    #endregion

    #region 银期转账
    public void OnRspQryTransferBank(ITradeApi api, CThostFtdcTransferBankField transferBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _bankProcessor.OnRspQryTransferBank(transferBank, rspInfo, requestId, isLast);
    }

    public void OnRspQryTransferSerial(ITradeApi api, CThostFtdcTransferSerialField transferSerial, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _bankProcessor.OnRspQryTransferSerial(transferSerial, rspInfo, requestId, isLast);
    }

    public void OnRspQryAccountregister(ITradeApi api, CThostFtdcAccountregisterField accountregister, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _bankProcessor.OnRspQryAccountregister(accountregister, rspInfo, requestId, isLast);
    }

    public void OnRspQryContractBank(ITradeApi api, CThostFtdcContractBankField contractBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _bankProcessor.OnRspQryContractBank(contractBank, rspInfo, requestId, isLast);
    }

    public void OnRtnFromBankToFutureByBank(ITradeApi api, CThostFtdcRspTransferField rspTransfer)
    {
        _bankProcessor.OnRtnFromBankToFutureByBank(rspTransfer);
    }

    public void OnRtnFromFutureToBankByBank(ITradeApi api, CThostFtdcRspTransferField rspTransfer)
    {
        _bankProcessor.OnRtnFromFutureToBankByBank(rspTransfer);
    }

    public void OnRtnRepealFromBankToFutureByBank(ITradeApi api, CThostFtdcRspRepealField rspRepeal)
    {
        _bankProcessor.OnRtnRepealFromBankToFutureByBank(rspRepeal);
    }

    public void OnRtnRepealFromFutureToBankByBank(ITradeApi api, CThostFtdcRspRepealField rspRepeal)
    {
        _bankProcessor.OnRtnRepealFromFutureToBankByBank(rspRepeal);
    }

    public void OnRtnFromBankToFutureByFuture(ITradeApi api, CThostFtdcRspTransferField rspTransfer)
    {
        _bankProcessor.OnRtnFromBankToFutureByFuture(rspTransfer);
    }

    public void OnRtnFromFutureToBankByFuture(ITradeApi api, CThostFtdcRspTransferField rspTransfer)
    {
        _bankProcessor.OnRtnFromFutureToBankByFuture(rspTransfer);
    }

    public void OnRtnRepealFromBankToFutureByFutureManual(ITradeApi api, CThostFtdcRspRepealField rspRepeal)
    {
        _bankProcessor.OnRtnRepealFromBankToFutureByFutureManual(rspRepeal);
    }

    public void OnRtnRepealFromFutureToBankByFutureManual(ITradeApi api, CThostFtdcRspRepealField rspRepeal)
    {
        _bankProcessor.OnRtnRepealFromFutureToBankByFutureManual(rspRepeal);
    }

    public void OnRtnQueryBankBalanceByFuture(ITradeApi api, CThostFtdcNotifyQueryAccountField notifyQueryAccount)
    {
        _bankProcessor.OnRtnQueryBankBalanceByFuture(notifyQueryAccount);
    }

    public void OnErrRtnBankToFutureByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo)
    {
        _bankProcessor.OnErrRtnBankToFutureByFuture(reqTransfer, rspInfo);
    }

    public void OnErrRtnFutureToBankByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo)
    {
        _bankProcessor.OnErrRtnFutureToBankByFuture(reqTransfer, rspInfo);
    }

    public void OnErrRtnRepealBankToFutureByFutureManual(ITradeApi api, CThostFtdcReqRepealField reqRepeal, CThostFtdcRspInfoField rspInfo)
    {
        _bankProcessor.OnErrRtnRepealBankToFutureByFutureManual(reqRepeal, rspInfo);
    }

    public void OnErrRtnRepealFutureToBankByFutureManual(ITradeApi api, CThostFtdcReqRepealField reqRepeal, CThostFtdcRspInfoField rspInfo)
    {
        _bankProcessor.OnErrRtnRepealFutureToBankByFutureManual(reqRepeal, rspInfo);
    }

    public void OnErrRtnQueryBankBalanceByFuture(ITradeApi api, CThostFtdcReqQueryAccountField reqQueryAccount, CThostFtdcRspInfoField rspInfo)
    {
        _bankProcessor.OnErrRtnQueryBankBalanceByFuture(reqQueryAccount, rspInfo);
    }

    public void OnRtnRepealFromBankToFutureByFuture(ITradeApi api, CThostFtdcRspRepealField rspRepeal)
    {
        _bankProcessor.OnRtnRepealFromBankToFutureByFuture(rspRepeal);
    }

    public void OnRtnRepealFromFutureToBankByFuture(ITradeApi api, CThostFtdcRspRepealField rspRepeal)
    {
        _bankProcessor.OnRtnRepealFromFutureToBankByFuture(rspRepeal);
    }

    public void OnRspFromBankToFutureByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _bankProcessor.OnRspFromBankToFutureByFuture(reqTransfer, rspInfo, requestId, isLast);
    }

    public void OnRspFromFutureToBankByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _bankProcessor.OnRspFromFutureToBankByFuture(reqTransfer, rspInfo, requestId, isLast);
    }

    public void OnRspQueryBankAccountMoneyByFuture(ITradeApi api, CThostFtdcReqQueryAccountField reqQueryAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _bankProcessor.OnRspQueryBankAccountMoneyByFuture(reqQueryAccount, rspInfo, requestId, isLast);
    }

    public void OnRtnOpenAccountByBank(ITradeApi api, CThostFtdcOpenAccountField openAccount)
    {
        _bankProcessor.OnRtnOpenAccountByBank(openAccount);
    }

    public void OnRtnCancelAccountByBank(ITradeApi api, CThostFtdcCancelAccountField cancelAccount)
    {
        _bankProcessor.OnRtnCancelAccountByBank(cancelAccount);
    }

    public void OnRtnChangeAccountByBank(ITradeApi api, CThostFtdcChangeAccountField changeAccount)
    {
        _bankProcessor.OnRtnChangeAccountByBank(changeAccount);
    }
    #endregion

    #region 信息通知
    public void OnRspQryNotice(ITradeApi api, CThostFtdcNoticeField notice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _notificationProcessor.OnRspQryNotice(notice, rspInfo, requestId, isLast);
    }

    public void OnRspError(ITradeApi api, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _notificationProcessor.OnRspError(rspInfo, requestId, isLast);
    }

    public void OnRtnBulletin(ITradeApi api, CThostFtdcBulletinField bulletin)
    {
        _notificationProcessor.OnRtnBulletin(bulletin);
    }

    public void OnRtnTradingNotice(ITradeApi api, CThostFtdcTradingNoticeInfoField tradingNoticeInfo)
    {
        _notificationProcessor.OnRtnTradingNotice(tradingNoticeInfo);
    }
    public void OnRspQryTradingNotice(ITradeApi api, CThostFtdcTradingNoticeField tradingNotice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _notificationProcessor.OnRspQryTradingNotice(tradingNotice, rspInfo, requestId, isLast);
    }
    #endregion

    #region 保证金监管系统
    public void OnRspQryCFMMCTradingAccountKey(ITradeApi api, CThostFtdcCFMMCTradingAccountKeyField cFMMCTradingAccountKey, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _cfmmctProcessor.OnRspQryCFMMCTradingAccountKey(cFMMCTradingAccountKey, rspInfo, requestId, isLast);
    }
    public void OnRtnCFMMCTradingAccountToken(ITradeApi api, CThostFtdcCFMMCTradingAccountTokenField cFMMCTradingAccountToken)
    {
        _cfmmctProcessor.OnRtnCFMMCTradingAccountToken(cFMMCTradingAccountToken);
    }
    public void OnRspQueryCFMMCTradingAccountToken(ITradeApi api, CThostFtdcQueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _cfmmctProcessor.OnRspQueryCFMMCTradingAccountToken(queryCFMMCTradingAccountToken, rspInfo, requestId, isLast);
    }
    #endregion

    #region 其他查询
    public void OnRspQryEWarrantOffset(ITradeApi api, CThostFtdcEWarrantOffsetField eWarrantOffset, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryEWarrantOffset(eWarrantOffset, rspInfo, requestId, isLast);
    }
    public void OnRspQryExchangeRate(ITradeApi api, CThostFtdcExchangeRateField exchangeRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryExchangeRate(exchangeRate, rspInfo, requestId, isLast);
    }
    public void OnRspQrySecAgentACIDMap(ITradeApi api, CThostFtdcSecAgentACIdMapField secAgentACIDMap, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQrySecAgentACIDMap(secAgentACIDMap, rspInfo, requestId, isLast);
    }

    public void OnRspQryProductExchRate(ITradeApi api, CThostFtdcProductExchRateField productExchRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryProductExchRate(productExchRate, rspInfo, requestId, isLast);
    }

    public void OnRspQryMMInstrumentCommissionRate(ITradeApi api, CThostFtdcMMInstrumentCommissionRateField mMInstrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryMMInstrumentCommissionRate(mMInstrumentCommissionRate, rspInfo, requestId, isLast);
    }
    public void OnRspQryMMOptionInstrCommRate(ITradeApi api, CThostFtdcMMOptionInstrCommRateField mMOptionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryMMOptionInstrCommRate(mMOptionInstrCommRate, rspInfo, requestId, isLast);
    }

    public void OnRspQrySecAgentCheckMode(ITradeApi api, CThostFtdcSecAgentCheckModeField secAgentCheckMode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQrySecAgentCheckMode(secAgentCheckMode, rspInfo, requestId, isLast);
    }
    public void OnRspQrySecAgentTradeInfo(ITradeApi api, CThostFtdcSecAgentTradeInfoField secAgentTradeInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQrySecAgentTradeInfo(secAgentTradeInfo, rspInfo, requestId, isLast);
    }
    public void OnRspQryCombInstrumentGuard(ITradeApi api, CThostFtdcCombInstrumentGuardField combInstrumentGuard, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryCombInstrumentGuard(combInstrumentGuard, rspInfo, requestId, isLast);
    }
    public void OnRspQryRiskSettleInvstPosition(ITradeApi api, CThostFtdcRiskSettleInvstPositionField riskSettleInvstPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryRiskSettleInvstPosition(riskSettleInvstPosition, rspInfo, requestId, isLast);
    }

    public void OnRspQryRiskSettleProductStatus(ITradeApi api, CThostFtdcRiskSettleProductStatusField riskSettleProductStatus, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryRiskSettleProductStatus(riskSettleProductStatus, rspInfo, requestId, isLast);
    }
    public void OnRspQryInvestorPortfMarginRatio(ITradeApi api, CThostFtdcInvestorPortfMarginRatioField investorPortfMarginRatio, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryInvestorPortfMarginRatio(investorPortfMarginRatio, rspInfo, requestId, isLast);
    }
    public void OnRspQryInvestorPortfSetting(ITradeApi api, CThostFtdcInvestorPortfSettingField investorPortfSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryInvestorPortfSetting(investorPortfSetting, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorInfoCommRec(ITradeApi api, CThostFtdcInvestorInfoCommRecField investorInfoCommRec, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {         
        _queryProcessor.OnRspQryInvestorInfoCommRec(investorInfoCommRec, rspInfo, requestId, isLast);
    }

    public void OnRspQryCombLeg(ITradeApi api, CThostFtdcCombLegField combLeg, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _queryProcessor.OnRspQryCombLeg(combLeg, rspInfo, requestId, isLast);
    }

    #endregion

    #region SPBM
    public void OnRspQrySPBMFutureParameter(ITradeApi api, CThostFtdcSPBMFutureParameterField spbmFutureParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQrySPBMFutureParameter(spbmFutureParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPBMOptionParameter(ITradeApi api, CThostFtdcSPBMOptionParameterField spbmOptionParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQrySPBMOptionParameter(spbmOptionParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPBMIntraParameter(ITradeApi api, CThostFtdcSPBMIntraParameterField spmbIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQrySPBMIntraParameter(spmbIntraParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPBMInterParameter(ITradeApi api, CThostFtdcSPBMInterParameterField spmbInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQrySPBMInterParameter(spmbInterParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPBMPortfDefinition(ITradeApi api, CThostFtdcSPBMPortfDefinitionField spmbPortfDefinition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQrySPBMPortfDefinition(spmbPortfDefinition, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPBMInvestorPortfDef(ITradeApi api, CThostFtdcSPBMInvestorPortfDefField spmbInvestorPortfDef, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQrySPBMInvestorPortfDef(spmbInvestorPortfDef, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorProdSPBMDetail(ITradeApi api, CThostFtdcInvestorProdSPBMDetailField investorProdSPBMDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQryInvestorProdSPBMDetail(investorProdSPBMDetail, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPBMAddOnInterParameter(ITradeApi api, CThostFtdcSPBMAddOnInterParameterField spbmAddOnInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spbmProcessor.OnRspQrySPBMAddOnInterParameter(spbmAddOnInterParameter, rspInfo, requestId, isLast);
    }

    #endregion

    #region SPMM
    public void OnRspQryInvestorCommoditySPMMMargin(ITradeApi api, CThostFtdcInvestorCommoditySPMMMarginField investorCommoditySPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spmmProcessor.OnRspQryInvestorCommoditySPMMMargin(investorCommoditySPMMMargin, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorCommodityGroupSPMMMargin(ITradeApi api, CThostFtdcInvestorCommodityGroupSPMMMarginField investorCommodityGroupSPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spmmProcessor.OnRspQryInvestorCommodityGroupSPMMMargin(investorCommodityGroupSPMMMargin, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPMMInstParam(ITradeApi api, CThostFtdcSPMMInstParamField spmmInstParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spmmProcessor.OnRspQrySPMMInstParam(spmmInstParam, rspInfo, requestId, isLast);
    }

    public void OnRspQrySPMMProductParam(ITradeApi api, CThostFtdcSPMMProductParamField spmmProductParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _spmmProcessor.OnRspQrySPMMProductParam(spmmProductParam, rspInfo, requestId, isLast);
    }
    #endregion

    #region RCAMS
    public void OnRspQryRCAMSCombProductInfo(ITradeApi api, CThostFtdcRCAMSCombProductInfoField rcamsCombProductInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _rcamsProcessor.OnRspQryRCAMSCombProductInfo(rcamsCombProductInfo, rspInfo, requestId, isLast);
    }

    public void OnRspQryRCAMSInstrParameter(ITradeApi api, CThostFtdcRCAMSInstrParameterField rcamsInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _rcamsProcessor.OnRspQryRCAMSInstrParameter(rcamsInstrParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQryRCAMSIntraParameter(ITradeApi api, CThostFtdcRCAMSIntraParameterField rcamsIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _rcamsProcessor.OnRspQryRCAMSIntraParameter(rcamsIntraParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQryRCAMSInterParameter(ITradeApi api, CThostFtdcRCAMSInterParameterField rcamsInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _rcamsProcessor.OnRspQryRCAMSInterParameter(rcamsInterParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQryRCAMSShortOptAdjustParam(ITradeApi api, CThostFtdcRCAMSShortOptAdjustParamField rcamsShortOptAdjustParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _rcamsProcessor.OnRspQryRCAMSShortOptAdjustParam(rcamsShortOptAdjustParam, rspInfo, requestId, isLast);
    }

    public void OnRspQryRCAMSInvestorCombPosition(ITradeApi api, CThostFtdcRCAMSInvestorCombPositionField rcamsInvestorCombPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _rcamsProcessor.OnRspQryRCAMSInvestorCombPosition(rcamsInvestorCombPosition, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorProdRCAMSMargin(ITradeApi api, CThostFtdcInvestorProdRCAMSMarginField investorProdRCAMSMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _rcamsProcessor.OnRspQryInvestorProdRCAMSMargin(investorProdRCAMSMargin, rspInfo, requestId, isLast);
    }
    #endregion

    #region RULE
    public void OnRspQryRULEInstrParameter(ITradeApi api, CThostFtdcRULEInstrParameterField ruleInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _ruleProcessor.OnRspQryRULEInstrParameter(ruleInstrParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQryRULEIntraParameter(ITradeApi api, CThostFtdcRULEIntraParameterField ruleIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _ruleProcessor.OnRspQryRULEIntraParameter(ruleIntraParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQryRULEInterParameter(ITradeApi api, CThostFtdcRULEInterParameterField ruleInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _ruleProcessor.OnRspQryRULEInterParameter(ruleInterParameter, rspInfo, requestId, isLast);
    }

    public void OnRspQryInvestorProdRULEMargin(ITradeApi api, CThostFtdcInvestorProdRULEMarginField investorProdRULEMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        _ruleProcessor.OnRspQryInvestorProdRULEMargin(investorProdRULEMargin, rspInfo, requestId, isLast);
    }
    #endregion

    private readonly TradeQuery _tradeQuery;
    private readonly DefaultTradeApi _tradeApi;
    private readonly ClientContext _clientContext;

    private readonly AuthProcessor _authProcessor;
    private readonly AccountProcessor _accountProcessor;
    private readonly OrderProcessor _orderProcessor;
    private readonly CombActionProcessor _combActionProcessor;
    private readonly ParkedOrderProcessor _parkedOrderProcessor;
    private readonly QueryTradeProcessor _queryTradeProcessor;
    private readonly SettlementProcessor _settlementProcessor;
    private readonly ExecOrderProcessor _execOrderProcessor;
    private readonly QuoteProcessor _quoteProcessor;
    private readonly OptionSelfCloseProcessor _optionSelfCloseProcessor;
    private readonly BankProcessor _bankProcessor;
    private readonly NotificationProcessor _notificationProcessor;
    private readonly CfmmctProcessor _cfmmctProcessor;
    private readonly QueryProcessor _queryProcessor;
    private readonly SPBMProcessor _spbmProcessor;
    private readonly SPMMProcessor _spmmProcessor;
    private readonly RCAMSProcessor _rcamsProcessor;
    private readonly RULEProcessor _ruleProcessor;
    private readonly OffsetSettingProcessor _offsetSettingProcessor;

    public TradeClientCore(ClientSetting clientSetting, ILogger<TradeClient> logger)
    {
        _tradeQuery = new TradeQuery();

        _tradeApi = new DefaultTradeApi(this, clientSetting.TradeVersion, clientSetting.GetFlowPath());
        _tradeApi.OnException += (ex, methodName) => logger.LogError(ex, "[{UserId}]CTP回调执行错误,{MethodName}", clientSetting.UserId, methodName);
        _tradeApi.OnRspQryAction += (n) => _tradeQuery.RspQuery();

        _clientContext = new ClientContext(_tradeApi, clientSetting, logger, _tradeQuery);

        _authProcessor = new AuthProcessor(_clientContext);
        _accountProcessor = new AccountProcessor(_clientContext);
        _orderProcessor = new OrderProcessor(_clientContext);
        _combActionProcessor = new CombActionProcessor(_clientContext);
        _parkedOrderProcessor = new ParkedOrderProcessor(_clientContext);
        _queryTradeProcessor = new QueryTradeProcessor(_clientContext);
        _settlementProcessor = new SettlementProcessor(_clientContext);
        _execOrderProcessor = new ExecOrderProcessor(_clientContext);
        _quoteProcessor = new QuoteProcessor(_clientContext);
        _optionSelfCloseProcessor = new OptionSelfCloseProcessor(_clientContext);
        _bankProcessor = new BankProcessor(_clientContext);
        _notificationProcessor = new NotificationProcessor(_clientContext);
        _cfmmctProcessor = new CfmmctProcessor(_clientContext);
        _queryProcessor = new QueryProcessor(_clientContext);
        _spbmProcessor = new SPBMProcessor(_clientContext);
        _spmmProcessor = new SPMMProcessor(_clientContext);
        _rcamsProcessor = new RCAMSProcessor(_clientContext);
        _ruleProcessor = new RULEProcessor(_clientContext);
        _offsetSettingProcessor = new OffsetSettingProcessor(_clientContext);
    }

    public IClientContext ClientContext => _clientContext;

    public string GetApiVersion()
    {
        return $"{_tradeApi.GetTradeVersion()}-{_tradeApi.GetApiVersion()}";
    }

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    public FrontInfoField GetFrontInfo()
    {
        var field = _tradeApi.GetFrontInfo();

        return new FrontInfoField(field);
    }

    public bool HasLogined()
    {
        return _authProcessor.HasLogined();
    }

    public void Start()
    {
        _authProcessor.Start();

        _tradeQuery.Start();
    }

    public void Stop()
    {
        _authProcessor.Stop();

        _tradeQuery.Stop();
    }

    public int ReqUserAuthMethod(ReqUserAuthMethodField reqUserAuthMethod)
    {
        return _authProcessor.ReqUserAuthMethod(reqUserAuthMethod);
    }

    public int ReqGenUserCaptcha(ReqGenUserCaptchaField reqGenUserCaptcha)
    {
        return _authProcessor.ReqGenUserCaptcha(reqGenUserCaptcha);
    }

    public int ReqGenUserText(ReqGenUserTextField reqGenUserText)
    {
        return _authProcessor.ReqGenUserText(reqGenUserText);
    }

    public int ReqUserLogout(UserLogoutField userLogout)
    {
        return _authProcessor.ReqUserLogout(userLogout);
    }

    public int ReqUserPasswordUpdate(UserPasswordUpdateField userPasswordUpdate)
    {
        return _accountProcessor.ReqUserPasswordUpdate(userPasswordUpdate);
    }

    public int ReqTradingAccountPasswordUpdate(TradingAccountPasswordUpdateField tradingAccountPasswordUpdate)
    {
        return _accountProcessor.ReqTradingAccountPasswordUpdate(tradingAccountPasswordUpdate);
    }

    public int ReqQryTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        return _accountProcessor.ReqQryTradingAccount(qryTradingAccount);
    }

    public int ReqQryInvestor(QryInvestorField qryInvestor)
    {
        return _accountProcessor.ReqQryInvestor(qryInvestor);
    }

    public int ReqQrySecAgentTradingAccount(QryTradingAccountField qryTradingAccount)
    {
        return _accountProcessor.ReqQrySecAgentTradingAccount(qryTradingAccount);
    }

    public int ReqFromBankToFutureByFuture(ReqTransferField reqTransfer)
    {
        return _bankProcessor.ReqFromBankToFutureByFuture(reqTransfer);
    }

    public int ReqQryTransferBank(QryTransferBankField qryTransferBank)
    {
        return _bankProcessor.ReqQryTransferBank(qryTransferBank);
    }

    public int ReqFromFutureToBankByFuture(ReqTransferField reqTransfer)
    {
        return _bankProcessor.ReqFromFutureToBankByFuture(reqTransfer);
    }

    public int ReqQryAccountregister(QryAccountregisterField qryAccountregister)
    {
        return _bankProcessor.ReqQryAccountregister(qryAccountregister);
    }

    public int ReqQryContractBank(QryContractBankField qryContractBank)
    {
        return _bankProcessor.ReqQryContractBank(qryContractBank);
    }

    public int ReqQryTransferSerial(QryTransferSerialField qryTransferSerial)
    {
        return _bankProcessor.ReqQryTransferSerial(qryTransferSerial);
    }

    public int ReqQueryBankAccountMoneyByFuture(ReqQueryAccountField reqQueryAccount)
    {
        return _bankProcessor.ReqQueryBankAccountMoneyByFuture(reqQueryAccount);
    }

    public int ReqQryCFMMCTradingAccountKey(QryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey)
    {
        return _cfmmctProcessor.ReqQryCFMMCTradingAccountKey(qryCFMMCTradingAccountKey);
    }

    public int ReqQueryCFMMCTradingAccountToken(QueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken)
    {
        return _cfmmctProcessor.ReqQueryCFMMCTradingAccountToken(queryCFMMCTradingAccountToken);
    }

    public int ReqQryOrder(QryOrderField qryOrder)
    {
        return _orderProcessor.ReqQryOrder(qryOrder);
    }

    public int ReqQryTrade(QryTradeField qryTrade)
    {
        return _orderProcessor.ReqQryTrade(qryTrade);
    }

    public int ReqQryInvestorPosition(QryInvestorPositionField qryInvestorPosition)
    {
        return _orderProcessor.ReqQryInvestorPosition(qryInvestorPosition);
    }

    public int ReqQryTradingCode(QryTradingCodeField qryTradingCode)
    {
        return _queryTradeProcessor.ReqQryTradingCode(qryTradingCode);
    }

    public int ReqQryInstrumentMarginRate(QryInstrumentMarginRateField qryInstrumentMarginRate)
    {
        return _queryTradeProcessor.ReqQryInstrumentMarginRate(qryInstrumentMarginRate);
    }

    public int ReqQryInstrumentCommissionRate(QryInstrumentCommissionRateField qryInstrumentCommissionRate)
    {
        return _queryTradeProcessor.ReqQryInstrumentCommissionRate(qryInstrumentCommissionRate);
    }

    public int ReqQryExchange(QryExchangeField qryExchange)
    {
        return _queryTradeProcessor.ReqQryExchange(qryExchange);
    }

    public int ReqQryProduct(QryProductField qryProduct)
    {
        return _queryTradeProcessor.ReqQryProduct(qryProduct);
    }

    public int ReqQryInstrument(QryInstrumentField qryInstrument)
    {
        return _queryTradeProcessor.ReqQryInstrument(qryInstrument);
    }

    public int ReqQryDepthMarketData(QryDepthMarketDataField qryDepthMarketData)
    {
        return _queryTradeProcessor.ReqQryDepthMarketData(qryDepthMarketData);
    }

    public int ReqQrySettlementInfo(QrySettlementInfoField qrySettlementInfo)
    {
        return _settlementProcessor.ReqQrySettlementInfo(qrySettlementInfo);
    }

    public int ReqQryInvestorPositionDetail(QryInvestorPositionDetailField qryInvestorPositionDetail)
    {
        return _orderProcessor.ReqQryInvestorPositionDetail(qryInvestorPositionDetail);
    }

    public int ReqQryNotice(QryNoticeField qryNotice)
    {
        return _notificationProcessor.ReqQryNotice(qryNotice);
    }

    public int ReqQrySettlementInfoConfirm(QrySettlementInfoConfirmField qrySettlementInfoConfirm)
    {
        return _settlementProcessor.ReqQrySettlementInfoConfirm(qrySettlementInfoConfirm);
    }

    public int ReqQryInvestorPositionCombineDetail(QryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail)
    {
        return _combActionProcessor.ReqQryInvestorPositionCombineDetail(qryInvestorPositionCombineDetail);
    }

    public int ReqQryCombPromotionParam(QryCombPromotionParamField qryCombPromotionParam)
    {
        return _combActionProcessor.ReqQryCombPromotionParam(qryCombPromotionParam);
    }

    public int ReqQryClassifiedInstrument(QryClassifiedInstrumentField qryClassifiedInstrument)
    {
        return _queryTradeProcessor.ReqQryClassifiedInstrument(qryClassifiedInstrument);
    }

    public int ReqQryRiskSettleInvstPosition(QryRiskSettleInvstPositionField qryRiskSettleInvstPosition)
    {
        return _queryProcessor.ReqQryRiskSettleInvstPosition(qryRiskSettleInvstPosition);
    }

    public int ReqQryRiskSettleProductStatus(QryRiskSettleProductStatusField qryRiskSettleProductStatus)
    {
        return _queryProcessor.ReqQryRiskSettleProductStatus(qryRiskSettleProductStatus);
    }

    public int ReqQrySPBMFutureParameter(QrySPBMFutureParameterField qrySPBMFutureParameter)
    {
        return _spbmProcessor.ReqQrySPBMFutureParameter(qrySPBMFutureParameter);
    }

    public int ReqQrySPBMOptionParameter(QrySPBMOptionParameterField qrySPBMOptionParameter)
    {
        return _spbmProcessor.ReqQrySPBMOptionParameter(qrySPBMOptionParameter);
    }

    public int ReqQrySPBMIntraParameter(QrySPBMIntraParameterField qrySPBMIntraParameter)
    {
        return _spbmProcessor.ReqQrySPBMIntraParameter(qrySPBMIntraParameter);
    }

    public int ReqQrySPBMInterParameter(QrySPBMInterParameterField qrySPBMInterParameter)
    {
        return _spbmProcessor.ReqQrySPBMInterParameter(qrySPBMInterParameter);
    }

    public int ReqQrySPBMPortfDefinition(QrySPBMPortfDefinitionField qrySPBMPortfDefinition)
    {
        return _spbmProcessor.ReqQrySPBMPortfDefinition(qrySPBMPortfDefinition);
    }

    public int ReqQrySPBMInvestorPortfDef(QrySPBMInvestorPortfDefField qrySPBMInvestorPortfDef)
    {
        return _spbmProcessor.ReqQrySPBMInvestorPortfDef(qrySPBMInvestorPortfDef);
    }

    public int ReqQryInvestorProdSPBMDetail(QryInvestorProdSPBMDetailField qryInvestorProdSPBMDetail)
    {
        return _spbmProcessor.ReqQryInvestorProdSPBMDetail(qryInvestorProdSPBMDetail);
    }

    public int ReqQryInvestorPortfMarginRatio(QryInvestorPortfMarginRatioField qryInvestorPortfMarginRatio)
    {
        return _queryProcessor.ReqQryInvestorPortfMarginRatio(qryInvestorPortfMarginRatio);
    }

    public int ReqQryEWarrantOffset(QryEWarrantOffsetField qryEWarrantOffset)
    {
        return _queryProcessor.ReqQryEWarrantOffset(qryEWarrantOffset);
    }

    public int ReqQryInvestorProductGroupMargin(QryInvestorProductGroupMarginField qryInvestorProductGroupMargin)
    {
        return _queryTradeProcessor.ReqQryInvestorProductGroupMargin(qryInvestorProductGroupMargin);
    }

    public int ReqQryExchangeMarginRate(QryExchangeMarginRateField qryExchangeMarginRate)
    {
        return _queryTradeProcessor.ReqQryExchangeMarginRate(qryExchangeMarginRate);
    }

    public int ReqQryExchangeMarginRateAdjust(QryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust)
    {
        return _queryTradeProcessor.ReqQryExchangeMarginRateAdjust(qryExchangeMarginRateAdjust);
    }

    public int ReqQryExchangeRate(QryExchangeRateField qryExchangeRate)
    {
        return _queryProcessor.ReqQryExchangeRate(qryExchangeRate);
    }

    public int ReqQrySecAgentACIdMap(QrySecAgentACIdMapField qrySecAgentACIdMap)
    {
        return _queryProcessor.ReqQrySecAgentACIdMap(qrySecAgentACIdMap);
    }

    public int ReqQryProductExchRate(QryProductExchRateField qryProductExchRate)
    {
        return _queryProcessor.ReqQryProductExchRate(qryProductExchRate);
    }

    public int ReqQryProductGroup(QryProductGroupField qryProductGroup)
    {
        return _queryTradeProcessor.ReqQryProductGroup(qryProductGroup);
    }

    public int ReqQryMMInstrumentCommissionRate(QryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate)
    {
        return _queryProcessor.ReqQryMMInstrumentCommissionRate(qryMMInstrumentCommissionRate);
    }

    public int ReqQryMMOptionInstrCommRate(QryMMOptionInstrCommRateField qryMMOptionInstrCommRate)
    {
        return _queryProcessor.ReqQryMMOptionInstrCommRate(qryMMOptionInstrCommRate);
    }

    public int ReqQryInstrumentOrderCommRate(QryInstrumentOrderCommRateField qryInstrumentOrderCommRate)
    {
        return _queryTradeProcessor.ReqQryInstrumentOrderCommRate(qryInstrumentOrderCommRate);
    }

    public int ReqQrySecAgentCheckMode(QrySecAgentCheckModeField qrySecAgentCheckMode)
    {
        return _queryProcessor.ReqQrySecAgentCheckMode(qrySecAgentCheckMode);
    }

    public int ReqQrySecAgentTradeInfo(QrySecAgentTradeInfoField qrySecAgentTradeInfo)
    {
        return _queryProcessor.ReqQrySecAgentTradeInfo(qrySecAgentTradeInfo);
    }

    public int ReqQryOptionInstrTradeCost(QryOptionInstrTradeCostField qryOptionInstrTradeCost)
    {
        return _optionSelfCloseProcessor.ReqQryOptionInstrTradeCost(qryOptionInstrTradeCost);
    }

    public int ReqQryOptionInstrCommRate(QryOptionInstrCommRateField qryOptionInstrCommRate)
    {
        return _optionSelfCloseProcessor.ReqQryOptionInstrCommRate(qryOptionInstrCommRate);
    }

    public int ReqQryExecOrder(QryExecOrderField qryExecOrder)
    {
        return _execOrderProcessor.ReqQryExecOrder(qryExecOrder);
    }

    public int ReqQryForQuote(QryForQuoteField qryForQuote)
    {
        return _quoteProcessor.ReqQryForQuote(qryForQuote);
    }

    public int ReqQryQuote(QryQuoteField qryQuote)
    {
        return _quoteProcessor.ReqQryQuote(qryQuote);
    }

    public int ReqQryOptionSelfClose(QryOptionSelfCloseField qryOptionSelfClose)
    {
        return _optionSelfCloseProcessor.ReqQryOptionSelfClose(qryOptionSelfClose);
    }

    public int ReqQryInvestUnit(QryInvestUnitField qryInvestUnit)
    {
        return _queryTradeProcessor.ReqQryInvestUnit(qryInvestUnit);
    }

    public int ReqQryCombInstrumentGuard(QryCombInstrumentGuardField qryCombInstrumentGuard)
    {
        return _queryProcessor.ReqQryCombInstrumentGuard(qryCombInstrumentGuard);
    }

    public int ReqQryCombAction(QryCombActionField qryCombAction)
    {
        return _combActionProcessor.ReqQryCombAction(qryCombAction);
    }

    public int ReqQryParkedOrder(QryParkedOrderField qryParkedOrder)
    {
        return _parkedOrderProcessor.ReqQryParkedOrder(qryParkedOrder);
    }

    public int ReqQryParkedOrderAction(QryParkedOrderActionField qryParkedOrderAction)
    {
        return _parkedOrderProcessor.ReqQryParkedOrderAction(qryParkedOrderAction);
    }

    public int ReqQryTradingNotice(QryTradingNoticeField qryTradingNotice)
    {
        return _notificationProcessor.ReqQryTradingNotice(qryTradingNotice);
    }

    public int ReqQryBrokerTradingParams(QryBrokerTradingParamsField qryBrokerTradingParams)
    {
        return _queryTradeProcessor.ReqQryBrokerTradingParams(qryBrokerTradingParams);
    }

    public int ReqQryBrokerTradingAlgos(QryBrokerTradingAlgosField qryBrokerTradingAlgos)
    {
        return _queryTradeProcessor.ReqQryBrokerTradingAlgos(qryBrokerTradingAlgos);
    }

    public int ReqOrderInsert(InputOrderField inputOrder)
    {
        return _orderProcessor.ReqOrderInsert(inputOrder);
    }

    public int ReqParkedOrderInsert(ParkedOrderField parkedOrder)
    {
        return _parkedOrderProcessor.ReqParkedOrderInsert(parkedOrder);
    }

    public int ReqParkedOrderAction(ParkedOrderActionField parkedOrderAction)
    {
        return _parkedOrderProcessor.ReqParkedOrderAction(parkedOrderAction);
    }

    public int ReqOrderAction(InputOrderActionField inputOrderAction)
    {
        return _orderProcessor.ReqOrderAction(inputOrderAction);
    }

    public int ReqQryMaxOrderVolume(QryMaxOrderVolumeField qryMaxOrderVolume)
    {
        return _queryTradeProcessor.ReqQryMaxOrderVolume(qryMaxOrderVolume);
    }

    public int ReqSettlementInfoConfirm(SettlementInfoConfirmField pSettlementInfoConfirm)
    {
        return _settlementProcessor.ReqSettlementInfoConfirm(pSettlementInfoConfirm);
    }

    public int ReqRemoveParkedOrder(RemoveParkedOrderField removeParkedOrder)
    {
        return _parkedOrderProcessor.ReqRemoveParkedOrder(removeParkedOrder);
    }

    public int ReqRemoveParkedOrderAction(RemoveParkedOrderActionField removeParkedOrderAction)
    {
        return _parkedOrderProcessor.ReqRemoveParkedOrderAction(removeParkedOrderAction);
    }

    public int ReqExecOrderInsert(InputExecOrderField inputExecOrder)
    {
        return _execOrderProcessor.ReqExecOrderInsert(inputExecOrder);
    }

    public int ReqExecOrderAction(InputExecOrderActionField inputExecOrderAction)
    {
        return _execOrderProcessor.ReqExecOrderAction(inputExecOrderAction);
    }

    public int ReqForQuoteInsert(InputForQuoteField inputForQuote)
    {
        return _quoteProcessor.ReqForQuoteInsert(inputForQuote);
    }

    public int ReqQuoteInsert(InputQuoteField inputQuote)
    {
        return _quoteProcessor.ReqQuoteInsert(inputQuote);
    }

    public int ReqQuoteAction(InputQuoteActionField inputQuoteAction)
    {
        return _quoteProcessor.ReqQuoteAction(inputQuoteAction);
    }

    public int ReqBatchOrderAction(InputBatchOrderActionField inputBatchOrderAction)
    {
        return _orderProcessor.ReqBatchOrderAction(inputBatchOrderAction);
    }

    public int ReqOptionSelfCloseInsert(InputOptionSelfCloseField inputOptionSelfClose)
    {
        return _optionSelfCloseProcessor.ReqOptionSelfCloseInsert(inputOptionSelfClose);
    }

    public int ReqOptionSelfCloseAction(InputOptionSelfCloseActionField inputOptionSelfCloseAction)
    {
        return _optionSelfCloseProcessor.ReqOptionSelfCloseAction(inputOptionSelfCloseAction);
    }

    public int ReqCombActionInsert(InputCombActionField inputCombAction)
    {
        return _combActionProcessor.ReqCombActionInsert(inputCombAction);
    }

    public int ReqQryInvestorCommoditySPMMMargin(QryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin)
    {
        return _spmmProcessor.ReqQryInvestorCommoditySPMMMargin(qryInvestorCommoditySPMMMargin);
    }

    public int ReqQryInvestorCommodityGroupSPMMMargin(QryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin)
    {
        return _spmmProcessor.ReqQryInvestorCommodityGroupSPMMMargin(qryInvestorCommodityGroupSPMMMargin);
    }

    public int ReqQrySPMMInstParam(QrySPMMInstParamField qrySPMMInstParam)
    {
        return _spmmProcessor.ReqQrySPMMInstParam(qrySPMMInstParam);
    }

    public int ReqQrySPMMProductParam(QrySPMMProductParamField qrySPMMProductParam)
    {
        return _spmmProcessor.ReqQrySPMMProductParam(qrySPMMProductParam);
    }

    /// <summary>
    /// 请求查询SPBM附加跨品种抵扣参数
    /// </summary>
    /// <param name="qrySPBMAddOnInterParameter">查询SPBM附加跨品种抵扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQrySPBMAddOnInterParameter(QrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter)
    {
        return _spbmProcessor.ReqQrySPBMAddOnInterParameter(qrySPBMAddOnInterParameter);
    }

    /// <summary>
    /// 请求查询RCAMS组合产品信息
    /// </summary>
    /// <param name="qryRCAMSCombProductInfo">查询RCAMS组合产品信息</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSCombProductInfo(QryRCAMSCombProductInfoField qryRCAMSCombProductInfo)
    {
        return _rcamsProcessor.ReqQryRCAMSCombProductInfo(qryRCAMSCombProductInfo);
    }

    /// <summary>
    /// 请求查询RCAMS合约参数
    /// </summary>
    /// <param name="qryRCAMSInstrParameter">查询RCAMS合约参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSInstrParameter(QryRCAMSInstrParameterField qryRCAMSInstrParameter)
    {
        return _rcamsProcessor.ReqQryRCAMSInstrParameter(qryRCAMSInstrParameter);
    }

    /// <summary>
    /// 请求查询RCAMS品种内对锁仓折扣参数
    /// </summary>
    /// <param name="qryRCAMSIntraParameter">查询RCAMS品种内对锁仓折扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSIntraParameter(QryRCAMSIntraParameterField qryRCAMSIntraParameter)
    {
        return _rcamsProcessor.ReqQryRCAMSIntraParameter(qryRCAMSIntraParameter);
    }

    /// <summary>
    /// 请求查询RCAMS跨品种抵扣参数
    /// </summary>
    /// <param name="qryRCAMSInterParameter">查询RCAMS跨品种抵扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSInterParameter(QryRCAMSInterParameterField qryRCAMSInterParameter)
    {
        return _rcamsProcessor.ReqQryRCAMSInterParameter(qryRCAMSInterParameter);
    }

    /// <summary>
    /// 请求查询RCAMS空头期权调整参数
    /// </summary>
    /// <param name="qryRCAMSShortOptAdjustParam">查询RCAMS空头期权调整参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSShortOptAdjustParam(QryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam)
    {
        return _rcamsProcessor.ReqQryRCAMSShortOptAdjustParam(qryRCAMSShortOptAdjustParam);
    }

    /// <summary>
    /// 请求查询RCAMS投资者组合持仓
    /// </summary>
    /// <param name="qryRCAMSInvestorCombPosition">查询RCAMS投资者组合持仓</param>
    /// <returns>请求ID</returns>
    public int ReqQryRCAMSInvestorCombPosition(QryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition)
    {
        return _rcamsProcessor.ReqQryRCAMSInvestorCombPosition(qryRCAMSInvestorCombPosition);
    }

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金
    /// </summary>
    /// <param name="qryInvestorProdRCAMSMargin">查询投资者品种/跨品种保证金</param>
    /// <returns>请求ID</returns>
    public int ReqQryInvestorProdRCAMSMargin(QryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin)
    {
        return _rcamsProcessor.ReqQryInvestorProdRCAMSMargin(qryInvestorProdRCAMSMargin);
    }

    /// <summary>
    /// 请求查询RULE合约参数
    /// </summary>
    /// <param name="qryRULEInstrParameter">查询RULE合约参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRULEInstrParameter(QryRULEInstrParameterField qryRULEInstrParameter)
    {
        return _ruleProcessor.ReqQryRULEInstrParameter(qryRULEInstrParameter);
    }

    /// <summary>
    /// 请求查询RULE品种内对锁仓折扣参数
    /// </summary>
    /// <param name="qryRULEIntraParameter">查询RULE品种内对锁仓折扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRULEIntraParameter(QryRULEIntraParameterField qryRULEIntraParameter)
    {
        return _ruleProcessor.ReqQryRULEIntraParameter(qryRULEIntraParameter);
    }

    /// <summary>
    /// 请求查询RULE跨品种抵扣参数
    /// </summary>
    /// <param name="qryRULEInterParameter">查询RULE跨品种抵扣参数</param>
    /// <returns>请求ID</returns>
    public int ReqQryRULEInterParameter(QryRULEInterParameterField qryRULEInterParameter)
    {
        return _ruleProcessor.ReqQryRULEInterParameter(qryRULEInterParameter);
    }

    /// <summary>
    /// 请求查询投资者产品RULE保证金
    /// </summary>
    /// <param name="qryInvestorProdRULEMargin">查询投资者产品RULE保证金</param>
    /// <returns>请求ID</returns>
    public int ReqQryInvestorProdRULEMargin(QryInvestorProdRULEMarginField qryInvestorProdRULEMargin)
    {
        return _ruleProcessor.ReqQryInvestorProdRULEMargin(qryInvestorProdRULEMargin);
    }

    /// <summary>
    /// 投资者新型组合保证金开关查询
    /// </summary>
    /// <param name="qryInvestorPortfSetting"></param>
    /// <returns></returns>
    public int ReqQryInvestorPortfSetting(QryInvestorPortfSettingField qryInvestorPortfSetting)
    {
        return _queryProcessor.ReqQryInvestorPortfSetting(qryInvestorPortfSetting);
    }

    /// <summary>
    /// 投资者申报费阶梯收取记录查询
    /// </summary>
    /// <param name="qryInvestorInfoCommRec"></param>
    /// <returns></returns>
    public int ReqQryInvestorInfoCommRec(QryInvestorInfoCommRecField qryInvestorInfoCommRec)
    {
        return _queryProcessor.ReqQryInvestorInfoCommRec(qryInvestorInfoCommRec);
    }

    /// <summary>
    /// 组合腿信息查询
    /// </summary>
    /// <param name="qryCombLeg"></param>
    /// <returns></returns>
    public int ReqQryCombLeg(QryCombLegField qryCombLeg)
    {
        return _queryProcessor.ReqQryCombLeg(qryCombLeg);
    }

    /// <summary>
    /// 对冲设置请求
    /// </summary>
    /// <param name="inputOffsetSetting"></param>
    /// <returns></returns>
    public int ReqOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
       return _offsetSettingProcessor.ReqOffsetSetting(inputOffsetSetting);
    }

    /// <summary>
    /// 对冲设置撤销请求
    /// </summary>
    /// <param name="inputOffsetSetting"></param>
    /// <returns></returns>
    public int ReqCancelOffsetSetting(InputOffsetSettingField inputOffsetSetting)
    {
       return _offsetSettingProcessor.ReqCancelOffsetSetting(inputOffsetSetting);
    }

    /// <summary>
    /// 投资者对冲设置查询
    /// </summary>
    /// <param name="qryOffsetSetting"></param>
    /// <returns></returns>
    public int ReqQryOffsetSetting(QryOffsetSettingField qryOffsetSetting)
    {
       return _offsetSettingProcessor.ReqQryOffsetSetting(qryOffsetSetting);
    }
}
