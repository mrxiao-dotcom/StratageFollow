#include "AgentMdSpi.h"

AgentMdSpi::AgentMdSpi(const char* pszFlowPath, const bool bIsUsingUdp, const bool bIsMulticast)
{
	MdApi = CThostFtdcMdApi::CreateFtdcMdApi(pszFlowPath, bIsUsingUdp, bIsMulticast);
	MdApi->RegisterSpi(this);
}

AgentMdSpi::~AgentMdSpi()
{
	OnFrontConnectedEvent = nullptr;
	OnFrontDisconnectedEvent = nullptr;
	OnHeartBeatWarningEvent = nullptr;
	OnRspErrorEvent = nullptr;
	OnRspSubForQuoteRspEvent = nullptr;
	OnRspSubMarketDataEvent = nullptr;
	OnRspUnSubForQuoteRspEvent = nullptr;
	OnRspUnSubMarketDataEvent = nullptr;
	OnRspUserLoginEvent = nullptr;
	OnRspUserLogoutEvent = nullptr;
	OnRtnDepthMarketDataEvent = nullptr;
	OnRtnForQuoteRspEvent = nullptr;
	OnRspQryMulticastInstrumentEvent = nullptr;
}

///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
void AgentMdSpi::OnFrontConnected()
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
void AgentMdSpi::OnFrontDisconnected(int nReason)
{
	if (OnFrontDisconnectedEvent)
		OnFrontDisconnectedEvent(nReason);
};

///心跳超时警告。当长时间未收到报文时，该方法被调用。
///@param nTimeLapse 距离上次接收报文的时间
void AgentMdSpi::OnHeartBeatWarning(int nTimeLapse)
{
	if (OnHeartBeatWarningEvent)
		OnHeartBeatWarningEvent(nTimeLapse);
};

///登录请求响应
void AgentMdSpi::OnRspUserLogin(CThostFtdcRspUserLoginField* pRspUserLogin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspUserLoginEvent)
		OnRspUserLoginEvent(pRspUserLogin, pRspInfo, nRequestID, bIsLast);
};

///登出请求响应
void AgentMdSpi::OnRspUserLogout(CThostFtdcUserLogoutField* pUserLogout, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspUserLogoutEvent)
		OnRspUserLogoutEvent(pUserLogout, pRspInfo, nRequestID, bIsLast);
};

///请求查询组播合约响应
void AgentMdSpi::OnRspQryMulticastInstrument(CThostFtdcMulticastInstrumentField* pMulticastInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspQryMulticastInstrumentEvent)
		OnRspQryMulticastInstrumentEvent(pMulticastInstrument, pRspInfo, nRequestID, bIsLast);
};

///错误应答
void AgentMdSpi::OnRspError(CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspErrorEvent)
		OnRspErrorEvent(pRspInfo, nRequestID, bIsLast);
};

///订阅行情应答
void AgentMdSpi::OnRspSubMarketData(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspSubMarketDataEvent)
		OnRspSubMarketDataEvent(pSpecificInstrument, pRspInfo, nRequestID, bIsLast);
};

///取消订阅行情应答
void AgentMdSpi::OnRspUnSubMarketData(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspUnSubMarketDataEvent)
		OnRspUnSubMarketDataEvent(pSpecificInstrument, pRspInfo, nRequestID, bIsLast);
};

///订阅询价应答
void AgentMdSpi::OnRspSubForQuoteRsp(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspSubForQuoteRspEvent)
		OnRspSubForQuoteRspEvent(pSpecificInstrument, pRspInfo, nRequestID, bIsLast);
};

///取消订阅询价应答
void AgentMdSpi::OnRspUnSubForQuoteRsp(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast)
{
	if (OnRspSubForQuoteRspEvent)
		OnRspSubForQuoteRspEvent(pSpecificInstrument, pRspInfo, nRequestID, bIsLast);
};

///深度行情通知
void AgentMdSpi::OnRtnDepthMarketData(CThostFtdcDepthMarketDataField* pDepthMarketData)
{
	if (OnRtnDepthMarketDataEvent)
		OnRtnDepthMarketDataEvent(pDepthMarketData);
};

///询价通知
void AgentMdSpi::OnRtnForQuoteRsp(CThostFtdcForQuoteRspField* pForQuoteRsp)
{
	if (OnRtnForQuoteRspEvent)
		OnRtnForQuoteRspEvent(pForQuoteRsp);
};
