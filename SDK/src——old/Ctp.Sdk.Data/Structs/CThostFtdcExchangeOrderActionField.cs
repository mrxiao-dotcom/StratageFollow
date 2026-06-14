using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所报单操作
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeOrderActionField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string OrderSysId;
    ///<summary>
    ///操作标志
    ///</summary>
    public ActionFlagType ActionFlag;
    ///<summary>
    ///价格
    ///</summary>
    public double LimitPrice;
    ///<summary>
    ///数量变化
    ///</summary>
    public int VolumeChange;
    ///<summary>
    ///操作日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ActionDate;
    ///<summary>
    ///操作时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ActionTime;
    ///<summary>
    ///交易所交易员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string TraderId;
    ///<summary>
    ///安装编号
    ///</summary>
    public int InstallId;
    ///<summary>
    ///本地报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string OrderLocalId;
    ///<summary>
    ///操作本地编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string ActionLocalId;
    ///<summary>
    ///会员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ParticipantId;
    ///<summary>
    ///客户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClientId;
    ///<summary>
    ///业务单元
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string BusinessUnit;
    ///<summary>
    ///报单操作状态
    ///</summary>
    public OrderActionStatusType OrderActionStatus;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///营业部编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string BranchId;
    /// <summary>
    /// 保留的无效字段(IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///Mac地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MacAddress;
    ///<summary>
    ///IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string IPAddress;
}
