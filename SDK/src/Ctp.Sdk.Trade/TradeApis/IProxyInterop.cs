using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;
using static Ctp.Sdk.Trade.Interop;

namespace Ctp.Sdk.Trade.TradeApis;

/// <summary>
/// 交易接口的多版本代理
/// </summary>
public interface IProxyInterop : IDisposable
{
    /// <summary>
    /// native的交易api实例句柄
    /// </summary>
    nint Handle { get; }

    /// <summary>
    /// 获取API的版本信息
    /// </summary>
    /// <returns></returns>
    string GetApiVersion();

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
    /// 删除接口对象本身
    /// 不再使用本接口对象时,调用该函数删除接口对象
    /// </summary>
    void Delete();

    /// <summary>
    /// 初始化
    /// 初始化运行环境,只有调用后,接口才开始工作
    /// </summary>
    void Init();

    /// <summary>
    /// 等待接口线程结束运行
    /// </summary>
    /// <returns>线程退出代码</returns>
    int Join();

    /// <summary>
    /// 注册前置机网络地址
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:17001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”17001”代表服务器端口号。
    /// </summary>
    /// <param name="frontAddress">前置机网络地址。</param>
    void RegisterFront(string frontAddress);

    /// <summary>
    /// 获取已连接的前置的信息
    /// @remark 连接成功后，可获取正确的前置地址信息
    /// @remark 登录成功后，可获取正确的前置流控信息
    /// </summary>
    /// <returns>
    /// 输出参数，用于存储获取到的前置信息，不能为空
    /// </returns>
    CThostFtdcFrontInfoField GetFrontInfo();

    /// <summary>
    /// 注册名字服务器网络地址
    /// 网络地址的格式为：“protocol://ipaddress:port”，如：”tcp://127.0.0.1:12001”。 
    /// “tcp”代表传输协议，“127.0.0.1”代表服务器地址。”12001”代表服务器端口号。
    /// RegisterNameServer优先于RegisterFront
    /// </summary>
    /// <param name="nsAddress">名字服务器网络地址。</param>
    void RegisterNameServer(string nsAddress);

    /// <summary>
    /// 注册名字服务器用户信息
    /// </summary>
    /// <param name="fensUserInfo">用户信息。</param>
    void RegisterFensUserInfo(CThostFtdcFensUserInfoField fensUserInfo);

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
    void SubscribePrivateTopic(ResumeType resumeType);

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
    void SubscribePublicTopic(ResumeType resumeType);

    /// <summary>
    /// 客户端认证请求
    /// </summary>
    /// <param name="reqAuthenticateField">客户端认证请求</param>
    /// <param name="requestId">请求Id，对应响应里的requestId，无递增规则，由用户自行维护。</param>
    /// <returns></returns>
    int ReqAuthenticate(CThostFtdcReqAuthenticateField reqAuthenticateField, int requestId);

    /// <summary>
    /// 注册用户终端信息，用于中继服务器多连接模式
    /// 需要在终端认证成功后，用户登录前调用该接口
    /// </summary>
    /// <param name="userSystemInfo">用户系统信息</param>
    /// <returns></returns>
    int RegisterUserSystemInfo(CThostFtdcUserSystemInfoField userSystemInfo);

    /// <summary>
    /// 上报用户终端信息，用于中继服务器操作员登录模式
    /// 操作员登录后，可以多次调用该接口上报客户信息
    /// </summary>
    /// <param name="userSystemInfo">用户系统信息</param>
    /// <returns></returns>
    int SubmitUserSystemInfo(CThostFtdcUserSystemInfoField userSystemInfo);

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
    /// 用户口令更新请求
    /// </summary>
    /// <param name="userPasswordUpdate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqUserPasswordUpdate(CThostFtdcUserPasswordUpdateField userPasswordUpdate, int requestId);

    /// <summary>
    /// 资金账户口令更新请求
    /// </summary>
    /// <param name="tradingAccountPasswordUpdate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqTradingAccountPasswordUpdate(CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate, int requestId);

