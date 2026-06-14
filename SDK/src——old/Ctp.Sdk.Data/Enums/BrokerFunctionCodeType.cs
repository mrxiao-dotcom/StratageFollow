namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个经纪公司功能代码类型
/// </summary>
public enum BrokerFunctionCodeType : byte
{
    /// <summary>
    ///强制用户登出
    /// </summary>
    ForceUserLogout = (byte)'1',
    /// <summary>
    ///变更用户口令
    /// </summary>
    UserPasswordUpdate = (byte)'2',
    /// <summary>
    ///同步经纪公司数据
    /// </summary>
    SyncBrokerData = (byte)'3',
    /// <summary>
    ///批量同步经纪公司数据
    /// </summary>
    BachSyncBrokerData = (byte)'4',
    /// <summary>
    ///报单插入
    /// </summary>
    OrderInsert = (byte)'5',
    /// <summary>
    ///报单操作
    /// </summary>
    OrderAction = (byte)'6',
    /// <summary>
    ///全部查询
    /// </summary>
    AllQuery = (byte)'7',
    /// <summary>
    ///系统功能：登入/登出/修改密码等
    /// </summary>
    log = (byte)'a',
    /// <summary>
    ///基本查询：查询基础数据，如合约，交易所等常量
    /// </summary>
    BaseQry = (byte)'b',
    /// <summary>
    ///交易查询：如查成交，委托
    /// </summary>
    TradeQry = (byte)'c',
    /// <summary>
    ///交易功能：报单，撤单
    /// </summary>
    Trade = (byte)'d',
    /// <summary>
    ///银期转账
    /// </summary>
    Virement = (byte)'e',
    /// <summary>
    ///风险监控
    /// </summary>
    Risk = (byte)'f',
    /// <summary>
    ///查询/管理：查询会话，踢人等
    /// </summary>
    Session = (byte)'g',
    /// <summary>
    ///风控通知控制
    /// </summary>
    RiskNoticeCtl = (byte)'h',
    /// <summary>
    ///风控通知发送
    /// </summary>
    RiskNotice = (byte)'i',
    /// <summary>
    ///察看经纪公司资金权限
    /// </summary>
    BrokerDeposit = (byte)'j',
    /// <summary>
    ///资金查询
    /// </summary>
    QueryFund = (byte)'k',
    /// <summary>
    ///报单查询
    /// </summary>
    QueryOrder = (byte)'l',
    /// <summary>
    ///成交查询
    /// </summary>
    QueryTrade = (byte)'m',
    /// <summary>
    ///持仓查询
    /// </summary>
    QueryPosition = (byte)'n',
    /// <summary>
    ///行情查询
    /// </summary>
    QueryMarketData = (byte)'o',
    /// <summary>
    ///用户事件查询
    /// </summary>
    QueryUserEvent = (byte)'p',
    /// <summary>
    ///风险通知查询
    /// </summary>
    QueryRiskNotify = (byte)'q',
    /// <summary>
    ///出入金查询
    /// </summary>
    QueryFundChange = (byte)'r',
    /// <summary>
    ///投资者信息查询
    /// </summary>
    QueryInvestor = (byte)'s',
    /// <summary>
    ///交易编码查询
    /// </summary>
    QueryTradingCode = (byte)'t',
    /// <summary>
    ///强平
    /// </summary>
    ForceClose = (byte)'u',
    /// <summary>
    ///压力测试
    /// </summary>
    PressTest = (byte)'v',
    /// <summary>
    ///权益反算
    /// </summary>
    RemainCalc = (byte)'w',
    /// <summary>
    ///净持仓保证金指标
    /// </summary>
    NetPositionInd = (byte)'x',
    /// <summary>
    ///风险预算
    /// </summary>
    RiskPredict = (byte)'y',
    /// <summary>
    ///数据导出
    /// </summary>
    DataExport = (byte)'z',
    /// <summary>
    ///风控指标设置
    /// </summary>
    RiskTargetSetup = (byte)'A',
    /// <summary>
    ///行情预警
    /// </summary>
    MarketDataWarn = (byte)'B',
    /// <summary>
    ///业务通知查询
    /// </summary>
    QryBizNotice = (byte)'C',
    /// <summary>
    ///业务通知模板设置
    /// </summary>
    CfgBizNotice = (byte)'D',
    /// <summary>
    ///同步动态令牌
    /// </summary>
    SyncOTP = (byte)'E',
    /// <summary>
    ///发送业务通知
    /// </summary>
    SendBizNotice = (byte)'F',
    /// <summary>
    ///风险级别标准设置
    /// </summary>
    CfgRiskLevelStd = (byte)'G',
    /// <summary>
    ///交易终端应急功能
    /// </summary>
    TbCommand = (byte)'H',
    /// <summary>
    ///删除未知单
    /// </summary>
    DeleteOrder = (byte)'J',
    /// <summary>
    ///预埋报单插入
    /// </summary>
    ParkedOrderInsert = (byte)'K',
    /// <summary>
    ///预埋报单操作
    /// </summary>
    ParkedOrderAction = (byte)'L',
    /// <summary>
    ///资金不够仍允许行权
    /// </summary>
    ExecOrderNoCheck = (byte)'M',
    /// <summary>
    ///指定
    /// </summary>
    Designate = (byte)'N',
    /// <summary>
    ///证券处置
    /// </summary>
    StockDisposal = (byte)'O',
    /// <summary>
    ///席位资金预警
    /// </summary>
    BrokerDepositWarn = (byte)'Q',
    /// <summary>
    ///备兑不足预警
    /// </summary>
    CoverWarn = (byte)'S',
    /// <summary>
    ///行权试算
    /// </summary>
    PreExecOrder = (byte)'T',
    /// <summary>
    ///行权交收风险
    /// </summary>
    ExecOrderRisk = (byte)'P',
    /// <summary>
    ///持仓限额预警
    /// </summary>
    PosiLimitWarn = (byte)'U',
    /// <summary>
    ///持仓限额查询
    /// </summary>
    QryPosiLimit = (byte)'V',
    /// <summary>
    ///银期签到签退
    /// </summary>
    FBSign = (byte)'W',
    /// <summary>
    ///银期签约解约
    /// </summary>
    FBAccount = (byte)'X',
}
