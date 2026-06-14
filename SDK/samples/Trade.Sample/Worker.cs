using Ctp.Sdk.Data.Fields;
using Trade.Client.Core;

namespace Trade.Sample;

public class Worker : IHostedService
{
    private readonly ILogger<Worker> _logger;
    private readonly ITradeClient _tradeClient;

    public Worker(ILogger<Worker> logger, ITradeClient tradeClient)
    {
        _logger = logger;

        _tradeClient = tradeClient;

        _tradeClient.ClientContext.OnLoginSuccess += TradeClient_OnLoginSuccess;
        _tradeClient.ClientContext.OnCallBack += ClientContext_OnRspCallBack;
    }

    private void ClientContext_OnRspCallBack(string name, object? data, RspInfoField? rspInfo)
    {
        if (rspInfo == null)
        {
            _logger.LogInformation("{name},响应的数据为：{@data}", name, data);
        }
        else
        {
            _logger.LogInformation("{name},错误信息: {@rspInfo},响应的数据为：{@data}", name, rspInfo, data);
        }
    }
    private void TradeClient_OnLoginSuccess(RspUserLoginField obj)
    {
        //_tradeClient.ReqGenUserCaptcha(new ReqGenUserCaptchaField());
        //_tradeClient.ReqGenUserText(new ReqGenUserTextField());
        //_tradeClient.ReqUserAuthMethod(new ReqUserAuthMethodField());
        ////_tradeClient.ReqUserLogout(new UserLogoutField());

        //_tradeClient.ReqQryTradingAccount(new QryTradingAccountField());
        //_tradeClient.ReqQryInvestor(new QryInvestorField());
        //_tradeClient.ReqQrySecAgentTradingAccount(new QryTradingAccountField());
        //_tradeClient.ReqTradingAccountPasswordUpdate(new TradingAccountPasswordUpdateField());
        //_tradeClient.ReqUserPasswordUpdate(new UserPasswordUpdateField());

        //_tradeClient.ReqFromBankToFutureByFuture(new ReqTransferField());
        //_tradeClient.ReqFromFutureToBankByFuture(new ReqTransferField());
        //_tradeClient.ReqQryAccountregister(new QryAccountregisterField());
        //_tradeClient.ReqQryContractBank(new QryContractBankField());
        //_tradeClient.ReqQryTransferBank(new QryTransferBankField());
        //_tradeClient.ReqQryTransferSerial(new QryTransferSerialField());
        //_tradeClient.ReqQueryBankAccountMoneyByFuture(new ReqQueryAccountField());

        //_tradeClient.ReqQryCFMMCTradingAccountKey(new QryCFMMCTradingAccountKeyField());
        //_tradeClient.ReqQueryCFMMCTradingAccountToken(new QueryCFMMCTradingAccountTokenField());

        //_tradeClient.ReqQrySettlementInfo(new QrySettlementInfoField() { TradingDay = "20250312" });
        //_tradeClient.ReqQrySettlementInfoConfirm(new QrySettlementInfoConfirmField());
        //_tradeClient.ReqSettlementInfoConfirm(new SettlementInfoConfirmField());

        //_tradeClient.ReqOrderInsert(new InputOrderField
        //{
        //    InstrumentId = "c2505",
        //    ExchangeId = "DCE",
        //    OrderPriceType = OrderPriceTypeType.LimitPrice,
        //    Direction = DirectionType.Buy,
        //    CombOffsetFlag = Extensions.ToMapString([OffsetFlagType.Open]),
        //    CombHedgeFlag = Extensions.ToMapString([HedgeFlagType.Speculation]),
        //    LimitPrice = 2306,
        //    VolumeTotalOriginal = 1,
        //    TimeCondition = TimeConditionType.GFD,
        //    VolumeCondition = VolumeConditionType.AV,
        //    MinVolume = 1,
        //    ContingentCondition = ContingentConditionType.Immediately,
        //    StopPrice = 0,
        //    ForceCloseReason = ForceCloseReasonType.NotForceClose,
        //});

        //_tradeClient.ReqQryOrder(new QryOrderField());
        //_tradeClient.ReqQryTrade(new QryTradeField());
        //_tradeClient.ReqQryInvestorPosition(new QryInvestorPositionField());
        //_tradeClient.ReqQryInvestorPositionDetail(new QryInvestorPositionDetailField());

        //_tradeClient.ReqQryTradingCode(new QryTradingCodeField());
        //_tradeClient.ReqQryInstrumentCommissionRate(new QryInstrumentCommissionRateField { InstrumentId = "c2505"});
        //_tradeClient.ReqQryInstrumentMarginRate(new QryInstrumentMarginRateField { InstrumentId = "c2505" });
        //_tradeClient.ReqQryInstrumentMarginRate(new QryInstrumentMarginRateField());
        //_tradeClient.ReqQryExchange(new QryExchangeField());
        //_tradeClient.ReqQryProduct(new QryProductField() { ProductId = "c" });
        //_tradeClient.ReqQryInstrument(new QryInstrumentField() { InstrumentId = "c2505" });
        //_tradeClient.ReqQryDepthMarketData(new QryDepthMarketDataField() { InstrumentId = "c2505" });

        //_tradeClient.ReqQryNotice(new QryNoticeField());
        //_tradeClient.ReqQryInvestorPositionCombineDetail(new QryInvestorPositionCombineDetailField());
        //_tradeClient.ReqQryCombPromotionParam(new QryCombPromotionParamField());
        //_tradeClient.ReqQryClassifiedInstrument(new QryClassifiedInstrumentField());
        //_tradeClient.ReqQryRiskSettleInvstPosition(new QryRiskSettleInvstPositionField());
        //_tradeClient.ReqQryRiskSettleProductStatus(new QryRiskSettleProductStatusField());

        //_tradeClient.ReqQrySPBMFutureParameter(new QrySPBMFutureParameterField());
        //_tradeClient.ReqQrySPBMOptionParameter(new QrySPBMOptionParameterField());
        //_tradeClient.ReqQrySPBMIntraParameter(new QrySPBMIntraParameterField());
        //_tradeClient.ReqQrySPBMInterParameter(new QrySPBMInterParameterField());
        //_tradeClient.ReqQrySPBMPortfDefinition(new QrySPBMPortfDefinitionField());
        //_tradeClient.ReqQrySPBMInvestorPortfDef(new QrySPBMInvestorPortfDefField());
        //_tradeClient.ReqQryInvestorProdSPBMDetail(new QryInvestorProdSPBMDetailField());

        //_tradeClient.ReqQryInvestorPortfMarginRatio(new QryInvestorPortfMarginRatioField());
        //_tradeClient.ReqQryEWarrantOffset(new QryEWarrantOffsetField());
        //_tradeClient.ReqQryInvestorProductGroupMargin(new QryInvestorProductGroupMarginField());
        //_tradeClient.ReqQryExchangeMarginRate(new QryExchangeMarginRateField());
        //_tradeClient.ReqQryExchangeMarginRateAdjust(new QryExchangeMarginRateAdjustField());
        //_tradeClient.ReqQrySecAgentACIdMap(new QrySecAgentACIdMapField());

        //_tradeClient.ReqQryProductExchRate(new QryProductExchRateField());
        //_tradeClient.ReqQryMMInstrumentCommissionRate(new QryMMInstrumentCommissionRateField());
        //_tradeClient.ReqQrySecAgentCheckMode(new QrySecAgentCheckModeField());
        //_tradeClient.ReqQrySecAgentTradeInfo(new QrySecAgentTradeInfoField());

        //_tradeClient.ReqQryProductGroup(new QryProductGroupField());
        //_tradeClient.ReqQryMMOptionInstrCommRate(new QryMMOptionInstrCommRateField());
        //_tradeClient.ReqQryInstrumentOrderCommRate(new QryInstrumentOrderCommRateField());
        //_tradeClient.ReqQryOptionInstrTradeCost(new QryOptionInstrTradeCostField());
        //_tradeClient.ReqQryOptionInstrCommRate(new QryOptionInstrCommRateField());

        //_tradeClient.ReqQryExecOrder(new QryExecOrderField());
        //_tradeClient.ReqQryForQuote(new QryForQuoteField());
        //_tradeClient.ReqQryQuote(new QryQuoteField());
        //_tradeClient.ReqQryOptionSelfClose(new QryOptionSelfCloseField());
        //_tradeClient.ReqQryInvestUnit(new QryInvestUnitField());//没有这个功能的查询，需要处理query
        //_tradeClient.ReqQryCombInstrumentGuard(new QryCombInstrumentGuardField());
        //_tradeClient.ReqQryCombAction(new QryCombActionField());
        //_tradeClient.ReqQryParkedOrder(new QryParkedOrderField());
        //_tradeClient.ReqQryParkedOrderAction(new QryParkedOrderActionField());

        //_tradeClient.ReqQryTradingNotice(new QryTradingNoticeField());
        //_tradeClient.ReqQryBrokerTradingParams(new QryBrokerTradingParamsField());
        //_tradeClient.ReqQryBrokerTradingAlgos(new QryBrokerTradingAlgosField());

        //_tradeClient.ReqParkedOrderInsert(new ParkedOrderField());
        //_tradeClient.ReqParkedOrderAction(new ParkedOrderActionField());
        //_tradeClient.ReqQryMaxOrderVolume(new QryMaxOrderVolumeField());
        //_tradeClient.ReqRemoveParkedOrder(new RemoveParkedOrderField());
        //_tradeClient.ReqRemoveParkedOrderAction(new RemoveParkedOrderActionField());
        //_tradeClient.ReqExecOrderInsert(new InputExecOrderField());
        //_tradeClient.ReqExecOrderAction(new InputExecOrderActionField());

        //_tradeClient.ReqForQuoteInsert(new InputForQuoteField());
        //_tradeClient.ReqQuoteInsert(new InputQuoteField());
        //_tradeClient.ReqQuoteAction(new InputQuoteActionField());
        //_tradeClient.ReqBatchOrderAction(new InputBatchOrderActionField());
        //_tradeClient.ReqOptionSelfCloseInsert(new InputOptionSelfCloseField());
        //_tradeClient.ReqOptionSelfCloseAction(new InputOptionSelfCloseActionField());
        //_tradeClient.ReqCombActionInsert(new InputCombActionField());
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("API版本：{Version}", _tradeClient.GetApiVersion());

        _tradeClient.Start();

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _tradeClient.Stop();

        return Task.CompletedTask;
    }
}
