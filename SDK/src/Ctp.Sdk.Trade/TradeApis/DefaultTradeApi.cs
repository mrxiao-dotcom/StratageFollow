using Ctp.Sdk.Data;
using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;
using static Ctp.Sdk.Trade.Interop;

namespace Ctp.Sdk.Trade.TradeApis;

/// <summary>
/// 交易api的实现
/// </summary>
public class DefaultTradeApi : ITradeApi
{
    private readonly TradeVersion _tradeVersion;
    private readonly ITradeSpi _tradeSpi;
    private readonly IProxyInterop _proxyInterop;

    /// <summary>
    /// 交易api的构造方法
    /// </summary>
    /// <param name="tradeSpi"></param>
    /// <param name="tradeVersion"></param>
    /// <param name="pszFlowPath"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public DefaultTradeApi(ITradeSpi tradeSpi, TradeVersion tradeVersion, string pszFlowPath)
    {
        _tradeVersion = tradeVersion;

        _proxyInterop = tradeVersion switch
        {
            TradeVersion.RohonReal => new RohonRealProxyInterop(pszFlowPath),
            TradeVersion.Standard => new StandardProxyInterop(pszFlowPath),
            _ => new StandardProxyInterop(pszFlowPath),
        };

        _tradeSpi = tradeSpi ?? throw new ArgumentNullException(nameof(tradeSpi));
    }

    /// <summary>
    /// 获取交易接口的DLL版本信息
    /// </summary>
    /// <returns></returns>
    public TradeVersion GetTradeVersion()
    {
        return _tradeVersion;
    }

    /// <summary>
    /// API接口实例是否已经创建
    /// </summary>
    /// <returns></returns>
    public bool IsCreated() => _proxyInterop.Handle != nint.Zero;

    /// <summary>
    /// 实例销毁调用
    /// </summary>
    public void Dispose()
    {
        _proxyInterop.Dispose();
    }

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    public string GetApiVersion()
    {
        return _proxyInterop.GetApiVersion();
    }

    /// <summary>
    /// 获取当前交易日
    /// </summary>
    /// <returns></returns>
    public string GetTradingDay()
    {
        return _proxyInterop.GetTradingDay();
    }

    /// <summary>
    /// 创建Ctp接口对象
    /// </summary>
    public void Create()
    {
        _proxyInterop.Create();

        BindDelegate();
    }

    /// <summary>
    /// 删除CTP接口对象
    /// </summary>
    public void Delete()
    {
        UnBindDelegate();

        _proxyInterop.Delete();
    }

    /// <summary>
    /// 初始化
    /// 初始化运行环境,只有调用后,接口才开始工作
    /// </summary>
    public void Init()
    {
        _proxyInterop.Init();
    }

    /// <summary>
    /// 等待接口线程结束运行
    /// </summary>
    /// <returns>线程退出代码</returns>
    public int Join()
    {
        return _proxyInterop.Join();
    }

    /// <summary>
    /// 注册前置机网络地址
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
    /// </summary>
    /// <param name="frontAddress">前置机网络地址。</param>
    public void RegisterFront(string frontAddress)
    {
        _proxyInterop.RegisterFront(frontAddress);
    }

    /// <inheritdoc/>
    public CThostFtdcFrontInfoField GetFrontInfo()
    {
        return _proxyInterop.GetFrontInfo();
    }

    /// <summary>
    /// 注册名字服务器网络地址
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
    /// RegisterNameServer优先于RegisterFront
    /// </summary>
    /// <param name="nsAddress">名字服务器网络地址。</param>
    public void RegisterNameServer(string nsAddress)
    {
        _proxyInterop.RegisterNameServer(nsAddress);
    }

    /// <summary>
    /// 注册名字服务器用户信息
    /// </summary>
    /// <param name="fensUserInfo">用户信息。</param>
    public void RegisterFensUserInfo(CThostFtdcFensUserInfoField fensUserInfo)
    {
        _proxyInterop.RegisterFensUserInfo(fensUserInfo);
    }

    /// <summary>
    /// 订阅私有流。
    /// 该方法要在Init方法前调用。若不调用则不会收到私有流的数据。
    /// </summary>
    /// <param name="resumeType">
    /// 私有流重传方式  
    ///        THOST_TERT_RESTART:从本交易日开始重传
    ///        THOST_TERT_RESUME:从上次收到的续传
    ///        THOST_TERT_QUICK:只传送登录后私有流的内容
    /// </param>
    public void SubscribePrivateTopic(ResumeType resumeType)
    {
        _proxyInterop.SubscribePrivateTopic(resumeType);
    }

    /// <summary>
    /// 订阅公共流。
    /// 该方法要在Init方法前调用。若不调用则不会收到公共流的数据。
    /// </summary>
    /// <param name="resumeType">
    /// 公共流重传方式  
    ///        THOST_TERT_RESTART:从本交易日开始重传
    ///        THOST_TERT_RESUME:从上次收到的续传
    ///        THOST_TERT_QUICK:只传送登录后公共流的内容
    /// </param>
    public void SubscribePublicTopic(ResumeType resumeType)
    {
        _proxyInterop.SubscribePublicTopic(resumeType);
    }

    /// <summary>
    /// 客户端认证请求
    /// </summary>
    /// <param name="reqAuthenticateField">客户端认证请求</param>
    /// <param name="requestId">请求Id，对应响应里的requestId，无递增规则，由用户自行维护。</param>
    /// <returns></returns>
    public int ReqAuthenticate(CThostFtdcReqAuthenticateField reqAuthenticateField, int requestId)
    {
        return _proxyInterop.ReqAuthenticate(reqAuthenticateField, requestId);
    }

    /// <summary>
    /// 注册用户终端信息，用于中继服务器多连接模式
    /// 需要在终端认证成功后，用户登录前调用该接口
    /// </summary>
    /// <param name="userSystemInfo">用户系统信息</param>
    /// <returns></returns>
    public int RegisterUserSystemInfo(CThostFtdcUserSystemInfoField userSystemInfo)
    {
        return _proxyInterop.RegisterUserSystemInfo(userSystemInfo);
    }

