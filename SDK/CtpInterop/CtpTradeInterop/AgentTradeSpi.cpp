#include "AgentTradeSpi.h"

AgentTradeSpi::AgentTradeSpi(const char* pszFlowPath)
{
	TraderApi = CThostFtdcTraderApi::CreateFtdcTraderApi(pszFlowPath);
	TraderApi->RegisterSpi(this);
}

AgentTradeSpi::~AgentTradeSpi()
{
	OnFrontConnectedEvent = nullptr;
	OnFrontDisconnectedEvent = nullptr;
	OnHeartBeatWarningEvent = nullptr;
	OnRspEvent = nullptr;
	OnRspQryEvent = nullptr;
	OnRtnEvent = nullptr;
	OnErrRtnEvent = nullptr;
}

///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
void AgentTradeSpi::OnFrontConnected()
{
	if (OnFrontConnectedEvent)
		OnFrontConnectedEvent();
};


///当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
///@param nReason 错误原因
///        0x1001 网络读失败
///        0x1002 网络写失败
///        0x2001 接收心跳超时
///        0x2002 发送心跳失败
///        0x2003 收到错误报文
void AgentTradeSpi::OnFrontDisconnected(int nReason)
{
	if (OnFrontDisconnectedEvent)
		OnFrontDisconnectedEvent(nReason);
};

///心跳超时警告。当长时间未收到报文时，该方法被调用。
///@param nTimeLapse 距离上次接收报文的时间
void AgentTradeSpi::OnHeartBeatWarning(int nTimeLapse)
{
	if (OnHeartBeatWarningEvent)
		OnHeartBeatWarningEvent(nTimeLapse);
};

///客户端认证响应
void AgentTradeSpi::OnRspAuthenticate(CThostFtdcRspAuthenticateField* pRspAuthenticateField, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pRspAuthenticateField, pRspInfo, nRequestID, bIsLast);
};


///登录请求响应
void AgentTradeSpi::OnRspUserLogin(CThostFtdcRspUserLoginField* pRspUserLogin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pRspUserLogin, pRspInfo, nRequestID, bIsLast);
};

///登出请求响应
void AgentTradeSpi::OnRspUserLogout(CThostFtdcUserLogoutField* pUserLogout, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pUserLogout, pRspInfo, nRequestID, bIsLast);
};

///用户口令更新请求响应
void AgentTradeSpi::OnRspUserPasswordUpdate(CThostFtdcUserPasswordUpdateField* pUserPasswordUpdate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pUserPasswordUpdate, pRspInfo, nRequestID, bIsLast);
};

///资金账户口令更新请求响应
void AgentTradeSpi::OnRspTradingAccountPasswordUpdate(CThostFtdcTradingAccountPasswordUpdateField* pTradingAccountPasswordUpdate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pTradingAccountPasswordUpdate, pRspInfo, nRequestID, bIsLast);
};

///查询用户当前支持的认证模式的回复
void AgentTradeSpi::OnRspUserAuthMethod(CThostFtdcRspUserAuthMethodField* pRspUserAuthMethod, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pRspUserAuthMethod, pRspInfo, nRequestID, bIsLast);
};

///获取图形验证码请求的回复
void AgentTradeSpi::OnRspGenUserCaptcha(CThostFtdcRspGenUserCaptchaField* pRspGenUserCaptcha, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pRspGenUserCaptcha, pRspInfo, nRequestID, bIsLast);
};

///获取短信验证码请求的回复
void AgentTradeSpi::OnRspGenUserText(CThostFtdcRspGenUserTextField* pRspGenUserText, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pRspGenUserText, pRspInfo, nRequestID, bIsLast);
};

///报单录入请求响应
void AgentTradeSpi::OnRspOrderInsert(CThostFtdcInputOrderField* pInputOrder, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputOrder, pRspInfo, nRequestID, bIsLast);
};

///预埋单录入请求响应
void AgentTradeSpi::OnRspParkedOrderInsert(CThostFtdcParkedOrderField* pParkedOrder, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pParkedOrder, pRspInfo, nRequestID, bIsLast);
};

///预埋撤单录入请求响应
void AgentTradeSpi::OnRspParkedOrderAction(CThostFtdcParkedOrderActionField* pParkedOrderAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pParkedOrderAction, pRspInfo, nRequestID, bIsLast);
};

///报单操作请求响应
void AgentTradeSpi::OnRspOrderAction(CThostFtdcInputOrderActionField* pInputOrderAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputOrderAction, pRspInfo, nRequestID, bIsLast);
};

///查询最大报单数量响应
#if defined CTP_STANDARD
void AgentTradeSpi::OnRspQryMaxOrderVolume(CThostFtdcQryMaxOrderVolumeField* pQryMaxOrderVolume, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pQryMaxOrderVolume, pRspInfo, nRequestID, bIsLast);
};
#else
void AgentTradeSpi::OnRspQueryMaxOrderVolume(CThostFtdcQueryMaxOrderVolumeField* pQueryMaxOrderVolume, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pQueryMaxOrderVolume, pRspInfo, nRequestID, bIsLast);
};
#endif

