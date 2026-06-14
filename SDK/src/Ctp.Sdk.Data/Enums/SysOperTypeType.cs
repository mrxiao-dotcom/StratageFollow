namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个系统日志操作类型类型
/// </summary>
public enum SysOperTypeType : byte
{
    /// <summary>
    ///修改操作员密码
    /// </summary>
    UpdatePassword = (byte)'0',
    /// <summary>
    ///操作员组织架构关系
    /// </summary>
    UserDepartment = (byte)'1',
    /// <summary>
    ///角色管理
    /// </summary>
    RoleManager = (byte)'2',
    /// <summary>
    ///角色功能设置
    /// </summary>
    RoleFunction = (byte)'3',
    /// <summary>
    ///基础参数设置
    /// </summary>
    BaseParam = (byte)'4',
    /// <summary>
    ///设置操作员
    /// </summary>
    SetUserId = (byte)'5',
    /// <summary>
    ///用户角色设置
    /// </summary>
    SetUserRole = (byte)'6',
    /// <summary>
    ///用户IP限制
    /// </summary>
    UserIpRestriction = (byte)'7',
    /// <summary>
    ///组织架构管理
    /// </summary>
    DepartmentManager = (byte)'8',
    /// <summary>
    ///组织架构向查询分类复制
    /// </summary>
    DepartmentCopy = (byte)'9',
    /// <summary>
    ///交易编码管理
    /// </summary>
    Tradingcode = (byte)'A',
    /// <summary>
    ///投资者状态维护
    /// </summary>
    InvestorStatus = (byte)'B',
    /// <summary>
    ///投资者权限管理
    /// </summary>
    InvestorAuthority = (byte)'C',
    /// <summary>
    ///属性设置
    /// </summary>
    PropertySet = (byte)'D',
    /// <summary>
    ///重置投资者密码
    /// </summary>
    ReSetInvestorPasswd = (byte)'E',
    /// <summary>
    ///投资者个性信息维护
    /// </summary>
    InvestorPersonalityInfo = (byte)'F',
}
