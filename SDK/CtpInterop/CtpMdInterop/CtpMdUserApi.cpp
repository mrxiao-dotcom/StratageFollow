// ctpuserapi.cpp: 定义应用程序的入口点。
//

#include "CtpMdUserApi.h"


///创建一个Market实例
CTPINTEROP_API(void)* CTPINTEROPCALL CreateMarket(const char* pszFlowPath, const bool bIsUsingUdp, const bool bIsMulticast)
{
	return new AgentMdSpi(pszFlowPath, bIsUsingUdp, bIsMulticast);
}

///删除Market实例
CTPINTEROP_API(void) CTPINTEROPCALL Destroy(void* pApi)
{
	AgentMdSpi* mdSpi = static_cast<AgentMdSpi*>(pApi);

	// 释放UserApi  
	if (mdSpi->MdApi)
	{
		mdSpi->MdApi->Release();
	}
	// 释放UserSpi实例   
	if (mdSpi)
	{
		delete mdSpi;
	}
}

///获取API的版本信息
///@retrun 获取到的版本号
CTPINTEROP_API(const char)* CTPINTEROPCALL GetApiVersion()
{
	return CThostFtdcMdApi::GetApiVersion();
}

///获取当前交易日
///@param pApi:Market实例
///@retrun 获取到的交易日
///@remark 只有登录成功后,才能得到正确的交易日
CTPINTEROP_API(const char)* CTPINTEROPCALL GetTradingDay(void* pApi)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->GetTradingDay();
}

///初始化
///@param pApi:Market实例
///@remark 初始化运行环境,只有调用后,接口才开始工作
CTPINTEROP_API(void) CTPINTEROPCALL Init(void* pApi)
{
	(static_cast<AgentMdSpi*>(pApi))->MdApi->Init();
}

///等待接口线程结束运行
///@param pApi:Market实例
///@return 线程退出代码
CTPINTEROP_API(void) CTPINTEROPCALL Join(void* pApi)
{
	(static_cast<AgentMdSpi*>(pApi))->MdApi->Join();
}

//注册名字服务器用户信息
///@param pApi:Market实例
///@param pFensUserInfo：用户信息。
CTPINTEROP_API(void) CTPINTEROPCALL RegisterFensUserInfo(void* pApi, CThostFtdcFensUserInfoField* pFensUserInfo)
{
	(static_cast<AgentMdSpi*>(pApi))->MdApi->RegisterFensUserInfo(pFensUserInfo);
}

///注册前置机网络地址
///@param pApi:Market实例
///@param pszFrontAddress：前置机网络地址。
///@remark 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
///@remark “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
CTPINTEROP_API(void) CTPINTEROPCALL RegisterFront(void* pApi, char* pszFrontAddress)
{
	(static_cast<AgentMdSpi*>(pApi))->MdApi->RegisterFront(pszFrontAddress);
}

///注册名字服务器网络地址
///@param pApi:Market实例
///@param pszNsAddress：名字服务器网络地址。
///@remark 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
///@remark “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
///@remark RegisterNameServer优先于RegisterFront
CTPINTEROP_API(void) CTPINTEROPCALL RegisterNameServer(void* pApi, char* pszNsAddress)
{
	(static_cast<AgentMdSpi*>(pApi))->MdApi->RegisterNameServer(pszNsAddress);
}

///用户登录请求
///@param pApi:Market实例
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserLogin(void* pApi, CThostFtdcReqUserLoginField* pReqUserLoginField, int nRequestID)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->ReqUserLogin(pReqUserLoginField, nRequestID);
}

///登出请求
///@param pApi:Market实例
CTPINTEROP_API(int) CTPINTEROPCALL ReqUserLogout(void* pApi, CThostFtdcUserLogoutField* pUserLogout, int nRequestID)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->ReqUserLogout(pUserLogout, nRequestID);
}

///订阅询价。
///@param pApi:Market实例
///@param ppInstrumentID 合约ID  
///@param nCount 要订阅/退订行情的合约个数
///@remark 
CTPINTEROP_API(int) CTPINTEROPCALL SubscribeForQuoteRsp(void* pApi, char* ppInstrumentID[], int nCount)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->SubscribeForQuoteRsp(ppInstrumentID, nCount);
}

///订阅行情。
///@param pApi:Market实例
///@param ppInstrumentID 合约ID  
///@param nCount 要订阅/退订行情的合约个数
///@remark 
CTPINTEROP_API(int) CTPINTEROPCALL SubscribeMarketData(void* pApi, char* ppInstrumentID[], int nCount)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->SubscribeMarketData(ppInstrumentID, nCount);
}