///投资者结算结果确认响应
void AgentTradeSpi::OnRspSettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField* pSettlementInfoConfirm, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pSettlementInfoConfirm, pRspInfo, nRequestID, bIsLast);
};

///删除预埋单响应
void AgentTradeSpi::OnRspRemoveParkedOrder(CThostFtdcRemoveParkedOrderField* pRemoveParkedOrder, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pRemoveParkedOrder, pRspInfo, nRequestID, bIsLast);
};

///删除预埋撤单响应
void AgentTradeSpi::OnRspRemoveParkedOrderAction(CThostFtdcRemoveParkedOrderActionField* pRemoveParkedOrderAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pRemoveParkedOrderAction, pRspInfo, nRequestID, bIsLast);
};

///执行宣告录入请求响应
void AgentTradeSpi::OnRspExecOrderInsert(CThostFtdcInputExecOrderField* pInputExecOrder, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputExecOrder, pRspInfo, nRequestID, bIsLast);
};

///执行宣告操作请求响应
void AgentTradeSpi::OnRspExecOrderAction(CThostFtdcInputExecOrderActionField* pInputExecOrderAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputExecOrderAction, pRspInfo, nRequestID, bIsLast);
};

///询价录入请求响应
void AgentTradeSpi::OnRspForQuoteInsert(CThostFtdcInputForQuoteField* pInputForQuote, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputForQuote, pRspInfo, nRequestID, bIsLast);
};

///报价录入请求响应
void AgentTradeSpi::OnRspQuoteInsert(CThostFtdcInputQuoteField* pInputQuote, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputQuote, pRspInfo, nRequestID, bIsLast);
};

///报价操作请求响应
void AgentTradeSpi::OnRspQuoteAction(CThostFtdcInputQuoteActionField* pInputQuoteAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputQuoteAction, pRspInfo, nRequestID, bIsLast);
};

///批量报单操作请求响应
void AgentTradeSpi::OnRspBatchOrderAction(CThostFtdcInputBatchOrderActionField* pInputBatchOrderAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputBatchOrderAction, pRspInfo, nRequestID, bIsLast);
};

///期权自对冲录入请求响应
void AgentTradeSpi::OnRspOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField* pInputOptionSelfClose, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputOptionSelfClose, pRspInfo, nRequestID, bIsLast);
};

///期权自对冲操作请求响应
void AgentTradeSpi::OnRspOptionSelfCloseAction(CThostFtdcInputOptionSelfCloseActionField* pInputOptionSelfCloseAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputOptionSelfCloseAction, pRspInfo, nRequestID, bIsLast);
};

///申请组合录入请求响应
void AgentTradeSpi::OnRspCombActionInsert(CThostFtdcInputCombActionField* pInputCombAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputCombAction, pRspInfo, nRequestID, bIsLast);
};

///请求查询报单响应
void AgentTradeSpi::OnRspQryOrder(CThostFtdcOrderField* pOrder, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pOrder, pRspInfo, nRequestID, bIsLast);
};

///请求查询成交响应
void AgentTradeSpi::OnRspQryTrade(CThostFtdcTradeField* pTrade, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pTrade, pRspInfo, nRequestID, bIsLast);
};

///请求查询投资者持仓响应
void AgentTradeSpi::OnRspQryInvestorPosition(CThostFtdcInvestorPositionField* pInvestorPosition, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorPosition, pRspInfo, nRequestID, bIsLast);
};

///请求查询资金账户响应
void AgentTradeSpi::OnRspQryTradingAccount(CThostFtdcTradingAccountField* pTradingAccount, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pTradingAccount, pRspInfo, nRequestID, bIsLast);
};

///请求查询投资者响应
void AgentTradeSpi::OnRspQryInvestor(CThostFtdcInvestorField* pInvestor, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestor, pRspInfo, nRequestID, bIsLast);
};

///请求查询交易编码响应
void AgentTradeSpi::OnRspQryTradingCode(CThostFtdcTradingCodeField* pTradingCode, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pTradingCode, pRspInfo, nRequestID, bIsLast);
};

///请求查询合约保证金率响应
void AgentTradeSpi::OnRspQryInstrumentMarginRate(CThostFtdcInstrumentMarginRateField* pInstrumentMarginRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInstrumentMarginRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询合约手续费率响应
void AgentTradeSpi::OnRspQryInstrumentCommissionRate(CThostFtdcInstrumentCommissionRateField* pInstrumentCommissionRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInstrumentCommissionRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询交易所响应
void AgentTradeSpi::OnRspQryExchange(CThostFtdcExchangeField* pExchange, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pExchange, pRspInfo, nRequestID, bIsLast);
};

///请求查询产品响应
void AgentTradeSpi::OnRspQryProduct(CThostFtdcProductField* pProduct, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pProduct, pRspInfo, nRequestID, bIsLast);
};