    /// <summary>
    /// 上报用户终端信息，用于中继服务器操作员登录模式
    /// 操作员登录后，可以多次调用该接口上报客户信息
    /// </summary>
    /// <param name="userSystemInfo">用户系统信息</param>
    /// <returns></returns>
    public int SubmitUserSystemInfo(CThostFtdcUserSystemInfoField userSystemInfo)
    {
        return _proxyInterop.SubmitUserSystemInfo(userSystemInfo);
    }

    /// <summary>
    /// 用户登录请求
    /// </summary>
    /// <param name="reqUserLoginField"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLogin(CThostFtdcReqUserLoginField reqUserLoginField, int requestId)
    {
        return _proxyInterop.ReqUserLogin(reqUserLoginField, requestId);
    }

    /// <summary>
    /// 登出请求
    /// </summary>
    /// <param name="userLogout"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLogout(CThostFtdcUserLogoutField userLogout, int requestId)
    {
        return _proxyInterop.ReqUserLogout(userLogout, requestId);
    }

    /// <summary>
    /// 用户口令更新请求
    /// </summary>
    /// <param name="userPasswordUpdate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserPasswordUpdate(CThostFtdcUserPasswordUpdateField userPasswordUpdate, int requestId)
    {
        return _proxyInterop.ReqUserPasswordUpdate(userPasswordUpdate, requestId);
    }

    /// <summary>
    /// 资金账户口令更新请求
    /// </summary>
    /// <param name="tradingAccountPasswordUpdate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqTradingAccountPasswordUpdate(CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate, int requestId)
    {
        return _proxyInterop.ReqTradingAccountPasswordUpdate(tradingAccountPasswordUpdate, requestId);
    }

    /// <summary>
    /// 查询用户当前支持的认证模式
    /// </summary>
    /// <param name="reqUserAuthMethod"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserAuthMethod(CThostFtdcReqUserAuthMethodField reqUserAuthMethod, int requestId)
    {
        return _proxyInterop.ReqUserAuthMethod(reqUserAuthMethod, requestId);
    }

    /// <summary>
    /// 用户发出获取图形验证码请求
    /// </summary>
    /// <param name="reqGenUserCaptcha"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqGenUserCaptcha(CThostFtdcReqGenUserCaptchaField reqGenUserCaptcha, int requestId)
    {
        return _proxyInterop.ReqGenUserCaptcha(reqGenUserCaptcha, requestId);
    }

    /// <summary>
    /// 用户发出获取短信验证码请求
    /// </summary>
    /// <param name="reqGenUserText"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqGenUserText(CThostFtdcReqGenUserTextField reqGenUserText, int requestId)
    {
        return _proxyInterop.ReqGenUserText(reqGenUserText, requestId);
    }

    /// <summary>
    /// 用户发出带有图片验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithCaptcha"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLoginWithCaptcha(CThostFtdcReqUserLoginWithCaptchaField reqUserLoginWithCaptcha, int requestId)
    {
        return _proxyInterop.ReqUserLoginWithCaptcha(reqUserLoginWithCaptcha, requestId);
    }

    /// <summary>
    /// 用户发出带有短信验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithText"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLoginWithText(CThostFtdcReqUserLoginWithTextField reqUserLoginWithText, int requestId)
    {
        return _proxyInterop.ReqUserLoginWithText(reqUserLoginWithText, requestId);
    }

    /// <summary>
    /// 用户发出带有动态口令的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithOTP"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLoginWithOTP(CThostFtdcReqUserLoginWithOTPField reqUserLoginWithOTP, int requestId)
    {
        return _proxyInterop.ReqUserLoginWithOTP(reqUserLoginWithOTP, requestId);
    }

    /// <summary>
    /// 报单录入请求
    /// </summary>
    /// <param name="inputOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOrderInsert(CThostFtdcInputOrderField inputOrder, int requestId)
    {
        return _proxyInterop.ReqOrderInsert(inputOrder, requestId);
    }

    /// <summary>
    /// 预埋单录入请求
    /// </summary>
    /// <param name="parkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqParkedOrderInsert(CThostFtdcParkedOrderField parkedOrder, int requestId)
    {
        return _proxyInterop.ReqParkedOrderInsert(parkedOrder, requestId);
    }

    /// <summary>
    /// 预埋撤单录入请求
    /// </summary>
    /// <param name="parkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqParkedOrderAction(CThostFtdcParkedOrderActionField parkedOrderAction, int requestId)
    {
        return _proxyInterop.ReqParkedOrderAction(parkedOrderAction, requestId);
    }

    /// <summary>
    /// 报单操作请求
    /// </summary>
    /// <param name="inputOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOrderAction(CThostFtdcInputOrderActionField inputOrderAction, int requestId)
    {
        return _proxyInterop.ReqOrderAction(inputOrderAction, requestId);
    }

    /// <summary>
    /// 查询最大报单数量请求
    /// </summary>
    /// <param name="qryMaxOrderVolume"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryMaxOrderVolume(CThostFtdcQryMaxOrderVolumeField qryMaxOrderVolume, int requestId)
    {
        return _proxyInterop.ReqQryMaxOrderVolume(qryMaxOrderVolume, requestId);
    }

    /// <summary>
    /// 投资者结算结果确认
    /// </summary>
    /// <param name="settlementInfoConfirm"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqSettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, int requestId)
    {
        return _proxyInterop.ReqSettlementInfoConfirm(settlementInfoConfirm, requestId);
    }

    /// <summary>
    /// 请求删除预埋单
    /// </summary>
    /// <param name="removeParkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqRemoveParkedOrder(CThostFtdcRemoveParkedOrderField removeParkedOrder, int requestId)
    {
        return _proxyInterop.ReqRemoveParkedOrder(removeParkedOrder, requestId);
    }

    /// <summary>
    /// 请求删除预埋撤单
    /// </summary>
    /// <param name="removeParkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqRemoveParkedOrderAction(CThostFtdcRemoveParkedOrderActionField removeParkedOrderAction, int requestId)
    {
        return _proxyInterop.ReqRemoveParkedOrderAction(removeParkedOrderAction, requestId);
    }

