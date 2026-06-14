#include "CtpTradeInterop.h"
#include "AgentTradeSpi.h"

CTPINTEROP_API(void)* CTPINTEROPCALL CreateTraderApi(const char* pszFlowPath)
{
	return new AgentTradeSpi(pszFlowPath);
}

CTPINTEROP_API(void) CTPINTEROPCALL Destroy(void* pApi)
{
	AgentTradeSpi* traderSpi = static_cast<AgentTradeSpi*>(pApi);

	// 释放UserApi  
	if (traderSpi->TraderApi)
	{
		traderSpi->TraderApi->Release();
		traderSpi->TraderApi = nullptr;
	}
	// 释放UserSpi实例   
	if (traderSpi)
	{
		delete traderSpi;
	}
}

CTPINTEROP_API(const char)* CTPINTEROPCALL GetApiVersion()
{
	return CThostFtdcTraderApi::GetApiVersion();
}

///初始化
///@remark 初始化运行环境,只有调用后,接口才开始工作
CTPINTEROP_API(void) CTPINTEROPCALL Init(void* pApi)
{
	(static_cast<AgentTradeSpi*>(pApi))->TraderApi->Init();
}

///等待接口线程结束运行
///@return 线程退出代码
CTPINTEROP_API(int) CTPINTEROPCALL Join(void* pApi)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->Join();
}

///获取当前交易日
///@retrun 获取到的交易日
///@remark 只有登录成功后,才能得到正确的交易日
CTPINTEROP_API(const char)* CTPINTEROPCALL GetTradingDay(void* pApi)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->GetTradingDay();
}

///获取已连接的前置的信息
/// @param pFrontInfo：输入输出参数，用于存储获取到的前置信息，不能为空
/// @remark 连接成功后，可获取正确的前置地址信息
/// @remark 登录成功后，可获取正确的前置流控信息
#if defined CTP_STANDARD
CTPINTEROP_API(CThostFtdcFrontInfoField) CTPINTEROPCALL GetFrontInfo(void* pApi)
{
	CThostFtdcFrontInfoField pFrontInfo = {};

	(static_cast<AgentTradeSpi*>(pApi))->TraderApi->GetFrontInfo(&pFrontInfo);

	return pFrontInfo;
}
#endif

///注册前置机网络地址
///@param pszFrontAddress：前置机网络地址。
///@remark 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
///@remark “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
CTPINTEROP_API(void) CTPINTEROPCALL RegisterFront(void* pApi, char* pszFrontAddress)
{
	(static_cast<AgentTradeSpi*>(pApi))->TraderApi->RegisterFront(pszFrontAddress);
}

///注册名字服务器网络地址
///@param pszNsAddress：名字服务器网络地址。
///@remark 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
///@remark “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
///@remark RegisterNameServer优先于RegisterFront
CTPINTEROP_API(void) CTPINTEROPCALL RegisterNameServer(void* pApi, char* pszNsAddress)
{
	(static_cast<AgentTradeSpi*>(pApi))->TraderApi->RegisterNameServer(pszNsAddress);
}

///注册名字服务器用户信息
///@param pFensUserInfo：用户信息。
CTPINTEROP_API(void) CTPINTEROPCALL RegisterFensUserInfo(void* pApi, CThostFtdcFensUserInfoField* pFensUserInfo)
{
	(static_cast<AgentTradeSpi*>(pApi))->TraderApi->RegisterFensUserInfo(pFensUserInfo);
}

///订阅私有流。
///@param nResumeType 私有流重传方式  
///        THOST_TERT_RESTART:从本交易日开始重传
///        THOST_TERT_RESUME:从上次收到的续传
///        THOST_TERT_QUICK:只传送登录后私有流的内容
///@remark 该方法要在Init方法前调用。若不调用则不会收到私有流的数据。
CTPINTEROP_API(void) CTPINTEROPCALL SubscribePrivateTopic(void* pApi, THOST_TE_RESUME_TYPE nResumeType)
{
	(static_cast<AgentTradeSpi*>(pApi))->TraderApi->SubscribePrivateTopic(nResumeType);
}

///订阅公共流。
///@param nResumeType 公共流重传方式  
///        THOST_TERT_RESTART:从本交易日开始重传
///        THOST_TERT_RESUME:从上次收到的续传
///        THOST_TERT_QUICK:只传送登录后公共流的内容
///@remark 该方法要在Init方法前调用。若不调用则不会收到公共流的数据。
CTPINTEROP_API(void) CTPINTEROPCALL SubscribePublicTopic(void* pApi, THOST_TE_RESUME_TYPE nResumeType)
{
	(static_cast<AgentTradeSpi*>(pApi))->TraderApi->SubscribePublicTopic(nResumeType);
}