///退订询价。
///@param pApi:Market实例
///@param ppInstrumentID 合约ID  
///@param nCount 要订阅/退订行情的合约个数
///@remark 
CTPINTEROP_API(int) CTPINTEROPCALL UnSubscribeForQuoteRsp(void* pApi, char* ppInstrumentID[], int nCount)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->UnSubscribeForQuoteRsp(ppInstrumentID, nCount);
}

///退订行情。
///@param pApi:Market实例
///@param ppInstrumentID 合约ID  
///@param nCount 要订阅/退订行情的合约个数
///@remark 
CTPINTEROP_API(int) CTPINTEROPCALL UnSubscribeMarketData(void* pApi, char* ppInstrumentID[], int nCount)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->UnSubscribeMarketData(ppInstrumentID, nCount);
}

///请求查询组播合约
///@param pApi:Market实例
CTPINTEROP_API(int) CTPINTEROPCALL ReqQryMulticastInstrument(void* pApi, CThostFtdcQryMulticastInstrumentField* pQryMulticastInstrument, int nRequestID)
{
	return (static_cast<AgentMdSpi*>(pApi))->MdApi->ReqQryMulticastInstrument(pQryMulticastInstrument, nRequestID);
}

/// 当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnFrontConnected(void* pApi, FrontConnectedHandler onFrontConnectedEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnFrontConnectedEvent = onFrontConnectedEvent;
}

///当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
///@param nReason 错误原因
///        0x1001 网络读失败
///        0x1002 网络写失败
///        0x2001 接收心跳超时
///        0x2002 发送心跳失败
///        0x2003 收到错误报文
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnFrontDisconnected(void* pApi, FrontDisconnectedHandler onFrontDisconnectedEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnFrontDisconnectedEvent = onFrontDisconnectedEvent;
}

///心跳超时警告。当长时间未收到报文时，该方法被调用。
///@param nTimeLapse 距离上次接收报文的时间
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnHeartBeatWarning(void* pApi, HeartBeatWarningHandler onHeartBeatWarningEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnHeartBeatWarningEvent = onHeartBeatWarningEvent;
}

///错误应答
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspError(void* pApi, RspErrorHandler onRspErrorEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspErrorEvent = onRspErrorEvent;
}

///订阅询价应答
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspSubForQuoteRsp(void* pApi, RspSubForQuoteRspHandler onRspSubForQuoteRspEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspSubForQuoteRspEvent = onRspSubForQuoteRspEvent;
}

///订阅行情应答
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspSubMarketData(void* pApi, RspSubMarketDataHandler onRspSubMarketDataEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspSubMarketDataEvent = onRspSubMarketDataEvent;
}

///取消订阅询价应答
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspUnSubForQuoteRsp(void* pApi, RspUnSubForQuoteRspHandler onRspUnSubForQuoteRspEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspUnSubForQuoteRspEvent = onRspUnSubForQuoteRspEvent;
}

///取消订阅行情应答
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspUnSubMarketData(void* pApi, RspUnSubMarketDataHandler onRspUnSubMarketDataEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspUnSubMarketDataEvent = onRspUnSubMarketDataEvent;
}

///登录请求响应
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspUserLogin(void* pApi, RspUserLoginHandler onRspUserLoginEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspUserLoginEvent = onRspUserLoginEvent;
}

///登出请求响应
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspUserLogout(void* pApi, RspUserLogoutHandler onRspUserLogoutEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspUserLogoutEvent = onRspUserLogoutEvent;
}

///深度行情通知
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRtnDepthMarketData(void* pApi, RtnDepthMarketDataHandler onRtnDepthMarketDataEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRtnDepthMarketDataEvent = onRtnDepthMarketDataEvent;
}

///询价通知
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRtnForQuoteRsp(void* pApi, RtnForQuoteRspHandler onRtnForQuoteRspEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRtnForQuoteRspEvent = onRtnForQuoteRspEvent;
}

///请求查询组播合约响应
CTPINTEROP_API(void) CTPINTEROPCALL SubscribeOnRspQryMulticastInstrument(void* pApi, RspQryMulticastInstrumentHandler onRspQryMulticastInstrumentEvent)
{
	(static_cast<AgentMdSpi*>(pApi))->OnRspQryMulticastInstrumentEvent = onRspQryMulticastInstrumentEvent;
}