    /// <summary>
    /// 执行宣告录入请求
    /// </summary>
    /// <param name="inputExecOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqExecOrderInsert(CThostFtdcInputExecOrderField inputExecOrder, int requestId)
    {
        return _proxyInterop.ReqExecOrderInsert(inputExecOrder, requestId);
    }

    /// <summary>
    /// 执行宣告操作请求
    /// </summary>
    /// <param name="inputExecOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqExecOrderAction(CThostFtdcInputExecOrderActionField inputExecOrderAction, int requestId)
    {
        return _proxyInterop.ReqExecOrderAction(inputExecOrderAction, requestId);
    }

    /// <summary>
    /// 询价录入请求
    /// </summary>
    /// <param name="inputForQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqForQuoteInsert(CThostFtdcInputForQuoteField inputForQuote, int requestId)
    {
        return _proxyInterop.ReqForQuoteInsert(inputForQuote, requestId);
    }

    /// <summary>
    /// 报价录入请求
    /// </summary>
    /// <param name="inputQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQuoteInsert(CThostFtdcInputQuoteField inputQuote, int requestId)
    {
        return _proxyInterop.ReqQuoteInsert(inputQuote, requestId);
    }

    /// <summary>
    /// 报价操作请求
    /// </summary>
    /// <param name="inputQuoteAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQuoteAction(CThostFtdcInputQuoteActionField inputQuoteAction, int requestId)
    {
        return _proxyInterop.ReqQuoteAction(inputQuoteAction, requestId);
    }

    /// <summary>
    /// 批量报单操作请求
    /// </summary>
    /// <param name="inputBatchOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqBatchOrderAction(CThostFtdcInputBatchOrderActionField inputBatchOrderAction, int requestId)
    {
        return _proxyInterop.ReqBatchOrderAction(inputBatchOrderAction, requestId);
    }

    /// <summary>
    /// 期权自对冲录入请求
    /// </summary>
    /// <param name="inputOptionSelfClose"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, int requestId)
    {
        return _proxyInterop.ReqOptionSelfCloseInsert(inputOptionSelfClose, requestId);
    }

    /// <summary>
    /// 期权自对冲操作请求
    /// </summary>
    /// <param name="inputOptionSelfCloseAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOptionSelfCloseAction(CThostFtdcInputOptionSelfCloseActionField inputOptionSelfCloseAction, int requestId)
    {
        return _proxyInterop.ReqOptionSelfCloseAction(inputOptionSelfCloseAction, requestId);
    }

    /// <summary>
    /// 申请组合录入请求
    /// </summary>
    /// <param name="inputCombAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqCombActionInsert(CThostFtdcInputCombActionField inputCombAction, int requestId)
    {
        return _proxyInterop.ReqCombActionInsert(inputCombAction, requestId);
    }

    /// <summary>
    /// 请求查询报单
    /// </summary>
    /// <param name="qryOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOrder(CThostFtdcQryOrderField qryOrder, int requestId)
    {
        return _proxyInterop.ReqQryOrder(qryOrder, requestId);
    }

    /// <summary>
    /// 请求查询成交
    /// </summary>
    /// <param name="qryTrade"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTrade(CThostFtdcQryTradeField qryTrade, int requestId)
    {
        return _proxyInterop.ReqQryTrade(qryTrade, requestId);
    }

    /// <summary>
    /// 请求查询投资者持仓
    /// </summary>
    /// <param name="qryInvestorPosition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorPosition(CThostFtdcQryInvestorPositionField qryInvestorPosition, int requestId)
    {
        return _proxyInterop.ReqQryInvestorPosition(qryInvestorPosition, requestId);
    }

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTradingAccount(CThostFtdcQryTradingAccountField qryTradingAccount, int requestId)
    {
        return _proxyInterop.ReqQryTradingAccount(qryTradingAccount, requestId);
    }

    /// <summary>
    /// 请求查询投资者
    /// </summary>
    /// <param name="qryInvestor"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestor(CThostFtdcQryInvestorField qryInvestor, int requestId)
    {
        return _proxyInterop.ReqQryInvestor(qryInvestor, requestId);
    }

    /// <summary>
    /// 请求查询交易编码
    /// </summary>
    /// <param name="qryTradingCode"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTradingCode(CThostFtdcQryTradingCodeField qryTradingCode, int requestId)
    {
        return _proxyInterop.ReqQryTradingCode(qryTradingCode, requestId);
    }

    /// <summary>
    /// 请求查询合约保证金率
    /// </summary>
    /// <param name="qryInstrumentMarginRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrumentMarginRate(CThostFtdcQryInstrumentMarginRateField qryInstrumentMarginRate, int requestId)
    {
        return _proxyInterop.ReqQryInstrumentMarginRate(qryInstrumentMarginRate, requestId);
    }

    /// <summary>
    /// 请求查询合约手续费率
    /// </summary>
    /// <param name="qryInstrumentCommissionRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrumentCommissionRate(CThostFtdcQryInstrumentCommissionRateField qryInstrumentCommissionRate, int requestId)
    {
        return _proxyInterop.ReqQryInstrumentCommissionRate(qryInstrumentCommissionRate, requestId);
    }

    /// <summary>
    /// 请求查询交易所
    /// </summary>
    /// <param name="qryExchange"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchange(CThostFtdcQryExchangeField qryExchange, int requestId)
    {
        return _proxyInterop.ReqQryExchange(qryExchange, requestId);
    }

    /// <summary>
    /// 请求查询产品
    /// </summary>
    /// <param name="qryProduct"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryProduct(CThostFtdcQryProductField qryProduct, int requestId)
    {
        return _proxyInterop.ReqQryProduct(qryProduct, requestId);
    }

    /// <summary>
    /// 请求查询合约
    /// </summary>
    /// <param name="qryInstrument"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrument(CThostFtdcQryInstrumentField qryInstrument, int requestId)
    {
        return _proxyInterop.ReqQryInstrument(qryInstrument, requestId);
    }

    /// <summary>
    /// 请求查询行情
    /// </summary>
    /// <param name="qryDepthMarketData"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryDepthMarketData(CThostFtdcQryDepthMarketDataField qryDepthMarketData, int requestId)
    {
        return _proxyInterop.ReqQryDepthMarketData(qryDepthMarketData, requestId);
    }

