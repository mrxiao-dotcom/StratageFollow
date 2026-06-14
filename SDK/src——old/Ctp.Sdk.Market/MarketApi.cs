using Ctp.Sdk.Data;
using Ctp.Sdk.Data.Structs;
using System.Runtime.InteropServices;
using static Ctp.Sdk.Market.Interop;

namespace Ctp.Sdk.Market;

/// <summary>
/// 行情API的实现
/// </summary>
public class MarketApi : IMarketApi
{
    /// <summary>
    ///     FtdcMd_CTP里面的Market对象
    /// </summary>
    public IntPtr Handle { get; private set; }

    /// <summary>
    ///     存储私有流文件路径
    /// </summary>
    private readonly string _flowPath;

    /// <summary>
    ///     是否使用UDP
    /// </summary>
    private readonly bool _usingUdp;

    /// <summary>
    ///     是否使用multicast模式
    /// </summary>
    private readonly bool _multicast;

    /// <summary>
    /// 接收回报
    /// </summary>
    private readonly IMarketSpi _mdSpi;

    /// <summary>
    /// 构造方法
    /// </summary>
    /// <param name="mdSpi"></param>
    /// <param name="flowPath"></param>
    /// <param name="usingUdp"></param>
    /// <param name="multicast"></param>
    public MarketApi(IMarketSpi mdSpi, string flowPath, bool usingUdp = false, bool multicast = false)
    {
        _flowPath = flowPath.EndsWith('\\') ? flowPath : flowPath + "\\";
        _usingUdp = usingUdp;
        _multicast = multicast;
        _mdSpi = mdSpi;
    }

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    public static string GetApiVersion()
    {
        return Marshal.PtrToStringAnsi(Interop.GetApiVersion())!;
    }

    /// <summary>
    /// 获取当前交易日
    /// </summary>
    /// <returns></returns>
    public string GetTradingDay()
    {
        return Marshal.PtrToStringAnsi(Interop.GetTradingDay(Handle))!;
    }

    /// <summary>
    /// 初始化
    /// 初始化运行环境,只有调用后,接口才开始工作
    /// </summary>
    public void Init()
    {
        Interop.Init(Handle);
    }

    /// <summary>
    /// 等待接口线程结束运行
    /// </summary>
    public void Join()
    {
        Interop.Join(Handle);
    }

    /// <summary>
    /// 创建Ctp接口对象
    /// </summary>
    public void Create()
    {
        Handle = CreateMarket(_flowPath, _usingUdp, _multicast);

        if (Handle == IntPtr.Zero)
            throw new Exception("CreateMarket Failed!");

        BindDelegate();
    }

    /// <summary>
    /// 删除CTP接口对象
    /// </summary>
    public void Delete()
    {
        UnBindDelegate();

        if (Handle != IntPtr.Zero)
        {
            Destroy(Handle);
            Handle = IntPtr.Zero;
        };
    }

    /// <summary>
    /// 注册名字服务器用户信息
    /// </summary>
    /// <param name="fensUserInfo">用户信息。</param>
    public void RegisterFensUserInfo(CThostFtdcFensUserInfoField fensUserInfo)
    {
        Interop.RegisterFensUserInfo(Handle, ref fensUserInfo);
    }

    /// <summary>
    /// 注册前置机网络地址
    /// </summary>
    /// <param name="frontAddress">
    /// 前置机网络地址。
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
    /// </param>
    public void RegisterFront(string frontAddress)
    {
        Interop.RegisterFront(Handle, frontAddress.ToCharArray());
    }

    /// <summary>
    /// 注册前置机网络地址
    /// RegisterNameServer优先于RegisterFront
    /// </summary>
    /// <param name="nsAddress">
    /// 名字服务器网络地址。。
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
    /// </param>
    public void RegisterNameServer(string nsAddress)
    {
        Interop.RegisterNameServer(Handle, nsAddress.ToCharArray());
    }

    /// <summary>
    /// 用户登录请求
    /// </summary>
    /// <param name="reqUserLoginField"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLogin(CThostFtdcReqUserLoginField reqUserLoginField, int requestId)
    {
        return Interop.ReqUserLogin(Handle, ref reqUserLoginField, requestId);
    }

    /// <summary>
    /// 登出请求
    /// </summary>
    /// <param name="userLogout"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLogout(CThostFtdcUserLogoutField userLogout, int requestId)
    {
        return Interop.ReqUserLogout(Handle, ref userLogout, requestId);
    }

    /// <summary>
    /// 订阅询价。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    public int SubscribeForQuoteRsp(string[] instrumentIds)
    {
        return Interop.SubscribeForQuoteRsp(Handle, instrumentIds, instrumentIds.Length);
    }

