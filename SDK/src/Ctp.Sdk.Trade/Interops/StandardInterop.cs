using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;
using System.Runtime.InteropServices;
using static Ctp.Sdk.Trade.Interop;

namespace Ctp.Sdk.Trade;
/// <summary>
/// 标准的接口封装
/// </summary>
public static class StandardInterop
{
    const string LibraryName = "CtpInterop";

    static StandardInterop()
    {
        Interop.SetLibPath();
    }

    /// <summary>
    /// 创建Trade实例
    /// </summary>
    /// <param name="pszFlowPath">存贮订阅信息文件的目录，默认为当前目录</param>
    /// <returns>创建出的Market</returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr CreateTraderApi(string pszFlowPath);

    /// <summary>
    /// 删除Trade实例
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
    /// 初始化
    /// 初始化运行环境,只有调用后,接口才开始工作
    /// </summary>
    /// <param name="pApi"></param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void Init(IntPtr pApi);

    /// <summary>
    /// 等待接口线程结束运行
    /// </summary>
    /// <param name="pApi"></param>
    /// <returns>线程退出代码</returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int Join(IntPtr pApi);

    /// <summary>
    /// 获取当前交易日
    /// 只有登录成功后,才能得到正确的交易日
    /// </summary>
    /// <param name="pApi"></param>
    /// <returns>获取到的交易日</returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr GetTradingDay(IntPtr pApi);

    /// <summary>
    /// 注册前置机网络地址
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pszFrontAddress">前置机网络地址。</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void RegisterFront(IntPtr pApi, char[] pszFrontAddress);

    /// <summary>
    /// 获取已连接的前置的信息
    /// @remark 连接成功后，可获取正确的前置地址信息
    /// @remark 登录成功后，可获取正确的前置流控信息
    /// </summary>
    /// <param name="pApi"></param>
    /// <returns>
    /// 输出参数，用于存储获取到的前置信息，不能为空
    /// </returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern CThostFtdcFrontInfoField GetFrontInfo(IntPtr pApi);

    /// <summary>
    /// 注册名字服务器网络地址
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
    /// RegisterNameServer优先于RegisterFront
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pszNsAddress">名字服务器网络地址。</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void RegisterNameServer(IntPtr pApi, char[] pszNsAddress);

    /// <summary>
    /// 注册名字服务器用户信息
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pFensUserInfo">用户信息。</param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void RegisterFensUserInfo(IntPtr pApi, ref CThostFtdcFensUserInfoField pFensUserInfo);

    /// <summary>
    /// 订阅私有流。
    /// 该方法要在Init方法前调用。若不调用则不会收到私有流的数据。
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="nResumeType">
    /// 私有流重传方式  
    ///        THOST_TERT_RESTART:从本交易日开始重传
    ///        THOST_TERT_RESUME:从上次收到的续传
    ///        THOST_TERT_QUICK:只传送登录后私有流的内容
    /// </param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void SubscribePrivateTopic(IntPtr pApi, ResumeType nResumeType);

    /// <summary>
    /// 订阅公共流。
    /// 该方法要在Init方法前调用。若不调用则不会收到公共流的数据。
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="nResumeType">
    /// 公共流重传方式  
    ///        THOST_TERT_RESTART:从本交易日开始重传
    ///        THOST_TERT_RESUME:从上次收到的续传
    ///        THOST_TERT_QUICK:只传送登录后公共流的内容
    /// </param>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern void SubscribePublicTopic(IntPtr pApi, ResumeType nResumeType);

    /// <summary>
    /// 客户端认证请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqAuthenticateField">客户端认证请求</param>
    /// <param name="nRequestId">请求Id，对应响应里的nRequestId，无递增规则，由用户自行维护。</param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqAuthenticate(IntPtr pApi, ref CThostFtdcReqAuthenticateField pReqAuthenticateField, int nRequestId);

    /// <summary>
    /// 注册用户终端信息，用于中继服务器多连接模式
    /// 需要在终端认证成功后，用户登录前调用该接口
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pUserSystemInfo">用户系统信息</param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int RegisterUserSystemInfo(IntPtr pApi, ref CThostFtdcUserSystemInfoField pUserSystemInfo);