    /// <summary>
    /// 请求查询投资者结算结果
    /// </summary>
    /// <param name="qrySettlementInfo"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySettlementInfo(CThostFtdcQrySettlementInfoField qrySettlementInfo, int requestId)
    {
        return _proxyInterop.ReqQrySettlementInfo(qrySettlementInfo, requestId);
    }

    /// <summary>
    /// 请求查询转帐银行
    /// </summary>
    /// <param name="qryTransferBank"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTransferBank(CThostFtdcQryTransferBankField qryTransferBank, int requestId)
    {
        return _proxyInterop.ReqQryTransferBank(qryTransferBank, requestId);
    }

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorPositionDetail(CThostFtdcQryInvestorPositionDetailField qryInvestorPositionDetail, int requestId)
    {
        return _proxyInterop.ReqQryInvestorPositionDetail(qryInvestorPositionDetail, requestId);
    }

    /// <summary>
    /// 请求查询客户通知
    /// </summary>
    /// <param name="qryNotice"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryNotice(CThostFtdcQryNoticeField qryNotice, int requestId)
    {
        return _proxyInterop.ReqQryNotice(qryNotice, requestId);
    }

    /// <summary>
    /// 请求查询结算信息确认
    /// </summary>
    /// <param name="qrySettlementInfoConfirm"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySettlementInfoConfirm(CThostFtdcQrySettlementInfoConfirmField qrySettlementInfoConfirm, int requestId)
    {
        return _proxyInterop.ReqQrySettlementInfoConfirm(qrySettlementInfoConfirm, requestId);
    }

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionCombineDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorPositionCombineDetail(CThostFtdcQryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail, int requestId)
    {
        return _proxyInterop.ReqQryInvestorPositionCombineDetail(qryInvestorPositionCombineDetail, requestId);
    }

    /// <summary>
    /// 请求查询保证金监管系统经纪公司资金账户密钥
    /// </summary>
    /// <param name="qryCFMMCTradingAccountKey"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryCFMMCTradingAccountKey(CThostFtdcQryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey, int requestId)
    {
        return _proxyInterop.ReqQryCFMMCTradingAccountKey(qryCFMMCTradingAccountKey, requestId);
    }

    /// <summary>
    /// 请求查询仓单折抵信息
    /// </summary>
    /// <param name="qryEWarrantOffset"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryEWarrantOffset(CThostFtdcQryEWarrantOffsetField qryEWarrantOffset, int requestId)
    {
        return _proxyInterop.ReqQryEWarrantOffset(qryEWarrantOffset, requestId);
    }

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金
    /// </summary>
    /// <param name="qryInvestorProductGroupMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorProductGroupMargin(CThostFtdcQryInvestorProductGroupMarginField qryInvestorProductGroupMargin, int requestId)
    {
        return _proxyInterop.ReqQryInvestorProductGroupMargin(qryInvestorProductGroupMargin, requestId);
    }

    /// <summary>
    /// 请求查询交易所保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchangeMarginRate(CThostFtdcQryExchangeMarginRateField qryExchangeMarginRate, int requestId)
    {
        return _proxyInterop.ReqQryExchangeMarginRate(qryExchangeMarginRate, requestId);
    }

    /// <summary>
    /// 请求查询交易所调整保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRateAdjust"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchangeMarginRateAdjust(CThostFtdcQryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust, int requestId)
    {
        return _proxyInterop.ReqQryExchangeMarginRateAdjust(qryExchangeMarginRateAdjust, requestId);
    }

    /// <summary>
    /// 请求查询汇率
    /// </summary>
    /// <param name="qryExchangeRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchangeRate(CThostFtdcQryExchangeRateField qryExchangeRate, int requestId)
    {
        return _proxyInterop.ReqQryExchangeRate(qryExchangeRate, requestId);
    }

    /// <summary>
    /// 请求查询二级代理操作员银期权限
    /// </summary>
    /// <param name="qrySecAgentACIdMap"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentACIdMap(CThostFtdcQrySecAgentACIdMapField qrySecAgentACIdMap, int requestId)
    {
        return _proxyInterop.ReqQrySecAgentACIdMap(qrySecAgentACIdMap, requestId);
    }

    /// <summary>
    /// 请求查询产品报价汇率
    /// </summary>
    /// <param name="qryProductExchRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryProductExchRate(CThostFtdcQryProductExchRateField qryProductExchRate, int requestId)
    {
        return _proxyInterop.ReqQryProductExchRate(qryProductExchRate, requestId);
    }

    /// <summary>
    /// 请求查询产品组
    /// </summary>
    /// <param name="qryProductGroup"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryProductGroup(CThostFtdcQryProductGroupField qryProductGroup, int requestId)
    {
        return _proxyInterop.ReqQryProductGroup(qryProductGroup, requestId);
    }

    /// <summary>
    /// 请求查询做市商合约手续费率
    /// </summary>
    /// <param name="qryMMInstrumentCommissionRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryMMInstrumentCommissionRate(CThostFtdcQryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate, int requestId)
    {
        return _proxyInterop.ReqQryMMInstrumentCommissionRate(qryMMInstrumentCommissionRate, requestId);
    }

    /// <summary>
    /// 请求查询做市商期权合约手续费
    /// </summary>
    /// <param name="qryMMOptionInstrCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryMMOptionInstrCommRate(CThostFtdcQryMMOptionInstrCommRateField qryMMOptionInstrCommRate, int requestId)
    {
        return _proxyInterop.ReqQryMMOptionInstrCommRate(qryMMOptionInstrCommRate, requestId);
    }

    /// <summary>
    /// 请求查询报单手续费
    /// </summary>
    /// <param name="qryInstrumentOrderCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrumentOrderCommRate(CThostFtdcQryInstrumentOrderCommRateField qryInstrumentOrderCommRate, int requestId)
    {
        return _proxyInterop.ReqQryInstrumentOrderCommRate(qryInstrumentOrderCommRate, requestId);
    }

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentTradingAccount(CThostFtdcQryTradingAccountField qryTradingAccount, int requestId)
    {
        return _proxyInterop.ReqQrySecAgentTradingAccount(qryTradingAccount, requestId);
    }