///客户端认证请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqAuthenticate(void* pApi, CThostFtdcReqAuthenticateField* pReqAuthenticateField, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqAuthenticate(pReqAuthenticateField, nRequestID);
}

///注册用户终端信息，用于中继服务器多连接模式
///需要在终端认证成功后，用户登录前调用该接口
CTPINTEROP_API(int) CTPINTEROPCALL RegisterUserSystemInfo(void* pApi, CThostFtdcUserSystemInfoField* pUserSystemInfo)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->RegisterUserSystemInfo(pUserSystemInfo);
}

///上报用户终端信息，用于中继服务器操作员登录模式
///操作员登录后，可以多次调用该接口上报客户信息
CTPINTEROP_API(int) CTPINTEROPCALL SubmitUserSystemInfo(void* pApi, CThostFtdcUserSystemInfoField* pUserSystemInfo)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->SubmitUserSystemInfo(pUserSystemInfo);
}

///用户登录请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserLogin(void* pApi, CThostFtdcReqUserLoginField* pReqUserLoginField, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqUserLogin(pReqUserLoginField, nRequestID);
}

///登出请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserLogout(void* pApi, CThostFtdcUserLogoutField* pUserLogout, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqUserLogout(pUserLogout, nRequestID);
}

///用户口令更新请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserPasswordUpdate(void* pApi, CThostFtdcUserPasswordUpdateField* pUserPasswordUpdate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqUserPasswordUpdate(pUserPasswordUpdate, nRequestID);
}

///资金账户口令更新请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqTradingAccountPasswordUpdate(void* pApi, CThostFtdcTradingAccountPasswordUpdateField* pTradingAccountPasswordUpdate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqTradingAccountPasswordUpdate(pTradingAccountPasswordUpdate, nRequestID);
}

///查询用户当前支持的认证模式
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserAuthMethod(void* pApi, CThostFtdcReqUserAuthMethodField* pReqUserAuthMethod, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqUserAuthMethod(pReqUserAuthMethod, nRequestID);
}

///用户发出获取图形验证码请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqGenUserCaptcha(void* pApi, CThostFtdcReqGenUserCaptchaField* pReqGenUserCaptcha, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqGenUserCaptcha(pReqGenUserCaptcha, nRequestID);
}

///用户发出获取短信验证码请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqGenUserText(void* pApi, CThostFtdcReqGenUserTextField* pReqGenUserText, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqGenUserText(pReqGenUserText, nRequestID);
}

///用户发出带有图片验证码的登陆请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserLoginWithCaptcha(void* pApi, CThostFtdcReqUserLoginWithCaptchaField* pReqUserLoginWithCaptcha, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqUserLoginWithCaptcha(pReqUserLoginWithCaptcha, nRequestID);
}

///用户发出带有短信验证码的登陆请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserLoginWithText(void* pApi, CThostFtdcReqUserLoginWithTextField* pReqUserLoginWithText, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqUserLoginWithText(pReqUserLoginWithText, nRequestID);
}

///用户发出带有动态口令的登陆请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserLoginWithOTP(void* pApi, CThostFtdcReqUserLoginWithOTPField* pReqUserLoginWithOTP, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqUserLoginWithOTP(pReqUserLoginWithOTP, nRequestID);
}

///报单录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqOrderInsert(void* pApi, CThostFtdcInputOrderField* pInputOrder, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqOrderInsert(pInputOrder, nRequestID);
}

///预埋单录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqParkedOrderInsert(void* pApi, CThostFtdcParkedOrderField* pParkedOrder, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqParkedOrderInsert(pParkedOrder, nRequestID);
}

///预埋撤单录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqParkedOrderAction(void* pApi, CThostFtdcParkedOrderActionField* pParkedOrderAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqParkedOrderAction(pParkedOrderAction, nRequestID);
}

///报单操作请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqOrderAction(void* pApi, CThostFtdcInputOrderActionField* pInputOrderAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqOrderAction(pInputOrderAction, nRequestID);
}

///查询最大报单数量请求

