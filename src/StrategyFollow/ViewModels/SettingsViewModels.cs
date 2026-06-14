using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using StrategyFollow.Models;
using StrategyFollow.Services.Config;
using StrategyFollow.Services.Ctp;
using StrategyFollow.Services.Api;
using Trade.Client.Core;

namespace StrategyFollow.ViewModels;

public partial class CtpConfigViewModel : ObservableObject
{
    private readonly ILogger<CtpConfigViewModel> _logger;
    private readonly ILoggerFactory _loggerFactory;
    private readonly CtpProfileService _profileService;
    private readonly CtpProfileManager _profileManager;

    [ObservableProperty]
    private ObservableCollection<CtpProfile> _profiles = new();

    [ObservableProperty]
    private CtpProfile? _selectedProfile;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isConnecting;

    [ObservableProperty]
    private bool _isConnectedTrade;

    [ObservableProperty]
    private bool _isConnectedMarket;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private bool _isNewProfile;

    [ObservableProperty]
    private CtpProfile? _editingProfile;

    public event EventHandler? ConfigSaved;

    public CtpConfigViewModel(
        ILogger<CtpConfigViewModel> logger,
        ILoggerFactory loggerFactory,
        CtpProfileService profileService,
        CtpProfileManager profileManager)
    {
        _logger = logger;
        _loggerFactory = loggerFactory;
        _profileService = profileService;
        _profileManager = profileManager;

        // 订阅连接状态变化
        _profileManager.OnConnectionStatusChanged += (_, status) =>
        {
            IsConnectedTrade = status.IsTradeConnected;
            IsConnectedMarket = status.IsMarketConnected;
        };
    }

    public async Task LoadAsync()
    {
        System.Diagnostics.Debug.WriteLine($"[DEBUG] LoadAsync called");
        try
        {
            var profiles = await _profileService.GetAllProfilesAsync();
            System.Diagnostics.Debug.WriteLine($"[DEBUG] Loaded {profiles.Count} profiles");

            // 如果没有配置，自动创建两个 SimNow 配置
            if (profiles.Count == 0)
            {
                var simnow7x24 = new CtpProfile
                {
                    Name = "SimNow 7x24",
                    BrokerId = "9999",
                    AppId = "simnow_client_test",
                    AuthCode = "0000000000000000",
                    UserProductInfo = "CTPApp",
                    TradeAddress = "tcp://218.202.237.33:10202",
                    MdAddress = "tcp://218.202.237.33:10203",
                    IsDefault = true
                };
                simnow7x24.Id = await _profileService.SaveProfileAsync(simnow7x24);

                var simnowNormal = new CtpProfile
                {
                    Name = "SimNow 普通",
                    BrokerId = "9999",
                    AppId = "simnow_client_test",
                    AuthCode = "0000000000000000",
                    UserProductInfo = "CTPApp",
                    TradeAddress = "tcp://180.168.146.187:10131",
                    MdAddress = "tcp://180.168.146.187:10211"
                };
                simnowNormal.Id = await _profileService.SaveProfileAsync(simnowNormal);

                profiles.Add(simnow7x24);
                profiles.Add(simnowNormal);

                _logger.LogInformation("已自动创建两个 SimNow 配置");
            }

            Profiles = new ObservableCollection<CtpProfile>(profiles);

            // 自动选中默认配置
            var defaultProfile = profiles.FirstOrDefault(p => p.IsDefault) ?? profiles.FirstOrDefault();
            if (defaultProfile != null)
            {
                SelectedProfile = defaultProfile;
                UpdateConnectionStatus();
            }

            StatusMessage = $"已加载 {Profiles.Count} 个配置";
        }
        catch (Exception ex)
        {
            StatusMessage = $"加载失败: {ex.Message}";
            _logger.LogError(ex, "加载CTP配置失败");
        }
    }

    private void UpdateConnectionStatus()
    {
        if (SelectedProfile == null) return;

        // 检查当前连接的配置文件是否匹配
        var current = _profileManager.CurrentProfile;
        if (current != null && current.Id == SelectedProfile.Id)
        {
            IsConnectedTrade = _profileManager.CurrentStatus.IsTradeConnected;
            IsConnectedMarket = _profileManager.CurrentStatus.IsMarketConnected;
        }
        else
        {
            IsConnectedTrade = false;
            IsConnectedMarket = false;
        }
    }

