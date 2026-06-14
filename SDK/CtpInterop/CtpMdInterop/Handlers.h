#pragma once

#if defined DLL_EXPORTS
#if defined WIN32
#define CTPINTEROP_API(RetType) extern "C" __declspec(dllexport) RetType
#else
#define __stdcall
#define CTPINTEROP_API(RetType) extern "C" RetType __attribute__((visibility("default")))
#endif
#else
#if defined WIN32
#define CTPINTEROP_API(RetType) extern "C" __declspec(dllimport) RetType
#else
#define __stdcall
#define CTPINTEROP_API(RetType) extern "C" RetType
#endif
#endif

#include "ThostFtdcUserApiStruct.h"

#define CTPINTEROPCALL	__stdcall

///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
typedef void(CTPINTEROPCALL* FrontConnectedHandler)();

///当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
///自动重连地址，可能是原来注册的地址，也可能是注册的其它可用的通信地址，它由程序自动选择。
///@param nReason 错误原因
///        0x1001 网络读失败
///        0x1002 网络写失败
///        0x2001 接收心跳超时
///        0x2002 发送心跳失败
///        0x2003 收到错误报文
typedef void(CTPINTEROPCALL* FrontDisconnectedHandler)(int nReason);

///心跳超时警告。当长时间未收到报文时，该方法被调用。目前该方法暂不启用。
///@param nTimeLapse 距离上次接收报文的时间
typedef void(CTPINTEROPCALL* HeartBeatWarningHandler)(int nTimeLapse);

///针对用户请求的出错通知。
typedef void(CTPINTEROPCALL* RspErrorHandler)(CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);

///订阅询价应答，当调用SubscribeForQuoteRsp后，通过此接口返回。
typedef void(CTPINTEROPCALL* RspSubForQuoteRspHandler)(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);

///订阅行情应答，调用SubscribeMarketData后，通过此接口返回。
typedef void(CTPINTEROPCALL* RspSubMarketDataHandler)(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);

///取消订阅询价应答，当UnSubscribeForQuoteRsp后，调用此接口。
typedef void(CTPINTEROPCALL* RspUnSubForQuoteRspHandler)(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);

///取消订阅行情应答，当UnSubscribeMarketData后，调用此接口。
typedef void(CTPINTEROPCALL* RspUnSubMarketDataHandler)(CThostFtdcSpecificInstrumentField* pSpecificInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);

///登录请求响应，当ReqUserLogin后，该方法被调用。
typedef void(CTPINTEROPCALL* RspUserLoginHandler)(CThostFtdcRspUserLoginField* pRspUserLogin, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);

///登出请求响应，当ReqUserLogout后，该方法被调用。
typedef void(CTPINTEROPCALL* RspUserLogoutHandler)(CThostFtdcUserLogoutField* pUserLogout, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);

///深度行情通知，当SubscribeMarketData订阅行情后，行情通知由此推送。
typedef void(CTPINTEROPCALL* RtnDepthMarketDataHandler)(CThostFtdcDepthMarketDataField* pDepthMarketData);

///询价通知，使用SubscribeForQuoteRsp订阅该询价通知。私有流回报。
typedef void(CTPINTEROPCALL* RtnForQuoteRspHandler)(CThostFtdcForQuoteRspField* pForQuoteRsp);

///请求查询组播合约响应
typedef void(CTPINTEROPCALL* RspQryMulticastInstrumentHandler)(CThostFtdcMulticastInstrumentField* pMulticastInstrument, CThostFtdcRspInfoField* pRspInfo, int nRequestID, bool bIsLast);
