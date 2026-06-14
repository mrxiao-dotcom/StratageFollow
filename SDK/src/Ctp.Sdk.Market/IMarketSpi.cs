using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Market;
/// <summary>
/// 行情api的定义
/// </summary>
public interface IMarketSpi
{
    /// <summary>
    /// 当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
	void OnFrontConnected(IMarketApi api);

    /// <summary>
    ///当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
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
    void OnFrontDisconnected(IMarketApi api, int reason);

    /// <summary>
    ///心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    /// <param name="api"></param>
    /// <param name="timeLapse">距离上次接收报文的时间</param>
    void OnHeartBeatWarning(IMarketApi api, int timeLapse);

    /// <summary>
    /// 登录请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspUserLogin"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUserLogin(IMarketApi api, CThostFtdcRspUserLoginField rspUserLogin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 登出请求响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="userLogout"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUserLogout(IMarketApi api, CThostFtdcUserLogoutField userLogout, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 请求查询组播合约响应
    /// </summary>
    /// <param name="api"></param>
    /// <param name="multicastInstrument"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspQryMulticastInstrument(IMarketApi api, CThostFtdcMulticastInstrumentField multicastInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 错误应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspError(IMarketApi api, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    ///  订阅行情应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="specificInstrument"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspSubMarketData(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 取消订阅行情应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="specificInstrument"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUnSubMarketData(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 订阅询价应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="specificInstrument"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspSubForQuoteRsp(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 取消订阅询价应答
    /// </summary>
    /// <param name="api"></param>
    /// <param name="specificInstrument"></param>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    void OnRspUnSubForQuoteRsp(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast);

    /// <summary>
    /// 深度行情通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="depthMarketData"></param>
    void OnRtnDepthMarketData(IMarketApi api, CThostFtdcDepthMarketDataField depthMarketData);

    /// <summary>
    /// 询价通知
    /// </summary>
    /// <param name="api"></param>
    /// <param name="forQuoteRsp"></param>
    void OnRtnForQuoteRsp(IMarketApi api, CThostFtdcForQuoteRspField forQuoteRsp);
}