    /// <summary>
    /// 上报用户终端信息，用于中继服务器操作员登录模式
    /// 操作员登录后，可以多次调用该接口上报客户信息
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pUserSystemInfo">用户系统信息</param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int SubmitUserSystemInfo(IntPtr pApi, ref CThostFtdcUserSystemInfoField pUserSystemInfo);

    /// <summary>
    /// 用户登录请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqUserLoginField"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserLogin(IntPtr pApi, ref CThostFtdcReqUserLoginField pReqUserLoginField, int nRequestId);

    /// <summary>
    /// 登出请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pUserLogout"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserLogout(IntPtr pApi, ref CThostFtdcUserLogoutField pUserLogout, int nRequestId);

    /// <summary>
    /// 用户口令更新请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pUserPasswordUpdate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserPasswordUpdate(IntPtr pApi, ref CThostFtdcUserPasswordUpdateField pUserPasswordUpdate, int nRequestId);

    /// <summary>
    /// 资金账户口令更新请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pTradingAccountPasswordUpdate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqTradingAccountPasswordUpdate(IntPtr pApi, ref CThostFtdcTradingAccountPasswordUpdateField pTradingAccountPasswordUpdate, int nRequestId);

    /// <summary>
    /// 查询用户当前支持的认证模式
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqUserAuthMethod"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserAuthMethod(IntPtr pApi, ref CThostFtdcReqUserAuthMethodField pReqUserAuthMethod, int nRequestId);

    /// <summary>
    /// 用户发出获取图形验证码请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqGenUserCaptcha"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqGenUserCaptcha(IntPtr pApi, ref CThostFtdcReqGenUserCaptchaField pReqGenUserCaptcha, int nRequestId);

    /// <summary>
    /// 用户发出获取短信验证码请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqGenUserText"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqGenUserText(IntPtr pApi, ref CThostFtdcReqGenUserTextField pReqGenUserText, int nRequestId);

    /// <summary>
    /// 用户发出带有图片验证码的登陆请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqUserLoginWithCaptcha"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserLoginWithCaptcha(IntPtr pApi, ref CThostFtdcReqUserLoginWithCaptchaField pReqUserLoginWithCaptcha, int nRequestId);

    /// <summary>
    /// 用户发出带有短信验证码的登陆请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqUserLoginWithText"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserLoginWithText(IntPtr pApi, ref CThostFtdcReqUserLoginWithTextField pReqUserLoginWithText, int nRequestId);

    /// <summary>
    /// 用户发出带有动态口令的登陆请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqUserLoginWithOTP"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqUserLoginWithOTP(IntPtr pApi, ref CThostFtdcReqUserLoginWithOTPField pReqUserLoginWithOTP, int nRequestId);

    /// <summary>
    /// 报单录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputOrder"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqOrderInsert(IntPtr pApi, ref CThostFtdcInputOrderField pInputOrder, int nRequestId);

    /// <summary>
    /// 预埋单录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pParkedOrder"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqParkedOrderInsert(IntPtr pApi, ref CThostFtdcParkedOrderField pParkedOrder, int nRequestId);

    /// <summary>
    /// 预埋撤单录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pParkedOrderAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqParkedOrderAction(IntPtr pApi, ref CThostFtdcParkedOrderActionField pParkedOrderAction, int nRequestId);

    /// <summary>
    /// 报单操作请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputOrderAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqOrderAction(IntPtr pApi, ref CThostFtdcInputOrderActionField pInputOrderAction, int nRequestId);

    /// <summary>
    /// 查询最大报单数量请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryMaxOrderVolume"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryMaxOrderVolume(IntPtr pApi, ref CThostFtdcQryMaxOrderVolumeField pQryMaxOrderVolume, int nRequestId);

    /// <summary>
    /// 投资者结算结果确认
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pSettlementInfoConfirm"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqSettlementInfoConfirm(IntPtr pApi, ref CThostFtdcSettlementInfoConfirmField pSettlementInfoConfirm, int nRequestId);