    [RelayCommand]
    private async Task AddProfile()
    {
        System.Diagnostics.Debug.WriteLine($"[DEBUG] AddProfile called, Profiles.Count = {Profiles.Count}");
        
        var newProfile = new CtpProfile
        {
            Name = $"新配置 {Profiles.Count + 1}",
            BrokerId = "9999",
            AppId = "simnow_client_test",
            TradeAddress = "tcp://218.202.237.33:10202",
            MdAddress = "tcp://218.202.237.33:10203"
        };

        newProfile.Id = await _profileService.SaveProfileAsync(newProfile);
        System.Diagnostics.Debug.WriteLine($"[DEBUG] Saved new profile with Id = {newProfile.Id}");
        
        Profiles.Add(newProfile);
        SelectedProfile = newProfile;
        
        System.Diagnostics.Debug.WriteLine($"[DEBUG] SelectedProfile set to: {SelectedProfile?.Name}");

        // 进入编辑模式
        EditingProfile = newProfile;
        IsNewProfile = true;
        IsEditMode = true;
        
        System.Diagnostics.Debug.WriteLine($"[DEBUG] IsEditMode = {IsEditMode}, IsNewProfile = {IsNewProfile}, EditingProfile = {EditingProfile?.Name}");

        StatusMessage = "已创建新配置，请填写完整信息后保存";
    }

    [RelayCommand]
    private void EditProfile()
    {
        System.Diagnostics.Debug.WriteLine($"[DEBUG] EditProfile called, SelectedProfile = {SelectedProfile?.Name}");
        if (SelectedProfile == null) return;

        // 进入编辑模式，直接在右侧面板编辑所有字段
        EditingProfile = SelectedProfile;
        IsNewProfile = false;
        IsEditMode = true;
        
        System.Diagnostics.Debug.WriteLine($"[DEBUG] IsEditMode = {IsEditMode}, EditingProfile = {EditingProfile?.Name}");

        StatusMessage = $"正在编辑「{SelectedProfile.Name}」";
    }

    [RelayCommand]
    private async Task SaveProfile()
    {
        System.Diagnostics.Debug.WriteLine($"[DEBUG] SaveProfile called, EditingProfile = {EditingProfile?.Name}");
        if (EditingProfile == null) return;

        try
        {
            System.Diagnostics.Debug.WriteLine($"[DEBUG] Before save - SelectedProfile = {SelectedProfile?.Name}, EditingProfile = {EditingProfile?.Name}");

            // 同步编辑内容到 SelectedProfile
            SelectedProfile = EditingProfile;

            System.Diagnostics.Debug.WriteLine($"[DEBUG] After assignment - SelectedProfile = {SelectedProfile?.Name}");

            await _profileService.SaveProfileAsync(SelectedProfile);

            System.Diagnostics.Debug.WriteLine($"[DEBUG] Saved to database");

            // 退出编辑模式
            IsEditMode = false;
            IsNewProfile = false;
            EditingProfile = null;

            System.Diagnostics.Debug.WriteLine($"[DEBUG] Exited edit mode");

            // 刷新列表以显示更新后的名称
            var temp = Profiles.ToList();
            Profiles = new ObservableCollection<CtpProfile>(temp);

            StatusMessage = "配置已保存";
            ConfigSaved?.Invoke(this, EventArgs.Empty);
            _logger.LogInformation("CTP配置组 {Name} 已保存", SelectedProfile.Name);
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败: {ex.Message}";
            _logger.LogError(ex, "保存CTP配置失败");
        }
    }

    [RelayCommand]
    private void CancelEdit()
    {
        if (IsNewProfile && SelectedProfile != null)
        {
            // 如果是新建的，删除它
            var newProfile = SelectedProfile;
            SelectedProfile = Profiles.FirstOrDefault();
            Profiles.Remove(newProfile);
            _profileService.DeleteProfileAsync(newProfile.Id).Wait();
        }

        IsEditMode = false;
        IsNewProfile = false;
        EditingProfile = null;
        StatusMessage = "已取消编辑";
    }

    [RelayCommand]
    private async Task DeleteProfile()
    {
        if (SelectedProfile == null) return;

        var name = SelectedProfile.Name;

        await _profileService.DeleteProfileAsync(SelectedProfile.Id);
        Profiles.Remove(SelectedProfile);
        SelectedProfile = Profiles.FirstOrDefault();

        StatusMessage = $"已删除配置: {name}";
        _logger.LogInformation("CTP配置组 {Name} 已删除", name);
    }

