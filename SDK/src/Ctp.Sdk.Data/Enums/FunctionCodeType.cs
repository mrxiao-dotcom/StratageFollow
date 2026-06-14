namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个功能代码类型
/// </summary>
public enum FunctionCodeType : byte
{
    /// <summary>
    ///数据异步化
    /// </summary>
    DataAsync = (byte)'1',
    /// <summary>
    ///强制用户登出
    /// </summary>
    ForceUserLogout = (byte)'2',
    /// <summary>
    ///变更管理用户口令
    /// </summary>
    UserPasswordUpdate = (byte)'3',
    /// <summary>
    ///变更经纪公司口令
    /// </summary>
    BrokerPasswordUpdate = (byte)'4',
    /// <summary>
    ///变更投资者口令
    /// </summary>
    InvestorPasswordUpdate = (byte)'5',
    /// <summary>
    ///报单插入
    /// </summary>
    OrderInsert = (byte)'6',
    /// <summary>
    ///报单操作
    /// </summary>
    OrderAction = (byte)'7',
    /// <summary>
    ///同步系统数据
    /// </summary>
    SyncSystemData = (byte)'8',
    /// <summary>
    ///同步经纪公司数据
    /// </summary>
    SyncBrokerData = (byte)'9',
    /// <summary>
    ///批量同步经纪公司数据
    /// </summary>
    BachSyncBrokerData = (byte)'A',
    /// <summary>
    ///超级查询
    /// </summary>
    SuperQuery = (byte)'B',
    /// <summary>
    ///预埋报单插入
    /// </summary>
    ParkedOrderInsert = (byte)'C',
    /// <summary>
    ///预埋报单操作
    /// </summary>
    ParkedOrderAction = (byte)'D',
    /// <summary>
    ///同步动态令牌
    /// </summary>
    SyncOTP = (byte)'E',
    /// <summary>
    ///删除未知单
    /// </summary>
    DeleteOrder = (byte)'F',
}