    /// <summary>
    /// 请求删除预埋单
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pRemoveParkedOrder"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqRemoveParkedOrder(IntPtr pApi, ref CThostFtdcRemoveParkedOrderField pRemoveParkedOrder, int nRequestId);

    /// <summary>
    /// 请求删除预埋撤单
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pRemoveParkedOrderAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqRemoveParkedOrderAction(IntPtr pApi, ref CThostFtdcRemoveParkedOrderActionField pRemoveParkedOrderAction, int nRequestId);

    /// <summary>
    /// 执行宣告录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputExecOrder"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqExecOrderInsert(IntPtr pApi, ref CThostFtdcInputExecOrderField pInputExecOrder, int nRequestId);

    /// <summary>
    /// 执行宣告操作请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputExecOrderAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqExecOrderAction(IntPtr pApi, ref CThostFtdcInputExecOrderActionField pInputExecOrderAction, int nRequestId);

    /// <summary>
    /// 询价录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputForQuote"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqForQuoteInsert(IntPtr pApi, ref CThostFtdcInputForQuoteField pInputForQuote, int nRequestId);

    /// <summary>
    /// 报价录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputQuote"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQuoteInsert(IntPtr pApi, ref CThostFtdcInputQuoteField pInputQuote, int nRequestId);

    /// <summary>
    /// 报价操作请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputQuoteAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQuoteAction(IntPtr pApi, ref CThostFtdcInputQuoteActionField pInputQuoteAction, int nRequestId);

    /// <summary>
    /// 批量报单操作请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputBatchOrderAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqBatchOrderAction(IntPtr pApi, ref CThostFtdcInputBatchOrderActionField pInputBatchOrderAction, int nRequestId);

    /// <summary>
    /// 期权自对冲录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputOptionSelfClose"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqOptionSelfCloseInsert(IntPtr pApi, ref CThostFtdcInputOptionSelfCloseField pInputOptionSelfClose, int nRequestId);

    /// <summary>
    /// 期权自对冲操作请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputOptionSelfCloseAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqOptionSelfCloseAction(IntPtr pApi, ref CThostFtdcInputOptionSelfCloseActionField pInputOptionSelfCloseAction, int nRequestId);

    /// <summary>
    /// 申请组合录入请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputCombAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqCombActionInsert(IntPtr pApi, ref CThostFtdcInputCombActionField pInputCombAction, int nRequestId);

    /// <summary>
    /// 请求查询报单
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryOrder"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryOrder(IntPtr pApi, ref CThostFtdcQryOrderField pQryOrder, int nRequestId);

    /// <summary>
    /// 请求查询成交
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryTrade"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryTrade(IntPtr pApi, ref CThostFtdcQryTradeField pQryTrade, int nRequestId);

    /// <summary>
    /// 请求查询投资者持仓
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorPosition"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorPosition(IntPtr pApi, ref CThostFtdcQryInvestorPositionField pQryInvestorPosition, int nRequestId);

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryTradingAccount"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryTradingAccount(IntPtr pApi, ref CThostFtdcQryTradingAccountField pQryTradingAccount, int nRequestId);

    /// <summary>
    /// 请求查询投资者
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestor"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestor(IntPtr pApi, ref CThostFtdcQryInvestorField pQryInvestor, int nRequestId);

    /// <summary>
    /// 请求查询交易编码
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryTradingCode"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryTradingCode(IntPtr pApi, ref CThostFtdcQryTradingCodeField pQryTradingCode, int nRequestId);

    /// <summary>
    /// 请求查询合约保证金率
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInstrumentMarginRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInstrumentMarginRate(IntPtr pApi, ref CThostFtdcQryInstrumentMarginRateField pQryInstrumentMarginRate, int nRequestId);

    /// <summary>
    /// 请求查询合约手续费率
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInstrumentCommissionRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInstrumentCommissionRate(IntPtr pApi, ref CThostFtdcQryInstrumentCommissionRateField pQryInstrumentCommissionRate, int nRequestId);

    /// <summary>
    /// 请求查询交易所
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryExchange"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryExchange(IntPtr pApi, ref CThostFtdcQryExchangeField pQryExchange, int nRequestId);