    /// <summary>
    /// 请求查询二级代理商资金校验模式
    /// </summary>
    /// <param name="qrySecAgentCheckMode"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentCheckMode(CThostFtdcQrySecAgentCheckModeField qrySecAgentCheckMode, int requestId)
    {
        return _proxyInterop.ReqQrySecAgentCheckMode(qrySecAgentCheckMode, requestId);
    }

    /// <summary>
    /// 请求查询二级代理商信息
    /// </summary>
    /// <param name="qrySecAgentTradeInfo"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentTradeInfo(CThostFtdcQrySecAgentTradeInfoField qrySecAgentTradeInfo, int requestId)
    {
        return _proxyInterop.ReqQrySecAgentTradeInfo(qrySecAgentTradeInfo, requestId);
    }

    /// <summary>
    /// 请求查询期权交易成本
    /// </summary>
    /// <param name="qryOptionInstrTradeCost"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOptionInstrTradeCost(CThostFtdcQryOptionInstrTradeCostField qryOptionInstrTradeCost, int requestId)
    {
        return _proxyInterop.ReqQryOptionInstrTradeCost(qryOptionInstrTradeCost, requestId);
    }

    /// <summary>
    /// 请求查询期权合约手续费
    /// </summary>
    /// <param name="qryOptionInstrCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOptionInstrCommRate(CThostFtdcQryOptionInstrCommRateField qryOptionInstrCommRate, int requestId)
    {
        return _proxyInterop.ReqQryOptionInstrCommRate(qryOptionInstrCommRate, requestId);
    }

    /// <summary>
    /// 请求查询执行宣告
    /// </summary>
    /// <param name="qryExecOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExecOrder(CThostFtdcQryExecOrderField qryExecOrder, int requestId)
    {
        return _proxyInterop.ReqQryExecOrder(qryExecOrder, requestId);
    }

    /// <summary>
    /// 请求查询询价
    /// </summary>
    /// <param name="qryForQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryForQuote(CThostFtdcQryForQuoteField qryForQuote, int requestId)
    {
        return _proxyInterop.ReqQryForQuote(qryForQuote, requestId);
    }

    /// <summary>
    /// 请求查询报价
    /// </summary>
    /// <param name="qryQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryQuote(CThostFtdcQryQuoteField qryQuote, int requestId)
    {
        return _proxyInterop.ReqQryQuote(qryQuote, requestId);
    }
    /// <summary>
    /// 请求查询期权自对冲
    /// </summary>
    /// <param name="qryOptionSelfClose"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOptionSelfClose(CThostFtdcQryOptionSelfCloseField qryOptionSelfClose, int requestId)
    {
        return _proxyInterop.ReqQryOptionSelfClose(qryOptionSelfClose, requestId);
    }

    /// <summary>
    /// 请求查询投资单元
    /// </summary>
    /// <param name="qryInvestUnit"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestUnit(CThostFtdcQryInvestUnitField qryInvestUnit, int requestId)
    {
        return _proxyInterop.ReqQryInvestUnit(qryInvestUnit, requestId);
    }

    /// <summary>
    /// 请求查询组合合约安全系数
    /// </summary>
    /// <param name="qryCombInstrumentGuard"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryCombInstrumentGuard(CThostFtdcQryCombInstrumentGuardField qryCombInstrumentGuard, int requestId)
    {
        return _proxyInterop.ReqQryCombInstrumentGuard(qryCombInstrumentGuard, requestId);
    }

    /// <summary>
    /// 请求查询申请组合
    /// </summary>
    /// <param name="qryCombAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryCombAction(CThostFtdcQryCombActionField qryCombAction, int requestId)
    {
        return _proxyInterop.ReqQryCombAction(qryCombAction, requestId);
    }

    /// <summary>
    /// 请求查询转帐流水
    /// </summary>
    /// <param name="qryTransferSerial"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTransferSerial(CThostFtdcQryTransferSerialField qryTransferSerial, int requestId)
    {
        return _proxyInterop.ReqQryTransferSerial(qryTransferSerial, requestId);
    }

    /// <summary>
    /// 请求查询银期签约关系
    /// </summary>
    /// <param name="qryAccountregister"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryAccountregister(CThostFtdcQryAccountregisterField qryAccountregister, int requestId)
    {
        return _proxyInterop.ReqQryAccountregister(qryAccountregister, requestId);
    }

    /// <summary>
    /// 请求查询签约银行
    /// </summary>
    /// <param name="qryContractBank"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryContractBank(CThostFtdcQryContractBankField qryContractBank, int requestId)
    {
        return _proxyInterop.ReqQryContractBank(qryContractBank, requestId);
    }

    /// <summary>
    /// 请求查询预埋单
    /// </summary>
    /// <param name="qryParkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryParkedOrder(CThostFtdcQryParkedOrderField qryParkedOrder, int requestId)
    {
        return _proxyInterop.ReqQryParkedOrder(qryParkedOrder, requestId);
    }

    /// <summary>
    /// 请求查询预埋撤单
    /// </summary>
    /// <param name="qryParkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryParkedOrderAction(CThostFtdcQryParkedOrderActionField qryParkedOrderAction, int requestId)
    {
        return _proxyInterop.ReqQryParkedOrderAction(qryParkedOrderAction, requestId);
    }

    /// <summary>
    /// 请求查询交易通知
    /// </summary>
    /// <param name="qryTradingNotice"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTradingNotice(CThostFtdcQryTradingNoticeField qryTradingNotice, int requestId)
    {
        return _proxyInterop.ReqQryTradingNotice(qryTradingNotice, requestId);
    }

    /// <summary>
    /// 请求查询经纪公司交易参数
    /// </summary>
    /// <param name="qryBrokerTradingParams"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryBrokerTradingParams(CThostFtdcQryBrokerTradingParamsField qryBrokerTradingParams, int requestId)
    {
        return _proxyInterop.ReqQryBrokerTradingParams(qryBrokerTradingParams, requestId);
    }