///请求查询合约响应
void AgentTradeSpi::OnRspQryInstrument(CThostFtdcInstrumentField* pInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInstrument, pRspInfo, nRequestID, bIsLast);
};

///请求查询行情响应
void AgentTradeSpi::OnRspQryDepthMarketData(CThostFtdcDepthMarketDataField* pDepthMarketData, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pDepthMarketData, pRspInfo, nRequestID, bIsLast);
};

///请求查询投资者结算结果响应
void AgentTradeSpi::OnRspQrySettlementInfo(CThostFtdcSettlementInfoField* pSettlementInfo, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSettlementInfo, pRspInfo, nRequestID, bIsLast);
};

///请求查询转帐银行响应
void AgentTradeSpi::OnRspQryTransferBank(CThostFtdcTransferBankField* pTransferBank, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pTransferBank, pRspInfo, nRequestID, bIsLast);
};

///请求查询投资者持仓明细响应
void AgentTradeSpi::OnRspQryInvestorPositionDetail(CThostFtdcInvestorPositionDetailField* pInvestorPositionDetail, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorPositionDetail, pRspInfo, nRequestID, bIsLast);
};

///请求查询客户通知响应
void AgentTradeSpi::OnRspQryNotice(CThostFtdcNoticeField* pNotice, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pNotice, pRspInfo, nRequestID, bIsLast);
};

///请求查询结算信息确认响应
void AgentTradeSpi::OnRspQrySettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField* pSettlementInfoConfirm, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSettlementInfoConfirm, pRspInfo, nRequestID, bIsLast);
};

///请求查询投资者持仓明细响应
void AgentTradeSpi::OnRspQryInvestorPositionCombineDetail(CThostFtdcInvestorPositionCombineDetailField* pInvestorPositionCombineDetail, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorPositionCombineDetail, pRspInfo, nRequestID, bIsLast);
};

///查询保证金监管系统经纪公司资金账户密钥响应
void AgentTradeSpi::OnRspQryCFMMCTradingAccountKey(CThostFtdcCFMMCTradingAccountKeyField* pCFMMCTradingAccountKey, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pCFMMCTradingAccountKey, pRspInfo, nRequestID, bIsLast);
};

///请求查询仓单折抵信息响应
void AgentTradeSpi::OnRspQryEWarrantOffset(CThostFtdcEWarrantOffsetField* pEWarrantOffset, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pEWarrantOffset, pRspInfo, nRequestID, bIsLast);
};

///请求查询投资者品种/跨品种保证金响应
void AgentTradeSpi::OnRspQryInvestorProductGroupMargin(CThostFtdcInvestorProductGroupMarginField* pInvestorProductGroupMargin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorProductGroupMargin, pRspInfo, nRequestID, bIsLast);
};

///请求查询交易所保证金率响应
void AgentTradeSpi::OnRspQryExchangeMarginRate(CThostFtdcExchangeMarginRateField* pExchangeMarginRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pExchangeMarginRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询交易所调整保证金率响应
void AgentTradeSpi::OnRspQryExchangeMarginRateAdjust(CThostFtdcExchangeMarginRateAdjustField* pExchangeMarginRateAdjust, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pExchangeMarginRateAdjust, pRspInfo, nRequestID, bIsLast);
};

///请求查询汇率响应
void AgentTradeSpi::OnRspQryExchangeRate(CThostFtdcExchangeRateField* pExchangeRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pExchangeRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询二级代理操作员银期权限响应
void AgentTradeSpi::OnRspQrySecAgentACIDMap(CThostFtdcSecAgentACIDMapField* pSecAgentACIDMap, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSecAgentACIDMap, pRspInfo, nRequestID, bIsLast);
};

///请求查询产品报价汇率
void AgentTradeSpi::OnRspQryProductExchRate(CThostFtdcProductExchRateField* pProductExchRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pProductExchRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询产品组
void AgentTradeSpi::OnRspQryProductGroup(CThostFtdcProductGroupField* pProductGroup, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pProductGroup, pRspInfo, nRequestID, bIsLast);
};

///请求查询做市商合约手续费率响应
void AgentTradeSpi::OnRspQryMMInstrumentCommissionRate(CThostFtdcMMInstrumentCommissionRateField* pMMInstrumentCommissionRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pMMInstrumentCommissionRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询做市商期权合约手续费响应
void AgentTradeSpi::OnRspQryMMOptionInstrCommRate(CThostFtdcMMOptionInstrCommRateField* pMMOptionInstrCommRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pMMOptionInstrCommRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询报单手续费响应
void AgentTradeSpi::OnRspQryInstrumentOrderCommRate(CThostFtdcInstrumentOrderCommRateField* pInstrumentOrderCommRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInstrumentOrderCommRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询资金账户响应
void AgentTradeSpi::OnRspQrySecAgentTradingAccount(CThostFtdcTradingAccountField* pTradingAccount, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pTradingAccount, pRspInfo, nRequestID, bIsLast);
};

///请求查询二级代理商资金校验模式响应
void AgentTradeSpi::OnRspQrySecAgentCheckMode(CThostFtdcSecAgentCheckModeField* pSecAgentCheckMode, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSecAgentCheckMode, pRspInfo, nRequestID, bIsLast);
};

///请求查询二级代理商信息响应
void AgentTradeSpi::OnRspQrySecAgentTradeInfo(CThostFtdcSecAgentTradeInfoField* pSecAgentTradeInfo, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSecAgentTradeInfo, pRspInfo, nRequestID, bIsLast);
};