    /// <summary>
    /// 请求查询产品
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryProduct"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryProduct(IntPtr pApi, ref CThostFtdcQryProductField pQryProduct, int nRequestId);

    /// <summary>
    /// 请求查询合约
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInstrument"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInstrument(IntPtr pApi, ref CThostFtdcQryInstrumentField pQryInstrument, int nRequestId);

    /// <summary>
    /// 请求查询行情
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryDepthMarketData"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryDepthMarketData(IntPtr pApi, ref CThostFtdcQryDepthMarketDataField pQryDepthMarketData, int nRequestId);

    /// <summary>
    /// 请求查询投资者结算结果
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySettlementInfo"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySettlementInfo(IntPtr pApi, ref CThostFtdcQrySettlementInfoField pQrySettlementInfo, int nRequestId);

    /// <summary>
    /// 请求查询转帐银行
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryTransferBank"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryTransferBank(IntPtr pApi, ref CThostFtdcQryTransferBankField pQryTransferBank, int nRequestId);

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorPositionDetail"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorPositionDetail(IntPtr pApi, ref CThostFtdcQryInvestorPositionDetailField pQryInvestorPositionDetail, int nRequestId);

    /// <summary>
    /// 请求查询客户通知
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryNotice"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryNotice(IntPtr pApi, ref CThostFtdcQryNoticeField pQryNotice, int nRequestId);

    /// <summary>
    /// 请求查询结算信息确认
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySettlementInfoConfirm"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySettlementInfoConfirm(IntPtr pApi, ref CThostFtdcQrySettlementInfoConfirmField pQrySettlementInfoConfirm, int nRequestId);

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorPositionCombineDetail"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorPositionCombineDetail(IntPtr pApi, ref CThostFtdcQryInvestorPositionCombineDetailField pQryInvestorPositionCombineDetail, int nRequestId);

    /// <summary>
    /// 请求查询保证金监管系统经纪公司资金账户密钥
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryCFMMCTradingAccountKey"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryCFMMCTradingAccountKey(IntPtr pApi, ref CThostFtdcQryCFMMCTradingAccountKeyField pQryCFMMCTradingAccountKey, int nRequestId);

    /// <summary>
    /// 请求查询仓单折抵信息
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryEWarrantOffset"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryEWarrantOffset(IntPtr pApi, ref CThostFtdcQryEWarrantOffsetField pQryEWarrantOffset, int nRequestId);

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorProductGroupMargin"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorProductGroupMargin(IntPtr pApi, ref CThostFtdcQryInvestorProductGroupMarginField pQryInvestorProductGroupMargin, int nRequestId);

    /// <summary>
    /// 请求查询交易所保证金率
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryExchangeMarginRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryExchangeMarginRate(IntPtr pApi, ref CThostFtdcQryExchangeMarginRateField pQryExchangeMarginRate, int nRequestId);

    /// <summary>
    /// 请求查询交易所调整保证金率
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryExchangeMarginRateAdjust"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryExchangeMarginRateAdjust(IntPtr pApi, ref CThostFtdcQryExchangeMarginRateAdjustField pQryExchangeMarginRateAdjust, int nRequestId);

    /// <summary>
    /// 请求查询汇率
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryExchangeRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryExchangeRate(IntPtr pApi, ref CThostFtdcQryExchangeRateField pQryExchangeRate, int nRequestId);

    /// <summary>
    /// 请求查询二级代理操作员银期权限
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySecAgentACIdMap"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, EntryPoint = "ReqQrySecAgentACIDMap", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySecAgentACIdMap(IntPtr pApi, ref CThostFtdcQrySecAgentACIdMapField pQrySecAgentACIdMap, int nRequestId);

    /// <summary>
    /// 请求查询产品报价汇率
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryProductExchRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryProductExchRate(IntPtr pApi, ref CThostFtdcQryProductExchRateField pQryProductExchRate, int nRequestId);

    /// <summary>
    /// 请求查询产品组
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryProductGroup"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryProductGroup(IntPtr pApi, ref CThostFtdcQryProductGroupField pQryProductGroup, int nRequestId);

