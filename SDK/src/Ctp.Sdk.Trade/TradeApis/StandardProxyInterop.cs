using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Trade.TradeApis;
internal class StandardProxyInterop : IProxyInterop
{
    /// <summary>
    /// native的交易api实例句柄
    /// </summary>
    public nint Handle { get; private set; }

    /// <summary>
    ///     存储私有流文件路径
    /// </summary>
    private readonly string _flowPath;

    /// <summary>
    /// 交易api的构造方法
    /// </summary>
    /// <param name="pszFlowPath"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public StandardProxyInterop(string pszFlowPath)
    {
        _flowPath = pszFlowPath.EndsWith('\\') ? pszFlowPath : pszFlowPath + "\\";
    }

    /// <summary>
    /// 实例销毁调用
    /// </summary>
    public void Dispose()
    {
        if (Handle != nint.Zero)
        {
            StandardInterop.Destroy(Handle);
            Handle = nint.Zero;
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    public string GetApiVersion()
    {
        return Marshal.PtrToStringAnsi(StandardInterop.GetApiVersion())!;
    }

    /// <summary>
    /// 获取当前交易日
    /// </summary>
    /// <returns></returns>
    public string GetTradingDay()
    {
        return Marshal.PtrToStringAnsi(StandardInterop.GetTradingDay(Handle))!;
    }

    /// <summary>
    /// 创建Ctp接口对象
    /// </summary>
    public void Create()
    {
        Handle = StandardInterop.CreateTraderApi(_flowPath);

        if (Handle == nint.Zero)
            throw new Exception("CreateTraderApi Failed!");
    }

    /// <summary>
    /// 删除CTP接口对象
    /// </summary>
    public void Delete()
    {
        if (Handle != nint.Zero)
        {
            StandardInterop.Destroy(Handle);
            Handle = nint.Zero;
        }
        ;
    }

    /// <summary>
    /// 初始化
    /// 初始化运行环境,只有调用后,接口才开始工作
    /// </summary>
    public void Init()
    {
        StandardInterop.Init(Handle);
    }

    /// <summary>
    /// 等待接口线程结束运行
    /// </summary>
    /// <returns>线程退出代码</returns>
    public int Join()
    {
        return StandardInterop.Join(Handle);
    }

    /// <summary>
    /// 注册前置机网络地址
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
    /// </summary>
    /// <param name="frontAddress">前置机网络地址。</param>
    public void RegisterFront(string frontAddress)
    {
        StandardInterop.RegisterFront(Handle, frontAddress.ToCharArray());
    }

    /// <inheritdoc/>
    public CThostFtdcFrontInfoField GetFrontInfo()
    {
        return StandardInterop.GetFrontInfo(Handle);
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
        StandardInterop.RegisterNameServer(Handle, nsAddress.ToCharArray());
    }

    /// <summary>
    /// 注册名字服务器用户信息
    /// </summary>
    /// <param name="fensUserInfo">用户信息。</param>
    public void RegisterFensUserInfo(CThostFtdcFensUserInfoField fensUserInfo)
    {
        StandardInterop.RegisterFensUserInfo(Handle, ref fensUserInfo);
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
        StandardInterop.SubscribePrivateTopic(Handle, resumeType);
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
        StandardInterop.SubscribePublicTopic(Handle, resumeType);
    }

    /// <summary>
    /// 客户端认证请求
    /// </summary>
    /// <param name="reqAuthenticateField">客户端认证请求</param>
    /// <param name="requestId">请求Id，对应响应里的requestId，无递增规则，由用户自行维护。</param>
    /// <returns></returns>
    public int ReqAuthenticate(CThostFtdcReqAuthenticateField reqAuthenticateField, int requestId)
    {
        return StandardInterop.ReqAuthenticate(Handle, ref reqAuthenticateField, requestId);
    }

    /// <summary>
    /// 注册用户终端信息，用于中继服务器多连接模式
    /// 需要在终端认证成功后，用户登录前调用该接口
    /// </summary>
    /// <param name="userSystemInfo">用户系统信息</param>
    /// <returns></returns>
    public int RegisterUserSystemInfo(CThostFtdcUserSystemInfoField userSystemInfo)
    {
        return StandardInterop.RegisterUserSystemInfo(Handle, ref userSystemInfo);
    }

    /// <summary>
    /// 上报用户终端信息，用于中继服务器操作员登录模式
    /// 操作员登录后，可以多次调用该接口上报客户信息
    /// </summary>
    /// <param name="userSystemInfo">用户系统信息</param>
    /// <returns></returns>
    public int SubmitUserSystemInfo(CThostFtdcUserSystemInfoField userSystemInfo)
    {
        return StandardInterop.SubmitUserSystemInfo(Handle, ref userSystemInfo);
    }

    /// <summary>
    /// 用户登录请求
    /// </summary>
    /// <param name="reqUserLoginField"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLogin(CThostFtdcReqUserLoginField reqUserLoginField, int requestId)
    {
        return StandardInterop.ReqUserLogin(Handle, ref reqUserLoginField, requestId);
    }

    /// <summary>
    /// 登出请求
    /// </summary>
    /// <param name="userLogout"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLogout(CThostFtdcUserLogoutField userLogout, int requestId)
    {
        return StandardInterop.ReqUserLogout(Handle, ref userLogout, requestId);
    }

    /// <summary>
    /// 用户口令更新请求
    /// </summary>
    /// <param name="userPasswordUpdate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserPasswordUpdate(CThostFtdcUserPasswordUpdateField userPasswordUpdate, int requestId)
    {
        return StandardInterop.ReqUserPasswordUpdate(Handle, ref userPasswordUpdate, requestId);
    }

    /// <summary>
    /// 资金账户口令更新请求
    /// </summary>
    /// <param name="tradingAccountPasswordUpdate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqTradingAccountPasswordUpdate(CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate, int requestId)
    {
        return StandardInterop.ReqTradingAccountPasswordUpdate(Handle, ref tradingAccountPasswordUpdate, requestId);
    }

    /// <summary>
    /// 查询用户当前支持的认证模式
    /// </summary>
    /// <param name="reqUserAuthMethod"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserAuthMethod(CThostFtdcReqUserAuthMethodField reqUserAuthMethod, int requestId)
    {
        return StandardInterop.ReqUserAuthMethod(Handle, ref reqUserAuthMethod, requestId);
    }

    /// <summary>
    /// 用户发出获取图形验证码请求
    /// </summary>
    /// <param name="reqGenUserCaptcha"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqGenUserCaptcha(CThostFtdcReqGenUserCaptchaField reqGenUserCaptcha, int requestId)
    {
        return StandardInterop.ReqGenUserCaptcha(Handle, ref reqGenUserCaptcha, requestId);
    }

    /// <summary>
    /// 用户发出获取短信验证码请求
    /// </summary>
    /// <param name="reqGenUserText"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqGenUserText(CThostFtdcReqGenUserTextField reqGenUserText, int requestId)
    {
        return StandardInterop.ReqGenUserText(Handle, ref reqGenUserText, requestId);
    }

    /// <summary>
    /// 用户发出带有图片验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithCaptcha"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLoginWithCaptcha(CThostFtdcReqUserLoginWithCaptchaField reqUserLoginWithCaptcha, int requestId)
    {
        return StandardInterop.ReqUserLoginWithCaptcha(Handle, ref reqUserLoginWithCaptcha, requestId);
    }

    /// <summary>
    /// 用户发出带有短信验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithText"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLoginWithText(CThostFtdcReqUserLoginWithTextField reqUserLoginWithText, int requestId)
    {
        return StandardInterop.ReqUserLoginWithText(Handle, ref reqUserLoginWithText, requestId);
    }

    /// <summary>
    /// 用户发出带有动态口令的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithOTP"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqUserLoginWithOTP(CThostFtdcReqUserLoginWithOTPField reqUserLoginWithOTP, int requestId)
    {
        return StandardInterop.ReqUserLoginWithOTP(Handle, ref reqUserLoginWithOTP, requestId);
    }

    /// <summary>
    /// 报单录入请求
    /// </summary>
    /// <param name="inputOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOrderInsert(CThostFtdcInputOrderField inputOrder, int requestId)
    {
        return StandardInterop.ReqOrderInsert(Handle, ref inputOrder, requestId);
    }

    /// <summary>
    /// 预埋单录入请求
    /// </summary>
    /// <param name="parkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqParkedOrderInsert(CThostFtdcParkedOrderField parkedOrder, int requestId)
    {
        return StandardInterop.ReqParkedOrderInsert(Handle, ref parkedOrder, requestId);
    }

    /// <summary>
    /// 预埋撤单录入请求
    /// </summary>
    /// <param name="parkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqParkedOrderAction(CThostFtdcParkedOrderActionField parkedOrderAction, int requestId)
    {
        return StandardInterop.ReqParkedOrderAction(Handle, ref parkedOrderAction, requestId);
    }

    /// <summary>
    /// 报单操作请求
    /// </summary>
    /// <param name="inputOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOrderAction(CThostFtdcInputOrderActionField inputOrderAction, int requestId)
    {
        return StandardInterop.ReqOrderAction(Handle, ref inputOrderAction, requestId);
    }

    /// <summary>
    /// 查询最大报单数量请求
    /// </summary>
    /// <param name="qryMaxOrderVolume"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryMaxOrderVolume(CThostFtdcQryMaxOrderVolumeField qryMaxOrderVolume, int requestId)
    {
        return StandardInterop.ReqQryMaxOrderVolume(Handle, ref qryMaxOrderVolume, requestId);
    }

    /// <summary>
    /// 投资者结算结果确认
    /// </summary>
    /// <param name="settlementInfoConfirm"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqSettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, int requestId)
    {
        return StandardInterop.ReqSettlementInfoConfirm(Handle, ref settlementInfoConfirm, requestId);
    }

    /// <summary>
    /// 请求删除预埋单
    /// </summary>
    /// <param name="removeParkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqRemoveParkedOrder(CThostFtdcRemoveParkedOrderField removeParkedOrder, int requestId)
    {
        return StandardInterop.ReqRemoveParkedOrder(Handle, ref removeParkedOrder, requestId);
    }

    /// <summary>
    /// 请求删除预埋撤单
    /// </summary>
    /// <param name="removeParkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqRemoveParkedOrderAction(CThostFtdcRemoveParkedOrderActionField removeParkedOrderAction, int requestId)
    {
        return StandardInterop.ReqRemoveParkedOrderAction(Handle, ref removeParkedOrderAction, requestId);
    }

    /// <summary>
    /// 执行宣告录入请求
    /// </summary>
    /// <param name="inputExecOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqExecOrderInsert(CThostFtdcInputExecOrderField inputExecOrder, int requestId)
    {
        return StandardInterop.ReqExecOrderInsert(Handle, ref inputExecOrder, requestId);
    }

    /// <summary>
    /// 执行宣告操作请求
    /// </summary>
    /// <param name="inputExecOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqExecOrderAction(CThostFtdcInputExecOrderActionField inputExecOrderAction, int requestId)
    {
        return StandardInterop.ReqExecOrderAction(Handle, ref inputExecOrderAction, requestId);
    }

    /// <summary>
    /// 询价录入请求
    /// </summary>
    /// <param name="inputForQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqForQuoteInsert(CThostFtdcInputForQuoteField inputForQuote, int requestId)
    {
        return StandardInterop.ReqForQuoteInsert(Handle, ref inputForQuote, requestId);
    }

    /// <summary>
    /// 报价录入请求
    /// </summary>
    /// <param name="inputQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQuoteInsert(CThostFtdcInputQuoteField inputQuote, int requestId)
    {
        return StandardInterop.ReqQuoteInsert(Handle, ref inputQuote, requestId);
    }

    /// <summary>
    /// 报价操作请求
    /// </summary>
    /// <param name="inputQuoteAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQuoteAction(CThostFtdcInputQuoteActionField inputQuoteAction, int requestId)
    {
        return StandardInterop.ReqQuoteAction(Handle, ref inputQuoteAction, requestId);
    }

    /// <summary>
    /// 批量报单操作请求
    /// </summary>
    /// <param name="inputBatchOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqBatchOrderAction(CThostFtdcInputBatchOrderActionField inputBatchOrderAction, int requestId)
    {
        return StandardInterop.ReqBatchOrderAction(Handle, ref inputBatchOrderAction, requestId);
    }

    /// <summary>
    /// 期权自对冲录入请求
    /// </summary>
    /// <param name="inputOptionSelfClose"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, int requestId)
    {
        return StandardInterop.ReqOptionSelfCloseInsert(Handle, ref inputOptionSelfClose, requestId);
    }

    /// <summary>
    /// 期权自对冲操作请求
    /// </summary>
    /// <param name="inputOptionSelfCloseAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqOptionSelfCloseAction(CThostFtdcInputOptionSelfCloseActionField inputOptionSelfCloseAction, int requestId)
    {
        return StandardInterop.ReqOptionSelfCloseAction(Handle, ref inputOptionSelfCloseAction, requestId);
    }

    /// <summary>
    /// 申请组合录入请求
    /// </summary>
    /// <param name="inputCombAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqCombActionInsert(CThostFtdcInputCombActionField inputCombAction, int requestId)
    {
        return StandardInterop.ReqCombActionInsert(Handle, ref inputCombAction, requestId);
    }

    /// <summary>
    /// 请求查询报单
    /// </summary>
    /// <param name="qryOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOrder(CThostFtdcQryOrderField qryOrder, int requestId)
    {
        return StandardInterop.ReqQryOrder(Handle, ref qryOrder, requestId);
    }

    /// <summary>
    /// 请求查询成交
    /// </summary>
    /// <param name="qryTrade"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTrade(CThostFtdcQryTradeField qryTrade, int requestId)
    {
        return StandardInterop.ReqQryTrade(Handle, ref qryTrade, requestId);
    }

    /// <summary>
    /// 请求查询投资者持仓
    /// </summary>
    /// <param name="qryInvestorPosition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorPosition(CThostFtdcQryInvestorPositionField qryInvestorPosition, int requestId)
    {
        return StandardInterop.ReqQryInvestorPosition(Handle, ref qryInvestorPosition, requestId);
    }

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTradingAccount(CThostFtdcQryTradingAccountField qryTradingAccount, int requestId)
    {
        return StandardInterop.ReqQryTradingAccount(Handle, ref qryTradingAccount, requestId);
    }

    /// <summary>
    /// 请求查询投资者
    /// </summary>
    /// <param name="qryInvestor"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestor(CThostFtdcQryInvestorField qryInvestor, int requestId)
    {
        return StandardInterop.ReqQryInvestor(Handle, ref qryInvestor, requestId);
    }

    /// <summary>
    /// 请求查询交易编码
    /// </summary>
    /// <param name="qryTradingCode"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTradingCode(CThostFtdcQryTradingCodeField qryTradingCode, int requestId)
    {
        return StandardInterop.ReqQryTradingCode(Handle, ref qryTradingCode, requestId);
    }

    /// <summary>
    /// 请求查询合约保证金率
    /// </summary>
    /// <param name="qryInstrumentMarginRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrumentMarginRate(CThostFtdcQryInstrumentMarginRateField qryInstrumentMarginRate, int requestId)
    {
        return StandardInterop.ReqQryInstrumentMarginRate(Handle, ref qryInstrumentMarginRate, requestId);
    }

    /// <summary>
    /// 请求查询合约手续费率
    /// </summary>
    /// <param name="qryInstrumentCommissionRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrumentCommissionRate(CThostFtdcQryInstrumentCommissionRateField qryInstrumentCommissionRate, int requestId)
    {
        return StandardInterop.ReqQryInstrumentCommissionRate(Handle, ref qryInstrumentCommissionRate, requestId);
    }

    /// <summary>
    /// 请求查询交易所
    /// </summary>
    /// <param name="qryExchange"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchange(CThostFtdcQryExchangeField qryExchange, int requestId)
    {
        return StandardInterop.ReqQryExchange(Handle, ref qryExchange, requestId);
    }

    /// <summary>
    /// 请求查询产品
    /// </summary>
    /// <param name="qryProduct"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryProduct(CThostFtdcQryProductField qryProduct, int requestId)
    {
        return StandardInterop.ReqQryProduct(Handle, ref qryProduct, requestId);
    }

    /// <summary>
    /// 请求查询合约
    /// </summary>
    /// <param name="qryInstrument"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrument(CThostFtdcQryInstrumentField qryInstrument, int requestId)
    {
        return StandardInterop.ReqQryInstrument(Handle, ref qryInstrument, requestId);
    }

    /// <summary>
    /// 请求查询行情
    /// </summary>
    /// <param name="qryDepthMarketData"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryDepthMarketData(CThostFtdcQryDepthMarketDataField qryDepthMarketData, int requestId)
    {
        return StandardInterop.ReqQryDepthMarketData(Handle, ref qryDepthMarketData, requestId);
    }

    /// <summary>
    /// 请求查询投资者结算结果
    /// </summary>
    /// <param name="qrySettlementInfo"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySettlementInfo(CThostFtdcQrySettlementInfoField qrySettlementInfo, int requestId)
    {
        return StandardInterop.ReqQrySettlementInfo(Handle, ref qrySettlementInfo, requestId);
    }

    /// <summary>
    /// 请求查询转帐银行
    /// </summary>
    /// <param name="qryTransferBank"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTransferBank(CThostFtdcQryTransferBankField qryTransferBank, int requestId)
    {
        return StandardInterop.ReqQryTransferBank(Handle, ref qryTransferBank, requestId);
    }

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorPositionDetail(CThostFtdcQryInvestorPositionDetailField qryInvestorPositionDetail, int requestId)
    {
        return StandardInterop.ReqQryInvestorPositionDetail(Handle, ref qryInvestorPositionDetail, requestId);
    }

    /// <summary>
    /// 请求查询客户通知
    /// </summary>
    /// <param name="qryNotice"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryNotice(CThostFtdcQryNoticeField qryNotice, int requestId)
    {
        return StandardInterop.ReqQryNotice(Handle, ref qryNotice, requestId);
    }

    /// <summary>
    /// 请求查询结算信息确认
    /// </summary>
    /// <param name="qrySettlementInfoConfirm"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySettlementInfoConfirm(CThostFtdcQrySettlementInfoConfirmField qrySettlementInfoConfirm, int requestId)
    {
        return StandardInterop.ReqQrySettlementInfoConfirm(Handle, ref qrySettlementInfoConfirm, requestId);
    }

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionCombineDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorPositionCombineDetail(CThostFtdcQryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail, int requestId)
    {
        return StandardInterop.ReqQryInvestorPositionCombineDetail(Handle, ref qryInvestorPositionCombineDetail, requestId);
    }

    /// <summary>
    /// 请求查询保证金监管系统经纪公司资金账户密钥
    /// </summary>
    /// <param name="qryCFMMCTradingAccountKey"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryCFMMCTradingAccountKey(CThostFtdcQryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey, int requestId)
    {
        return StandardInterop.ReqQryCFMMCTradingAccountKey(Handle, ref qryCFMMCTradingAccountKey, requestId);
    }

    /// <summary>
    /// 请求查询仓单折抵信息
    /// </summary>
    /// <param name="qryEWarrantOffset"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryEWarrantOffset(CThostFtdcQryEWarrantOffsetField qryEWarrantOffset, int requestId)
    {
        return StandardInterop.ReqQryEWarrantOffset(Handle, ref qryEWarrantOffset, requestId);
    }

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金
    /// </summary>
    /// <param name="qryInvestorProductGroupMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorProductGroupMargin(CThostFtdcQryInvestorProductGroupMarginField qryInvestorProductGroupMargin, int requestId)
    {
        return StandardInterop.ReqQryInvestorProductGroupMargin(Handle, ref qryInvestorProductGroupMargin, requestId);
    }

    /// <summary>
    /// 请求查询交易所保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchangeMarginRate(CThostFtdcQryExchangeMarginRateField qryExchangeMarginRate, int requestId)
    {
        return StandardInterop.ReqQryExchangeMarginRate(Handle, ref qryExchangeMarginRate, requestId);
    }

    /// <summary>
    /// 请求查询交易所调整保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRateAdjust"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchangeMarginRateAdjust(CThostFtdcQryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust, int requestId)
    {
        return StandardInterop.ReqQryExchangeMarginRateAdjust(Handle, ref qryExchangeMarginRateAdjust, requestId);
    }

    /// <summary>
    /// 请求查询汇率
    /// </summary>
    /// <param name="qryExchangeRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExchangeRate(CThostFtdcQryExchangeRateField qryExchangeRate, int requestId)
    {
        return StandardInterop.ReqQryExchangeRate(Handle, ref qryExchangeRate, requestId);
    }

    /// <summary>
    /// 请求查询二级代理操作员银期权限
    /// </summary>
    /// <param name="qrySecAgentACIdMap"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentACIdMap(CThostFtdcQrySecAgentACIdMapField qrySecAgentACIdMap, int requestId)
    {
        return StandardInterop.ReqQrySecAgentACIdMap(Handle, ref qrySecAgentACIdMap, requestId);
    }

    /// <summary>
    /// 请求查询产品报价汇率
    /// </summary>
    /// <param name="qryProductExchRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryProductExchRate(CThostFtdcQryProductExchRateField qryProductExchRate, int requestId)
    {
        return StandardInterop.ReqQryProductExchRate(Handle, ref qryProductExchRate, requestId);
    }

    /// <summary>
    /// 请求查询产品组
    /// </summary>
    /// <param name="qryProductGroup"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryProductGroup(CThostFtdcQryProductGroupField qryProductGroup, int requestId)
    {
        return StandardInterop.ReqQryProductGroup(Handle, ref qryProductGroup, requestId);
    }

    /// <summary>
    /// 请求查询做市商合约手续费率
    /// </summary>
    /// <param name="qryMMInstrumentCommissionRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryMMInstrumentCommissionRate(CThostFtdcQryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate, int requestId)
    {
        return StandardInterop.ReqQryMMInstrumentCommissionRate(Handle, ref qryMMInstrumentCommissionRate, requestId);
    }

    /// <summary>
    /// 请求查询做市商期权合约手续费
    /// </summary>
    /// <param name="qryMMOptionInstrCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryMMOptionInstrCommRate(CThostFtdcQryMMOptionInstrCommRateField qryMMOptionInstrCommRate, int requestId)
    {
        return StandardInterop.ReqQryMMOptionInstrCommRate(Handle, ref qryMMOptionInstrCommRate, requestId);
    }

    /// <summary>
    /// 请求查询报单手续费
    /// </summary>
    /// <param name="qryInstrumentOrderCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInstrumentOrderCommRate(CThostFtdcQryInstrumentOrderCommRateField qryInstrumentOrderCommRate, int requestId)
    {
        return StandardInterop.ReqQryInstrumentOrderCommRate(Handle, ref qryInstrumentOrderCommRate, requestId);
    }

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentTradingAccount(CThostFtdcQryTradingAccountField qryTradingAccount, int requestId)
    {
        return StandardInterop.ReqQrySecAgentTradingAccount(Handle, ref qryTradingAccount, requestId);
    }

    /// <summary>
    /// 请求查询二级代理商资金校验模式
    /// </summary>
    /// <param name="qrySecAgentCheckMode"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentCheckMode(CThostFtdcQrySecAgentCheckModeField qrySecAgentCheckMode, int requestId)
    {
        return StandardInterop.ReqQrySecAgentCheckMode(Handle, ref qrySecAgentCheckMode, requestId);
    }

    /// <summary>
    /// 请求查询二级代理商信息
    /// </summary>
    /// <param name="qrySecAgentTradeInfo"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySecAgentTradeInfo(CThostFtdcQrySecAgentTradeInfoField qrySecAgentTradeInfo, int requestId)
    {
        return StandardInterop.ReqQrySecAgentTradeInfo(Handle, ref qrySecAgentTradeInfo, requestId);
    }

    /// <summary>
    /// 请求查询期权交易成本
    /// </summary>
    /// <param name="qryOptionInstrTradeCost"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOptionInstrTradeCost(CThostFtdcQryOptionInstrTradeCostField qryOptionInstrTradeCost, int requestId)
    {
        return StandardInterop.ReqQryOptionInstrTradeCost(Handle, ref qryOptionInstrTradeCost, requestId);
    }

    /// <summary>
    /// 请求查询期权合约手续费
    /// </summary>
    /// <param name="qryOptionInstrCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOptionInstrCommRate(CThostFtdcQryOptionInstrCommRateField qryOptionInstrCommRate, int requestId)
    {
        return StandardInterop.ReqQryOptionInstrCommRate(Handle, ref qryOptionInstrCommRate, requestId);
    }

    /// <summary>
    /// 请求查询执行宣告
    /// </summary>
    /// <param name="qryExecOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryExecOrder(CThostFtdcQryExecOrderField qryExecOrder, int requestId)
    {
        return StandardInterop.ReqQryExecOrder(Handle, ref qryExecOrder, requestId);
    }

    /// <summary>
    /// 请求查询询价
    /// </summary>
    /// <param name="qryForQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryForQuote(CThostFtdcQryForQuoteField qryForQuote, int requestId)
    {
        return StandardInterop.ReqQryForQuote(Handle, ref qryForQuote, requestId);
    }

    /// <summary>
    /// 请求查询报价
    /// </summary>
    /// <param name="qryQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryQuote(CThostFtdcQryQuoteField qryQuote, int requestId)
    {
        return StandardInterop.ReqQryQuote(Handle, ref qryQuote, requestId);
    }
    /// <summary>
    /// 请求查询期权自对冲
    /// </summary>
    /// <param name="qryOptionSelfClose"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryOptionSelfClose(CThostFtdcQryOptionSelfCloseField qryOptionSelfClose, int requestId)
    {
        return StandardInterop.ReqQryOptionSelfClose(Handle, ref qryOptionSelfClose, requestId);
    }

    /// <summary>
    /// 请求查询投资单元
    /// </summary>
    /// <param name="qryInvestUnit"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestUnit(CThostFtdcQryInvestUnitField qryInvestUnit, int requestId)
    {
        return StandardInterop.ReqQryInvestUnit(Handle, ref qryInvestUnit, requestId);
    }

    /// <summary>
    /// 请求查询组合合约安全系数
    /// </summary>
    /// <param name="qryCombInstrumentGuard"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryCombInstrumentGuard(CThostFtdcQryCombInstrumentGuardField qryCombInstrumentGuard, int requestId)
    {
        return StandardInterop.ReqQryCombInstrumentGuard(Handle, ref qryCombInstrumentGuard, requestId);
    }

    /// <summary>
    /// 请求查询申请组合
    /// </summary>
    /// <param name="qryCombAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryCombAction(CThostFtdcQryCombActionField qryCombAction, int requestId)
    {
        return StandardInterop.ReqQryCombAction(Handle, ref qryCombAction, requestId);
    }

    /// <summary>
    /// 请求查询转帐流水
    /// </summary>
    /// <param name="qryTransferSerial"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTransferSerial(CThostFtdcQryTransferSerialField qryTransferSerial, int requestId)
    {
        return StandardInterop.ReqQryTransferSerial(Handle, ref qryTransferSerial, requestId);
    }

    /// <summary>
    /// 请求查询银期签约关系
    /// </summary>
    /// <param name="qryAccountregister"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryAccountregister(CThostFtdcQryAccountregisterField qryAccountregister, int requestId)
    {
        return StandardInterop.ReqQryAccountregister(Handle, ref qryAccountregister, requestId);
    }

    /// <summary>
    /// 请求查询签约银行
    /// </summary>
    /// <param name="qryContractBank"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryContractBank(CThostFtdcQryContractBankField qryContractBank, int requestId)
    {
        return StandardInterop.ReqQryContractBank(Handle, ref qryContractBank, requestId);
    }

    /// <summary>
    /// 请求查询预埋单
    /// </summary>
    /// <param name="qryParkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryParkedOrder(CThostFtdcQryParkedOrderField qryParkedOrder, int requestId)
    {
        return StandardInterop.ReqQryParkedOrder(Handle, ref qryParkedOrder, requestId);
    }

    /// <summary>
    /// 请求查询预埋撤单
    /// </summary>
    /// <param name="qryParkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryParkedOrderAction(CThostFtdcQryParkedOrderActionField qryParkedOrderAction, int requestId)
    {
        return StandardInterop.ReqQryParkedOrderAction(Handle, ref qryParkedOrderAction, requestId);
    }

    /// <summary>
    /// 请求查询交易通知
    /// </summary>
    /// <param name="qryTradingNotice"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryTradingNotice(CThostFtdcQryTradingNoticeField qryTradingNotice, int requestId)
    {
        return StandardInterop.ReqQryTradingNotice(Handle, ref qryTradingNotice, requestId);
    }

    /// <summary>
    /// 请求查询经纪公司交易参数
    /// </summary>
    /// <param name="qryBrokerTradingParams"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryBrokerTradingParams(CThostFtdcQryBrokerTradingParamsField qryBrokerTradingParams, int requestId)
    {
        return StandardInterop.ReqQryBrokerTradingParams(Handle, ref qryBrokerTradingParams, requestId);
    }

    /// <summary>
    /// 请求查询经纪公司交易算法
    /// </summary>
    /// <param name="qryBrokerTradingAlgos"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryBrokerTradingAlgos(CThostFtdcQryBrokerTradingAlgosField qryBrokerTradingAlgos, int requestId)
    {
        return StandardInterop.ReqQryBrokerTradingAlgos(Handle, ref qryBrokerTradingAlgos, requestId);
    }

    /// <summary>
    /// 请求查询监控中心用户令牌
    /// </summary>
    /// <param name="queryCFMMCTradingAccountToken"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQueryCFMMCTradingAccountToken(CThostFtdcQueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken, int requestId)
    {
        return StandardInterop.ReqQueryCFMMCTradingAccountToken(Handle, ref queryCFMMCTradingAccountToken, requestId);
    }

    /// <summary>
    /// 期货发起银行资金转期货请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqFromBankToFutureByFuture(CThostFtdcReqTransferField reqTransfer, int requestId)
    {
        return StandardInterop.ReqFromBankToFutureByFuture(Handle, ref reqTransfer, requestId);
    }

    /// <summary>
    /// 期货发起期货资金转银行请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqFromFutureToBankByFuture(CThostFtdcReqTransferField reqTransfer, int requestId)
    {
        return StandardInterop.ReqFromFutureToBankByFuture(Handle, ref reqTransfer, requestId);
    }

    /// <summary>
    /// 期货发起查询银行余额请求
    /// </summary>
    /// <param name="reqQueryAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQueryBankAccountMoneyByFuture(CThostFtdcReqQueryAccountField reqQueryAccount, int requestId)
    {
        return StandardInterop.ReqQueryBankAccountMoneyByFuture(Handle, ref reqQueryAccount, requestId);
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
        return StandardInterop.ReqQryCombPromotionParam(Handle, ref qryCombPromotionParam, requestId);
    }

    /// <summary>
    /// 请求查询分类合约
    /// </summary>
    /// <param name="qryClassifiedInstrument"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryClassifiedInstrument(CThostFtdcQryClassifiedInstrumentField qryClassifiedInstrument, int requestId)
    {
        return StandardInterop.ReqQryClassifiedInstrument(Handle, ref qryClassifiedInstrument, requestId);
    }

    /// <summary>
    /// 投资者风险结算持仓查询
    /// </summary>
    /// <param name="qryRiskSettleInvstPosition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryRiskSettleInvstPosition(CThostFtdcQryRiskSettleInvstPositionField qryRiskSettleInvstPosition, int requestId)
    {
        return StandardInterop.ReqQryRiskSettleInvstPosition(Handle, ref qryRiskSettleInvstPosition, requestId);
    }

    /// <summary>
    /// 风险结算产品查询
    /// </summary>
    /// <param name="qryRiskSettleProductStatus"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryRiskSettleProductStatus(CThostFtdcQryRiskSettleProductStatusField qryRiskSettleProductStatus, int requestId)
    {
        return StandardInterop.ReqQryRiskSettleProductStatus(Handle, ref qryRiskSettleProductStatus, requestId);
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
        return StandardInterop.ReqQrySPBMFutureParameter(Handle, ref qrySPBMFutureParameter, requestId);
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
        return StandardInterop.ReqQrySPBMOptionParameter(Handle, ref qrySPBMOptionParameter, requestId);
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
        return StandardInterop.ReqQrySPBMIntraParameter(Handle, ref qrySPBMIntraParameter, requestId);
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
        return StandardInterop.ReqQrySPBMInterParameter(Handle, ref qrySPBMInterParameter, requestId);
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
        return StandardInterop.ReqQrySPBMPortfDefinition(Handle, ref qrySPBMPortfDefinition, requestId);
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
        return StandardInterop.ReqQrySPBMInvestorPortfDef(Handle, ref qrySPBMInvestorPortfDef, requestId);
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
        return StandardInterop.ReqQryInvestorPortfMarginRatio(Handle, ref qryInvestorPortfMarginRatio, requestId);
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
        return StandardInterop.ReqQryInvestorProdSPBMDetail(Handle, ref qryInvestorProdSPBMDetail, requestId);
    }

    /// <summary>
    /// 投资者商品组SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommoditySPMMMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorCommoditySPMMMargin(CThostFtdcQryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin, int requestId)
    {
        return StandardInterop.ReqQryInvestorCommoditySPMMMargin(Handle, ref qryInvestorCommoditySPMMMargin, requestId);
    }

    /// <summary>
    /// 投资者商品群SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommodityGroupSPMMMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQryInvestorCommodityGroupSPMMMargin(CThostFtdcQryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin, int requestId)
    {
        return StandardInterop.ReqQryInvestorCommodityGroupSPMMMargin(Handle, ref qryInvestorCommodityGroupSPMMMargin, requestId);
    }

    /// <summary>
    /// SPMM合约参数查询
    /// </summary>
    /// <param name="qrySPMMInstParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySPMMInstParam(CThostFtdcQrySPMMInstParamField qrySPMMInstParam, int requestId)
    {
        return StandardInterop.ReqQrySPMMInstParam(Handle, ref qrySPMMInstParam, requestId);
    }

    /// <summary>
    /// SPMM产品参数查询
    /// </summary>
    /// <param name="qrySPMMProductParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    public int ReqQrySPMMProductParam(CThostFtdcQrySPMMProductParamField qrySPMMProductParam, int requestId)
    {
        return StandardInterop.ReqQrySPMMProductParam(Handle, ref qrySPMMProductParam, requestId);
    }

    public int ReqQrySPBMAddOnInterParameter(CThostFtdcQrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter, int requestId)
    {
        return StandardInterop.ReqQrySPBMAddOnInterParameter(Handle, ref qrySPBMAddOnInterParameter, requestId);
    }

    public int ReqQryRCAMSCombProductInfo(CThostFtdcQryRCAMSCombProductInfoField qryRCAMSCombProductInfo, int requestId)
    {
        return StandardInterop.ReqQryRCAMSCombProductInfo(Handle, ref qryRCAMSCombProductInfo, requestId);
    }

    public int ReqQryRCAMSInstrParameter(CThostFtdcQryRCAMSInstrParameterField qryRCAMSInstrParameter, int requestId)
    {
        return StandardInterop.ReqQryRCAMSInstrParameter(Handle, ref qryRCAMSInstrParameter, requestId);
    }

    public int ReqQryRCAMSIntraParameter(CThostFtdcQryRCAMSIntraParameterField qryRCAMSIntraParameter, int requestId)
    {
        return StandardInterop.ReqQryRCAMSIntraParameter(Handle, ref qryRCAMSIntraParameter, requestId);
    }

    public int ReqQryRCAMSInterParameter(CThostFtdcQryRCAMSInterParameterField qryRCAMSInterParameter, int requestId)
    {
        return StandardInterop.ReqQryRCAMSInterParameter(Handle, ref qryRCAMSInterParameter, requestId);
    }

    public int ReqQryRCAMSShortOptAdjustParam(CThostFtdcQryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam, int requestId)
    {
        return StandardInterop.ReqQryRCAMSShortOptAdjustParam(Handle, ref qryRCAMSShortOptAdjustParam, requestId);
    }

    public int ReqQryRCAMSInvestorCombPosition(CThostFtdcQryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition, int requestId)
    {
        return StandardInterop.ReqQryRCAMSInvestorCombPosition(Handle, ref qryRCAMSInvestorCombPosition, requestId);
    }

    public int ReqQryInvestorProdRCAMSMargin(CThostFtdcQryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin, int requestId)
    {
        return StandardInterop.ReqQryInvestorProdRCAMSMargin(Handle, ref qryInvestorProdRCAMSMargin, requestId);
    }

    public int ReqQryRULEInstrParameter(CThostFtdcQryRULEInstrParameterField qryRULEInstrParameter, int requestId)
    {
        return StandardInterop.ReqQryRULEInstrParameter(Handle, ref qryRULEInstrParameter, requestId);
    }

    public int ReqQryRULEIntraParameter(CThostFtdcQryRULEIntraParameterField qryRULEIntraParameter, int requestId)
    {
        return StandardInterop.ReqQryRULEIntraParameter(Handle, ref qryRULEIntraParameter, requestId);
    }

    public int ReqQryRULEInterParameter(CThostFtdcQryRULEInterParameterField qryRULEInterParameter, int requestId)
    {
        return StandardInterop.ReqQryRULEInterParameter(Handle, ref qryRULEInterParameter, requestId);
    }

    public int ReqQryInvestorProdRULEMargin(CThostFtdcQryInvestorProdRULEMarginField qryInvestorProdRULEMargin, int requestId)
    {
        return StandardInterop.ReqQryInvestorProdRULEMargin(Handle, ref qryInvestorProdRULEMargin, requestId);
    }

    public int ReqQryInvestorPortfSetting(CThostFtdcQryInvestorPortfSettingField qryInvestorPortfSetting, int requestId)
    {
        return StandardInterop.ReqQryInvestorPortfSetting(Handle, ref qryInvestorPortfSetting, requestId);
    }

    public int ReqQryInvestorInfoCommRec(CThostFtdcQryInvestorInfoCommRecField qryInvestorInfoCommRec, int requestId)
    {
        return StandardInterop.ReqQryInvestorInfoCommRec(Handle, ref qryInvestorInfoCommRec, requestId);
    }

    public int ReqQryCombLeg(CThostFtdcQryCombLegField qryCombLeg, int requestId)
    {
        return StandardInterop.ReqQryCombLeg(Handle, ref qryCombLeg, requestId);
    }

    public int ReqOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, int requestId)
    {
        return StandardInterop.ReqOffsetSetting(Handle, ref inputOffsetSetting, requestId);
    }

    public int ReqCancelOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, int requestId)
    {
        return StandardInterop.ReqCancelOffsetSetting(Handle, ref inputOffsetSetting, requestId);
    }