#if defined CTP_STANDARD
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryMaxOrderVolume(void* pApi, CThostFtdcQryMaxOrderVolumeField* pQryMaxOrderVolume, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryMaxOrderVolume(pQryMaxOrderVolume, nRequestID);
}
#else
CTPINTEROP_API(int) CTPINTEROPCALL ReqQueryMaxOrderVolume(void* pApi, CThostFtdcQueryMaxOrderVolumeField* pQueryMaxOrderVolume, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQueryMaxOrderVolume(pQueryMaxOrderVolume, nRequestID);
}
#endif

///投资者结算结果确认
CTPINTEROP_API(int) CTPINTEROPCALL ReqSettlementInfoConfirm(void* pApi, CThostFtdcSettlementInfoConfirmField* pSettlementInfoConfirm, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqSettlementInfoConfirm(pSettlementInfoConfirm, nRequestID);
}

///请求删除预埋单
CTPINTEROP_API(int) CTPINTEROPCALL ReqRemoveParkedOrder(void* pApi, CThostFtdcRemoveParkedOrderField* pRemoveParkedOrder, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqRemoveParkedOrder(pRemoveParkedOrder, nRequestID);
}

///请求删除预埋撤单
CTPINTEROP_API(int) CTPINTEROPCALL ReqRemoveParkedOrderAction(void* pApi, CThostFtdcRemoveParkedOrderActionField* pRemoveParkedOrderAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqRemoveParkedOrderAction(pRemoveParkedOrderAction, nRequestID);
}

///执行宣告录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqExecOrderInsert(void* pApi, CThostFtdcInputExecOrderField* pInputExecOrder, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqExecOrderInsert(pInputExecOrder, nRequestID);
}

///执行宣告操作请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqExecOrderAction(void* pApi, CThostFtdcInputExecOrderActionField* pInputExecOrderAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqExecOrderAction(pInputExecOrderAction, nRequestID);
}

///询价录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqForQuoteInsert(void* pApi, CThostFtdcInputForQuoteField* pInputForQuote, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqForQuoteInsert(pInputForQuote, nRequestID);
}

///报价录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqQuoteInsert(void* pApi, CThostFtdcInputQuoteField* pInputQuote, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQuoteInsert(pInputQuote, nRequestID);
}

///报价操作请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqQuoteAction(void* pApi, CThostFtdcInputQuoteActionField* pInputQuoteAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQuoteAction(pInputQuoteAction, nRequestID);
}

///批量报单操作请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqBatchOrderAction(void* pApi, CThostFtdcInputBatchOrderActionField* pInputBatchOrderAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqBatchOrderAction(pInputBatchOrderAction, nRequestID);
}

///期权自对冲录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqOptionSelfCloseInsert(void* pApi, CThostFtdcInputOptionSelfCloseField* pInputOptionSelfClose, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqOptionSelfCloseInsert(pInputOptionSelfClose, nRequestID);
}

///期权自对冲操作请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqOptionSelfCloseAction(void* pApi, CThostFtdcInputOptionSelfCloseActionField* pInputOptionSelfCloseAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqOptionSelfCloseAction(pInputOptionSelfCloseAction, nRequestID);
}

///申请组合录入请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqCombActionInsert(void* pApi, CThostFtdcInputCombActionField* pInputCombAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqCombActionInsert(pInputCombAction, nRequestID);
}

///请求查询报单
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryOrder(void* pApi, CThostFtdcQryOrderField* pQryOrder, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryOrder(pQryOrder, nRequestID);
}

///请求查询成交
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryTrade(void* pApi, CThostFtdcQryTradeField* pQryTrade, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryTrade(pQryTrade, nRequestID);
}

///请求查询投资者持仓
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorPosition(void* pApi, CThostFtdcQryInvestorPositionField* pQryInvestorPosition, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorPosition(pQryInvestorPosition, nRequestID);
}

///请求查询资金账户
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryTradingAccount(void* pApi, CThostFtdcQryTradingAccountField* pQryTradingAccount, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryTradingAccount(pQryTradingAccount, nRequestID);
}

///请求查询投资者
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestor(void* pApi, CThostFtdcQryInvestorField* pQryInvestor, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestor(pQryInvestor, nRequestID);
}

///请求查询交易编码
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryTradingCode(void* pApi, CThostFtdcQryTradingCodeField* pQryTradingCode, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryTradingCode(pQryTradingCode, nRequestID);
}