    /// <summary>
    /// 请求查询做市商合约手续费率
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryMMInstrumentCommissionRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryMMInstrumentCommissionRate(IntPtr pApi, ref CThostFtdcQryMMInstrumentCommissionRateField pQryMMInstrumentCommissionRate, int nRequestId);

    /// <summary>
    /// 请求查询做市商期权合约手续费
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryMMOptionInstrCommRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryMMOptionInstrCommRate(IntPtr pApi, ref CThostFtdcQryMMOptionInstrCommRateField pQryMMOptionInstrCommRate, int nRequestId);

    /// <summary>
    /// 请求查询报单手续费
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInstrumentOrderCommRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInstrumentOrderCommRate(IntPtr pApi, ref CThostFtdcQryInstrumentOrderCommRateField pQryInstrumentOrderCommRate, int nRequestId);

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryTradingAccount"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySecAgentTradingAccount(IntPtr pApi, ref CThostFtdcQryTradingAccountField pQryTradingAccount, int nRequestId);

    /// <summary>
    /// 请求查询二级代理商资金校验模式
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySecAgentCheckMode"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySecAgentCheckMode(IntPtr pApi, ref CThostFtdcQrySecAgentCheckModeField pQrySecAgentCheckMode, int nRequestId);

    /// <summary>
    /// 请求查询二级代理商信息
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySecAgentTradeInfo"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySecAgentTradeInfo(IntPtr pApi, ref CThostFtdcQrySecAgentTradeInfoField pQrySecAgentTradeInfo, int nRequestId);

    /// <summary>
    /// 请求查询期权交易成本
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryOptionInstrTradeCost"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryOptionInstrTradeCost(IntPtr pApi, ref CThostFtdcQryOptionInstrTradeCostField pQryOptionInstrTradeCost, int nRequestId);

    /// <summary>
    /// 请求查询期权合约手续费
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryOptionInstrCommRate"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryOptionInstrCommRate(IntPtr pApi, ref CThostFtdcQryOptionInstrCommRateField pQryOptionInstrCommRate, int nRequestId);

    /// <summary>
    /// 请求查询执行宣告
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryExecOrder"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryExecOrder(IntPtr pApi, ref CThostFtdcQryExecOrderField pQryExecOrder, int nRequestId);

    /// <summary>
    /// 请求查询询价
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryForQuote"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryForQuote(IntPtr pApi, ref CThostFtdcQryForQuoteField pQryForQuote, int nRequestId);

    /// <summary>
    /// 请求查询报价
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryQuote"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryQuote(IntPtr pApi, ref CThostFtdcQryQuoteField pQryQuote, int nRequestId);

    /// <summary>
    /// 请求查询期权自对冲
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryOptionSelfClose"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryOptionSelfClose(IntPtr pApi, ref CThostFtdcQryOptionSelfCloseField pQryOptionSelfClose, int nRequestId);

    /// <summary>
    /// 请求查询投资单元
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestUnit"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestUnit(IntPtr pApi, ref CThostFtdcQryInvestUnitField pQryInvestUnit, int nRequestId);

    /// <summary>
    /// 请求查询组合合约安全系数
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryCombInstrumentGuard"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryCombInstrumentGuard(IntPtr pApi, ref CThostFtdcQryCombInstrumentGuardField pQryCombInstrumentGuard, int nRequestId);

    /// <summary>
    /// 请求查询申请组合
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryCombAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryCombAction(IntPtr pApi, ref CThostFtdcQryCombActionField pQryCombAction, int nRequestId);

    /// <summary>
    /// 请求查询转帐流水
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryTransferSerial"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryTransferSerial(IntPtr pApi, ref CThostFtdcQryTransferSerialField pQryTransferSerial, int nRequestId);

    /// <summary>
    /// 请求查询银期签约关系
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryAccountregister"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryAccountregister(IntPtr pApi, ref CThostFtdcQryAccountregisterField pQryAccountregister, int nRequestId);

    /// <summary>
    /// 请求查询签约银行
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryContractBank"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryContractBank(IntPtr pApi, ref CThostFtdcQryContractBankField pQryContractBank, int nRequestId);