    public int ReqQryOffsetSetting(CThostFtdcQryOffsetSettingField qryOffsetSetting, int requestId)
    {
        return StandardInterop.ReqQryOffsetSetting(Handle, ref qryOffsetSetting, requestId);
    }

    public void SubscribeFrontConnected(Interop.OnFrontConnectedHandler onFrontConnectedEvent)
    {
        StandardInterop.SubscribeFrontConnected(Handle, onFrontConnectedEvent);
    }

    public void SubscribeFrontDisconnected(Interop.OnFrontDisconnectedHandler onFrontDisconnectedEvent)
    {
        StandardInterop.SubscribeFrontDisconnected(Handle, onFrontDisconnectedEvent);
    }

    public void SubscribeHeartBeatWarning(Interop.OnHeartBeatWarningHandler onHeartBeatWarningEvent)
    {
        StandardInterop.SubscribeHeartBeatWarning(Handle, onHeartBeatWarningEvent);
    }

    public void SubscribeRspErrorHandler(Interop.OnRspErrorHandler onRspErrorEvent)
    {
        StandardInterop.SubscribeRspErrorHandler(Handle, onRspErrorEvent);
    }

    public void SubscribeRspHandler(Interop.OnRspHandler onRspEvent)
    {
        StandardInterop.SubscribeRspHandler(Handle, onRspEvent);
    }

    public void SubscribeRspQryHandler(Interop.OnRspQryHandler onRspQryEvent)
    {
        StandardInterop.SubscribeRspQryHandler(Handle, onRspQryEvent);
    }

    public void SubscribeRtnHandler(Interop.OnRtnHandler onRtnEvent)
    {
        StandardInterop.SubscribeRtnHandler(Handle, onRtnEvent);
    }

    public void SubscribeErrRtnHandler(Interop.OnErrRtnHandler onErrRtnEvent)
    {
        StandardInterop.SubscribeErrRtnHandler(Handle, onErrRtnEvent);
    }
}