///请求查询合约保证金率
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInstrumentMarginRate(void* pApi, CThostFtdcQryInstrumentMarginRateField* pQryInstrumentMarginRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInstrumentMarginRate(pQryInstrumentMarginRate, nRequestID);
}

///请求查询合约手续费率
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInstrumentCommissionRate(void* pApi, CThostFtdcQryInstrumentCommissionRateField* pQryInstrumentCommissionRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInstrumentCommissionRate(pQryInstrumentCommissionRate, nRequestID);
}

///请求查询交易所
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryExchange(void* pApi, CThostFtdcQryExchangeField* pQryExchange, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryExchange(pQryExchange, nRequestID);
}

///请求查询产品
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryProduct(void* pApi, CThostFtdcQryProductField* pQryProduct, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryProduct(pQryProduct, nRequestID);
}

///请求查询合约
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInstrument(void* pApi, CThostFtdcQryInstrumentField* pQryInstrument, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInstrument(pQryInstrument, nRequestID);
}

///请求查询行情
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryDepthMarketData(void* pApi, CThostFtdcQryDepthMarketDataField* pQryDepthMarketData, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryDepthMarketData(pQryDepthMarketData, nRequestID);
}

///请求查询投资者结算结果
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySettlementInfo(void* pApi, CThostFtdcQrySettlementInfoField* pQrySettlementInfo, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySettlementInfo(pQrySettlementInfo, nRequestID);
}

///请求查询转帐银行
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryTransferBank(void* pApi, CThostFtdcQryTransferBankField* pQryTransferBank, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryTransferBank(pQryTransferBank, nRequestID);
}

///请求查询投资者持仓明细
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorPositionDetail(void* pApi, CThostFtdcQryInvestorPositionDetailField* pQryInvestorPositionDetail, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorPositionDetail(pQryInvestorPositionDetail, nRequestID);
}

///请求查询客户通知
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryNotice(void* pApi, CThostFtdcQryNoticeField* pQryNotice, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryNotice(pQryNotice, nRequestID);
}

///请求查询结算信息确认
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySettlementInfoConfirm(void* pApi, CThostFtdcQrySettlementInfoConfirmField* pQrySettlementInfoConfirm, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySettlementInfoConfirm(pQrySettlementInfoConfirm, nRequestID);
}

///请求查询投资者持仓明细
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorPositionCombineDetail(void* pApi, CThostFtdcQryInvestorPositionCombineDetailField* pQryInvestorPositionCombineDetail, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorPositionCombineDetail(pQryInvestorPositionCombineDetail, nRequestID);
}

///请求查询保证金监管系统经纪公司资金账户密钥
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryCFMMCTradingAccountKey(void* pApi, CThostFtdcQryCFMMCTradingAccountKeyField* pQryCFMMCTradingAccountKey, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryCFMMCTradingAccountKey(pQryCFMMCTradingAccountKey, nRequestID);
}

///请求查询仓单折抵信息
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryEWarrantOffset(void* pApi, CThostFtdcQryEWarrantOffsetField* pQryEWarrantOffset, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryEWarrantOffset(pQryEWarrantOffset, nRequestID);
}

///请求查询投资者品种/跨品种保证金
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorProductGroupMargin(void* pApi, CThostFtdcQryInvestorProductGroupMarginField* pQryInvestorProductGroupMargin, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorProductGroupMargin(pQryInvestorProductGroupMargin, nRequestID);
}

///请求查询交易所保证金率
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryExchangeMarginRate(void* pApi, CThostFtdcQryExchangeMarginRateField* pQryExchangeMarginRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryExchangeMarginRate(pQryExchangeMarginRate, nRequestID);
}

///请求查询交易所调整保证金率
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryExchangeMarginRateAdjust(void* pApi, CThostFtdcQryExchangeMarginRateAdjustField* pQryExchangeMarginRateAdjust, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryExchangeMarginRateAdjust(pQryExchangeMarginRateAdjust, nRequestID);
}

///请求查询汇率
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryExchangeRate(void* pApi, CThostFtdcQryExchangeRateField* pQryExchangeRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryExchangeRate(pQryExchangeRate, nRequestID);
}

///请求查询二级代理操作员银期权限
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySecAgentACIDMap(void* pApi, CThostFtdcQrySecAgentACIDMapField* pQrySecAgentACIDMap, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySecAgentACIDMap(pQrySecAgentACIDMap, nRequestID);
}