    /// <summary>
    /// 请求查询预埋单
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryParkedOrder"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryParkedOrder(IntPtr pApi, ref CThostFtdcQryParkedOrderField pQryParkedOrder, int nRequestId);

    /// <summary>
    /// 请求查询预埋撤单
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryParkedOrderAction"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryParkedOrderAction(IntPtr pApi, ref CThostFtdcQryParkedOrderActionField pQryParkedOrderAction, int nRequestId);

    /// <summary>
    /// 请求查询交易通知
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryTradingNotice"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryTradingNotice(IntPtr pApi, ref CThostFtdcQryTradingNoticeField pQryTradingNotice, int nRequestId);

    /// <summary>
    /// 请求查询经纪公司交易参数
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryBrokerTradingParams"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryBrokerTradingParams(IntPtr pApi, ref CThostFtdcQryBrokerTradingParamsField pQryBrokerTradingParams, int nRequestId);

    /// <summary>
    /// 请求查询经纪公司交易算法
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryBrokerTradingAlgos"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryBrokerTradingAlgos(IntPtr pApi, ref CThostFtdcQryBrokerTradingAlgosField pQryBrokerTradingAlgos, int nRequestId);

    /// <summary>
    /// 请求查询监控中心用户令牌
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQueryCFMMCTradingAccountToken"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQueryCFMMCTradingAccountToken(IntPtr pApi, ref CThostFtdcQueryCFMMCTradingAccountTokenField pQueryCFMMCTradingAccountToken, int nRequestId);

    /// <summary>
    /// 期货发起银行资金转期货请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqTransfer"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqFromBankToFutureByFuture(IntPtr pApi, ref CThostFtdcReqTransferField pReqTransfer, int nRequestId);

    /// <summary>
    /// 期货发起期货资金转银行请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqTransfer"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqFromFutureToBankByFuture(IntPtr pApi, ref CThostFtdcReqTransferField pReqTransfer, int nRequestId);

    /// <summary>
    /// 期货发起查询银行余额请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pReqQueryAccount"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQueryBankAccountMoneyByFuture(IntPtr pApi, ref CThostFtdcReqQueryAccountField pReqQueryAccount, int nRequestId);

    /// <summary>
    /// 请求组合优惠比例
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pRryCombPromotionParam"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryCombPromotionParam(IntPtr pApi, ref CThostFtdcQryCombPromotionParamField pRryCombPromotionParam, int nRequestId);

    /// <summary>
    /// 请求查询分类合约
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryClassifiedInstrument"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryClassifiedInstrument(IntPtr pApi, ref CThostFtdcQryClassifiedInstrumentField pQryClassifiedInstrument, int nRequestId);

    /// <summary>
    /// 投资者风险结算持仓查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRiskSettleInvstPosition"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>

    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRiskSettleInvstPosition(IntPtr pApi, ref CThostFtdcQryRiskSettleInvstPositionField pQryRiskSettleInvstPosition, int nRequestId);

    /// <summary>
    /// 风险结算产品查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRiskSettleProductStatus"></param>
    /// <param name="nRequestId"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRiskSettleProductStatus(IntPtr pApi, ref CThostFtdcQryRiskSettleProductStatusField pQryRiskSettleProductStatus, int nRequestId);

    /// <summary>
    /// SPBM期货合约参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPBMFutureParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPBMFutureParameter(IntPtr pApi, ref CThostFtdcQrySPBMFutureParameterField pQrySPBMFutureParameter, int nRequestID);

    /// <summary>
    /// SPBM期权合约参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPBMOptionParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPBMOptionParameter(IntPtr pApi, ref CThostFtdcQrySPBMOptionParameterField pQrySPBMOptionParameter, int nRequestID);

    /// <summary>
    /// SPBM品种内对锁仓折扣参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPBMIntraParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPBMIntraParameter(IntPtr pApi, ref CThostFtdcQrySPBMIntraParameterField pQrySPBMIntraParameter, int nRequestID);

    /// <summary>
    /// SPBM跨品种抵扣参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPBMInterParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPBMInterParameter(IntPtr pApi, ref CThostFtdcQrySPBMInterParameterField pQrySPBMInterParameter, int nRequestID);