///请求查询期权交易成本响应
void AgentTradeSpi::OnRspQryOptionInstrTradeCost(CThostFtdcOptionInstrTradeCostField* pOptionInstrTradeCost, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pOptionInstrTradeCost, pRspInfo, nRequestID, bIsLast);
};

///请求查询期权合约手续费响应
void AgentTradeSpi::OnRspQryOptionInstrCommRate(CThostFtdcOptionInstrCommRateField* pOptionInstrCommRate, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pOptionInstrCommRate, pRspInfo, nRequestID, bIsLast);
};

///请求查询执行宣告响应
void AgentTradeSpi::OnRspQryExecOrder(CThostFtdcExecOrderField* pExecOrder, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pExecOrder, pRspInfo, nRequestID, bIsLast);
};

///请求查询询价响应
void AgentTradeSpi::OnRspQryForQuote(CThostFtdcForQuoteField* pForQuote, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pForQuote, pRspInfo, nRequestID, bIsLast);
};

///请求查询报价响应
void AgentTradeSpi::OnRspQryQuote(CThostFtdcQuoteField* pQuote, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pQuote, pRspInfo, nRequestID, bIsLast);
};

///请求查询期权自对冲响应
void AgentTradeSpi::OnRspQryOptionSelfClose(CThostFtdcOptionSelfCloseField* pOptionSelfClose, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pOptionSelfClose, pRspInfo, nRequestID, bIsLast);
};

///请求查询投资单元响应
void AgentTradeSpi::OnRspQryInvestUnit(CThostFtdcInvestUnitField* pInvestUnit, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestUnit, pRspInfo, nRequestID, bIsLast);
};

///请求查询组合合约安全系数响应
void AgentTradeSpi::OnRspQryCombInstrumentGuard(CThostFtdcCombInstrumentGuardField* pCombInstrumentGuard, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pCombInstrumentGuard, pRspInfo, nRequestID, bIsLast);
};

///请求查询申请组合响应
void AgentTradeSpi::OnRspQryCombAction(CThostFtdcCombActionField* pCombAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pCombAction, pRspInfo, nRequestID, bIsLast);
};

///请求查询转帐流水响应
void AgentTradeSpi::OnRspQryTransferSerial(CThostFtdcTransferSerialField* pTransferSerial, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pTransferSerial, pRspInfo, nRequestID, bIsLast);
};

///请求查询银期签约关系响应
void AgentTradeSpi::OnRspQryAccountregister(CThostFtdcAccountregisterField* pAccountregister, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pAccountregister, pRspInfo, nRequestID, bIsLast);
};

///错误应答
void AgentTradeSpi::OnRspError(CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspErrorEvent)
		OnRspErrorEvent(pRspInfo, nRequestID, bIsLast);
};

///报单通知
void AgentTradeSpi::OnRtnOrder(CThostFtdcOrderField* pOrder)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pOrder);
};

///成交通知
void AgentTradeSpi::OnRtnTrade(CThostFtdcTradeField* pTrade)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pTrade);
};

///报单录入错误回报
void AgentTradeSpi::OnErrRtnOrderInsert(CThostFtdcInputOrderField* pInputOrder, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pInputOrder, pRspInfo);
};

///报单操作错误回报
void AgentTradeSpi::OnErrRtnOrderAction(CThostFtdcOrderActionField* pOrderAction, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pOrderAction, pRspInfo);
};

///合约交易状态通知
void AgentTradeSpi::OnRtnInstrumentStatus(CThostFtdcInstrumentStatusField* pInstrumentStatus)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pInstrumentStatus);
};

///交易所公告通知
void AgentTradeSpi::OnRtnBulletin(CThostFtdcBulletinField* pBulletin)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pBulletin);
};

///交易通知
void AgentTradeSpi::OnRtnTradingNotice(CThostFtdcTradingNoticeInfoField* pTradingNoticeInfo)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pTradingNoticeInfo);
};

///提示条件单校验错误
void AgentTradeSpi::OnRtnErrorConditionalOrder(CThostFtdcErrorConditionalOrderField* pErrorConditionalOrder)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pErrorConditionalOrder);
};

///执行宣告通知
void AgentTradeSpi::OnRtnExecOrder(CThostFtdcExecOrderField* pExecOrder)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pExecOrder);
};

///执行宣告录入错误回报
void AgentTradeSpi::OnErrRtnExecOrderInsert(CThostFtdcInputExecOrderField* pInputExecOrder, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pInputExecOrder, pRspInfo);
};