    /// <summary>
    /// 查询用户当前支持的认证模式
    /// </summary>
    /// <param name="reqUserAuthMethod"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqUserAuthMethod(CThostFtdcReqUserAuthMethodField reqUserAuthMethod, int requestId);

    /// <summary>
    /// 用户发出获取图形验证码请求
    /// </summary>
    /// <param name="reqGenUserCaptcha"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqGenUserCaptcha(CThostFtdcReqGenUserCaptchaField reqGenUserCaptcha, int requestId);

    /// <summary>
    /// 用户发出获取短信验证码请求
    /// </summary>
    /// <param name="reqGenUserText"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqGenUserText(CThostFtdcReqGenUserTextField reqGenUserText, int requestId);

    /// <summary>
    /// 用户发出带有图片验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithCaptcha"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqUserLoginWithCaptcha(CThostFtdcReqUserLoginWithCaptchaField reqUserLoginWithCaptcha, int requestId);

    /// <summary>
    /// 用户发出带有短信验证码的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithText"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqUserLoginWithText(CThostFtdcReqUserLoginWithTextField reqUserLoginWithText, int requestId);

    /// <summary>
    /// 用户发出带有动态口令的登陆请求
    /// </summary>
    /// <param name="reqUserLoginWithOTP"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqUserLoginWithOTP(CThostFtdcReqUserLoginWithOTPField reqUserLoginWithOTP, int requestId);

    /// <summary>
    /// 报单录入请求
    /// </summary>
    /// <param name="inputOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqOrderInsert(CThostFtdcInputOrderField inputOrder, int requestId);

    /// <summary>
    /// 预埋单录入请求
    /// </summary>
    /// <param name="parkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqParkedOrderInsert(CThostFtdcParkedOrderField parkedOrder, int requestId);

    /// <summary>
    /// 预埋撤单录入请求
    /// </summary>
    /// <param name="parkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqParkedOrderAction(CThostFtdcParkedOrderActionField parkedOrderAction, int requestId);

    /// <summary>
    /// 报单操作请求
    /// </summary>
    /// <param name="inputOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqOrderAction(CThostFtdcInputOrderActionField inputOrderAction, int requestId);

    /// <summary>
    /// 查询最大报单数量请求
    /// </summary>
    /// <param name="qryMaxOrderVolume"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryMaxOrderVolume(CThostFtdcQryMaxOrderVolumeField qryMaxOrderVolume, int requestId);

    /// <summary>
    /// 投资者结算结果确认
    /// </summary>
    /// <param name="pSettlementInfoConfirm"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqSettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField pSettlementInfoConfirm, int requestId);

    /// <summary>
    /// 请求删除预埋单
    /// </summary>
    /// <param name="removeParkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqRemoveParkedOrder(CThostFtdcRemoveParkedOrderField removeParkedOrder, int requestId);

    /// <summary>
    /// 请求删除预埋撤单
    /// </summary>
    /// <param name="removeParkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqRemoveParkedOrderAction(CThostFtdcRemoveParkedOrderActionField removeParkedOrderAction, int requestId);

    /// <summary>
    /// 执行宣告录入请求
    /// </summary>
    /// <param name="inputExecOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqExecOrderInsert(CThostFtdcInputExecOrderField inputExecOrder, int requestId);

    /// <summary>
    /// 执行宣告操作请求
    /// </summary>
    /// <param name="inputExecOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqExecOrderAction(CThostFtdcInputExecOrderActionField inputExecOrderAction, int requestId);

    /// <summary>
    /// 询价录入请求
    /// </summary>
    /// <param name="inputForQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqForQuoteInsert(CThostFtdcInputForQuoteField inputForQuote, int requestId);

    /// <summary>
    /// 报价录入请求
    /// </summary>
    /// <param name="inputQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQuoteInsert(CThostFtdcInputQuoteField inputQuote, int requestId);

