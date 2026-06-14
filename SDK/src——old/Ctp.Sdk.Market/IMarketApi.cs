using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Market;
/// <summary>
/// 行情的API
/// </summary>
public interface IMarketApi : IDisposable
{
    /// <summary>
    /// 获取当前交易日
    /// </summary>
    /// <returns></returns>
    string GetTradingDay();

    /// <summary>
    /// 创建Ctp接口对象
    /// </summary>
    void Create();

    /// <summary>
    /// 初始化
    /// 初始化运行环境,只有调用后,接口才开始工作
    /// </summary>
    void Init();

    /// <summary>
    /// 等待接口线程结束运行
    /// </summary>
    void Join();

    /// <summary>
    /// 删除CTP接口对象
    /// </summary>
    void Delete();

    /// <summary>
    /// 注册名字服务器用户信息
    /// </summary>
    /// <param name="fensUserInfo">用户信息。</param>
    void RegisterFensUserInfo(CThostFtdcFensUserInfoField fensUserInfo);

    /// <summary>
    /// 注册前置机网络地址
    /// </summary>
    /// <param name="frontAddress">
    /// 前置机网络地址。
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
    /// </param>
    void RegisterFront(string frontAddress);

    /// <summary>
    /// 注册前置机网络地址
    /// RegisterNameServer优先于RegisterFront
    /// </summary>
    /// <param name="nsAddress">
    /// 名字服务器网络地址。。
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
    /// </param>
    void RegisterNameServer(string nsAddress);

    /// <summary>
    /// 请求查询组播合约
    /// </summary>
    /// <param name="qryMulticastInstrument"></param>
    /// <param name="requestID"></param>
    /// <returns></returns>
    int ReqQryMulticastInstrument(CThostFtdcQryMulticastInstrumentField qryMulticastInstrument, int requestID);

    /// <summary>
    /// 用户登录请求
    /// </summary>
    /// <param name="reqUserLoginField"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqUserLogin(CThostFtdcReqUserLoginField reqUserLoginField, int requestId);

    /// <summary>
    /// 登出请求
    /// </summary>
    /// <param name="userLogout"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqUserLogout(CThostFtdcUserLogoutField userLogout, int requestId);

    /// <summary>
    /// 订阅询价。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    int SubscribeForQuoteRsp(string[] instrumentIds);

    /// <summary>
    /// 订阅行情。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    int SubscribeMarketData(string[] instrumentIds);

    /// <summary>
    /// 退订询价。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    int UnSubscribeForQuoteRsp(string[] instrumentIds);

    /// <summary>
    /// 退订行情。
    /// </summary>
    /// <param name="instrumentIds">合约ID</param>
    /// <returns></returns>
    int UnSubscribeMarketData(string[] instrumentIds);
}