    /// <summary>
    /// 请求查询经纪公司交易算法
    /// </summary>
    /// <param name="qryBrokerTradingAlgos"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryBrokerTradingAlgos(CThostFtdcQryBrokerTradingAlgosField qryBrokerTradingAlgos, int requestId)
    {
        return _proxyInterop.ReqQryBrokerTradingAlgos(qryBrokerTradingAlgos, requestId);
    }

    /// <summary>
    /// 请求查询监控中心用户令牌
    /// </summary>
    /// <param name="queryCFMMCTradingAccountToken"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQueryCFMMCTradingAccountToken(CThostFtdcQueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken, int requestId)
    {
        return _proxyInterop.ReqQueryCFMMCTradingAccountToken(queryCFMMCTradingAccountToken, requestId);
    }

    /// <summary>
    /// 期货发起银行资金转期货请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqFromBankToFutureByFuture(CThostFtdcReqTransferField reqTransfer, int requestId)
    {
        return _proxyInterop.ReqFromBankToFutureByFuture(reqTransfer, requestId);
    }

    /// <summary>
    /// 期货发起期货资金转银行请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqFromFutureToBankByFuture(CThostFtdcReqTransferField reqTransfer, int requestId)
    {
        return _proxyInterop.ReqFromFutureToBankByFuture(reqTransfer, requestId);
    }

    /// <summary>
    /// 期货发起查询银行余额请求
    /// </summary>
    /// <param name="reqQueryAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQueryBankAccountMoneyByFuture(CThostFtdcReqQueryAccountField reqQueryAccount, int requestId)
    {
        return _proxyInterop.ReqQueryBankAccountMoneyByFuture(reqQueryAccount, requestId);
    }

    /// <summary>
    /// 请求组合优惠比例
    /// </summary>
    /// <param name="qryCombPromotionParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQryCombPromotionParam(CThostFtdcQryCombPromotionParamField qryCombPromotionParam, int requestId)
    {
        return _proxyInterop.ReqQryCombPromotionParam(qryCombPromotionParam, requestId);
    }

    /// <summary>
    /// 请求查询分类合约
    /// </summary>
    /// <param name="qryClassifiedInstrument"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryClassifiedInstrument(CThostFtdcQryClassifiedInstrumentField qryClassifiedInstrument, int requestId)
    {
        return _proxyInterop.ReqQryClassifiedInstrument(qryClassifiedInstrument, requestId);
    }

    /// <summary>
    /// 投资者风险结算持仓查询
    /// </summary>
    /// <param name="qryRiskSettleInvstPosition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryRiskSettleInvstPosition(CThostFtdcQryRiskSettleInvstPositionField qryRiskSettleInvstPosition, int requestId)
    {
        return _proxyInterop.ReqQryRiskSettleInvstPosition(qryRiskSettleInvstPosition, requestId);
    }

    /// <summary>
    /// 风险结算产品查询
    /// </summary>
    /// <param name="qryRiskSettleProductStatus"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryRiskSettleProductStatus(CThostFtdcQryRiskSettleProductStatusField qryRiskSettleProductStatus, int requestId)
    {
        return _proxyInterop.ReqQryRiskSettleProductStatus(qryRiskSettleProductStatus, requestId);
    }

    /// <summary>
    /// SPBM期货合约参数查询
    /// </summary>
    /// <param name="qrySPBMFutureParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQrySPBMFutureParameter(CThostFtdcQrySPBMFutureParameterField qrySPBMFutureParameter, int requestId)
    {
        return _proxyInterop.ReqQrySPBMFutureParameter(qrySPBMFutureParameter, requestId);
    }

    /// <summary>
    /// SPBM期权合约参数查询
    /// </summary>
    /// <param name="qrySPBMOptionParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQrySPBMOptionParameter(CThostFtdcQrySPBMOptionParameterField qrySPBMOptionParameter, int requestId)
    {
        return _proxyInterop.ReqQrySPBMOptionParameter(qrySPBMOptionParameter, requestId);
    }

    /// <summary>
    /// SPBM品种内对锁仓折扣参数查询
    /// </summary>
    /// <param name="qrySPBMIntraParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQrySPBMIntraParameter(CThostFtdcQrySPBMIntraParameterField qrySPBMIntraParameter, int requestId)
    {
        return _proxyInterop.ReqQrySPBMIntraParameter(qrySPBMIntraParameter, requestId);
    }

    /// <summary>
    /// SPBM跨品种抵扣参数查询
    /// </summary>
    /// <param name="qrySPBMInterParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQrySPBMInterParameter(CThostFtdcQrySPBMInterParameterField qrySPBMInterParameter, int requestId)
    {
        return _proxyInterop.ReqQrySPBMInterParameter(qrySPBMInterParameter, requestId);
    }

    /// <summary>
    /// SPBM组合保证金套餐查询
    /// </summary>
    /// <param name="qrySPBMPortfDefinition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQrySPBMPortfDefinition(CThostFtdcQrySPBMPortfDefinitionField qrySPBMPortfDefinition, int requestId)
    {
        return _proxyInterop.ReqQrySPBMPortfDefinition(qrySPBMPortfDefinition, requestId);
    }

    /// <summary>
    /// 投资者SPBM套餐选择查询
    /// </summary>
    /// <param name="qrySPBMInvestorPortfDef"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQrySPBMInvestorPortfDef(CThostFtdcQrySPBMInvestorPortfDefField qrySPBMInvestorPortfDef, int requestId)
    {
        return _proxyInterop.ReqQrySPBMInvestorPortfDef(qrySPBMInvestorPortfDef, requestId);
    }

    /// <summary>
    /// 投资者新型组合保证金系数查询
    /// </summary>
    /// <param name="qryInvestorPortfMarginRatio"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQryInvestorPortfMarginRatio(CThostFtdcQryInvestorPortfMarginRatioField qryInvestorPortfMarginRatio, int requestId)
    {
        return _proxyInterop.ReqQryInvestorPortfMarginRatio(qryInvestorPortfMarginRatio, requestId);
    }

    /// <summary>
    /// 投资者产品SPBM明细查询
    /// </summary>
    /// <param name="qryInvestorProdSPBMDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public int ReqQryInvestorProdSPBMDetail(CThostFtdcQryInvestorProdSPBMDetailField qryInvestorProdSPBMDetail, int requestId)
    {
        return _proxyInterop.ReqQryInvestorProdSPBMDetail(qryInvestorProdSPBMDetail, requestId);
    }

