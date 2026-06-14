namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个接入机构状态类型
/// </summary>
public enum OrganStatusType : byte
{
    /// <summary>
    ///启用
    /// </summary>
    Ready = (byte)'0',
    /// <summary>
    ///签到
    /// </summary>
    CheckIn = (byte)'1',
    /// <summary>
    ///签退
    /// </summary>
    CheckOut = (byte)'2',
    /// <summary>
    ///对帐文件到达
    /// </summary>
    CheckFileArrived = (byte)'3',
    /// <summary>
    ///对帐
    /// </summary>
    CheckDetail = (byte)'4',
    /// <summary>
    ///日终清理
    /// </summary>
    DayEndClean = (byte)'5',
    /// <summary>
    ///注销
    /// </summary>
    Invalid = (byte)'9',
}