    /// <summary>
    /// 报价操作请求
    /// </summary>
    /// <param name="inputQuoteAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQuoteAction(CThostFtdcInputQuoteActionField inputQuoteAction, int requestId);

    /// <summary>
    /// 批量报单操作请求
    /// </summary>
    /// <param name="inputBatchOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqBatchOrderAction(CThostFtdcInputBatchOrderActionField inputBatchOrderAction, int requestId);

    /// <summary>
    /// 期权自对冲录入请求
    /// </summary>
    /// <param name="inputOptionSelfClose"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqOptionSelfCloseInsert(CThostFtdcInputOptionSelfCloseField inputOptionSelfClose, int requestId);

    /// <summary>
    /// 期权自对冲操作请求
    /// </summary>
    /// <param name="inputOptionSelfCloseAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqOptionSelfCloseAction(CThostFtdcInputOptionSelfCloseActionField inputOptionSelfCloseAction, int requestId);

    /// <summary>
    /// 申请组合录入请求
    /// </summary>
    /// <param name="inputCombAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqCombActionInsert(CThostFtdcInputCombActionField inputCombAction, int requestId);

    /// <summary>
    /// 请求查询报单
    /// </summary>
    /// <param name="qryOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryOrder(CThostFtdcQryOrderField qryOrder, int requestId);

    /// <summary>
    /// 请求查询成交
    /// </summary>
    /// <param name="qryTrade"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryTrade(CThostFtdcQryTradeField qryTrade, int requestId);

    /// <summary>
    /// 请求查询投资者持仓
    /// </summary>
    /// <param name="qryInvestorPosition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorPosition(CThostFtdcQryInvestorPositionField qryInvestorPosition, int requestId);

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryTradingAccount(CThostFtdcQryTradingAccountField qryTradingAccount, int requestId);

    /// <summary>
    /// 请求查询投资者
    /// </summary>
    /// <param name="qryInvestor"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestor(CThostFtdcQryInvestorField qryInvestor, int requestId);

    /// <summary>
    /// 请求查询交易编码
    /// </summary>
    /// <param name="qryTradingCode"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryTradingCode(CThostFtdcQryTradingCodeField qryTradingCode, int requestId);

    /// <summary>
    /// 请求查询合约保证金率
    /// </summary>
    /// <param name="qryInstrumentMarginRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInstrumentMarginRate(CThostFtdcQryInstrumentMarginRateField qryInstrumentMarginRate, int requestId);

    /// <summary>
    /// 请求查询合约手续费率
    /// </summary>
    /// <param name="qryInstrumentCommissionRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInstrumentCommissionRate(CThostFtdcQryInstrumentCommissionRateField qryInstrumentCommissionRate, int requestId);

    /// <summary>
    /// 请求查询交易所
    /// </summary>
    /// <param name="qryExchange"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryExchange(CThostFtdcQryExchangeField qryExchange, int requestId);

    /// <summary>
    /// 请求查询产品
    /// </summary>
    /// <param name="qryProduct"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryProduct(CThostFtdcQryProductField qryProduct, int requestId);

    /// <summary>
    /// 请求查询合约
    /// </summary>
    /// <param name="qryInstrument"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInstrument(CThostFtdcQryInstrumentField qryInstrument, int requestId);

    /// <summary>
    /// 请求查询行情
    /// </summary>
    /// <param name="qryDepthMarketData"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryDepthMarketData(CThostFtdcQryDepthMarketDataField qryDepthMarketData, int requestId);

    /// <summary>
    /// 请求查询投资者结算结果
    /// </summary>
    /// <param name="qrySettlementInfo"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySettlementInfo(CThostFtdcQrySettlementInfoField qrySettlementInfo, int requestId);

    /// <summary>
    /// 请求查询转帐银行
    /// </summary>
    /// <param name="qryTransferBank"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryTransferBank(CThostFtdcQryTransferBankField qryTransferBank, int requestId);

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorPositionDetail(CThostFtdcQryInvestorPositionDetailField qryInvestorPositionDetail, int requestId);