    /// <summary>
    /// SPBM组合保证金套餐查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPBMPortfDefinition"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPBMPortfDefinition(IntPtr pApi, ref CThostFtdcQrySPBMPortfDefinitionField pQrySPBMPortfDefinition, int nRequestID);

    /// <summary>
    /// 投资者SPBM套餐选择查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPBMInvestorPortfDef"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPBMInvestorPortfDef(IntPtr pApi, ref CThostFtdcQrySPBMInvestorPortfDefField pQrySPBMInvestorPortfDef, int nRequestID);

    /// <summary>
    /// 投资者新型组合保证金系数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorPortfMarginRatio"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorPortfMarginRatio(IntPtr pApi, ref CThostFtdcQryInvestorPortfMarginRatioField pQryInvestorPortfMarginRatio, int nRequestID);

    /// <summary>
    /// 投资者产品SPBM明细查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorProdSPBMDetail"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorProdSPBMDetail(IntPtr pApi, ref CThostFtdcQryInvestorProdSPBMDetailField pQryInvestorProdSPBMDetail, int nRequestID);

    /// <summary>
    /// 投资者商品组SPMM记录查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorCommoditySPMMMargin"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorCommoditySPMMMargin(IntPtr pApi, ref CThostFtdcQryInvestorCommoditySPMMMarginField pQryInvestorCommoditySPMMMargin, int nRequestID);

    /// <summary>
    /// 投资者商品群SPMM记录查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorCommodityGroupSPMMMargin"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorCommodityGroupSPMMMargin(IntPtr pApi, ref CThostFtdcQryInvestorCommodityGroupSPMMMarginField pQryInvestorCommodityGroupSPMMMargin, int nRequestID);

    /// <summary>
    /// SPMM合约参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPMMInstParam"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPMMInstParam(IntPtr pApi, ref CThostFtdcQrySPMMInstParamField pQrySPMMInstParam, int nRequestID);

    /// <summary>
    /// SPMM产品参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPMMProductParam"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPMMProductParam(IntPtr pApi, ref CThostFtdcQrySPMMProductParamField pQrySPMMProductParam, int nRequestID);

    /// <summary>
    /// SPBM附加跨品种抵扣参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQrySPBMAddOnInterParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQrySPBMAddOnInterParameter(IntPtr pApi, ref CThostFtdcQrySPBMAddOnInterParameterField pQrySPBMAddOnInterParameter, int nRequestID);

    /// <summary>
    /// RCAMS产品组合信息查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRCAMSCombProductInfo"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRCAMSCombProductInfo(IntPtr pApi, ref CThostFtdcQryRCAMSCombProductInfoField pQryRCAMSCombProductInfo, int nRequestID);

    /// <summary>
    /// RCAMS同合约风险对冲参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRCAMSInstrParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRCAMSInstrParameter(IntPtr pApi, ref CThostFtdcQryRCAMSInstrParameterField pQryRCAMSInstrParameter, int nRequestID);

    /// <summary>
    /// RCAMS品种内风险对冲参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRCAMSIntraParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRCAMSIntraParameter(IntPtr pApi, ref CThostFtdcQryRCAMSIntraParameterField pQryRCAMSIntraParameter, int nRequestID);

    /// <summary>
    /// RCAMS跨品种风险折抵参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRCAMSInterParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRCAMSInterParameter(IntPtr pApi, ref CThostFtdcQryRCAMSInterParameterField pQryRCAMSInterParameter, int nRequestID);

    /// <summary>
    /// RCAMS空头期权风险调整参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRCAMSShortOptAdjustParam"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRCAMSShortOptAdjustParam(IntPtr pApi, ref CThostFtdcQryRCAMSShortOptAdjustParamField pQryRCAMSShortOptAdjustParam, int nRequestID);

    /// <summary>
    /// RCAMS策略组合持仓查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRCAMSInvestorCombPosition"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRCAMSInvestorCombPosition(IntPtr pApi, ref CThostFtdcQryRCAMSInvestorCombPositionField pQryRCAMSInvestorCombPosition, int nRequestID);