    [RelayCommand]
    private async Task SetAsDefault()
    {
        if (SelectedProfile == null) return;

        await _profileService.SetDefaultProfileAsync(SelectedProfile.Id);

        // 更新所有配置的 IsDefault 状态
        foreach (var p in Profiles)
        {
            p.IsDefault = p.Id == SelectedProfile.Id;
        }

        // 刷新列表
        var temp = SelectedProfile;
        Profiles = new ObservableCollection<CtpProfile>(Profiles);
        SelectedProfile = temp;

        StatusMessage = $"已将「{SelectedProfile.Name}」设为默认";
    }

    [RelayCommand]
    private async Task TestConnection()
    {
        if (EditingProfile == null)
        {
            StatusMessage = "请先选择或创建一个配置";
            return;
        }

        // 验证必填字段
        if (string.IsNullOrWhiteSpace(EditingProfile.UserId))
        {
            StatusMessage = "请输入交易账号 (UserID)";
            return;
        }
        if (string.IsNullOrWhiteSpace(EditingProfile.Password))
        {
            StatusMessage = "请输入交易密码";
            return;
        }
        if (string.IsNullOrWhiteSpace(EditingProfile.TradeAddress))
        {
            StatusMessage = "请输入交易服务器地址";
            return;
        }

        IsConnecting = true;
        StatusMessage = "正在测试连接...";
        string lastError = "";

        try
        {
            // 创建临时配置
            var config = new CtpConfig
            {
                BrokerId = EditingProfile.BrokerId,
                UserId = EditingProfile.UserId,
                Password = EditingProfile.Password,
                AppId = EditingProfile.AppId,
                AuthCode = EditingProfile.AuthCode,
                UserProductInfo = EditingProfile.UserProductInfo,
                TradeAddress = EditingProfile.TradeAddress,
                MdAddress = EditingProfile.MdAddress
            };

            // 创建临时服务进行测试
            using var tempService = new CtpService(
                _loggerFactory.CreateLogger<CtpService>(),
                _loggerFactory,
                null!);

            // 订阅错误事件以捕获详细错误信息
            tempService.OnError += (_, error) =>
            {
                lastError = error;
                _logger.LogWarning("CTP错误: {Error}", error);
            };

            // 测试交易连接
            var tradeConnected = await tempService.ConnectTradeAsync(config);
            if (tradeConnected)
            {
                // 测试行情连接
                var marketConnected = await tempService.ConnectMarketAsync(config);

                if (marketConnected)
                {
                    StatusMessage = "测试成功！交易和行情服务器连接正常";
                    IsConnectedTrade = true;
                    IsConnectedMarket = true;
                }
                else
                {
                    StatusMessage = string.IsNullOrEmpty(lastError) 
                        ? "交易连接成功，但行情连接失败" 
                        : $"交易连接成功，行情连接失败: {lastError}";
                    IsConnectedTrade = true;
                    IsConnectedMarket = false;
                }

                // 断开测试连接
                tempService.Disconnect();
            }
            else
            {
                StatusMessage = string.IsNullOrEmpty(lastError) 
                    ? "测试失败！交易服务器连接失败，请检查配置" 
                    : $"测试失败: {lastError}";
                IsConnectedTrade = false;
                IsConnectedMarket = false;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"测试异常: {ex.Message}\n{ex.StackTrace}";
            _logger.LogError(ex, "CTP连接测试失败");
            IsConnectedTrade = false;
            IsConnectedMarket = false;
        }
        finally
        {
            IsConnecting = false;
        }
    }

    [RelayCommand]
    private void LoadSimNowDefaults()
    {
        if (SelectedProfile == null) return;

        SelectedProfile.BrokerId = "9999";
        SelectedProfile.TradeAddress = "tcp://218.202.237.33:10202";
        SelectedProfile.MdAddress = "tcp://218.202.237.33:10203";
        SelectedProfile.AppId = "simnow_client_test";
        SelectedProfile.AuthCode = "0000000000000000";
        SelectedProfile.UserProductInfo = "CTPApp";

        OnPropertyChanged(nameof(SelectedProfile));
        StatusMessage = "已加载 SimNow 默认配置";
    }

    [RelayCommand]
    private void LoadSimNow7x24()
    {
        if (SelectedProfile == null) return;

        SelectedProfile.Name = "SimNow 7x24";
        SelectedProfile.BrokerId = "9999";
        SelectedProfile.TradeAddress = "tcp://218.202.237.33:10202";  // 移动 7x24
        SelectedProfile.MdAddress = "tcp://218.202.237.33:10203";     // 移动 7x24
        SelectedProfile.AppId = "simnow_client_test";
        SelectedProfile.AuthCode = "0000000000000000";
        SelectedProfile.UserProductInfo = "CTPApp";

        OnPropertyChanged(nameof(SelectedProfile));
        StatusMessage = "已加载 SimNow 7x24 配置";
    }

    [RelayCommand]
    private void LoadSimNowNormal()
    {
        if (SelectedProfile == null) return;

        SelectedProfile.Name = "SimNow 普通";
        SelectedProfile.BrokerId = "9999";
        SelectedProfile.TradeAddress = "tcp://180.168.146.187:10131"; // 电信
        SelectedProfile.MdAddress = "tcp://180.168.146.187:10211";    // 电信
        SelectedProfile.AppId = "simnow_client_test";
        SelectedProfile.AuthCode = "0000000000000000";
        SelectedProfile.UserProductInfo = "CTPApp";

        OnPropertyChanged(nameof(SelectedProfile));
        StatusMessage = "已加载 SimNow 普通配置";
    }

    public void SetPassword(string pwd)
    {
        if (SelectedProfile != null)
        {
            SelectedProfile.Password = pwd;
        }
    }

    private System.Windows.Controls.PasswordBox? _passwordBox;

    public void SetPasswordBox(System.Windows.Controls.PasswordBox passwordBox)
    {
        _passwordBox = passwordBox;
        // 初始同步密码
        if (EditingProfile != null && !string.IsNullOrEmpty(EditingProfile.Password))
        {
            _passwordBox.Password = EditingProfile.Password;
        }
    }

    partial void OnSelectedProfileChanged(CtpProfile? value)
    {
        System.Diagnostics.Debug.WriteLine($"[DEBUG] OnSelectedProfileChanged: value = {value?.Name}");
        System.Diagnostics.Debug.WriteLine($"[DEBUG] Before: IsEditMode = {IsEditMode}, IsNewProfile = {IsNewProfile}, EditingProfile = {EditingProfile?.Name}");
        
        // 切换配置时，如果正在编辑新配置，取消编辑
        if (IsNewProfile && IsEditMode && value != null)
        {
            // 退出编辑模式
            IsEditMode = false;
            IsNewProfile = false;
        }

        // 更新编辑中的配置
        EditingProfile = value;

        UpdateConnectionStatus();
        // 切换配置时同步密码框
        if (_passwordBox != null && value != null)
        {
            _passwordBox.Password = value.Password ?? string.Empty;
        }
        
        System.Diagnostics.Debug.WriteLine($"[DEBUG] After: IsEditMode = {IsEditMode}, EditingProfile = {EditingProfile?.Name}");
    }

    partial void OnIsEditModeChanged(bool value)
    {
        System.Diagnostics.Debug.WriteLine($"[DEBUG] OnIsEditModeChanged: value = {value}, SelectedProfile = {SelectedProfile?.Name}");
        // 编辑模式切换时，同步编辑配置
        if (value && SelectedProfile != null)
        {
            EditingProfile = SelectedProfile;
            System.Diagnostics.Debug.WriteLine($"[DEBUG] EditingProfile set to SelectedProfile: {EditingProfile?.Name}");
        }
    }
}

public partial class SystemSettingsViewModel : ObservableObject
{
    private readonly ILogger<SystemSettingsViewModel> _logger;
    private readonly ConfigService _configService;
    private StrategyApiService? _apiService;