    /// <summary>
    /// 请求查询客户通知
    /// </summary>
    /// <param name="qryNotice"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryNotice(CThostFtdcQryNoticeField qryNotice, int requestId);

    /// <summary>
    /// 请求查询结算信息确认
    /// </summary>
    /// <param name="qrySettlementInfoConfirm"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySettlementInfoConfirm(CThostFtdcQrySettlementInfoConfirmField qrySettlementInfoConfirm, int requestId);

    /// <summary>
    /// 请求查询投资者持仓明细
    /// </summary>
    /// <param name="qryInvestorPositionCombineDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorPositionCombineDetail(CThostFtdcQryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail, int requestId);

    /// <summary>
    /// 请求查询保证金监管系统经纪公司资金账户密钥
    /// </summary>
    /// <param name="qryCFMMCTradingAccountKey"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryCFMMCTradingAccountKey(CThostFtdcQryCFMMCTradingAccountKeyField qryCFMMCTradingAccountKey, int requestId);

    /// <summary>
    /// 请求查询仓单折抵信息
    /// </summary>
    /// <param name="qryEWarrantOffset"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryEWarrantOffset(CThostFtdcQryEWarrantOffsetField qryEWarrantOffset, int requestId);

    /// <summary>
    /// 请求查询投资者品种/跨品种保证金
    /// </summary>
    /// <param name="qryInvestorProductGroupMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorProductGroupMargin(CThostFtdcQryInvestorProductGroupMarginField qryInvestorProductGroupMargin, int requestId);

    /// <summary>
    /// 请求查询交易所保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryExchangeMarginRate(CThostFtdcQryExchangeMarginRateField qryExchangeMarginRate, int requestId);

    /// <summary>
    /// 请求查询交易所调整保证金率
    /// </summary>
    /// <param name="qryExchangeMarginRateAdjust"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryExchangeMarginRateAdjust(CThostFtdcQryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust, int requestId);

    /// <summary>
    /// 请求查询汇率
    /// </summary>
    /// <param name="qryExchangeRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryExchangeRate(CThostFtdcQryExchangeRateField qryExchangeRate, int requestId);

    /// <summary>
    /// 请求查询二级代理操作员银期权限
    /// </summary>
    /// <param name="qrySecAgentACIdMap"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySecAgentACIdMap(CThostFtdcQrySecAgentACIdMapField qrySecAgentACIdMap, int requestId);

    /// <summary>
    /// 请求查询产品报价汇率
    /// </summary>
    /// <param name="qryProductExchRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryProductExchRate(CThostFtdcQryProductExchRateField qryProductExchRate, int requestId);

    /// <summary>
    /// 请求查询产品组
    /// </summary>
    /// <param name="qryProductGroup"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryProductGroup(CThostFtdcQryProductGroupField qryProductGroup, int requestId);

    /// <summary>
    /// 请求查询做市商合约手续费率
    /// </summary>
    /// <param name="qryMMInstrumentCommissionRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryMMInstrumentCommissionRate(CThostFtdcQryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate, int requestId);

    /// <summary>
    /// 请求查询做市商期权合约手续费
    /// </summary>
    /// <param name="qryMMOptionInstrCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryMMOptionInstrCommRate(CThostFtdcQryMMOptionInstrCommRateField qryMMOptionInstrCommRate, int requestId);

    /// <summary>
    /// 请求查询报单手续费
    /// </summary>
    /// <param name="qryInstrumentOrderCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInstrumentOrderCommRate(CThostFtdcQryInstrumentOrderCommRateField qryInstrumentOrderCommRate, int requestId);

    /// <summary>
    /// 请求查询资金账户
    /// </summary>
    /// <param name="qryTradingAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySecAgentTradingAccount(CThostFtdcQryTradingAccountField qryTradingAccount, int requestId);