///执行宣告操作错误回报
void AgentTradeSpi::OnErrRtnExecOrderAction(CThostFtdcExecOrderActionField* pExecOrderAction, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pExecOrderAction, pRspInfo);
};

///询价录入错误回报
void AgentTradeSpi::OnErrRtnForQuoteInsert(CThostFtdcInputForQuoteField* pInputForQuote, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pInputForQuote, pRspInfo);
};

///报价通知
void AgentTradeSpi::OnRtnQuote(CThostFtdcQuoteField* pQuote)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pQuote);
};

///报价录入错误回报
void AgentTradeSpi::OnErrRtnQuoteInsert(CThostFtdcInputQuoteField* pInputQuote, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pInputQuote, pRspInfo);
};

///报价操作错误回报
void AgentTradeSpi::OnErrRtnQuoteAction(CThostFtdcQuoteActionField* pQuoteAction, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pQuoteAction, pRspInfo);
};

///询价通知
void AgentTradeSpi::OnRtnForQuoteRsp(CThostFtdcForQuoteRspField* pForQuoteRsp)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pForQuoteRsp);
};

///保证金监控中心用户令牌
void AgentTradeSpi::OnRtnCFMMCTradingAccountToken(CThostFtdcCFMMCTradingAccountTokenField* pCFMMCTradingAccountToken)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pCFMMCTradingAccountToken);
};

///批量报单操作错误回报
void AgentTradeSpi::OnErrRtnBatchOrderAction(CThostFtdcBatchOrderActionField* pBatchOrderAction, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pBatchOrderAction, pRspInfo);
};

///期权自对冲通知
void AgentTradeSpi::OnRtnOptionSelfClose(CThostFtdcOptionSelfCloseField* pOptionSelfClose)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pOptionSelfClose);
};

///期权自对冲录入错误回报
void AgentTradeSpi::OnErrRtnOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField* pInputOptionSelfClose, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pInputOptionSelfClose, pRspInfo);
};

///期权自对冲操作错误回报
void AgentTradeSpi::OnErrRtnOptionSelfCloseAction(CThostFtdcOptionSelfCloseActionField* pOptionSelfCloseAction, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pOptionSelfCloseAction, pRspInfo);
};

///申请组合通知
void AgentTradeSpi::OnRtnCombAction(CThostFtdcCombActionField* pCombAction)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pCombAction);
};

///申请组合录入错误回报
void AgentTradeSpi::OnErrRtnCombActionInsert(CThostFtdcInputCombActionField* pInputCombAction, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pInputCombAction, pRspInfo);
};

///请求查询签约银行响应
void AgentTradeSpi::OnRspQryContractBank(CThostFtdcContractBankField* pContractBank, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pContractBank, pRspInfo, nRequestID, bIsLast);
};

///请求查询预埋单响应
void AgentTradeSpi::OnRspQryParkedOrder(CThostFtdcParkedOrderField* pParkedOrder, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pParkedOrder, pRspInfo, nRequestID, bIsLast);
};

///请求查询预埋撤单响应
void AgentTradeSpi::OnRspQryParkedOrderAction(CThostFtdcParkedOrderActionField* pParkedOrderAction, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pParkedOrderAction, pRspInfo, nRequestID, bIsLast);
};

///请求查询交易通知响应
void AgentTradeSpi::OnRspQryTradingNotice(CThostFtdcTradingNoticeField* pTradingNotice, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pTradingNotice, pRspInfo, nRequestID, bIsLast);
};

///请求查询经纪公司交易参数响应
void AgentTradeSpi::OnRspQryBrokerTradingParams(CThostFtdcBrokerTradingParamsField* pBrokerTradingParams, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pBrokerTradingParams, pRspInfo, nRequestID, bIsLast);
};

///请求查询经纪公司交易算法响应
void AgentTradeSpi::OnRspQryBrokerTradingAlgos(CThostFtdcBrokerTradingAlgosField* pBrokerTradingAlgos, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pBrokerTradingAlgos, pRspInfo, nRequestID, bIsLast);
};

///请求查询监控中心用户令牌
void AgentTradeSpi::OnRspQueryCFMMCTradingAccountToken(CThostFtdcQueryCFMMCTradingAccountTokenField* pQueryCFMMCTradingAccountToken, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pQueryCFMMCTradingAccountToken, pRspInfo, nRequestID, bIsLast);
};

///银行发起银行资金转期货通知
void AgentTradeSpi::OnRtnFromBankToFutureByBank(CThostFtdcRspTransferField* pRspTransfer)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspTransfer);
};

///银行发起期货资金转银行通知
void AgentTradeSpi::OnRtnFromFutureToBankByBank(CThostFtdcRspTransferField* pRspTransfer)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspTransfer);
};

///银行发起冲正银行转期货通知
void AgentTradeSpi::OnRtnRepealFromBankToFutureByBank(CThostFtdcRspRepealField* pRspRepeal)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspRepeal);
};