    /// <summary>
    /// 投资者商品组SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommoditySPMMMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorCommoditySPMMMargin(CThostFtdcQryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin, int requestId)
    {
        return _proxyInterop.ReqQryInvestorCommoditySPMMMargin(qryInvestorCommoditySPMMMargin, requestId);
    }

    /// <summary>
    /// 投资者商品群SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommodityGroupSPMMMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorCommodityGroupSPMMMargin(CThostFtdcQryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin, int requestId)
    {
        return _proxyInterop.ReqQryInvestorCommodityGroupSPMMMargin(qryInvestorCommodityGroupSPMMMargin, requestId);
    }

    /// <summary>
    /// SPMM合约参数查询
    /// </summary>
    /// <param name="qrySPMMInstParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySPMMInstParam(CThostFtdcQrySPMMInstParamField qrySPMMInstParam, int requestId)
    {
        return _proxyInterop.ReqQrySPMMInstParam(qrySPMMInstParam, requestId);
    }

    /// <summary>
    /// SPMM产品参数查询
    /// </summary>
    /// <param name="qrySPMMProductParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySPMMProductParam(CThostFtdcQrySPMMProductParamField qrySPMMProductParam, int requestId)
    {
        return _proxyInterop.ReqQrySPMMProductParam(qrySPMMProductParam, requestId);
    }

