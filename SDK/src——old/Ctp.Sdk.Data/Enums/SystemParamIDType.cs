namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个系统参数代码类型
/// </summary>
public enum SystemParamIdType : byte
{
    /// <summary>
    ///投资者代码最小长度
    /// </summary>
    InvestorIdMinLength = (byte)'1',
    /// <summary>
    ///投资者帐号代码最小长度
    /// </summary>
    AccountIdMinLength = (byte)'2',
    /// <summary>
    ///投资者开户默认登录权限
    /// </summary>
    UserRightLogon = (byte)'3',
    /// <summary>
    ///投资者交易结算单成交汇总方式
    /// </summary>
    SettlementBillTrade = (byte)'4',
    /// <summary>
    ///统一开户更新交易编码方式
    /// </summary>
    TradingCode = (byte)'5',
    /// <summary>
    ///结算是否判断存在未复核的出入金和分项资金
    /// </summary>
    CheckFund = (byte)'6',
    /// <summary>
    ///是否启用手续费模板数据权限
    /// </summary>
    CommModelRight = (byte)'7',
    /// <summary>
    ///是否启用保证金率模板数据权限
    /// </summary>
    MarginModelRight = (byte)'9',
    /// <summary>
    ///是否规范用户才能激活
    /// </summary>
    IsStandardActive = (byte)'8',
    /// <summary>
    ///上传的交易所结算文件路径
    /// </summary>
    UploadSettlementFile = (byte)'U',
    /// <summary>
    ///上报保证金监控中心文件路径
    /// </summary>
    DownloadCSRCFile = (byte)'D',
    /// <summary>
    ///生成的结算单文件路径
    /// </summary>
    SettlementBillFile = (byte)'S',
    /// <summary>
    ///证监会文件标识
    /// </summary>
    CSRCOthersFile = (byte)'C',
    /// <summary>
    ///投资者照片路径
    /// </summary>
    InvestorPhoto = (byte)'P',
    /// <summary>
    ///全结经纪公司上传文件路径
    /// </summary>
    CSRCData = (byte)'R',
    /// <summary>
    ///开户密码录入方式
    /// </summary>
    InvestorPwdModel = (byte)'I',
    /// <summary>
    ///投资者中金所结算文件下载路径
    /// </summary>
    CFFEXInvestorSettleFile = (byte)'F',
    /// <summary>
    ///投资者代码编码方式
    /// </summary>
    InvestorIdType = (byte)'a',
    /// <summary>
    ///休眠户最高权益
    /// </summary>
    FreezeMaxReMain = (byte)'r',
    /// <summary>
    ///手续费相关操作实时上场开关
    /// </summary>
    IsSync = (byte)'A',
    /// <summary>
    ///解除开仓权限限制
    /// </summary>
    RelieveOpenLimit = (byte)'O',
    /// <summary>
    ///是否规范用户才能休眠
    /// </summary>
    IsStandardFreeze = (byte)'X',
    /// <summary>
    ///郑商所是否开放所有品种套保交易
    /// </summary>
    CZCENormalProductHedge = (byte)'B',
}