    /// <summary>
    /// 请求查询二级代理商资金校验模式
    /// </summary>
    /// <param name="qrySecAgentCheckMode"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySecAgentCheckMode(CThostFtdcQrySecAgentCheckModeField qrySecAgentCheckMode, int requestId);

    /// <summary>
    /// 请求查询二级代理商信息
    /// </summary>
    /// <param name="qrySecAgentTradeInfo"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySecAgentTradeInfo(CThostFtdcQrySecAgentTradeInfoField qrySecAgentTradeInfo, int requestId);

    /// <summary>
    /// 请求查询期权交易成本
    /// </summary>
    /// <param name="qryOptionInstrTradeCost"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryOptionInstrTradeCost(CThostFtdcQryOptionInstrTradeCostField qryOptionInstrTradeCost, int requestId);

    /// <summary>
    /// 请求查询期权合约手续费
    /// </summary>
    /// <param name="qryOptionInstrCommRate"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryOptionInstrCommRate(CThostFtdcQryOptionInstrCommRateField qryOptionInstrCommRate, int requestId);

    /// <summary>
    /// 请求查询执行宣告
    /// </summary>
    /// <param name="qryExecOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryExecOrder(CThostFtdcQryExecOrderField qryExecOrder, int requestId);

    /// <summary>
    /// 请求查询询价
    /// </summary>
    /// <param name="qryForQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryForQuote(CThostFtdcQryForQuoteField qryForQuote, int requestId);

    /// <summary>
    /// 请求查询报价
    /// </summary>
    /// <param name="qryQuote"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryQuote(CThostFtdcQryQuoteField qryQuote, int requestId);

    /// <summary>
    /// 请求查询期权自对冲
    /// </summary>
    /// <param name="qryOptionSelfClose"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryOptionSelfClose(CThostFtdcQryOptionSelfCloseField qryOptionSelfClose, int requestId);

    /// <summary>
    /// 请求查询投资单元
    /// </summary>
    /// <param name="qryInvestUnit"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestUnit(CThostFtdcQryInvestUnitField qryInvestUnit, int requestId);

    /// <summary>
    /// 请求查询组合合约安全系数
    /// </summary>
    /// <param name="qryCombInstrumentGuard"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryCombInstrumentGuard(CThostFtdcQryCombInstrumentGuardField qryCombInstrumentGuard, int requestId);

    /// <summary>
    /// 请求查询申请组合
    /// </summary>
    /// <param name="qryCombAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryCombAction(CThostFtdcQryCombActionField qryCombAction, int requestId);

    /// <summary>
    /// 请求查询转帐流水
    /// </summary>
    /// <param name="qryTransferSerial"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryTransferSerial(CThostFtdcQryTransferSerialField qryTransferSerial, int requestId);

    /// <summary>
    /// 请求查询银期签约关系
    /// </summary>
    /// <param name="qryAccountregister"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryAccountregister(CThostFtdcQryAccountregisterField qryAccountregister, int requestId);

    /// <summary>
    /// 请求查询签约银行
    /// </summary>
    /// <param name="qryContractBank"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryContractBank(CThostFtdcQryContractBankField qryContractBank, int requestId);

    /// <summary>
    /// 请求查询预埋单
    /// </summary>
    /// <param name="qryParkedOrder"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryParkedOrder(CThostFtdcQryParkedOrderField qryParkedOrder, int requestId);

    /// <summary>
    /// 请求查询预埋撤单
    /// </summary>
    /// <param name="qryParkedOrderAction"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryParkedOrderAction(CThostFtdcQryParkedOrderActionField qryParkedOrderAction, int requestId);

    /// <summary>
    /// 请求查询交易通知
    /// </summary>
    /// <param name="qryTradingNotice"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryTradingNotice(CThostFtdcQryTradingNoticeField qryTradingNotice, int requestId);

