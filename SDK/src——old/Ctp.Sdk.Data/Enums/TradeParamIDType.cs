namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易系统参数代码类型
/// </summary>
public enum TradeParamIdType : byte
{
    /// <summary>
    ///系统加密算法
    /// </summary>
    EncryptionStandard = (byte)'E',
    /// <summary>
    ///系统风险算法
    /// </summary>
    RiskMode = (byte)'R',
    /// <summary>
    ///系统风险算法是否全局 0-否 1-是
    /// </summary>
    RiskModeGlobal = (byte)'G',
    /// <summary>
    ///密码加密算法
    /// </summary>
    modeEncode = (byte)'P',
    /// <summary>
    ///价格小数位数参数
    /// </summary>
    tickMode = (byte)'T',
    /// <summary>
    ///用户最大会话数
    /// </summary>
    SingleUserSessionMaxNum = (byte)'S',
    /// <summary>
    ///最大连续登录失败数
    /// </summary>
    LoginFailMaxNum = (byte)'L',
    /// <summary>
    ///是否强制认证
    /// </summary>
    IsAuthForce = (byte)'A',
    /// <summary>
    ///是否冻结证券持仓
    /// </summary>
    IsPosiFreeze = (byte)'F',
    /// <summary>
    ///是否限仓
    /// </summary>
    IsPosiLimit = (byte)'M',
    /// <summary>
    ///郑商所询价时间间隔
    /// </summary>
    ForQuoteTimeInterval = (byte)'Q',
    /// <summary>
    ///是否期货限仓
    /// </summary>
    IsFuturePosiLimit = (byte)'B',
    /// <summary>
    ///是否期货下单频率限制
    /// </summary>
    IsFutureOrderFreq = (byte)'C',
    /// <summary>
    ///行权冻结是否计算盈利
    /// </summary>
    IsExecOrderProfit = (byte)'H',
    /// <summary>
    ///银期开户是否验证开户银行卡号是否是预留银行账户
    /// </summary>
    IsCheckBankAcc = (byte)'I',
    /// <summary>
    ///弱密码最后修改日期
    /// </summary>
    PasswordDeadLine = (byte)'J',
    /// <summary>
    ///强密码校验
    /// </summary>
    IsStrongPassword = (byte)'K',
    /// <summary>
    ///自有资金质押比
    /// </summary>
    BalanceMorgage = (byte)'a',
    /// <summary>
    ///最小密码长度
    /// </summary>
    MinPwdLen = (byte)'O',
    /// <summary>
    ///IP当日最大登陆失败次数
    /// </summary>
    LoginFailMaxNumForIP = (byte)'U',
    /// <summary>
    ///密码有效期
    /// </summary>
    PasswordPeriod = (byte)'V',
}
