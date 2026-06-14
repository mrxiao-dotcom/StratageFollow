using Ctp.Sdk.Data.Structs;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Market;

/// <summary>
/// 说明：pRspInfo的回调定义为IntPtr,是因为如果回调是0的话，会报错
/// </summary>
internal static class Interop
{
    const string LibraryName = "CtpMdInterop";

    static Interop()
    {
        NativeLibrary.SetDllImportResolver(typeof(Interop).Assembly, MapAndLoad);

        static IntPtr MapAndLoad(string libraryName, Assembly assembly, DllImportSearchPath? dllImportSearchPath)
        {
            var assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new NullReferenceException();

            var dir = Path.Combine(assemblyDirectory, "runtimes");

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                dir = Path.Combine(dir, Environment.Is64BitProcess ? "win-x64" : "win-x86");
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                libraryName = $"lib{libraryName}.so";

                dir = Path.Combine(dir, Environment.Is64BitProcess ? "linux-x64" : "linux-x86");

                //docker或者liunx上配置环境变量
                //LD_LIBRARY_PATH = LD_LIBRARY_PATH:/app/bin/Debug/net8.0/runtimes/linux-x64/native/
            }

            var libraryPath = Path.Combine(dir, "native", libraryName);

            return NativeLibrary.Load(libraryPath, assembly, dllImportSearchPath);
        }
    }

    /// <summary>
    /// 创建Market实例
    /// </summary>
    /// <param name="pszFlowPath">存贮订阅信息文件的目录，默认为当前目录</param>
    /// <param name="bIsUsingUdp"></param>
    /// <param name="bIsMulticast"></param>
    /// <returns>创建出的Market</returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr CreateMarket(string pszFlowPath, bool bIsUsingUdp, bool bIsMulticast);

    /// <summary>
    /// 删除Market实例
    /// </summary>
    /// <param name="pApi"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr Destroy(IntPtr pApi);

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns>获取到的版本号</returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr GetApiVersion();

    /// <summary>
    ///		获取当前交易日
    /// </summary>
    /// <param name="pApi">arket实例</param>
    /// <returns>
    /// 获取到的交易日
    /// 只有登录成功后,才能得到正确的交易日
    /// </returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr GetTradingDay(IntPtr pApi);

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <returns>初始化运行环境,只有调用后,接口才开始工作</returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void Init(IntPtr pApi);

    /// <summary>
    /// 等待接口线程结束运行
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <returns>线程退出代码</returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void Join(IntPtr pApi);

    /// <summary>
    /// 注册名字服务器用户信息
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="pFensUserInfo">用户信息。</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void RegisterFensUserInfo(IntPtr pApi, ref CThostFtdcFensUserInfoField pFensUserInfo);

    /// <summary>
    /// 注册前置机网络地址
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="pszFrontAddress">
    /// 前置机网络地址。
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
    /// </param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void RegisterFront(IntPtr pApi, char[] pszFrontAddress);

    /// <summary>
    /// 注册名字服务器网络地址
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="pszNsAddress">
    /// 名字服务器网络地址。
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
    /// RegisterNameServer优先于RegisterFront
    /// </param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void RegisterNameServer(IntPtr pApi, char[] pszNsAddress);

    /// <summary>
    /// 用户登录请求
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="pReqUserLoginField"></param>
    /// <param name="nRequestID"></param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserLogin(IntPtr pApi, ref CThostFtdcReqUserLoginField pReqUserLoginField, int nRequestID);

    /// <summary>
    /// 登出请求
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="pUserLogout"></param>
    /// <param name="nRequestID"></param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserLogout(IntPtr pApi, ref CThostFtdcUserLogoutField pUserLogout, int nRequestID);

    /// <summary>
    /// 订阅询价。
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="ppInstrumentID">合约ID</param>
    /// <param name="nCount">要订阅/退订行情的合约个数</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int SubscribeForQuoteRsp(IntPtr pApi, string[] ppInstrumentID, int nCount);

    /// <summary>
    /// 订阅行情。
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="ppInstrumentID">合约ID</param>
    /// <param name="nCount">要订阅/退订行情的合约个数</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int SubscribeMarketData(IntPtr pApi, string[] ppInstrumentID, int nCount);

    /// <summary>
    /// 退订询价。
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="ppInstrumentID">合约ID</param>
    /// <param name="nCount">要订阅/退订行情的合约个数</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int UnSubscribeForQuoteRsp(IntPtr pApi, string[] ppInstrumentID, int nCount);

    /// <summary>
    /// 退订行情。
    /// </summary>
    /// <param name="pApi">Market实例</param>
    /// <param name="ppInstrumentID">合约ID</param>
    /// <param name="nCount">要订阅/退订行情的合约个数</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int UnSubscribeMarketData(IntPtr pApi, string[] ppInstrumentID, int nCount);

    /// <summary>
    /// 请求查询组播合约
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryMulticastInstrument"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryMulticastInstrument(IntPtr pApi, ref CThostFtdcQryMulticastInstrumentField pQryMulticastInstrument, int nRequestID);

    /// <summary>
    ///	 当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void FrontConnectedHandler();

    /// <summary>
    ///当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    ///自动重连地址，可能是原来注册的地址，也可能是注册的其它可用的通信地址，它由程序自动选择。
    /// </summary>
    /// <param name="nReason">
    /// 错误原因
    ///        0x1001 网络读失败
    ///        0x1002 网络写失败
    ///        0x2001 接收心跳超时
    ///        0x2002 发送心跳失败
    ///        0x2003 收到错误报文
    /// </param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void FrontDisconnectedHandler(int nReason);

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。目前该方法暂不启用。
    /// </summary>
    /// <param name="nTimeLapse">距离上次接收报文的时间</param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void HeartBeatWarningHandler(int nTimeLapse);

    /// <summary>
    /// 针对用户请求的出错通知。
    /// </summary>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspErrorHandler(IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 订阅询价应答，当调用SubscribeForQuoteRsp后，通过此接口返回。
    /// </summary>
    /// <param name="pSpecificInstrument"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspSubForQuoteRspHandler(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 订阅行情应答，调用SubscribeMarketData后，通过此接口返回。
    /// </summary>
    /// <param name="pSpecificInstrument"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspSubMarketDataHandler(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 取消订阅询价应答，当UnSubscribeForQuoteRsp后，调用此接口。
    /// </summary>
    /// <param name="pSpecificInstrument"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspUnSubForQuoteRspHandler(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 取消订阅行情应答，当UnSubscribeMarketData后，调用此接口。
    /// </summary>
    /// <param name="pSpecificInstrument"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspUnSubMarketDataHandler(IntPtr pSpecificInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 登录请求响应，当ReqUserLogin后，该方法被调用。
    /// </summary>
    /// <param name="pRspUserLogin"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspUserLoginHandler(IntPtr pRspUserLogin, IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 登出请求响应，当ReqUserLogout后，该方法被调用。
    /// </summary>
    /// <param name="pUserLogout"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspUserLogoutHandler(IntPtr pUserLogout, IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 深度行情通知，当SubscribeMarketData订阅行情后，行情通知由此推送。
    /// </summary>
    /// <param name="pDepthMarketData"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RtnDepthMarketDataHandler(IntPtr pDepthMarketData);

    /// <summary>
    /// 询价通知，使用SubscribeForQuoteRsp订阅该询价通知。私有流回报。
    /// </summary>
    /// <param name="pForQuoteRsp"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RtnForQuoteRspHandler(IntPtr pForQuoteRsp);

    /// <summary>
    /// 请求查询组播合约响应
    /// </summary>
    /// <param name="pMulticastInstrument"></param>
    /// <param name="pRspInfo"></param>
    /// <param name="nRequestID"></param>
    /// <param name="bIsLast"></param>
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void RspQryMulticastInstrumentHandler(IntPtr pMulticastInstrument, IntPtr pRspInfo, int nRequestID, bool bIsLast);

    /// <summary>
    /// 当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onFrontConnectedEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnFrontConnected(IntPtr pApi, FrontConnectedHandler onFrontConnectedEvent);

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onFrontDisconnectedEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnFrontDisconnected(IntPtr pApi, FrontDisconnectedHandler onFrontDisconnectedEvent);

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onHeartBeatWarningEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnHeartBeatWarning(IntPtr pApi, HeartBeatWarningHandler onHeartBeatWarningEvent);

    /// <summary>
    /// 错误应答
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspErrorEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspError(IntPtr pApi, RspErrorHandler onRspErrorEvent);

    /// <summary>
    /// 订阅询价应答
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspSubForQuoteRspEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspSubForQuoteRsp(IntPtr pApi, RspSubForQuoteRspHandler onRspSubForQuoteRspEvent);

    /// <summary>
    /// 订阅行情应答
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspSubMarketDataEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspSubMarketData(IntPtr pApi, RspSubMarketDataHandler onRspSubMarketDataEvent);

    /// <summary>
    /// 取消订阅询价应答
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspUnSubForQuoteRspEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspUnSubForQuoteRsp(IntPtr pApi, RspUnSubForQuoteRspHandler onRspUnSubForQuoteRspEvent);

    /// <summary>
    /// 取消订阅行情应答
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspUnSubMarketDataEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspUnSubMarketData(IntPtr pApi, RspUnSubMarketDataHandler onRspUnSubMarketDataEvent);

    /// <summary>
    /// 登录请求响应
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspUserLoginEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspUserLogin(IntPtr pApi, RspUserLoginHandler onRspUserLoginEvent);

    /// <summary>
    /// 登出请求响应
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspUserLogoutEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspUserLogout(IntPtr pApi, RspUserLogoutHandler onRspUserLogoutEvent);

    /// <summary>
    /// 深度行情通知
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRtnDepthMarketDataEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRtnDepthMarketData(IntPtr pApi, RtnDepthMarketDataHandler onRtnDepthMarketDataEvent);

    /// <summary>
    /// 询价通知
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRtnForQuoteRspEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRtnForQuoteRsp(IntPtr pApi, RtnForQuoteRspHandler onRtnForQuoteRspEvent);

    /// <summary>
    /// 请求查询组播合约响应
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspQryMulticastInstrumentEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeOnRspQryMulticastInstrument(IntPtr pApi, RspQryMulticastInstrumentHandler onRspQryMulticastInstrumentEvent);

}