    /// <summary>
    /// 请求查询经纪公司交易参数
    /// </summary>
    /// <param name="qryBrokerTradingParams"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryBrokerTradingParams(CThostFtdcQryBrokerTradingParamsField qryBrokerTradingParams, int requestId);

    /// <summary>
    /// 请求查询经纪公司交易算法
    /// </summary>
    /// <param name="qryBrokerTradingAlgos"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryBrokerTradingAlgos(CThostFtdcQryBrokerTradingAlgosField qryBrokerTradingAlgos, int requestId);

    /// <summary>
    /// 请求查询监控中心用户令牌
    /// </summary>
    /// <param name="queryCFMMCTradingAccountToken"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQueryCFMMCTradingAccountToken(CThostFtdcQueryCFMMCTradingAccountTokenField queryCFMMCTradingAccountToken, int requestId);

    /// <summary>
    /// 期货发起银行资金转期货请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqFromBankToFutureByFuture(CThostFtdcReqTransferField reqTransfer, int requestId);

    /// <summary>
    /// 期货发起期货资金转银行请求
    /// </summary>
    /// <param name="reqTransfer"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqFromFutureToBankByFuture(CThostFtdcReqTransferField reqTransfer, int requestId);

    /// <summary>
    /// 期货发起查询银行余额请求
    /// </summary>
    /// <param name="reqQueryAccount"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQueryBankAccountMoneyByFuture(CThostFtdcReqQueryAccountField reqQueryAccount, int requestId);

    /// <summary>
    /// 请求组合优惠比例
    /// </summary>
    /// <param name="qryCombPromotionParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryCombPromotionParam(CThostFtdcQryCombPromotionParamField qryCombPromotionParam, int requestId);

    /// <summary>
    /// 请求查询分类合约
    /// </summary>
    /// <param name="qryClassifiedInstrument"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryClassifiedInstrument(CThostFtdcQryClassifiedInstrumentField qryClassifiedInstrument, int requestId);

    /// <summary>
    /// 投资者风险结算持仓查询
    /// </summary>
    /// <param name="qryRiskSettleInvstPosition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRiskSettleInvstPosition(CThostFtdcQryRiskSettleInvstPositionField qryRiskSettleInvstPosition, int requestId);

    /// <summary>
    /// 风险结算产品查询
    /// </summary>
    /// <param name="qryRiskSettleProductStatus"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRiskSettleProductStatus(CThostFtdcQryRiskSettleProductStatusField qryRiskSettleProductStatus, int requestId);

    /// <summary>
    /// SPBM期货合约参数查询
    /// </summary>
    /// <param name="qrySPBMFutureParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
	int ReqQrySPBMFutureParameter(CThostFtdcQrySPBMFutureParameterField qrySPBMFutureParameter, int requestId);

    /// <summary>
    /// SPBM期权合约参数查询
    /// </summary>
    /// <param name="qrySPBMOptionParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPBMOptionParameter(CThostFtdcQrySPBMOptionParameterField qrySPBMOptionParameter, int requestId);

    /// <summary>
    /// SPBM品种内对锁仓折扣参数查询
    /// </summary>
    /// <param name="qrySPBMIntraParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPBMIntraParameter(CThostFtdcQrySPBMIntraParameterField qrySPBMIntraParameter, int requestId);

    /// <summary>
    /// SPBM跨品种抵扣参数查询
    /// </summary>
    /// <param name="qrySPBMInterParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPBMInterParameter(CThostFtdcQrySPBMInterParameterField qrySPBMInterParameter, int requestId);

    /// <summary>
    /// SPBM组合保证金套餐查询
    /// </summary>
    /// <param name="qrySPBMPortfDefinition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPBMPortfDefinition(CThostFtdcQrySPBMPortfDefinitionField qrySPBMPortfDefinition, int requestId);

    /// <summary>
    /// 投资者SPBM套餐选择查询
    /// </summary>
    /// <param name="qrySPBMInvestorPortfDef"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPBMInvestorPortfDef(CThostFtdcQrySPBMInvestorPortfDefField qrySPBMInvestorPortfDef, int requestId);