///请求查询产品报价汇率
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryProductExchRate(void* pApi, CThostFtdcQryProductExchRateField* pQryProductExchRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryProductExchRate(pQryProductExchRate, nRequestID);
}

///请求查询产品组
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryProductGroup(void* pApi, CThostFtdcQryProductGroupField* pQryProductGroup, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryProductGroup(pQryProductGroup, nRequestID);
}

///请求查询做市商合约手续费率
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryMMInstrumentCommissionRate(void* pApi, CThostFtdcQryMMInstrumentCommissionRateField* pQryMMInstrumentCommissionRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryMMInstrumentCommissionRate(pQryMMInstrumentCommissionRate, nRequestID);
}

///请求查询做市商期权合约手续费
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryMMOptionInstrCommRate(void* pApi, CThostFtdcQryMMOptionInstrCommRateField* pQryMMOptionInstrCommRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryMMOptionInstrCommRate(pQryMMOptionInstrCommRate, nRequestID);
}

///请求查询报单手续费
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInstrumentOrderCommRate(void* pApi, CThostFtdcQryInstrumentOrderCommRateField* pQryInstrumentOrderCommRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInstrumentOrderCommRate(pQryInstrumentOrderCommRate, nRequestID);
}

///请求查询资金账户
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySecAgentTradingAccount(void* pApi, CThostFtdcQryTradingAccountField* pQryTradingAccount, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySecAgentTradingAccount(pQryTradingAccount, nRequestID);
}

///请求查询二级代理商资金校验模式
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySecAgentCheckMode(void* pApi, CThostFtdcQrySecAgentCheckModeField* pQrySecAgentCheckMode, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySecAgentCheckMode(pQrySecAgentCheckMode, nRequestID);
}

///请求查询二级代理商信息
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySecAgentTradeInfo(void* pApi, CThostFtdcQrySecAgentTradeInfoField* pQrySecAgentTradeInfo, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySecAgentTradeInfo(pQrySecAgentTradeInfo, nRequestID);
}

///请求查询期权交易成本
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryOptionInstrTradeCost(void* pApi, CThostFtdcQryOptionInstrTradeCostField* pQryOptionInstrTradeCost, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryOptionInstrTradeCost(pQryOptionInstrTradeCost, nRequestID);
}

///请求查询期权合约手续费
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryOptionInstrCommRate(void* pApi, CThostFtdcQryOptionInstrCommRateField* pQryOptionInstrCommRate, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryOptionInstrCommRate(pQryOptionInstrCommRate, nRequestID);
}

///请求查询执行宣告
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryExecOrder(void* pApi, CThostFtdcQryExecOrderField* pQryExecOrder, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryExecOrder(pQryExecOrder, nRequestID);
}

///请求查询询价
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryForQuote(void* pApi, CThostFtdcQryForQuoteField* pQryForQuote, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryForQuote(pQryForQuote, nRequestID);
}

///请求查询报价
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryQuote(void* pApi, CThostFtdcQryQuoteField* pQryQuote, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryQuote(pQryQuote, nRequestID);
}

///请求查询期权自对冲
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryOptionSelfClose(void* pApi, CThostFtdcQryOptionSelfCloseField* pQryOptionSelfClose, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryOptionSelfClose(pQryOptionSelfClose, nRequestID);
}

///请求查询投资单元
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestUnit(void* pApi, CThostFtdcQryInvestUnitField* pQryInvestUnit, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestUnit(pQryInvestUnit, nRequestID);
}

///请求查询组合合约安全系数
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryCombInstrumentGuard(void* pApi, CThostFtdcQryCombInstrumentGuardField* pQryCombInstrumentGuard, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryCombInstrumentGuard(pQryCombInstrumentGuard, nRequestID);
}

///请求查询申请组合
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryCombAction(void* pApi, CThostFtdcQryCombActionField* pQryCombAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryCombAction(pQryCombAction, nRequestID);
}

///请求查询转帐流水
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryTransferSerial(void* pApi, CThostFtdcQryTransferSerialField* pQryTransferSerial, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryTransferSerial(pQryTransferSerial, nRequestID);
}

///请求查询银期签约关系
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryAccountregister(void* pApi, CThostFtdcQryAccountregisterField* pQryAccountregister, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryAccountregister(pQryAccountregister, nRequestID);
}