    /// <summary>
    /// 投资者品种RCAMS保证金查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorProdRCAMSMargin"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorProdRCAMSMargin(IntPtr pApi, ref CThostFtdcQryInvestorProdRCAMSMarginField pQryInvestorProdRCAMSMargin, int nRequestID);

    /// <summary>
    /// RULE合约保证金参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRULEInstrParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRULEInstrParameter(IntPtr pApi, ref CThostFtdcQryRULEInstrParameterField pQryRULEInstrParameter, int nRequestID);

    /// <summary>
    /// RULE品种内对锁仓折扣参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRULEIntraParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRULEIntraParameter(IntPtr pApi, ref CThostFtdcQryRULEIntraParameterField pQryRULEIntraParameter, int nRequestID);

    /// <summary>
    /// RULE跨品种抵扣参数查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryRULEInterParameter"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryRULEInterParameter(IntPtr pApi, ref CThostFtdcQryRULEInterParameterField pQryRULEInterParameter, int nRequestID);

    /// <summary>
    /// 投资者产品RULE保证金查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorProdRULEMargin"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorProdRULEMargin(IntPtr pApi, ref CThostFtdcQryInvestorProdRULEMarginField pQryInvestorProdRULEMargin, int nRequestID);

    /// <summary>
    /// 投资者新型组合保证金开关查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorPortfSetting"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorPortfSetting(IntPtr pApi, ref CThostFtdcQryInvestorPortfSettingField pQryInvestorPortfSetting, int nRequestID);

    /// <summary>
    /// 投资者申报费阶梯收取记录查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryInvestorInfoCommRec"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryInvestorInfoCommRec(IntPtr pApi, ref CThostFtdcQryInvestorInfoCommRecField pQryInvestorInfoCommRec, int nRequestID);

    /// <summary>
    /// 组合腿信息查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryCombLeg"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryCombLeg(IntPtr pApi, ref CThostFtdcQryCombLegField pQryCombLeg, int nRequestID);

    /// <summary>
    /// 对冲设置请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputOffsetSetting"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqOffsetSetting(IntPtr pApi, ref CThostFtdcInputOffsetSettingField pInputOffsetSetting, int nRequestID);

    /// <summary>
    /// 对冲设置撤销请求
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pInputOffsetSetting"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqCancelOffsetSetting(IntPtr pApi, ref CThostFtdcInputOffsetSettingField pInputOffsetSetting, int nRequestID);

    /// <summary>
    /// 投资者对冲设置查询
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="pQryOffsetSetting"></param>
    /// <param name="nRequestID"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern int ReqQryOffsetSetting(IntPtr pApi, ref CThostFtdcQryOffsetSettingField pQryOffsetSetting, int nRequestID);

    /// <summary>
    ///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeFrontConnected(IntPtr pApi, OnFrontConnectedHandler onFrontConnectedEvent);

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// </summary>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeFrontDisconnected(IntPtr pApi, OnFrontDisconnectedHandler onFrontDisconnectedEvent);

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeHeartBeatWarning(IntPtr pApi, OnHeartBeatWarningHandler onHeartBeatWarningEvent);

    /// <summary>
    /// OnRspErr的响应事件
    /// </summary>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeRspErrorHandler(IntPtr pApi, OnRspErrorHandler onRspErrorEvent);

    /// <summary>
    /// OnRsp的响应事件
    /// </summary>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeRspHandler(IntPtr pApi, OnRspHandler onRspEvent);

    /// <summary>
    /// OnRspQry的响应事件
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRspQryEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeRspQryHandler(IntPtr pApi, OnRspQryHandler onRspQryEvent);

    /// <summary>
    /// OnRtn的响应事件
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onRtnEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeRtnHandler(IntPtr pApi, OnRtnHandler onRtnEvent);

    /// <summary>
    /// OnErrRtn的响应事件
    /// </summary>
    /// <param name="pApi"></param>
    /// <param name="onErrRtnEvent"></param>
    /// <returns></returns>
    [DllImport(LibraryName, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr SubscribeErrRtnHandler(IntPtr pApi, OnErrRtnHandler onErrRtnEvent);
}