    /// <summary>
    /// 投资者新型组合保证金系数查询
    /// </summary>
    /// <param name="qryInvestorPortfMarginRatio"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorPortfMarginRatio(CThostFtdcQryInvestorPortfMarginRatioField qryInvestorPortfMarginRatio, int requestId);

    /// <summary>
    /// 投资者产品SPBM明细查询
    /// </summary>
    /// <param name="qryInvestorProdSPBMDetail"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorProdSPBMDetail(CThostFtdcQryInvestorProdSPBMDetailField qryInvestorProdSPBMDetail, int requestId);

    /// <summary>
    /// 投资者商品组SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommoditySPMMMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorCommoditySPMMMargin(CThostFtdcQryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin, int requestId);

    /// <summary>
    /// 投资者商品群SPMM记录查询
    /// </summary>
    /// <param name="qryInvestorCommodityGroupSPMMMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorCommodityGroupSPMMMargin(CThostFtdcQryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin, int requestId);

    /// <summary>
    /// SPMM合约参数查询
    /// </summary>
    /// <param name="qrySPMMInstParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPMMInstParam(CThostFtdcQrySPMMInstParamField qrySPMMInstParam, int requestId);

    /// <summary>
    /// SPMM产品参数查询
    /// </summary>
    /// <param name="qrySPMMProductParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPMMProductParam(CThostFtdcQrySPMMProductParamField qrySPMMProductParam, int requestId);

    /// <summary>
    /// SPBM附加跨品种抵扣参数查询
    /// </summary>
    /// <param name="qrySPBMAddOnInterParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQrySPBMAddOnInterParameter(CThostFtdcQrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter, int requestId);

    /// <summary>
    /// RCAMS产品组合信息查询
    /// </summary>
    /// <param name="qryRCAMSCombProductInfo"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRCAMSCombProductInfo(CThostFtdcQryRCAMSCombProductInfoField qryRCAMSCombProductInfo, int requestId);

    /// <summary>
    /// RCAMS同合约风险对冲参数查询
    /// </summary>
    /// <param name="qryRCAMSInstrParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRCAMSInstrParameter(CThostFtdcQryRCAMSInstrParameterField qryRCAMSInstrParameter, int requestId);

    /// <summary>
    /// RCAMS品种内风险对冲参数查询
    /// </summary>
    /// <param name="qryRCAMSIntraParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRCAMSIntraParameter(CThostFtdcQryRCAMSIntraParameterField qryRCAMSIntraParameter, int requestId);

    /// <summary>
    /// RCAMS跨品种风险折抵参数查询
    /// </summary>
    /// <param name="qryRCAMSInterParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRCAMSInterParameter(CThostFtdcQryRCAMSInterParameterField qryRCAMSInterParameter, int requestId);

    /// <summary>
    /// RCAMS空头期权风险调整参数查询
    /// </summary>
    /// <param name="qryRCAMSShortOptAdjustParam"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRCAMSShortOptAdjustParam(CThostFtdcQryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam, int requestId);

    /// <summary>
    /// RCAMS策略组合持仓查询
    /// </summary>
    /// <param name="qryRCAMSInvestorCombPosition"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRCAMSInvestorCombPosition(CThostFtdcQryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition, int requestId);

    /// <summary>
    /// 投资者品种RCAMS保证金查询
    /// </summary>
    /// <param name="qryInvestorProdRCAMSMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorProdRCAMSMargin(CThostFtdcQryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin, int requestId);

    /// <summary>
    /// RULE合约保证金参数查询
    /// </summary>
    /// <param name="qryRULEInstrParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRULEInstrParameter(CThostFtdcQryRULEInstrParameterField qryRULEInstrParameter, int requestId);