///请求查询签约银行
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryContractBank(void* pApi, CThostFtdcQryContractBankField* pQryContractBank, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryContractBank(pQryContractBank, nRequestID);
}

///请求查询预埋单
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryParkedOrder(void* pApi, CThostFtdcQryParkedOrderField* pQryParkedOrder, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryParkedOrder(pQryParkedOrder, nRequestID);
}

///请求查询预埋撤单
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryParkedOrderAction(void* pApi, CThostFtdcQryParkedOrderActionField* pQryParkedOrderAction, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryParkedOrderAction(pQryParkedOrderAction, nRequestID);
}

///请求查询交易通知
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryTradingNotice(void* pApi, CThostFtdcQryTradingNoticeField* pQryTradingNotice, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryTradingNotice(pQryTradingNotice, nRequestID);
}

///请求查询经纪公司交易参数
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryBrokerTradingParams(void* pApi, CThostFtdcQryBrokerTradingParamsField* pQryBrokerTradingParams, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryBrokerTradingParams(pQryBrokerTradingParams, nRequestID);
}

///请求查询经纪公司交易算法
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryBrokerTradingAlgos(void* pApi, CThostFtdcQryBrokerTradingAlgosField* pQryBrokerTradingAlgos, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryBrokerTradingAlgos(pQryBrokerTradingAlgos, nRequestID);
}

///请求查询监控中心用户令牌
CTPINTEROP_API(int) CTPINTEROPCALL ReqQueryCFMMCTradingAccountToken(void* pApi, CThostFtdcQueryCFMMCTradingAccountTokenField* pQueryCFMMCTradingAccountToken, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQueryCFMMCTradingAccountToken(pQueryCFMMCTradingAccountToken, nRequestID);
}

///期货发起银行资金转期货请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqFromBankToFutureByFuture(void* pApi, CThostFtdcReqTransferField* pReqTransfer, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqFromBankToFutureByFuture(pReqTransfer, nRequestID);
}

///期货发起期货资金转银行请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqFromFutureToBankByFuture(void* pApi, CThostFtdcReqTransferField* pReqTransfer, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqFromFutureToBankByFuture(pReqTransfer, nRequestID);
}

///期货发起查询银行余额请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqQueryBankAccountMoneyByFuture(void* pApi, CThostFtdcReqQueryAccountField* pReqQueryAccount, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQueryBankAccountMoneyByFuture(pReqQueryAccount, nRequestID);
}

#if defined CTP_STANDARD
///请求组合优惠比例
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryCombPromotionParam(void* pApi, CThostFtdcQryCombPromotionParamField* pQryCombPromotionParam, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryCombPromotionParam(pQryCombPromotionParam, nRequestID);
}

///请求查询分类合约：
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryClassifiedInstrument(void* pApi, CThostFtdcQryClassifiedInstrumentField* pQryClassifiedInstrument, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryClassifiedInstrument(pQryClassifiedInstrument, nRequestID);
}

///投资者风险结算持仓查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRiskSettleInvstPosition(void* pApi, CThostFtdcQryRiskSettleInvstPositionField* pQryRiskSettleInvstPosition, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRiskSettleInvstPosition(pQryRiskSettleInvstPosition, nRequestID);
}
///风险结算产品查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRiskSettleProductStatus(void* pApi, CThostFtdcQryRiskSettleProductStatusField* pQryRiskSettleProductStatus, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRiskSettleProductStatus(pQryRiskSettleProductStatus, nRequestID);
}

///SPBM期货合约参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPBMFutureParameter(void* pApi, CThostFtdcQrySPBMFutureParameterField* pQrySPBMFutureParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPBMFutureParameter(pQrySPBMFutureParameter, nRequestID);
}

///SPBM期权合约参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPBMOptionParameter(void* pApi, CThostFtdcQrySPBMOptionParameterField* pQrySPBMOptionParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPBMOptionParameter(pQrySPBMOptionParameter, nRequestID);
}

///SPBM品种内对锁仓折扣参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPBMIntraParameter(void* pApi, CThostFtdcQrySPBMIntraParameterField* pQrySPBMIntraParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPBMIntraParameter(pQrySPBMIntraParameter, nRequestID);
}

///SPBM跨品种抵扣参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPBMInterParameter(void* pApi, CThostFtdcQrySPBMInterParameterField* pQrySPBMInterParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPBMInterParameter(pQrySPBMInterParameter, nRequestID);
}