    /// <inheritdoc/>
    public int ReqQrySPBMAddOnInterParameter(CThostFtdcQrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter, int requestId)
    {
        return _proxyInterop.ReqQrySPBMAddOnInterParameter(qrySPBMAddOnInterParameter, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRCAMSCombProductInfo(CThostFtdcQryRCAMSCombProductInfoField qryRCAMSCombProductInfo, int requestId)
    {
        return _proxyInterop.ReqQryRCAMSCombProductInfo(qryRCAMSCombProductInfo, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRCAMSInstrParameter(CThostFtdcQryRCAMSInstrParameterField qryRCAMSInstrParameter, int requestId)
    {
        return _proxyInterop.ReqQryRCAMSInstrParameter(qryRCAMSInstrParameter, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRCAMSIntraParameter(CThostFtdcQryRCAMSIntraParameterField qryRCAMSIntraParameter, int requestId)
    {
        return _proxyInterop.ReqQryRCAMSIntraParameter(qryRCAMSIntraParameter, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRCAMSInterParameter(CThostFtdcQryRCAMSInterParameterField qryRCAMSInterParameter, int requestId)
    {
        return _proxyInterop.ReqQryRCAMSInterParameter(qryRCAMSInterParameter, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRCAMSShortOptAdjustParam(CThostFtdcQryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam, int requestId)
    {
        return _proxyInterop.ReqQryRCAMSShortOptAdjustParam(qryRCAMSShortOptAdjustParam, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRCAMSInvestorCombPosition(CThostFtdcQryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition, int requestId)
    {
        return _proxyInterop.ReqQryRCAMSInvestorCombPosition(qryRCAMSInvestorCombPosition, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryInvestorProdRCAMSMargin(CThostFtdcQryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin, int requestId)
    {
        return _proxyInterop.ReqQryInvestorProdRCAMSMargin(qryInvestorProdRCAMSMargin, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRULEInstrParameter(CThostFtdcQryRULEInstrParameterField qryRULEInstrParameter, int requestId)
    {
        return _proxyInterop.ReqQryRULEInstrParameter(qryRULEInstrParameter, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRULEIntraParameter(CThostFtdcQryRULEIntraParameterField qryRULEIntraParameter, int requestId)
    {
        return _proxyInterop.ReqQryRULEIntraParameter(qryRULEIntraParameter, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryRULEInterParameter(CThostFtdcQryRULEInterParameterField qryRULEInterParameter, int requestId)
    {
        return _proxyInterop.ReqQryRULEInterParameter(qryRULEInterParameter, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryInvestorProdRULEMargin(CThostFtdcQryInvestorProdRULEMarginField qryInvestorProdRULEMargin, int requestId)
    {
        return _proxyInterop.ReqQryInvestorProdRULEMargin(qryInvestorProdRULEMargin, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryInvestorPortfSetting(CThostFtdcQryInvestorPortfSettingField qryInvestorPortfSetting, int requestId)
    {
        return _proxyInterop.ReqQryInvestorPortfSetting(qryInvestorPortfSetting, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryInvestorInfoCommRec(CThostFtdcQryInvestorInfoCommRecField qryInvestorInfoCommRec, int requestId)
    {
        return _proxyInterop.ReqQryInvestorInfoCommRec(qryInvestorInfoCommRec, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryCombLeg(CThostFtdcQryCombLegField qryCombLeg, int requestId)
    {
        return _proxyInterop.ReqQryCombLeg(qryCombLeg, requestId);
    }

    /// <inheritdoc/>
    public int ReqOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, int requestId)
    {
        return _proxyInterop.ReqOffsetSetting(inputOffsetSetting, requestId);
    }

    /// <inheritdoc/>
    public int ReqCancelOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, int requestId)
    {
        return _proxyInterop.ReqCancelOffsetSetting(inputOffsetSetting, requestId);
    }

    /// <inheritdoc/>
    public int ReqQryOffsetSetting(CThostFtdcQryOffsetSettingField qryOffsetSetting, int requestId)
    {
        return _proxyInterop.ReqQryOffsetSetting(qryOffsetSetting, requestId);
    }

    /// <summary>
    ///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    private OnFrontConnectedHandler? _onFrontConnectedDelegate;

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// </summary>
    /// 错误原因
    ///        0x1001 网络读失败
    ///        0x1002 网络写失败
    ///        0x2001 接收心跳超时
    ///        0x2002 发送心跳失败
    ///        0x2003 收到错误报文
    private OnFrontDisconnectedHandler? _onFrontDisconnectedDelegate;

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    private OnHeartBeatWarningHandler? _onHeartBeatWarningDelegate;

    /// <summary>
    /// OnRspError响应
    /// </summary>
    private OnRspErrorHandler? _onRspErrorDelegate;

    /// <summary>
    /// OnRsp响应
    /// </summary>
    private OnRspHandler? _onRspDelegate;

    /// <summary>
    /// OnRspQry响应
    /// </summary>
    private OnRspQryHandler? _onRspQryDelegate;

    /// <summary>
    /// OnRtn响应
    /// </summary>
    private OnRtnHandler? _onRtnDelegate;

    /// <summary>
    /// OnErrRtn响应
    /// </summary>
    private OnErrRtnHandler? _onErrRtnDelegate;

    /// <summary>
    /// 查询相关方法的响应
    /// </summary>
    public event Action<string>? OnRspQryAction;

    /// <summary>
    /// 错误信息
    /// </summary>
    public event Action<Exception, string>? OnException;

    private void BindDelegate()
    {
        _onFrontConnectedDelegate = OnFrontConnectedMethod;
        _onFrontDisconnectedDelegate = OnFrontDisconnectedMethod;
        _onHeartBeatWarningDelegate = OnHeartBeatWarningMethod;
        _onRspErrorDelegate = OnRspErrorMethod;
        _onRspDelegate = OnRspMethod;
        _onRspQryDelegate = OnRspQryMethod;
        _onRtnDelegate = OnRtnMethod;
        _onErrRtnDelegate = OnErrRtnMethod;

        _proxyInterop.SubscribeFrontConnected(_onFrontConnectedDelegate);
        _proxyInterop.SubscribeFrontDisconnected(_onFrontDisconnectedDelegate);
        _proxyInterop.SubscribeHeartBeatWarning(_onHeartBeatWarningDelegate);
        _proxyInterop.SubscribeRspErrorHandler(_onRspErrorDelegate);
        _proxyInterop.SubscribeRspHandler(_onRspDelegate);
        _proxyInterop.SubscribeRspQryHandler(_onRspQryDelegate);
        _proxyInterop.SubscribeRtnHandler(_onRtnDelegate);
        _proxyInterop.SubscribeErrRtnHandler(_onErrRtnDelegate);
    }

    private void OnErrRtnMethod(string methodName, nint pField, nint pRspInfo)
    {
        try
        {
            var method = _tradeSpi.GetType().GetMethod(methodName);

            if (method != null)
            {
                var parameters = method.GetParameters();

                var field = pField.ToStruct(parameters[1].ParameterType);

                var rspInfo = pRspInfo.ToStruct<CThostFtdcRspInfoField>();

                method.Invoke(_tradeSpi, [this, field, rspInfo]);
            }
        }
        catch (Exception ex)
        {
            OnException?.Invoke(ex, methodName);
        }
    }

    private void OnRtnMethod(string methodName, nint pField)
    {
        try
        {
            var method = _tradeSpi.GetType().GetMethod(methodName);

            if (method != null)
            {
                var parameters = method.GetParameters();

                var field = pField.ToStruct(parameters[1].ParameterType);

                method.Invoke(_tradeSpi, [this, field]);
            }
        }
        catch (Exception ex)
        {
            OnException?.Invoke(ex, methodName);
        }

    }

    private void OnRspQryMethod(string methodName, nint pField, nint pRspInfo, int nRequestID, bool bIsLast)
    {
        try
        {
            var method = _tradeSpi.GetType().GetMethod(methodName);

            if (method != null)
            {
                var parameters = method.GetParameters();

                var field = pField.ToStruct(parameters[1].ParameterType);

                var rspInfo = pRspInfo.ToStruct<CThostFtdcRspInfoField>();

                method.Invoke(_tradeSpi, [this, field, rspInfo, nRequestID, bIsLast]);

                if (bIsLast || rspInfo.ErrorId != 0)
                {
                    OnRspQryAction?.Invoke(methodName);
                }
            }
        }
        catch (Exception ex)
        {
            OnException?.Invoke(ex, methodName);
        }
    }

    private void OnRspMethod(string methodName, nint pField, nint pRspInfo, int nRequestID, bool bIsLast)
    {
        try
        {
            var method = _tradeSpi.GetType().GetMethod(methodName);

            if (method != null)
            {
                var parameters = method.GetParameters();

                var field = pField.ToStruct(parameters[1].ParameterType);

                var rspInfo = pRspInfo.ToStruct<CThostFtdcRspInfoField>();

                method.Invoke(_tradeSpi, [this, field, rspInfo, nRequestID, bIsLast]);
            }
        }
        catch (Exception ex)
        {
            OnException?.Invoke(ex, methodName);
        }
    }

    private void UnBindDelegate()
    {
        _onFrontConnectedDelegate = null;
        _onFrontDisconnectedDelegate = null;
        _onHeartBeatWarningDelegate = null;
        _onRspErrorDelegate = null;
        _onRspDelegate = null;
        _onRspQryDelegate = null;
        _onRtnDelegate = null;
        _onErrRtnDelegate = null;
    }

    /// <summary>
    ///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    private void OnFrontConnectedMethod()
    {
        _tradeSpi.OnFrontConnected(this);
    }

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// </summary>
    /// <param name="reason">
    /// 错误原因
    ///        0x1001 网络读失败
    ///        0x1002 网络写失败
    ///        0x2001 接收心跳超时
    ///        0x2002 发送心跳失败
    ///        0x2003 收到错误报文
    /// </param>
    private void OnFrontDisconnectedMethod(int reason)
    {
        _tradeSpi.OnFrontDisconnected(this, reason);
    }

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    /// <param name="timeLapse">距离上次接收报文的时间</param>
    private void OnHeartBeatWarningMethod(int timeLapse)
    {
        _tradeSpi.OnHeartBeatWarning(this, timeLapse);
    }

    /// <summary>
    /// 错误应答
    /// </summary>
    /// <param name="rspInfo"></param>
    /// <param name="requestId"></param>
    /// <param name="isLast"></param>
    private void OnRspErrorMethod(nint rspInfo, int requestId, bool isLast)
    {
        _tradeSpi.OnRspError(this, rspInfo.ToStruct<CThostFtdcRspInfoField>(), requestId, isLast);
    }
}