    [ObservableProperty]
    private string _apiBaseUrl = "http://localhost:8082";

    [ObservableProperty]
    private string _apiToken = string.Empty;

    [ObservableProperty]
    private int _defaultLot = 1;

    [ObservableProperty]
    private bool _autoStart;

    [ObservableProperty]
    private bool _useFixedStopLoss = true;

    [ObservableProperty]
    private bool _useTrailingStop;

    [ObservableProperty]
    private int _defaultStopLossPoints = 10;

    [ObservableProperty]
    private int _defaultTakeProfitPoints = 20;

    [ObservableProperty]
    private bool _enableAutoTrading;

    [ObservableProperty]
    private int _historyDays = 3;

    [ObservableProperty]
    private int _uiRefreshInterval = 60;

    [ObservableProperty]
    private bool _showProfitLoss = true;

    [ObservableProperty]
    private bool _showMaxProfitLoss = true;

    [ObservableProperty]
    private bool _showCommission;

    [ObservableProperty]
    private bool _enableSoundAlert;

    [ObservableProperty]
    private bool _enablePopupAlert = true;

    [ObservableProperty]
    private decimal _profitAlertThreshold = 1000;

    [ObservableProperty]
    private int _refreshInterval = 60;

    [ObservableProperty]
    private int _historyRetentionDays = 5;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _feishuWebhookUrl = string.Empty;

