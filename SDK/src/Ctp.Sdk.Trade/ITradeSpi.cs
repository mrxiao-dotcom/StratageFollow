using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Trade;
/// <summary>
/// 交易的消息回报
/// </summary>
public interface ITradeSpi
{
    /// <summary>
    ///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    void OnFrontConnected(ITradeApi api);

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reason">
    /// 错误原因
    ///        0x1001 网络读失败
    ///        0x1002 网络写失败
    ///        0x2001 接收心跳超时
    ///        0x2002 发送心跳失败
    ///        0x2003 收到错误报文
    /// </param>
    void OnFrontDisconnected(ITradeApi api, int reason);

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    /// <param name="api"></param>
    /// <param name="timeLapse">距离上次接收报文的时间</param>
    void OnHeartBeatWarning(ITradeApi api, int timeLapse);

    /// <summary>
    /// 客户端认证响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspAuthenticateField"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspAuthenticate(ITradeApi api, CThostFtdcRspAuthenticateField rspAuthenticateField, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 登录请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspUserLogin"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUserLogin(ITradeApi api, CThostFtdcRspUserLoginField rspUserLogin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 登出请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="userLogout"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUserLogout(ITradeApi api, CThostFtdcUserLogoutField userLogout, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 用户口令更新请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="userPasswordUpdate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUserPasswordUpdate(ITradeApi api, CThostFtdcUserPasswordUpdateField userPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 资金账户口令更新请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="tradingAccountPasswordUpdate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspTradingAccountPasswordUpdate(ITradeApi api, CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 查询用户当前支持的认证模式的回复
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspUserAuthMethod"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUserAuthMethod(ITradeApi api, CThostFtdcRspUserAuthMethodField rspUserAuthMethod, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 获取图形验证码请求的回复
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspGenUserCaptcha"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspGenUserCaptcha(ITradeApi api, CThostFtdcRspGenUserCaptchaField rspGenUserCaptcha, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 获取短信验证码请求的回复
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspGenUserText"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspGenUserText(ITradeApi api, CThostFtdcRspGenUserTextField rspGenUserText, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 报单录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOrder"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspOrderInsert(ITradeApi api, CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 预埋单录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="parkedOrder"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspParkedOrderInsert(ITradeApi api, CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 预埋撤单录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="parkedOrderAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspParkedOrderAction(ITradeApi api, CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 报单操作请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOrderAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspOrderAction(ITradeApi api, CThostFtdcInputOrderActionField inputOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 查询最大报单数量响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="qryMaxOrderVolume"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryMaxOrderVolume(ITradeApi api, CThostFtdcQryMaxOrderVolumeField qryMaxOrderVolume, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者结算结果确认响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="settlementInfoConfirm"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspSettlementInfoConfirm(ITradeApi api, CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 删除预埋单响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="removeParkedOrder"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspRemoveParkedOrder(ITradeApi api, CThostFtdcRemoveParkedOrderField removeParkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 删除预埋撤单响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="removeParkedOrderAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspRemoveParkedOrderAction(ITradeApi api, CThostFtdcRemoveParkedOrderActionField removeParkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 执行宣告录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputExecOrder"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspExecOrderInsert(ITradeApi api, CThostFtdcInputExecOrderField inputExecOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 执行宣告操作请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputExecOrderAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspExecOrderAction(ITradeApi api, CThostFtdcInputExecOrderActionField inputExecOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 询价录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputForQuote"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspForQuoteInsert(ITradeApi api, CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 报价录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputQuote"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQuoteInsert(ITradeApi api, CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 报价操作请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputQuoteAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQuoteAction(ITradeApi api, CThostFtdcInputQuoteActionField inputQuoteAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 批量报单操作请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputBatchOrderAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspBatchOrderAction(ITradeApi api, CThostFtdcInputBatchOrderActionField inputBatchOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 期权自对冲录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOptionSelfClose"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspOptionSelfCloseInsert(ITradeApi api, CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 期权自对冲操作请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOptionSelfCloseAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspOptionSelfCloseAction(ITradeApi api, CThostFtdcInputOptionSelfCloseActionField inputOptionSelfCloseAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 申请组合录入请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputCombAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspCombActionInsert(ITradeApi api, CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询报单响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="order"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryOrder(ITradeApi api, CThostFtdcOrderField order, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询成交响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="trade"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryTrade(ITradeApi api, CThostFtdcTradeField trade, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询投资者持仓响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorPosition"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorPosition(ITradeApi api, CThostFtdcInvestorPositionField investorPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询资金账户响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="tradingAccount"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryTradingAccount(ITradeApi api, CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询投资者响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investor"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestor(ITradeApi api, CThostFtdcInvestorField investor, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询交易编码响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="tradingCode"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryTradingCode(ITradeApi api, CThostFtdcTradingCodeField tradingCode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询合约保证金率响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="instrumentMarginRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInstrumentMarginRate(ITradeApi api, CThostFtdcInstrumentMarginRateField instrumentMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询合约手续费率响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="instrumentCommissionRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInstrumentCommissionRate(ITradeApi api, CThostFtdcInstrumentCommissionRateField instrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询交易所响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="exchange"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryExchange(ITradeApi api, CThostFtdcExchangeField exchange, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询产品响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="product"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryProduct(ITradeApi api, CThostFtdcProductField product, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询合约响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="instrument"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInstrument(ITradeApi api, CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询行情响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="depthMarketData"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryDepthMarketData(ITradeApi api, CThostFtdcDepthMarketDataField depthMarketData, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询投资者结算结果响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="settlementInfo"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySettlementInfo(ITradeApi api, CThostFtdcSettlementInfoField settlementInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询转帐银行响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="transferBank"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryTransferBank(ITradeApi api, CThostFtdcTransferBankField transferBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询投资者持仓明细响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorPositionDetail"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorPositionDetail(ITradeApi api, CThostFtdcInvestorPositionDetailField investorPositionDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询客户通知响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="notice"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryNotice(ITradeApi api, CThostFtdcNoticeField notice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询结算信息确认响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="settlementInfoConfirm"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySettlementInfoConfirm(ITradeApi api, CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询投资者持仓明细响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorPositionCombineDetail"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorPositionCombineDetail(ITradeApi api, CThostFtdcInvestorPositionCombineDetailField investorPositionCombineDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 查询保证金监管系统经纪公司资金账户密钥响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="cFMMCTradingAccountKey"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryCFMMCTradingAccountKey(ITradeApi api, CThostFtdcCFMMCTradingAccountKeyField cFMMCTradingAccountKey, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询仓单折抵信息响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="eWarrantOffset"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryEWarrantOffset(ITradeApi api, CThostFtdcEWarrantOffsetField eWarrantOffset, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorProductGroupMargin"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorProductGroupMargin(ITradeApi api, CThostFtdcInvestorProductGroupMarginField investorProductGroupMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询交易所保证金率响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="exchangeMarginRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryExchangeMarginRate(ITradeApi api, CThostFtdcExchangeMarginRateField exchangeMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询交易所调整保证金率响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="exchangeMarginRateAdjust"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryExchangeMarginRateAdjust(ITradeApi api, CThostFtdcExchangeMarginRateAdjustField exchangeMarginRateAdjust, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询汇率响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="exchangeRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryExchangeRate(ITradeApi api, CThostFtdcExchangeRateField exchangeRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询二级代理操作员银期权限响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="secAgentACIDMap"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySecAgentACIDMap(ITradeApi api, CThostFtdcSecAgentACIdMapField secAgentACIDMap, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询产品报价汇率
    /// </summary>
    /// <param name="api"></param>
    /// <param name="productExchRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryProductExchRate(ITradeApi api, CThostFtdcProductExchRateField productExchRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询产品组
    /// </summary>
    /// <param name="api"></param>
    /// <param name="productGroup"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryProductGroup(ITradeApi api, CThostFtdcProductGroupField productGroup, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询做市商合约手续费率响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="mMInstrumentCommissionRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryMMInstrumentCommissionRate(ITradeApi api, CThostFtdcMMInstrumentCommissionRateField mMInstrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询做市商期权合约手续费响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="mMOptionInstrCommRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryMMOptionInstrCommRate(ITradeApi api, CThostFtdcMMOptionInstrCommRateField mMOptionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询报单手续费响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="instrumentOrderCommRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInstrumentOrderCommRate(ITradeApi api, CThostFtdcInstrumentOrderCommRateField instrumentOrderCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询资金账户响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="tradingAccount"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySecAgentTradingAccount(ITradeApi api, CThostFtdcTradingAccountField tradingAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询二级代理商资金校验模式响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="secAgentCheckMode"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySecAgentCheckMode(ITradeApi api, CThostFtdcSecAgentCheckModeField secAgentCheckMode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询二级代理商信息响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="secAgentTradeInfo"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySecAgentTradeInfo(ITradeApi api, CThostFtdcSecAgentTradeInfoField secAgentTradeInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询期权交易成本响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="optionInstrTradeCost"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryOptionInstrTradeCost(ITradeApi api, CThostFtdcOptionInstrTradeCostField optionInstrTradeCost, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询期权合约手续费响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="optionInstrCommRate"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryOptionInstrCommRate(ITradeApi api, CThostFtdcOptionInstrCommRateField optionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询执行宣告响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="execOrder"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryExecOrder(ITradeApi api, CThostFtdcExecOrderField execOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询询价响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="forQuote"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryForQuote(ITradeApi api, CThostFtdcForQuoteField forQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询报价响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="quote"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryQuote(ITradeApi api, CThostFtdcQuoteField quote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询期权自对冲响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="optionSelfClose"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryOptionSelfClose(ITradeApi api, CThostFtdcOptionSelfCloseField optionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询投资单元响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investUnit"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestUnit(ITradeApi api, CThostFtdcInvestUnitField investUnit, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询组合合约安全系数响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="combInstrumentGuard"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryCombInstrumentGuard(ITradeApi api, CThostFtdcCombInstrumentGuardField combInstrumentGuard, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询申请组合响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="combAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryCombAction(ITradeApi api, CThostFtdcCombActionField combAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询转帐流水响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="transferSerial"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryTransferSerial(ITradeApi api, CThostFtdcTransferSerialField transferSerial, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询银期签约关系响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="accountregister"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryAccountregister(ITradeApi api, CThostFtdcAccountregisterField accountregister, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 错误应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspError(ITradeApi api, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 报单通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="order"></param>
    void OnRtnOrder(ITradeApi api, CThostFtdcOrderField order);

    /// <summary>
    /// 成交通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="trade"></param>
    void OnRtnTrade(ITradeApi api, CThostFtdcTradeField trade);

    /// <summary>
    /// 报单录入错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOrder"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnOrderInsert(ITradeApi api, CThostFtdcInputOrderField inputOrder, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 报单操作错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="orderAction"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnOrderAction(ITradeApi api, CThostFtdcOrderActionField orderAction, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 合约交易状态通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="instrumentStatus"></param>
    void OnRtnInstrumentStatus(ITradeApi api, CThostFtdcInstrumentStatusField instrumentStatus);

    /// <summary>
    /// 交易所公告通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="bulletin"></param>
    void OnRtnBulletin(ITradeApi api, CThostFtdcBulletinField bulletin);

    /// <summary>
    /// 交易通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="tradingNoticeInfo"></param>
    void OnRtnTradingNotice(ITradeApi api, CThostFtdcTradingNoticeInfoField tradingNoticeInfo);

    /// <summary>
    /// 提示条件单校验错误
    /// </summary>
    /// <param name="api"></param>
    /// <param name="errorConditionalOrder"></param>
    void OnRtnErrorConditionalOrder(ITradeApi api, CThostFtdcErrorConditionalOrderField errorConditionalOrder);

    /// <summary>
    /// 执行宣告通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="execOrder"></param>
    void OnRtnExecOrder(ITradeApi api, CThostFtdcExecOrderField execOrder);

    /// <summary>
    /// 执行宣告录入错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputExecOrder"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnExecOrderInsert(ITradeApi api, CThostFtdcInputExecOrderField inputExecOrder, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 执行宣告操作错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="execOrderAction"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnExecOrderAction(ITradeApi api, CThostFtdcExecOrderActionField execOrderAction, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 询价录入错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputForQuote"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnForQuoteInsert(ITradeApi api, CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 报价通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="quote"></param>
    void OnRtnQuote(ITradeApi api, CThostFtdcQuoteField quote);

    /// <summary>
    /// 报价录入错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputQuote"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnQuoteInsert(ITradeApi api, CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 报价操作错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="quoteAction"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnQuoteAction(ITradeApi api, CThostFtdcQuoteActionField quoteAction, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 询价通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="forQuoteRsp"></param>
    void OnRtnForQuoteRsp(ITradeApi api, CThostFtdcForQuoteRspField forQuoteRsp);

    /// <summary>
    /// 保证金监控中心用户令牌
    /// </summary>
    /// <param name="api"></param>
    /// <param name="cFMMCTradingAccountToken"></param>
    void OnRtnCFMMCTradingAccountToken(ITradeApi api, CThostFtdcCFMMCTradingAccountTokenField cFMMCTradingAccountToken);

    /// <summary>
    /// 批量报单操作错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="batchOrderAction"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnBatchOrderAction(ITradeApi api, CThostFtdcBatchOrderActionField batchOrderAction, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 期权自对冲通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="optionSelfClose"></param>
    void OnRtnOptionSelfClose(ITradeApi api, CThostFtdcOptionSelfCloseField optionSelfClose);

    /// <summary>
    /// 期权自对冲录入错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOptionSelfClose"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnOptionSelfCloseInsert(ITradeApi api, CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 期权自对冲操作错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="optionSelfCloseAction"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnOptionSelfCloseAction(ITradeApi api, CThostFtdcOptionSelfCloseActionField optionSelfCloseAction, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 申请组合通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="combAction"></param>
    void OnRtnCombAction(ITradeApi api, CThostFtdcCombActionField combAction);

    /// <summary>
    /// 申请组合录入错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputCombAction"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnCombActionInsert(ITradeApi api, CThostFtdcInputCombActionField inputCombAction, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 请求查询签约银行响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="contractBank"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryContractBank(ITradeApi api, CThostFtdcContractBankField contractBank, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询预埋单响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="parkedOrder"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryParkedOrder(ITradeApi api, CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询预埋撤单响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="parkedOrderAction"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryParkedOrderAction(ITradeApi api, CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询交易通知响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="tradingNotice"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryTradingNotice(ITradeApi api, CThostFtdcTradingNoticeField tradingNotice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询经纪公司交易参数响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="brokerTradingParams"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryBrokerTradingParams(ITradeApi api, CThostFtdcBrokerTradingParamsField brokerTradingParams, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询经纪公司交易算法响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="brokerTradingAlgos"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryBrokerTradingAlgos(ITradeApi api, CThostFtdcBrokerTradingAlgosField brokerTradingAlgos, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询监控中心用户令牌
    /// </summary>
    /// <param name="api"></param>
    /// <param name="queryCFMMCTradingAccountToken"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQueryCFMMCTradingAccountToken(ITradeApi api, CThostFtdcQueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 银行发起银行资金转期货通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspTransfer"></param>
    void OnRtnFromBankToFutureByBank(ITradeApi api, CThostFtdcRspTransferField rspTransfer);

    /// <summary>
    /// 银行发起期货资金转银行通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspTransfer"></param>
    void OnRtnFromFutureToBankByBank(ITradeApi api, CThostFtdcRspTransferField rspTransfer);

    /// <summary>
    /// 银行发起冲正银行转期货通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspRepeal"></param>
    void OnRtnRepealFromBankToFutureByBank(ITradeApi api, CThostFtdcRspRepealField rspRepeal);

    /// <summary>
    /// 银行发起冲正期货转银行通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspRepeal"></param>
    void OnRtnRepealFromFutureToBankByBank(ITradeApi api, CThostFtdcRspRepealField rspRepeal);

    /// <summary>
    /// 期货发起银行资金转期货通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspTransfer"></param>
    void OnRtnFromBankToFutureByFuture(ITradeApi api, CThostFtdcRspTransferField rspTransfer);

    /// <summary>
    /// 期货发起期货资金转银行通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspTransfer"></param>
    void OnRtnFromFutureToBankByFuture(ITradeApi api, CThostFtdcRspTransferField rspTransfer);

    /// <summary>
    /// 系统运行时期货端手工发起冲正银行转期货请求，银行处理完毕后报盘发回的通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspRepeal"></param>
    void OnRtnRepealFromBankToFutureByFutureManual(ITradeApi api, CThostFtdcRspRepealField rspRepeal);

    /// <summary>
    /// 系统运行时期货端手工发起冲正期货转银行请求，银行处理完毕后报盘发回的通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspRepeal"></param>
    void OnRtnRepealFromFutureToBankByFutureManual(ITradeApi api, CThostFtdcRspRepealField rspRepeal);

    /// <summary>
    /// 期货发起查询银行余额通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="notifyQueryAccount"></param>
    void OnRtnQueryBankBalanceByFuture(ITradeApi api, CThostFtdcNotifyQueryAccountField notifyQueryAccount);

    /// <summary>
    /// 期货发起银行资金转期货错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqTransfer"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnBankToFutureByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 期货发起期货资金转银行错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqTransfer"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnFutureToBankByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 系统运行时期货端手工发起冲正银行转期货错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqRepeal"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnRepealBankToFutureByFutureManual(ITradeApi api, CThostFtdcReqRepealField reqRepeal, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 系统运行时期货端手工发起冲正期货转银行错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqRepeal"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnRepealFutureToBankByFutureManual(ITradeApi api, CThostFtdcReqRepealField reqRepeal, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 期货发起查询银行余额错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqQueryAccount"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnQueryBankBalanceByFuture(ITradeApi api, CThostFtdcReqQueryAccountField reqQueryAccount, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 期货发起冲正银行转期货请求，银行处理完毕后报盘发回的通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspRepeal"></param>
    void OnRtnRepealFromBankToFutureByFuture(ITradeApi api, CThostFtdcRspRepealField rspRepeal);

    /// <summary>
    /// 期货发起冲正期货转银行请求，银行处理完毕后报盘发回的通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspRepeal"></param>
    void OnRtnRepealFromFutureToBankByFuture(ITradeApi api, CThostFtdcRspRepealField rspRepeal);

    /// <summary>
    /// 期货发起银行资金转期货应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqTransfer"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspFromBankToFutureByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 期货发起期货资金转银行应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqTransfer"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspFromFutureToBankByFuture(ITradeApi api, CThostFtdcReqTransferField reqTransfer, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 期货发起查询银行余额应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="reqQueryAccount"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQueryBankAccountMoneyByFuture(ITradeApi api, CThostFtdcReqQueryAccountField reqQueryAccount, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 银行发起银期开户通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="openAccount"></param>
    void OnRtnOpenAccountByBank(ITradeApi api, CThostFtdcOpenAccountField openAccount);

    /// <summary>
    /// 银行发起银期销户通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="cancelAccount"></param>
    void OnRtnCancelAccountByBank(ITradeApi api, CThostFtdcCancelAccountField cancelAccount);

    /// <summary>
    /// 银行发起变更银行账号通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="changeAccount"></param>
    void OnRtnChangeAccountByBank(ITradeApi api, CThostFtdcChangeAccountField changeAccount);

    /// <summary>
    /// 请求组合优惠比例响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="combPromotionParam"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryCombPromotionParam(ITradeApi api, CThostFtdcCombPromotionParamField combPromotionParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    ///<summary>
    /// 请求查询分类合约响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="instrument"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryClassifiedInstrument(ITradeApi api, CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者风险结算持仓查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="riskSettleInvstPosition"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRiskSettleInvstPosition(ITradeApi api, CThostFtdcRiskSettleInvstPositionField riskSettleInvstPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 风险结算产品查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="riskSettleProductStatus"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRiskSettleProductStatus(ITradeApi api, CThostFtdcRiskSettleProductStatusField riskSettleProductStatus, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPBM期货合约参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spbmFutureParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPBMFutureParameter(ITradeApi api, CThostFtdcSPBMFutureParameterField spbmFutureParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPBM期权合约参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spbmOptionParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPBMOptionParameter(ITradeApi api, CThostFtdcSPBMOptionParameterField spbmOptionParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPBM品种内对锁仓折扣参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spmbIntraParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPBMIntraParameter(ITradeApi api, CThostFtdcSPBMIntraParameterField spmbIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPBM跨品种抵扣参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spmbInterParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPBMInterParameter(ITradeApi api, CThostFtdcSPBMInterParameterField spmbInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPBM组合保证金套餐查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spmbPortfDefinition"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPBMPortfDefinition(ITradeApi api, CThostFtdcSPBMPortfDefinitionField spmbPortfDefinition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者SPBM套餐选择查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spmbInvestorPortfDef"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPBMInvestorPortfDef(ITradeApi api, CThostFtdcSPBMInvestorPortfDefField spmbInvestorPortfDef, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者新型组合保证金系数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorPortfMarginRatio"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorPortfMarginRatio(ITradeApi api, CThostFtdcInvestorPortfMarginRatioField investorPortfMarginRatio, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者产品SPBM明细查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorProdSPBMDetail"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorProdSPBMDetail(ITradeApi api, CThostFtdcInvestorProdSPBMDetailField investorProdSPBMDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者商品组SPMM记录查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorCommoditySPMMMargin"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorCommoditySPMMMargin(ITradeApi api, CThostFtdcInvestorCommoditySPMMMarginField investorCommoditySPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者商品群SPMM记录查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorCommodityGroupSPMMMargin"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorCommodityGroupSPMMMargin(ITradeApi api, CThostFtdcInvestorCommodityGroupSPMMMarginField investorCommodityGroupSPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPMM合约参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spmmInstParam"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPMMInstParam(ITradeApi api, CThostFtdcSPMMInstParamField spmmInstParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPMM产品参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spmmProductParam"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQrySPMMProductParam(ITradeApi api, CThostFtdcSPMMProductParamField spmmProductParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// SPBM附加跨品种抵扣参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="spbmAddOnInterParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
	void OnRspQrySPBMAddOnInterParameter(ITradeApi api, CThostFtdcSPBMAddOnInterParameterField spbmAddOnInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RCAMS产品组合信息查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rcamsCombProductInfo"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRCAMSCombProductInfo(ITradeApi api, CThostFtdcRCAMSCombProductInfoField rcamsCombProductInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RCAMS同合约风险对冲参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rcamsInstrParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRCAMSInstrParameter(ITradeApi api, CThostFtdcRCAMSInstrParameterField rcamsInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RCAMS品种内风险对冲参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rcamsIntraParameter"></param>
    /// <param name="r"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRCAMSIntraParameter(ITradeApi api, CThostFtdcRCAMSIntraParameterField rcamsIntraParameter, CThostFtdcRspInfoField r, int requestId, bool isLast);

    /// <summary>
    /// RCAMS跨品种风险折抵参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rcamsInterParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRCAMSInterParameter(ITradeApi api, CThostFtdcRCAMSInterParameterField rcamsInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RCAMS空头期权风险调整参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rcamsShortOptAdjustParam"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRCAMSShortOptAdjustParam(ITradeApi api, CThostFtdcRCAMSShortOptAdjustParamField rcamsShortOptAdjustParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RCAMS策略组合持仓查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rcamsInvestorCombPosition"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRCAMSInvestorCombPosition(ITradeApi api, CThostFtdcRCAMSInvestorCombPositionField rcamsInvestorCombPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者品种RCAMS保证金查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorProdRCAMSMargin"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorProdRCAMSMargin(ITradeApi api, CThostFtdcInvestorProdRCAMSMarginField investorProdRCAMSMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RULE合约保证金参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="ruleInstrParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRULEInstrParameter(ITradeApi api, CThostFtdcRULEInstrParameterField ruleInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RULE品种内对锁仓折扣参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="ruleIntraParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRULEIntraParameter(ITradeApi api, CThostFtdcRULEIntraParameterField ruleIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// RULE跨品种抵扣参数查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="ruleInterParameter"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryRULEInterParameter(ITradeApi api, CThostFtdcRULEInterParameterField ruleInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者产品RULE保证金查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorProdRULEMargin"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorProdRULEMargin(ITradeApi api, CThostFtdcInvestorProdRULEMarginField investorProdRULEMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者新型组合保证金开关查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorPortfSetting"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorPortfSetting(ITradeApi api, CThostFtdcInvestorPortfSettingField investorPortfSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 投资者申报费阶梯收取记录查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="investorInfoCommRec"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryInvestorInfoCommRec(ITradeApi api, CThostFtdcInvestorInfoCommRecField investorInfoCommRec, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 组合腿信息查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="combLeg"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryCombLeg(ITradeApi api, CThostFtdcCombLegField combLeg, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 对冲设置请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOffsetSetting"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspOffsetSetting(ITradeApi api, CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 对冲设置撤销请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOffsetSetting"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspCancelOffsetSetting(ITradeApi api, CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 对冲设置通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="offsetSetting"></param>
    void OnRtnOffsetSetting(ITradeApi api, CThostFtdcOffsetSettingField offsetSetting);

    /// <summary>
    /// 对冲设置错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="inputOffsetSetting"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnOffsetSetting(ITradeApi api, CThostFtdcInputOffsetSettingField inputOffsetSetting, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 对冲设置撤销错误回报
    /// </summary>
    /// <param name="api"></param>
    /// <param name="cancelOffsetSetting"></param>
    /// <param name="rspInfo"></param>
    void OnErrRtnCancelOffsetSetting(ITradeApi api, CThostFtdcCancelOffsetSettingField cancelOffsetSetting, CThostFtdcRspInfoField rspInfo);

    /// <summary>
    /// 投资者对冲设置查询响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="offsetSetting"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryOffsetSetting(ITradeApi api, CThostFtdcOffsetSettingField offsetSetting, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);
}