///SPBM组合保证金套餐查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPBMPortfDefinition(void* pApi, CThostFtdcQrySPBMPortfDefinitionField* pQrySPBMPortfDefinition, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPBMPortfDefinition(pQrySPBMPortfDefinition, nRequestID);
}

///投资者SPBM套餐选择查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPBMInvestorPortfDef(void* pApi, CThostFtdcQrySPBMInvestorPortfDefField* pQrySPBMInvestorPortfDef, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPBMInvestorPortfDef(pQrySPBMInvestorPortfDef, nRequestID);
}

///投资者新型组合保证金系数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorPortfMarginRatio(void* pApi, CThostFtdcQryInvestorPortfMarginRatioField* pQryInvestorPortfMarginRatio, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorPortfMarginRatio(pQryInvestorPortfMarginRatio, nRequestID);
}

///投资者产品SPBM明细查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorProdSPBMDetail(void* pApi, CThostFtdcQryInvestorProdSPBMDetailField* pQryInvestorProdSPBMDetail, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorProdSPBMDetail(pQryInvestorProdSPBMDetail, nRequestID);
}

///投资者商品组SPMM记录查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorCommoditySPMMMargin(void* pApi, CThostFtdcQryInvestorCommoditySPMMMarginField* pQryInvestorCommoditySPMMMargin, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorCommoditySPMMMargin(pQryInvestorCommoditySPMMMargin, nRequestID);
}

///投资者商品群SPMM记录查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorCommodityGroupSPMMMargin(void* pApi, CThostFtdcQryInvestorCommodityGroupSPMMMarginField* pQryInvestorCommodityGroupSPMMMargin, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorCommodityGroupSPMMMargin(pQryInvestorCommodityGroupSPMMMargin, nRequestID);
}

///SPMM合约参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPMMInstParam(void* pApi, CThostFtdcQrySPMMInstParamField* pQrySPMMInstParam, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPMMInstParam(pQrySPMMInstParam, nRequestID);
}

///SPMM产品参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPMMProductParam(void* pApi, CThostFtdcQrySPMMProductParamField* pQrySPMMProductParam, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPMMProductParam(pQrySPMMProductParam, nRequestID);
}

///SPBM附加跨品种抵扣参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQrySPBMAddOnInterParameter(void* pApi, CThostFtdcQrySPBMAddOnInterParameterField* pQrySPBMAddOnInterParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQrySPBMAddOnInterParameter(pQrySPBMAddOnInterParameter, nRequestID);
}
///RCAMS产品组合信息查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRCAMSCombProductInfo(void* pApi, CThostFtdcQryRCAMSCombProductInfoField* pQryRCAMSCombProductInfo, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRCAMSCombProductInfo(pQryRCAMSCombProductInfo, nRequestID);
}
///RCAMS同合约风险对冲参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRCAMSInstrParameter(void* pApi, CThostFtdcQryRCAMSInstrParameterField* pQryRCAMSInstrParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRCAMSInstrParameter(pQryRCAMSInstrParameter, nRequestID);
}
///RCAMS品种内风险对冲参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRCAMSIntraParameter(void* pApi, CThostFtdcQryRCAMSIntraParameterField* pQryRCAMSIntraParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRCAMSIntraParameter(pQryRCAMSIntraParameter, nRequestID);
}
///RCAMS跨品种风险折抵参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRCAMSInterParameter(void* pApi, CThostFtdcQryRCAMSInterParameterField* pQryRCAMSInterParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRCAMSInterParameter(pQryRCAMSInterParameter, nRequestID);
}
///RCAMS空头期权风险调整参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRCAMSShortOptAdjustParam(void* pApi, CThostFtdcQryRCAMSShortOptAdjustParamField* pQryRCAMSShortOptAdjustParam, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRCAMSShortOptAdjustParam(pQryRCAMSShortOptAdjustParam, nRequestID);
}
///RCAMS策略组合持仓查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRCAMSInvestorCombPosition(void* pApi, CThostFtdcQryRCAMSInvestorCombPositionField* pQryRCAMSInvestorCombPosition, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRCAMSInvestorCombPosition(pQryRCAMSInvestorCombPosition, nRequestID);
}
///投资者品种RCAMS保证金查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorProdRCAMSMargin(void* pApi, CThostFtdcQryInvestorProdRCAMSMarginField* pQryInvestorProdRCAMSMargin, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorProdRCAMSMargin(pQryInvestorProdRCAMSMargin, nRequestID);
}
///RULE合约保证金参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRULEInstrParameter(void* pApi, CThostFtdcQryRULEInstrParameterField* pQryRULEInstrParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRULEInstrParameter(pQryRULEInstrParameter, nRequestID);
}
///RULE品种内对锁仓折扣参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRULEIntraParameter(void* pApi, CThostFtdcQryRULEIntraParameterField* pQryRULEIntraParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRULEIntraParameter(pQryRULEIntraParameter, nRequestID);
}
///RULE跨品种抵扣参数查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryRULEInterParameter(void* pApi, CThostFtdcQryRULEInterParameterField* pQryRULEInterParameter, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryRULEInterParameter(pQryRULEInterParameter, nRequestID);
}
///投资者产品RULE保证金查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorProdRULEMargin(void* pApi, CThostFtdcQryInvestorProdRULEMarginField* pQryInvestorProdRULEMargin, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorProdRULEMargin(pQryInvestorProdRULEMargin, nRequestID);
}