    [ObservableProperty]
    private decimal _riskAmountPerTrade = 10000;

    public event EventHandler? SettingsSaved;

    public void SetApiService(StrategyApiService apiService)
    {
        _apiService = apiService;
    }

    public SystemSettingsViewModel(ILogger<SystemSettingsViewModel> logger, ConfigService configService)
    {
        _logger = logger;
        _configService = configService;
    }

    public async Task LoadAsync()
    {
        try
        {
            ApiBaseUrl = await _configService.GetApiBaseUrlAsync() ?? "http://localhost:8082";
            ApiToken = await _configService.GetApiTokenAsync() ?? string.Empty;
            DefaultLot = await _configService.GetDefaultLotAsync();
            AutoStart = await _configService.GetAutoStartAsync();

            var refreshIntervalStr = await _configService.GetAsync(SettingKeys.UIRefreshInterval);
            if (int.TryParse(refreshIntervalStr, out var interval))
            {
                RefreshInterval = interval;
                UiRefreshInterval = interval;
            }

            var historyDaysStr = await _configService.GetAsync(SettingKeys.HistoryDays);
            if (int.TryParse(historyDaysStr, out var days))
            {
                HistoryDays = days;
            }

            var historyRetentionStr = await _configService.GetAsync(SettingKeys.HistoryRetentionDays);
            if (int.TryParse(historyRetentionStr, out var retentionDays))
            {
                HistoryRetentionDays = retentionDays;
            }

            FeishuWebhookUrl = await _configService.GetAsync(SettingKeys.FeishuWebhookUrl) ?? string.Empty;
            RiskAmountPerTrade = await _configService.GetRiskAmountPerTradeAsync();

            StatusMessage = "配置已加载";
        }
        catch (Exception ex)
        {
            StatusMessage = $"加载失败: {ex.Message}";
            _logger.LogError(ex, "加载系统设置失败");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            await _configService.SetAsync(SettingKeys.ApiBaseUrl, ApiBaseUrl);
            await _configService.SetAsync(SettingKeys.ApiToken, ApiToken);
            await _configService.SetAsync(SettingKeys.TradingDefaultLot, DefaultLot.ToString());
            await _configService.SetAsync(SettingKeys.TradingAutoStart, AutoStart.ToString().ToLower());
            await _configService.SetAsync(SettingKeys.UIRefreshInterval, RefreshInterval.ToString());
            await _configService.SetAsync(SettingKeys.HistoryDays, HistoryDays.ToString());
            await _configService.SetAsync(SettingKeys.HistoryRetentionDays, HistoryRetentionDays.ToString());
            await _configService.SetAsync(SettingKeys.FeishuWebhookUrl, FeishuWebhookUrl);
            await _configService.SetAsync(SettingKeys.RiskAmountPerTrade, RiskAmountPerTrade.ToString());

            // 保存后立即应用 API 配置
            if (_apiService != null)
            {
                _apiService.SetBaseUrl(ApiBaseUrl);
                _apiService.SetToken(ApiToken);
                _logger.LogInformation("API配置已更新: {Url}", ApiBaseUrl);
            }

            StatusMessage = "配置已保存并应用";
            SettingsSaved?.Invoke(this, EventArgs.Empty);

            _logger.LogInformation("系统设置已保存");
        }
        catch (Exception ex)
        {
            StatusMessage = $"保存失败: {ex.Message}";
            _logger.LogError(ex, "保存系统设置失败");
        }
    }
}
