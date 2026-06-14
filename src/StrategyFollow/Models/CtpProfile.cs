using CommunityToolkit.Mvvm.ComponentModel;

namespace StrategyFollow.Models;

/// <summary>
/// CTP 连接配置组，支持多组配置切换
/// </summary>
public partial class CtpProfile : ObservableObject
{
    [ObservableProperty]
    private int _id;

    /// <summary>
    /// 配置组名称（如：SimNow 7x24、我的实盘等）
    /// </summary>
    [ObservableProperty]
    private string _name = string.Empty;

    /// <summary>
    /// 是否为默认选中配置
    /// </summary>
    [ObservableProperty]
    private bool _isDefault;

    /// <summary>
    /// BrokerID
    /// </summary>
    [ObservableProperty]
    private string _brokerId = "9999";

    /// <summary>
    /// 交易账号
    /// </summary>
    [ObservableProperty]
    private string _userId = string.Empty;

    /// <summary>
    /// 交易密码（加密存储）
    /// </summary>
    [ObservableProperty]
    private string _password = string.Empty;

    /// <summary>
    /// AppID
    /// </summary>
    [ObservableProperty]
    private string _appId = "simnow_client_test";

    /// <summary>
    /// 认证码
    /// </summary>
    [ObservableProperty]
    private string _authCode = string.Empty;

    /// <summary>
    /// 用户产品信息
    /// </summary>
    [ObservableProperty]
    private string _userProductInfo = string.Empty;

    /// <summary>
    /// 交易服务器地址
    /// </summary>
    [ObservableProperty]
    private string _tradeAddress = "tcp://218.202.237.33:10202";

    /// <summary>
    /// 行情服务器地址
    /// </summary>
    [ObservableProperty]
    private string _mdAddress = "tcp://218.202.237.33:10203";

    /// <summary>
    /// 创建时间
    /// </summary>
    [ObservableProperty]
    private DateTime _createdAt = DateTime.Now;

    /// <summary>
    /// 最后更新时间
    /// </summary>
    [ObservableProperty]
    private DateTime? _updatedAt;

    /// <summary>
    /// 备注
    /// </summary>
    [ObservableProperty]
    private string? _remark;
}

/// <summary>
/// 连接状态
/// </summary>
public class ConnectionStatus
{
    public bool IsTradeConnected { get; set; }
    public bool IsMarketConnected { get; set; }
    public string? LastError { get; set; }
    public DateTime? LastConnectedAt { get; set; }
}