///银行发起冲正期货转银行通知
void AgentTradeSpi::OnRtnRepealFromFutureToBankByBank(CThostFtdcRspRepealField* pRspRepeal)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspRepeal);
};

///期货发起银行资金转期货通知
void AgentTradeSpi::OnRtnFromBankToFutureByFuture(CThostFtdcRspTransferField* pRspTransfer)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspTransfer);
};

///期货发起期货资金转银行通知
void AgentTradeSpi::OnRtnFromFutureToBankByFuture(CThostFtdcRspTransferField* pRspTransfer)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspTransfer);
};

///系统运行时期货端手工发起冲正银行转期货请求，银行处理完毕后报盘发回的通知
void AgentTradeSpi::OnRtnRepealFromBankToFutureByFutureManual(CThostFtdcRspRepealField* pRspRepeal)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspRepeal);
};

///系统运行时期货端手工发起冲正期货转银行请求，银行处理完毕后报盘发回的通知
void AgentTradeSpi::OnRtnRepealFromFutureToBankByFutureManual(CThostFtdcRspRepealField* pRspRepeal)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspRepeal);
};

///期货发起查询银行余额通知
void AgentTradeSpi::OnRtnQueryBankBalanceByFuture(CThostFtdcNotifyQueryAccountField* pNotifyQueryAccount)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pNotifyQueryAccount);
};

///期货发起银行资金转期货错误回报
void AgentTradeSpi::OnErrRtnBankToFutureByFuture(CThostFtdcReqTransferField* pReqTransfer, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pReqTransfer, pRspInfo);
};

///期货发起期货资金转银行错误回报
void AgentTradeSpi::OnErrRtnFutureToBankByFuture(CThostFtdcReqTransferField* pReqTransfer, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pReqTransfer, pRspInfo);
};

///系统运行时期货端手工发起冲正银行转期货错误回报
void AgentTradeSpi::OnErrRtnRepealBankToFutureByFutureManual(CThostFtdcReqRepealField* pReqRepeal, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pReqRepeal, pRspInfo);
};

///系统运行时期货端手工发起冲正期货转银行错误回报
void AgentTradeSpi::OnErrRtnRepealFutureToBankByFutureManual(CThostFtdcReqRepealField* pReqRepeal, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pReqRepeal, pRspInfo);
};

///期货发起查询银行余额错误回报
void AgentTradeSpi::OnErrRtnQueryBankBalanceByFuture(CThostFtdcReqQueryAccountField* pReqQueryAccount, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pReqQueryAccount, pRspInfo);
};

///期货发起冲正银行转期货请求，银行处理完毕后报盘发回的通知
void AgentTradeSpi::OnRtnRepealFromBankToFutureByFuture(CThostFtdcRspRepealField* pRspRepeal)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspRepeal);
};

///期货发起冲正期货转银行请求，银行处理完毕后报盘发回的通知
void AgentTradeSpi::OnRtnRepealFromFutureToBankByFuture(CThostFtdcRspRepealField* pRspRepeal)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pRspRepeal);
};

///期货发起银行资金转期货应答
void AgentTradeSpi::OnRspFromBankToFutureByFuture(CThostFtdcReqTransferField* pReqTransfer, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pReqTransfer, pRspInfo, nRequestID, bIsLast);
};

///期货发起期货资金转银行应答
void AgentTradeSpi::OnRspFromFutureToBankByFuture(CThostFtdcReqTransferField* pReqTransfer, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pReqTransfer, pRspInfo, nRequestID, bIsLast);
};

///期货发起查询银行余额应答
void AgentTradeSpi::OnRspQueryBankAccountMoneyByFuture(CThostFtdcReqQueryAccountField* pReqQueryAccount, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pReqQueryAccount, pRspInfo, nRequestID, bIsLast);
};

///银行发起银期开户通知
void AgentTradeSpi::OnRtnOpenAccountByBank(CThostFtdcOpenAccountField* pOpenAccount)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pOpenAccount);
};

///银行发起银期销户通知
void AgentTradeSpi::OnRtnCancelAccountByBank(CThostFtdcCancelAccountField* pCancelAccount)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pCancelAccount);
};

///银行发起变更银行账号通知
void AgentTradeSpi::OnRtnChangeAccountByBank(CThostFtdcChangeAccountField* pChangeAccount)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pChangeAccount);
};

#if defined CTP_STANDARD

///请求组合优惠比例响应
void AgentTradeSpi::OnRspQryCombPromotionParam(CThostFtdcCombPromotionParamField* pCombPromotionParam, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pCombPromotionParam, pRspInfo, nRequestID, bIsLast);
};

///请求查询分类合约响应
void AgentTradeSpi::OnRspQryClassifiedInstrument(CThostFtdcInstrumentField* pInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInstrument, pRspInfo, nRequestID, bIsLast);
};