///投资者新型组合保证金开关查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorPortfSetting(void* pApi, CThostFtdcQryInvestorPortfSettingField* pQryInvestorPortfSetting, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorPortfSetting(pQryInvestorPortfSetting, nRequestID);
}

///投资者申报费阶梯收取记录查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryInvestorInfoCommRec(void* pApi, CThostFtdcQryInvestorInfoCommRecField* pQryInvestorInfoCommRec, int nRequestID) 
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryInvestorInfoCommRec(pQryInvestorInfoCommRec, nRequestID);
}

///组合腿信息查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryCombLeg(void* pApi, CThostFtdcQryCombLegField* pQryCombLeg, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryCombLeg(pQryCombLeg, nRequestID);
}

///对冲设置请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqOffsetSetting(void* pApi, CThostFtdcInputOffsetSettingField* pInputOffsetSetting, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqOffsetSetting(pInputOffsetSetting, nRequestID);
}

///对冲设置撤销请求
CTPINTEROP_API(int) CTPINTEROPCALL ReqCancelOffsetSetting(void* pApi, CThostFtdcInputOffsetSettingField* pInputOffsetSetting, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqCancelOffsetSetting(pInputOffsetSetting, nRequestID);
}

///投资者对冲设置查询
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryOffsetSetting(void* pApi, CThostFtdcQryOffsetSettingField* pQryOffsetSetting, int nRequestID)
{
	return (static_cast<AgentTradeSpi*>(pApi))->TraderApi->ReqQryOffsetSetting(pQryOffsetSetting, nRequestID);
}

#endif

CTPINTEROP_API(void) CTPINTEROPCALL SubscribeFrontConnected(void* pApi, OnFrontConnectedHandler onFrontConnectedEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnFrontConnectedEvent = onFrontConnectedEvent;
}

CTPINTEROP_API(void) CTPINTEROPCALL SubscribeFrontDisconnected(void* pApi, OnFrontDisconnectedHandler onFrontDisconnectedEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnFrontDisconnectedEvent = onFrontDisconnectedEvent;
}

CTPINTEROP_API(void) CTPINTEROPCALL SubscribeHeartBeatWarning(void* pApi, OnHeartBeatWarningHandler onHeartBeatWarningEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnHeartBeatWarningEvent = onHeartBeatWarningEvent;
}

CTPINTEROP_API(void)CTPINTEROPCALL SubscribeRspErrorHandler(void* pApi, OnRspErrorHandler onRspErrorEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnRspErrorEvent = onRspErrorEvent;
}

CTPINTEROP_API(void) CTPINTEROPCALL SubscribeRspHandler(void* pApi, OnRspHandler onRspEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnRspEvent = onRspEvent;
}

CTPINTEROP_API(void) CTPINTEROPCALL SubscribeRspQryHandler(void* pApi, OnRspQryHandler onRspQryEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnRspQryEvent = onRspQryEvent;
}

CTPINTEROP_API(void) CTPINTEROPCALL SubscribeRtnHandler(void* pApi, OnRtnHandler onRtnEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnRtnEvent = onRtnEvent;
}

CTPINTEROP_API(void) CTPINTEROPCALL SubscribeErrRtnHandler(void* pApi, OnErrRtnHandler onErrRtnEvent)
{
	(static_cast<AgentTradeSpi*>(pApi))->OnErrRtnEvent = onErrRtnEvent;
}