    /// <summary>
    /// RULE品种内对锁仓折扣参数查询
    /// </summary>
    /// <param name="qryRULEIntraParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRULEIntraParameter(CThostFtdcQryRULEIntraParameterField qryRULEIntraParameter, int requestId);

    /// <summary>
    /// RULE跨品种抵扣参数查询
    /// </summary>
    /// <param name="qryRULEInterParameter"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryRULEInterParameter(CThostFtdcQryRULEInterParameterField qryRULEInterParameter, int requestId);

    /// <summary>
    /// 投资者产品RULE保证金查询
    /// </summary>
    /// <param name="qryInvestorProdRULEMargin"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorProdRULEMargin(CThostFtdcQryInvestorProdRULEMarginField qryInvestorProdRULEMargin, int requestId);

    /// <summary>
    /// 投资者新型组合保证金开关查询
    /// </summary>
    /// <param name="qryInvestorPortfSetting"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorPortfSetting(CThostFtdcQryInvestorPortfSettingField qryInvestorPortfSetting, int requestId);

    /// <summary>
    /// 投资者申报费阶梯收取记录查询
    /// </summary>
    /// <param name="qryInvestorInfoCommRec"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryInvestorInfoCommRec(CThostFtdcQryInvestorInfoCommRecField qryInvestorInfoCommRec, int requestId);

    /// <summary>
    /// 组合腿信息查询
    /// </summary>
    /// <param name="qryCombLeg"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryCombLeg(CThostFtdcQryCombLegField qryCombLeg, int requestId);

    /// <summary>
    /// 对冲设置请求
    /// </summary>
    /// <param name="inputOffsetSetting"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, int requestId);

    /// <summary>
    /// 对冲设置撤销请求
    /// </summary>
    /// <param name="inputOffsetSetting"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqCancelOffsetSetting(CThostFtdcInputOffsetSettingField inputOffsetSetting, int requestId);

    /// <summary>
    /// 投资者对冲设置查询
    /// </summary>
    /// <param name="qryOffsetSetting"></param>
    /// <param name="requestId"></param>
    /// <returns></returns>
    int ReqQryOffsetSetting(CThostFtdcQryOffsetSettingField qryOffsetSetting, int requestId);

    /// <summary>
    ///当客户端与交易后台建立起通信连接时（还未登录前），该方法被调用。
    /// </summary>
    void SubscribeFrontConnected(OnFrontConnectedHandler onFrontConnectedEvent);

    /// <summary>
    /// 当客户端与交易后台通信连接断开时，该方法被调用。当发生这个情况后，API会自动重新连接，客户端可不做处理。
    /// </summary>
    void SubscribeFrontDisconnected(OnFrontDisconnectedHandler onFrontDisconnectedEvent);

    /// <summary>
    /// 心跳超时警告。当长时间未收到报文时，该方法被调用。
    /// </summary>
    void SubscribeHeartBeatWarning(OnHeartBeatWarningHandler onHeartBeatWarningEvent);

    /// <summary>
    /// OnRspErr的响应事件
    /// </summary>
    void SubscribeRspErrorHandler(OnRspErrorHandler onRspErrorEvent);

    /// <summary>
    /// OnRsp的响应事件
    /// </summary>
    void SubscribeRspHandler(OnRspHandler onRspEvent);

    /// <summary>
    /// OnRspQry的响应事件
    /// </summary>
    /// <param name="onRspQryEvent"></param>
    /// <returns></returns>
    void SubscribeRspQryHandler(OnRspQryHandler onRspQryEvent);

    /// <summary>
    /// OnRtn的响应事件
    /// </summary>
    /// <param name="onRtnEvent"></param>
    /// <returns></returns>
    void SubscribeRtnHandler(OnRtnHandler onRtnEvent);

    /// <summary>
    /// OnErrRtn的响应事件
    /// </summary>
    /// <param name="onErrRtnEvent"></param>
    /// <returns></returns>
    void SubscribeErrRtnHandler(OnErrRtnHandler onErrRtnEvent);
}