///投资者风险结算持仓查询响应
void AgentTradeSpi::OnRspQryRiskSettleInvstPosition(CThostFtdcRiskSettleInvstPositionField* pRiskSettleInvstPosition, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRiskSettleInvstPosition, pRspInfo, nRequestID, bIsLast);
};

///风险结算产品查询响应
void AgentTradeSpi::OnRspQryRiskSettleProductStatus(CThostFtdcRiskSettleProductStatusField* pRiskSettleProductStatus, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRiskSettleProductStatus, pRspInfo, nRequestID, bIsLast);
};


///SPBM期货合约参数查询响应
void AgentTradeSpi::OnRspQrySPBMFutureParameter(CThostFtdcSPBMFutureParameterField* pSPBMFutureParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPBMFutureParameter, pRspInfo, nRequestID, bIsLast);
};

///SPBM期权合约参数查询响应
void AgentTradeSpi::OnRspQrySPBMOptionParameter(CThostFtdcSPBMOptionParameterField* pSPBMOptionParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPBMOptionParameter, pRspInfo, nRequestID, bIsLast);
};

///SPBM品种内对锁仓折扣参数查询响应
void AgentTradeSpi::OnRspQrySPBMIntraParameter(CThostFtdcSPBMIntraParameterField* pSPBMIntraParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPBMIntraParameter, pRspInfo, nRequestID, bIsLast);
};

///SPBM跨品种抵扣参数查询响应
void AgentTradeSpi::OnRspQrySPBMInterParameter(CThostFtdcSPBMInterParameterField* pSPBMInterParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPBMInterParameter, pRspInfo, nRequestID, bIsLast);
};

///SPBM组合保证金套餐查询响应
void AgentTradeSpi::OnRspQrySPBMPortfDefinition(CThostFtdcSPBMPortfDefinitionField* pSPBMPortfDefinition, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPBMPortfDefinition, pRspInfo, nRequestID, bIsLast);
};

///投资者SPBM套餐选择查询响应
void AgentTradeSpi::OnRspQrySPBMInvestorPortfDef(CThostFtdcSPBMInvestorPortfDefField* pSPBMInvestorPortfDef, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPBMInvestorPortfDef, pRspInfo, nRequestID, bIsLast);
};

///投资者新型组合保证金系数查询响应
void AgentTradeSpi::OnRspQryInvestorPortfMarginRatio(CThostFtdcInvestorPortfMarginRatioField* pInvestorPortfMarginRatio, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorPortfMarginRatio, pRspInfo, nRequestID, bIsLast);
};

///投资者产品SPBM明细查询响应
void AgentTradeSpi::OnRspQryInvestorProdSPBMDetail(CThostFtdcInvestorProdSPBMDetailField* pInvestorProdSPBMDetail, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorProdSPBMDetail, pRspInfo, nRequestID, bIsLast);
};

///投资者商品组SPMM记录查询响应
void AgentTradeSpi::OnRspQryInvestorCommoditySPMMMargin(CThostFtdcInvestorCommoditySPMMMarginField* pInvestorCommoditySPMMMargin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorCommoditySPMMMargin, pRspInfo, nRequestID, bIsLast);
};

///投资者商品群SPMM记录查询响应
void AgentTradeSpi::OnRspQryInvestorCommodityGroupSPMMMargin(CThostFtdcInvestorCommodityGroupSPMMMarginField* pInvestorCommodityGroupSPMMMargin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorCommodityGroupSPMMMargin, pRspInfo, nRequestID, bIsLast);
};

///SPMM合约参数查询响应
void AgentTradeSpi::OnRspQrySPMMInstParam(CThostFtdcSPMMInstParamField* pSPMMInstParam, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPMMInstParam, pRspInfo, nRequestID, bIsLast);
};

///SPMM产品参数查询响应
void AgentTradeSpi::OnRspQrySPMMProductParam(CThostFtdcSPMMProductParamField* pSPMMProductParam, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPMMProductParam, pRspInfo, nRequestID, bIsLast);
};


///SPBM附加跨品种抵扣参数查询响应
void AgentTradeSpi::OnRspQrySPBMAddOnInterParameter(CThostFtdcSPBMAddOnInterParameterField* pSPBMAddOnInterParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pSPBMAddOnInterParameter, pRspInfo, nRequestID, bIsLast);
};

///RCAMS产品组合信息查询响应
void AgentTradeSpi::OnRspQryRCAMSCombProductInfo(CThostFtdcRCAMSCombProductInfoField* pRCAMSCombProductInfo, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRCAMSCombProductInfo, pRspInfo, nRequestID, bIsLast);
};

///RCAMS同合约风险对冲参数查询响应
void AgentTradeSpi::OnRspQryRCAMSInstrParameter(CThostFtdcRCAMSInstrParameterField* pRCAMSInstrParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRCAMSInstrParameter, pRspInfo, nRequestID, bIsLast);
};