    /// <summary>
    /// 订阅行情。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    public int SubscribeMarketData(string[] instrumentIds)
    {
        return Interop.SubscribeMarketData(Handle, instrumentIds, instrumentIds.Length);
    }

    /// <summary>
    /// 退订询价。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    public int UnSubscribeForQuoteRsp(string[] instrumentIds)
    {
        return Interop.UnSubscribeForQuoteRsp(Handle, instrumentIds, instrumentIds.Length);
    }

    /// <summary>
    /// 退订行情。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    public int UnSubscribeMarketData(string[] instrumentIds)
    {
        return Interop.UnSubscribeMarketData(Handle, instrumentIds, instrumentIds.Length);
    }

    /// <summary>
    /// 请求查询组播合约
    /// </summary>
    /// <param name="qryMulticastInstrument"></param>
    /// <param name="requestID"></param>
    /// <returns></returns>
    public int ReqQryMulticastInstrument(CThostFtdcQryMulticastInstrumentField qryMulticastInstrument, int requestID)
    {
        return Interop.ReqQryMulticastInstrument(Handle, ref qryMulticastInstrument, requestID);
    }

    /// <summary>
    /// 销毁实例化
    /// </summary>
    public void Dispose()
    {
        Delete();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// 当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    private FrontConnectedHandler? _onFrontConnectedDelegate;

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// 自动重连地址，可能是原来注册的地址，也可能是注册的其它可用的通信地址，它由程序自动选择。
    /// </summary>
    private FrontDisconnectedHandler? _onFrontDisconnectedDelegate;

    /// <summary>
    ///心跳超时警告。当长时间未收到报文时，该方法被调用。目前该方法暂不启用。
    /// </summary>
    private HeartBeatWarningHandler? _onHeartBeatWarningDelegate;

    /// <summary>
    ///针对用户请求的出错通知。
    /// </summary>
    private RspErrorHandler? _onRspErrorDelegate;

    /// <summary>
    ///订阅询价应答，当调用SubscribeForQuoteRsp后，通过此接口返回。
    /// </summary>
    private RspSubForQuoteRspHandler? _onRspSubForQuoteRspDelegate;

    /// <summary>
    ///订阅行情应答，调用SubscribeMarketData后，通过此接口返回。
    /// </summary>
    private RspSubMarketDataHandler? _onRspSubMarketDataDelegate;

    /// <summary>
    ///取消订阅询价应答，当UnSubscribeForQuoteRsp后，调用此接口。
    /// </summary>
    private RspUnSubForQuoteRspHandler? _onRspUnSubForQuoteRspDelegate;

    /// <summary>
    ///取消订阅行情应答，当UnSubscribeMarketData后，调用此接口。
    /// </summary>
    private RspUnSubMarketDataHandler? _onRspUnSubMarketDataDelegate;

    /// <summary>
    ///登录请求响应，当ReqUserLogin后，该方法被调用。
    /// </summary>
    private RspUserLoginHandler? _onRspUserLoginDelegate;

    /// <summary>
    ///登出请求响应，当ReqUserLogout后，该方法被调用。
    /// </summary>
    private RspUserLogoutHandler? _onRspUserLogoutDelegate;

    /// <summary>
    ///深度行情通知，当SubscribeMarketData订阅行情后，行情通知由此推送。
    /// </summary>
    private RtnDepthMarketDataHandler? _onRtnDepthMarketDataDelegate;

    /// <summary>
    ///询价通知，使用SubscribeForQuoteRsp订阅该询价通知。私有流回报。
    /// </summary>
    private RtnForQuoteRspHandler? _onRtnForQuoteRspDelegate;

    /// <summary>
    ///请求查询组播合约响应
    /// </summary>
    private RspQryMulticastInstrumentHandler? _onRspQryMulticastInstrumentDelegate;

    /// <summary>
    ///     绑定代理事件
    /// </summary>
    private void BindDelegate()
    {
        _onFrontConnectedDelegate = OnFrontConnectedMethod;
        _onFrontDisconnectedDelegate = OnFrontDisconnectedMethod;
        _onHeartBeatWarningDelegate = OnHeartBeatWarningMethod;
        _onRspErrorDelegate = OnRspErrorMethod;
        _onRspSubForQuoteRspDelegate = OnRspSubForQuoteRspMethod;
        _onRspSubMarketDataDelegate = OnRspSubMarketDataMethod;
        _onRspUnSubForQuoteRspDelegate = OnRspUnSubForQuoteRspMethod;
        _onRspUnSubMarketDataDelegate = OnRspUnSubMarketDataMethod;
        _onRspUserLoginDelegate = OnRspUserLoginMethod;
        _onRspUserLogoutDelegate = OnRspUserLogoutMethod;
        _onRtnDepthMarketDataDelegate = OnRtnDepthMarketDataMethod;
        _onRtnForQuoteRspDelegate = OnRtnForQuoteRspMethod;
        _onRspQryMulticastInstrumentDelegate = OnRspQryMulticastInstrumentMethod;

        SubscribeOnFrontConnected(Handle, _onFrontConnectedDelegate);
        SubscribeOnFrontDisconnected(Handle, _onFrontDisconnectedDelegate);
        SubscribeOnHeartBeatWarning(Handle, _onHeartBeatWarningDelegate);
        SubscribeOnRspError(Handle, _onRspErrorDelegate);
        SubscribeOnRspSubForQuoteRsp(Handle, _onRspSubForQuoteRspDelegate);
        SubscribeOnRspSubMarketData(Handle, _onRspSubMarketDataDelegate);
        SubscribeOnRspUnSubForQuoteRsp(Handle, _onRspUnSubForQuoteRspDelegate);
        SubscribeOnRspUnSubMarketData(Handle, _onRspUnSubMarketDataDelegate);
        SubscribeOnRspUserLogin(Handle, _onRspUserLoginDelegate);
        SubscribeOnRspUserLogout(Handle, _onRspUserLogoutDelegate);
        SubscribeOnRtnDepthMarketData(Handle, _onRtnDepthMarketDataDelegate);
        SubscribeOnRtnForQuoteRsp(Handle, _onRtnForQuoteRspDelegate);
        SubscribeOnRspQryMulticastInstrument(Handle, _onRspQryMulticastInstrumentDelegate);
    }

    private void UnBindDelegate()
    {
        _onFrontConnectedDelegate = null;
        _onFrontDisconnectedDelegate = null;
        _onHeartBeatWarningDelegate = null;
        _onRspErrorDelegate = null;
        _onRspSubForQuoteRspDelegate = null;
        _onRspSubMarketDataDelegate = null;
        _onRspUnSubForQuoteRspDelegate = null;
        _onRspUnSubMarketDataDelegate = null;
        _onRspUserLoginDelegate = null;
        _onRspUserLogoutDelegate = null;
        _onRtnDepthMarketDataDelegate = null;
        _onRtnForQuoteRspDelegate = null;
        _onRspQryMulticastInstrumentDelegate = null;
    }

    private void OnRspQryMulticastInstrumentMethod(IntPtr pMulticastInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspQryMulticastInstrument(this, pMulticastInstrument.ToStruct<CThostFtdcMulticastInstrumentField>(), pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnRtnForQuoteRspMethod(IntPtr pForQuoteRsp)
    {
        _mdSpi.OnRtnForQuoteRsp(this, pForQuoteRsp.ToStruct<CThostFtdcForQuoteRspField>());
    }

    private void OnRtnDepthMarketDataMethod(IntPtr pDepthMarketData)
    {
        _mdSpi.OnRtnDepthMarketData(this, pDepthMarketData.ToStruct<CThostFtdcDepthMarketDataField>());
    }

    private void OnRspUserLogoutMethod(IntPtr pUserLogout, IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspUserLogout(this, pUserLogout.ToStruct<CThostFtdcUserLogoutField>(), pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnRspUserLoginMethod(IntPtr pRspUserLogin, IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspUserLogin(this, pRspUserLogin.ToStruct<CThostFtdcRspUserLoginField>(), pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnRspUnSubMarketDataMethod(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspUnSubMarketData(this, pSpecificInstrument.ToStruct<CThostFtdcSpecificInstrumentField>(), pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnRspUnSubForQuoteRspMethod(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspUnSubForQuoteRsp(this, pSpecificInstrument.ToStruct<CThostFtdcSpecificInstrumentField>(), pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnRspSubMarketDataMethod(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspSubMarketData(this, pSpecificInstrument.ToStruct<CThostFtdcSpecificInstrumentField>(), pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnRspSubForQuoteRspMethod(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspSubForQuoteRsp(this, pSpecificInstrument.ToStruct<CThostFtdcSpecificInstrumentField>(), pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnRspErrorMethod(IntPtr pRspInfo, int nRequestID, bool bIsLast)
    {
        _mdSpi.OnRspError(this, pRspInfo.ToStruct<CThostFtdcRspInfoField>(), nRequestID, bIsLast);
    }

    private void OnHeartBeatWarningMethod(int nTimeLapse)
    {
        _mdSpi.OnHeartBeatWarning(this, nTimeLapse);
    }

    private void OnFrontDisconnectedMethod(int nReason)
    {
        _mdSpi.OnFrontDisconnected(this, nReason);
    }

    private void OnFrontConnectedMethod()
    {
        _mdSpi.OnFrontConnected(this);
    }
}