///RCAMS品种内风险对冲参数查询响应
void AgentTradeSpi::OnRspQryRCAMSIntraParameter(CThostFtdcRCAMSIntraParameterField* pRCAMSIntraParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRCAMSIntraParameter, pRspInfo, nRequestID, bIsLast);
};

///RCAMS跨品种风险折抵参数查询响应
void AgentTradeSpi::OnRspQryRCAMSInterParameter(CThostFtdcRCAMSInterParameterField* pRCAMSInterParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRCAMSInterParameter, pRspInfo, nRequestID, bIsLast);
};

///RCAMS空头期权风险调整参数查询响应
void AgentTradeSpi::OnRspQryRCAMSShortOptAdjustParam(CThostFtdcRCAMSShortOptAdjustParamField* pRCAMSShortOptAdjustParam, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRCAMSShortOptAdjustParam, pRspInfo, nRequestID, bIsLast);
};

///RCAMS策略组合持仓查询响应
void AgentTradeSpi::OnRspQryRCAMSInvestorCombPosition(CThostFtdcRCAMSInvestorCombPositionField* pRCAMSInvestorCombPosition, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRCAMSInvestorCombPosition, pRspInfo, nRequestID, bIsLast);
};

///投资者品种RCAMS保证金查询响应
void AgentTradeSpi::OnRspQryInvestorProdRCAMSMargin(CThostFtdcInvestorProdRCAMSMarginField* pInvestorProdRCAMSMargin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorProdRCAMSMargin, pRspInfo, nRequestID, bIsLast);
};

///RULE合约保证金参数查询响应
void AgentTradeSpi::OnRspQryRULEInstrParameter(CThostFtdcRULEInstrParameterField* pRULEInstrParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRULEInstrParameter, pRspInfo, nRequestID, bIsLast);
};

///RULE品种内对锁仓折扣参数查询响应
void AgentTradeSpi::OnRspQryRULEIntraParameter(CThostFtdcRULEIntraParameterField* pRULEIntraParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRULEIntraParameter, pRspInfo, nRequestID, bIsLast);
};

///RULE跨品种抵扣参数查询响应
void AgentTradeSpi::OnRspQryRULEInterParameter(CThostFtdcRULEInterParameterField* pRULEInterParameter, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pRULEInterParameter, pRspInfo, nRequestID, bIsLast);
};

///投资者产品RULE保证金查询响应
void AgentTradeSpi::OnRspQryInvestorProdRULEMargin(CThostFtdcInvestorProdRULEMarginField* pInvestorProdRULEMargin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorProdRULEMargin, pRspInfo, nRequestID, bIsLast);
};

///投资者新型组合保证金开关查询响应
void AgentTradeSpi::OnRspQryInvestorPortfSetting(CThostFtdcInvestorPortfSettingField* pInvestorPortfSetting, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorPortfSetting, pRspInfo, nRequestID, bIsLast);
};

///投资者申报费阶梯收取记录查询响应
void AgentTradeSpi::OnRspQryInvestorInfoCommRec(CThostFtdcInvestorInfoCommRecField* pInvestorInfoCommRec, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pInvestorInfoCommRec, pRspInfo, nRequestID, bIsLast);
};

///组合腿信息查询响应
void AgentTradeSpi::OnRspQryCombLeg(CThostFtdcCombLegField* pCombLeg, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pCombLeg, pRspInfo, nRequestID, bIsLast);
};


///对冲设置请求响应
void AgentTradeSpi::OnRspOffsetSetting(CThostFtdcInputOffsetSettingField* pInputOffsetSetting, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputOffsetSetting, pRspInfo, nRequestID, bIsLast);
};

///对冲设置撤销请求响应
void AgentTradeSpi::OnRspCancelOffsetSetting(CThostFtdcInputOffsetSettingField* pInputOffsetSetting, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspEvent)
		OnRspEvent(__func__, pInputOffsetSetting, pRspInfo, nRequestID, bIsLast);
};

///对冲设置通知
void AgentTradeSpi::OnRtnOffsetSetting(CThostFtdcOffsetSettingField* pOffsetSetting)
{
	if (OnRtnEvent)
		OnRtnEvent(__func__, pOffsetSetting);
};

///对冲设置错误回报
void AgentTradeSpi::OnErrRtnOffsetSetting(CThostFtdcInputOffsetSettingField* pInputOffsetSetting, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pInputOffsetSetting, pRspInfo);
};

///对冲设置撤销错误回报
void AgentTradeSpi::OnErrRtnCancelOffsetSetting(CThostFtdcCancelOffsetSettingField* pCancelOffsetSetting, CThostFtdcRspInfoField* pRspInfo)
{
	if (OnErrRtnEvent)
		OnErrRtnEvent(__func__, pCancelOffsetSetting, pRspInfo);
};

///投资者对冲设置查询响应
void AgentTradeSpi::OnRspQryOffsetSetting(CThostFtdcOffsetSettingField* pOffsetSetting, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryEvent)
		OnRspQryEvent(__func__, pOffsetSetting, pRspInfo, nRequestID, bIsLast);
};
#endif