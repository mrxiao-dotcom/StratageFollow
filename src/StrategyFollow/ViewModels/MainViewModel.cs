using System.Collections.ObjectModel;
using System.Windows;
using System.Timers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Serilog;
using StrategyFollow.Models;
using StrategyFollow.Services.Api;
using StrategyFollow.Services.Config;
using StrategyFollow.Services.Database;
using StrategyFollow.Services.Ctp;
using StrategyFollow.Services.Trading;
using StrategyFollow.Views.Settings;
using Application = System.Windows.Application;

namespace StrategyFollow.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ILogger<MainViewModel> _logger;
    private readonly DatabaseService _dbService;
    private readonly ConfigService _configService;
    private readonly StrategyApiService _apiService;
    private readonly CtpService _ctpService;
    private readonly CtpProfileManager _profileManager;
    private readonly CtpProfileService _profileService;
    private readonly TradingEngine _tradingEngine;
    private readonly System.Timers.Timer _midnightTimer;
    private readonly System.Timers.Timer _scheduledTimer;
    private DateTime _lastRefreshDate = DateTime.MinValue;

    [ObservableProperty]
    private int _todayStrategies;

    [ObservableProperty]
    private int _totalStrategies;

    [ObservableProperty]
    private int _holdingPositions;

    [ObservableProperty]
    private decimal _totalProfit;

    [ObservableProperty]
    private int _profitCount;

    [ObservableProperty]
    private int _lossCount;

    [ObservableProperty]
    private decimal _maxProfit;

    [ObservableProperty]
    private decimal _maxLoss;

    [ObservableProperty]
    private int _todaySignals;

    [ObservableProperty]
    private int _todayClosed;

    [ObservableProperty]
    private bool _isMonitoring;

    [ObservableProperty]
    private bool _isConnected;

    [ObservableProperty]
    private bool _isSelectedMode = true;  // true=精选, false=普通

    [ObservableProperty]
    private string _statusMessage = "就绪";

    [ObservableProperty]
    private ObservableCollection<StrategyItemViewModel> _todayStrategyItems = new();

    [ObservableProperty]
    private ObservableCollection<StrategyItemViewModel> _latestStrategyItems = new();

    [ObservableProperty]
    private ObservableCollection<StrategyItemViewModel> _historyStrategyItems = new();

    [ObservableProperty]
    private ObservableCollection<PositionViewModel> _todayPositions = new();

    [ObservableProperty]
    private ObservableCollection<PositionViewModel> _historyPositions = new();

    [ObservableProperty]
    private ObservableCollection<PositionViewModel> _closedPositions = new();

    [ObservableProperty]
    private int _historyRetentionDays = 5;

    [ObservableProperty]
    private Strategy? _selectedStrategy;

    [ObservableProperty]
    private Position? _selectedPosition;

    [ObservableProperty]
    private DateTime _selectedDate = DateTime.Today.AddDays(-3);

    /// <summary>
    /// 手动指定的策略刷新日期（用于刷新策略按钮）。默认为 null，表示自动判断（18点前取昨天，18点后取今天）。
    /// </summary>
    [ObservableProperty]
    private DateTime? _strategyRefreshDate;

    [ObservableProperty]
    private ObservableCollection<CtpProfile> _ctpProfiles = new();

    [ObservableProperty]
    private CtpProfile? _selectedCtpProfile;

    public MainViewModel(
        ILogger<MainViewModel> logger,
        DatabaseService dbService,
        ConfigService configService,
        StrategyApiService apiService,
        CtpService ctpService,
        CtpProfileManager profileManager,
        CtpProfileService profileService,
        TradingEngine tradingEngine)
    {
        _logger = logger;
        _dbService = dbService;
        _configService = configService;
        _apiService = apiService;
        _ctpService = ctpService;
        _profileManager = profileManager;
        _profileService = profileService;
        _tradingEngine = tradingEngine;

        _ctpService.OnConnectionStatusChanged += (s, connected) =>
        {
            IsConnected = connected;
            StatusMessage = connected ? "CTP已连接" : "CTP未连接";
        };

        _tradingEngine.OnLogMessage += (s, msg) =>
        {
            StatusMessage = msg;
        };

        _tradingEngine.OnPositionOpened += async (s, e) =>
        {
            await LoadDataAsync();
        };

        _tradingEngine.OnPositionClosed += async (s, e) =>
        {
            await LoadDataAsync();
        };

        _tradingEngine.OnSignalTriggered += async (s, e) =>
        {
            await LoadDataAsync();
        };

        // 定时器：每天 20:00 自动刷新策略
        _midnightTimer = new System.Timers.Timer(60_000); // 每分钟检查一次
        _midnightTimer.Elapsed += OnMidnightTimerElapsed;
        _midnightTimer.Start();
        _logger.LogInformation("策略自动刷新定时器已启动");

        // 简单的准点定时器（20:00 附近触发）
        _scheduledTimer = new System.Timers.Timer(30_000); // 每30秒检查
        _scheduledTimer.Elapsed += OnScheduledTimerElapsed;
        _scheduledTimer.Start();
    }

    private void OnMidnightTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        // 每分钟检查：是否到了新的一天（00:00 附近）
        var now = DateTime.Now;
        if (now.Hour == 0 && now.Minute < 5 && _lastRefreshDate.Date != now.Date)
        {
            _ = AutoRefreshStrategiesAsync();
        }
    }

    private void OnScheduledTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        var now = DateTime.Now;
        // 检查是否在 20:00 ±30秒 范围内，且今天还未刷新
        if (now.Hour == 20 && now.Minute == 0 && _lastRefreshDate.Date != now.Date)
        {
            _ = AutoRefreshStrategiesAsync();
        }
    }

    private async Task CheckAndRefreshOnStartupAsync()
    {
        // 启动时检查：如果今天还没刷新过，执行一次刷新
        var now = DateTime.Now;
        if (_lastRefreshDate.Date != now.Date)
        {
            _logger.LogInformation("启动时检测到今日尚未刷新，执行首次刷新...");
            await AutoRefreshStrategiesAsync();

            // 自动刷新完成后，也自动获取历史策略
            _logger.LogInformation("自动刷新完成，开始获取历史策略...");
            await FetchHistoryStrategiesAsync();
        }
        else
        {
            _logger.LogDebug("今日已完成刷新，跳过启动刷新");
        }
    }

    private async Task AutoRefreshStrategiesAsync()
    {
        if (_lastRefreshDate.Date == DateTime.Today)
        {
            _logger.LogDebug("今日已刷新，跳过自动刷新");
            return;
        }

        try
        {
            _logger.LogInformation("=== 开始自动刷新策略 ===");
            _lastRefreshDate = DateTime.Today;

            // 先将昨日未开仓品种标记为过期
            await _dbService.ExpireYesterdayItemsAsync(DateTime.Today);

            // 获取服务器上最新有策略的日期
            var serverDate = await _apiService.GetLatestServerDateAsync();
            if (serverDate == null)
            {
                _logger.LogWarning("服务器上没有找到任何策略，跳过刷新");
                return;
            }

            // 获取该日期的策略
            var strategies = await _apiService.GetStrategiesAsync(serverDate, serverDate);

            foreach (var info in strategies)
            {
                var strategy = await _apiService.FetchAndImportStrategyAsync(info.Id, true, info.Title);
                if (strategy != null)
                {
                    strategy.TradeDate = serverDate.Value;
                    var id = await _dbService.SaveStrategyAsync(strategy);
                    await _dbService.SaveStrategyItemsAsync(id, strategy.Items.ToList(), strategy.TradeDate);
                }
            }

            await LoadDataAsync();
            StatusMessage = $"自动刷新完成: 策略日期 {serverDate:yyyy-MM-dd}，共 {strategies.Count} 条";
            _logger.LogInformation("=== 自动刷新策略完成: 日期={Date}, 策略数={Count} ===", serverDate, strategies.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "自动刷新策略失败");
        }
    }

    public async Task InitializeAsync()
    {
        try
        {
            StatusMessage = "正在加载配置...";
            await _configService.LoadAsync();

            var apiUrl = await _configService.GetApiBaseUrlAsync();
            var apiToken = await _configService.GetApiTokenAsync();
            _apiService.SetBaseUrl(apiUrl);
            _apiService.SetToken(apiToken);

            // 加载历史保留天数配置
            HistoryRetentionDays = await _configService.GetHistoryRetentionDaysAsync();

            // 加载 CTP 配置列表
            var profiles = await _profileService.GetAllProfilesAsync();
            CtpProfiles = new ObservableCollection<CtpProfile>(profiles);
            
            // 自动选中默认配置或第一个配置
            SelectedCtpProfile = profiles.FirstOrDefault(p => p.IsDefault) ?? profiles.FirstOrDefault();

            // 启动时修复历史数据的 EffectiveDate（使用策略的 TradeDate）
            await _dbService.FixEffectiveDateAsync();

            // 启动时检查并刷新策略
            await CheckAndRefreshOnStartupAsync();

            // 如果没有执行刷新（今日已刷新），则手动加载一次数据
            await LoadDataAsync();

            StatusMessage = "就绪";
            _logger.LogInformation("MainViewModel初始化完成");
        }
        catch (Exception ex)
        {
            StatusMessage = $"初始化失败: {ex.Message}";
            _logger.LogError(ex, "MainViewModel初始化失败");
        }
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            _logger.LogInformation("开始加载数据...");

            // 重新加载历史保留天数（可能在设置中修改了）
            HistoryRetentionDays = await _configService.GetHistoryRetentionDaysAsync();

            var stats = await _dbService.GetStatisticsAsync();
            TodayStrategies = stats.todayStrategies;
            TotalStrategies = stats.totalStrategies;
            HoldingPositions = stats.holdingPositions;
            TotalProfit = stats.totalProfit;
            ProfitCount = stats.profitCount;
            LossCount = stats.lossCount;
            MaxProfit = stats.maxProfit;
            MaxLoss = stats.maxLoss;
            TodaySignals = stats.todaySignals;
            TodayClosed = stats.todayClosed;
            _logger.LogInformation("统计数据: 今日策略={Today}, 总策略={Total}, 持仓={Holding}", 
                stats.todayStrategies, stats.totalStrategies, stats.holdingPositions);

            await LoadStrategyItemsAsync();
            await LoadPositionsAsync();
            await LoadClosedPositionsAsync();
            
            _logger.LogInformation("数据加载完成");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加载数据失败");
        }
    }

    private async Task LoadStrategyItemsAsync()
    {
        // 1. 最新策略：最近2天内的策略
        var latestItems = await _dbService.GetLatestItemsAsync(2);
        _logger.LogInformation("最新策略项目数量: {Count}", latestItems.Count);
        LatestStrategyItems.Clear();
        foreach (var item in latestItems)
        {
            LatestStrategyItems.Add(CreateStrategyItemViewModel(item));
        }

        // 2. 历史策略：N天前的策略（去重）
        var historyItems = await _dbService.GetHistoryItemsForDedupAsync(HistoryRetentionDays);
        _logger.LogInformation("历史策略项目数量: {Count}", historyItems.Count);
        HistoryStrategyItems.Clear();
        foreach (var item in historyItems)
        {
            HistoryStrategyItems.Add(CreateStrategyItemViewModel(item));
        }
    }

    private StrategyItemViewModel CreateStrategyItemViewModel(StrategyItem item)
    {
        return new StrategyItemViewModel
        {
            Id = item.Id,
            Contract = item.Contract,
            ContractCode = item.ContractCode,
            Direction = item.Direction,
            EntryRange = $"{item.EntryRangeMin}-{item.EntryRangeMax}",
            StopLoss = item.StopLoss?.ToString() ?? "-",
            TakeProfit = item.TakeProfit?.ToString() ?? "-",
            Logic = item.Logic ?? string.Empty,
            IsTriggered = item.IsTriggered,
            CurrentPrice = item.CurrentPrice?.ToString("F2") ?? "-",
            TriggerTime = item.TriggerTime?.ToString("HH:mm:ss") ?? "",
            StrategyCreatedAt = item.StrategyCreatedAt
        };
    }

    /// <summary>
    /// 更新策略品种的触发状态（由CTP服务调用）
    /// </summary>
    public void UpdateItemTriggerStatus(int itemId, decimal currentPrice)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(async () =>
        {
            await _dbService.UpdateItemTriggerStatusAsync(itemId, true, currentPrice);
            await LoadStrategyItemsAsync();
        });
    }

    private async Task LoadPositionsAsync()
    {
        var todayPositions = await _dbService.GetPositionsAsync(openDate: DateTime.Today);
        TodayPositions.Clear();
        foreach (var pos in todayPositions.Where(p => p.Status != "已平仓"))
        {
            TodayPositions.Add(new PositionViewModel(pos));
        }

        var historyPositions = await _dbService.GetPositionsAsync(PositionStatus.Holding);
        HistoryPositions.Clear();
        foreach (var pos in historyPositions.Where(p => p.OpenDate.Date < DateTime.Today))
        {
            HistoryPositions.Add(new PositionViewModel(pos));
        }
    }

    private async Task LoadClosedPositionsAsync()
    {
        var closed = await _dbService.GetClosedPositionsAsync(SelectedDate);
        ClosedPositions.Clear();
        foreach (var pos in closed)
        {
            ClosedPositions.Add(new PositionViewModel(pos));
        }
    }

    [RelayCommand]
    private async Task QueryClosedByDateAsync()
    {
        await LoadClosedPositionsAsync();
        StatusMessage = $"已查询 {SelectedDate:yyyy-MM-dd} 的平仓记录";
    }

    [RelayCommand]
    private async Task RefreshStrategiesAsync()
    {
        try
        {
            StatusMessage = IsSelectedMode ? "正在获取精选策略..." : "正在获取普通策略...";

            // 优先使用服务器最新有策略的日期
            DateTime targetDate;
            if (StrategyRefreshDate.HasValue)
            {
                // 用户手动指定了日期
                targetDate = StrategyRefreshDate.Value.Date;
            }
            else
            {
                // 自动找到服务器上最新有策略的日期
                var serverDate = await _apiService.GetLatestServerDateAsync();
                if (serverDate == null)
                {
                    StatusMessage = "服务器上没有找到策略";
                    _logger.LogWarning("刷新失败：服务器上没有找到任何策略");
                    return;
                }
                targetDate = serverDate.Value;
            }

            var today = DateTime.Today;
            var isNewDay = targetDate.Date != today;

            // 如果日期跨越（20:00之后第一次刷新），先将昨日未开仓品种标记为过期
            if (isNewDay && targetDate.Date == today && DateTime.Now.Hour >= 20)
            {
                _logger.LogInformation("检测到日期跨越，开始标记昨日品种为已过期...");
                var expiredCount = await _dbService.ExpireYesterdayItemsAsync(today);
                StatusMessage = $"已标记 {expiredCount} 个昨日品种为已过期，";
            }

            // 获取指定日期的普通策略
            var strategies = await _apiService.GetStrategiesAsync(startDate: targetDate, endDate: targetDate, isSelected: false);
            _logger.LogInformation("API返回策略数量: {Count}", strategies.Count);
            foreach (var s in strategies)
            {
                _logger.LogInformation("  策略: Id={Id}, Title={Title}", s.Id, s.Title);
            }

            // 如果今天没有策略，自动回退到昨天
            if (strategies.Count == 0 && !StrategyRefreshDate.HasValue && targetDate.Date == today)
            {
                _logger.LogInformation("今日策略为空，自动回退到昨天的策略");
                targetDate = today.AddDays(-1);
                strategies = await _apiService.GetStrategiesAsync(startDate: targetDate, endDate: targetDate, isSelected: false);
                _logger.LogInformation("回退后API返回策略数量: {Count}", strategies.Count);
            }

            var importedCount = 0;
            var skippedCount = 0;
            foreach (var info in strategies)
            {
                // 检查是否已存在该日期的策略，避免重复导入
                var existing = await _dbService.GetStrategiesAsync(targetDate);
                var existsInDb = existing.Any(s => s.ExternalId == info.Id);
                _logger.LogInformation("检查策略 {Id}: 数据库中已存在={Exists}", info.Id, existsInDb);
                
                if (existsInDb)
                {
                    _logger.LogDebug("策略 {Id} 已存在，跳过", info.Id);
                    skippedCount++;
                    continue;
                }

                var strategy = await _apiService.FetchAndImportStrategyAsync(info.Id, false, info.Title);
                if (strategy != null)
                {
                    strategy.TradeDate = targetDate;
                    var id = await _dbService.SaveStrategyAsync(strategy);
                    strategy.Id = id;
                    await _dbService.SaveStrategyItemsAsync(id, strategy.Items.ToList(), targetDate);
                    importedCount++;
                    _logger.LogInformation("成功导入策略 {Id}: {Title}", info.Id, info.Title);
                }
                else
                {
                    _logger.LogWarning("获取策略详情失败: {Id}", info.Id);
                }
            }

            _logger.LogInformation("导入完成: 新增={Imported}, 跳过={Skipped}", importedCount, skippedCount);
            await LoadDataAsync();
            StatusMessage = $"策略刷新完成，日期: {targetDate:yyyy-MM-dd}，普通策略新增 {importedCount} 条";
        }
        catch (Exception ex)
        {
            StatusMessage = $"刷新策略失败: {ex.Message}";
            _logger.LogError(ex, "刷新策略失败");
        }
    }

    [RelayCommand]
    private async Task ConnectCtpAsync()
    {
        try
        {
            if (SelectedCtpProfile == null)
            {
                StatusMessage = "请先选择CTP配置";
                return;
            }

            StatusMessage = $"正在连接「{SelectedCtpProfile.Name}」...";

            // 使用选中的配置连接
            await _profileManager.ConnectAsync(SelectedCtpProfile);

            var status = _profileManager.CurrentStatus;
            if (status.IsTradeConnected || status.IsMarketConnected)
            {
                IsConnected = true;
                StatusMessage = $"已连接「{SelectedCtpProfile.Name}」";
            }
            else
            {
                StatusMessage = "CTP连接失败，请在配置中测试连接";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"连接失败: {ex.Message}";
            _logger.LogError(ex, "CTP连接失败");
        }
    }

    [RelayCommand]
    private void DisconnectCtp()
    {
        _ctpService.Disconnect();
        IsConnected = false;
        StatusMessage = "CTP已断开";
    }

    [RelayCommand]
    private async Task StartMonitoringAsync()
    {
        try
        {
            if (!IsConnected)
            {
                StatusMessage = "请先连接CTP";
                return;
            }

            await _tradingEngine.InitializeAsync();
            await _tradingEngine.StartMonitoringAsync();
            
            IsMonitoring = true;
            StatusMessage = "监控已启动";
        }
        catch (Exception ex)
        {
            StatusMessage = $"启动失败: {ex.Message}";
            _logger.LogError(ex, "启动监控失败");
        }
    }

    [RelayCommand]
    private void StopMonitoring()
    {
        _tradingEngine.StopMonitoring();
        IsMonitoring = false;
        StatusMessage = "监控已停止";
    }

    [RelayCommand]
    private async Task FetchHistoryStrategiesAsync()
    {
        try
        {
            StatusMessage = "正在从服务器获取历史策略...";
            var days = HistoryRetentionDays;
            var today = DateTime.Today;
            var fetchedCount = 0;
            var skippedItems = new List<string>(); // 记录被去重清理的品种

            // 按 "品种-方向" 去重，只保留最新日期的策略
            var itemDict = new Dictionary<string, (DateTime date, int strategyId, string title, List<StrategyItem> items)>();

            for (int i = 1; i <= days; i++)
            {
                var targetDate = today.AddDays(-i);
                
                _logger.LogInformation("正在获取 {Date} 的历史策略...", targetDate.ToString("yyyy-MM-dd"));
                
                var strategies = await _apiService.GetStrategiesAsync(
                    startDate: targetDate,
                    endDate: targetDate,
                    isSelected: false);

                if (strategies.Count > 0)
                {
                    _logger.LogInformation("{Date} 获取到 {Count} 条策略", targetDate.ToString("yyyy-MM-dd"), strategies.Count);
                    
                    foreach (var info in strategies)
                    {
                        var strategy = await _apiService.FetchAndImportStrategyAsync(info.Id, false, info.Title);
                        if (strategy != null && strategy.Items.Count > 0)
                        {
                            // 对该策略的每个品种进行检查
                            foreach (var item in strategy.Items)
                            {
                                var key = $"{item.ContractCode}|{item.Direction}";
                                
                                if (itemDict.ContainsKey(key))
                                {
                                    // 被去重：记录下来
                                    var existingDate = itemDict[key].date;
                                    skippedItems.Add($"{item.ContractCode} {item.Direction} ({targetDate:yyyy-MM-dd}被{existingDate:yyyy-MM-dd}覆盖)");
                                }
                                
                                // 只保留最新日期的
                                if (!itemDict.ContainsKey(key) || itemDict[key].date < targetDate)
                                {
                                    itemDict[key] = (targetDate, info.Id, info.Title ?? "", strategy.Items.ToList());
                                }
                            }
                        }
                    }
                }
            }

            // 记录去重清理的品种
            if (skippedItems.Count > 0)
            {
                _logger.LogInformation("=== 去重清理了以下品种 ===");
                foreach (var item in skippedItems)
                {
                    _logger.LogInformation("  - {Item}", item);
                }
            }

            // 保存去重后的策略
            foreach (var (_, value) in itemDict)
            {
                var (date, strategyId, title, items) = value;
                
                // 检查数据库中是否已存在该品种（任意日期）
                var existingItems = await _dbService.GetAllMonitoredItemsAsync();
                var existingKeys = existingItems.Select(i => $"{i.ContractCode}|{i.Direction}").ToHashSet();
                
                // 过滤出还不存在的品种
                var newItems = items.Where(i => !existingKeys.Contains($"{i.ContractCode}|{i.Direction}")).ToList();
                
                if (newItems.Count > 0)
                {
                    // 创建策略并保存
                    var strategy = new Strategy
                    {
                        ExternalId = strategyId,
                        Title = title,
                        TradeDate = date,
                        Items = newItems
                    };
                    
                    var id = await _dbService.SaveStrategyAsync(strategy);
                    strategy.Id = id;
                    await _dbService.SaveStrategyItemsAsync(id, newItems, date);
                    fetchedCount += newItems.Count;
                    
                    _logger.LogInformation("保存策略: 日期={Date}, 新增品种数={Count}", date.ToString("yyyy-MM-dd"), newItems.Count);
                }
            }

            StatusMessage = $"历史策略获取完成，新增 {fetchedCount} 条";
            _logger.LogInformation("历史策略获取完成: 去重后新增 {Count} 条", fetchedCount);
            
            // 刷新显示
            await LoadStrategyItemsAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"获取历史策略失败: {ex.Message}";
            _logger.LogError(ex, "获取历史策略失败");
        }
    }

    [RelayCommand]
    private void ShowSystemSettings()
    {
        var logger = LoggerFactory.Create(b => b.AddSerilog()).CreateLogger<SystemSettingsViewModel>();
        var vm = new SystemSettingsViewModel(logger, _configService);
        vm.SetApiService(_apiService);
        var window = new SystemSettingsView { DataContext = vm };
        window.Owner = Application.Current.MainWindow;
        window.ShowDialog();
    }

    [RelayCommand]
    private void ShowCtpConfig()
    {
        var logger = LoggerFactory.Create(b => b.AddSerilog()).CreateLogger<CtpConfigViewModel>();
        var loggerFactory = LoggerFactory.Create(b => b.AddSerilog());
        var vm = new CtpConfigViewModel(logger, loggerFactory, _profileService, _profileManager);
        var window = new CtpConfigView { DataContext = vm };
        window.Owner = Application.Current.MainWindow;
        window.ShowDialog();
    }
}

public partial class StrategyItemViewModel : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string _contract = string.Empty;

    [ObservableProperty]
    private string _contractCode = string.Empty;

    [ObservableProperty]
    private string _direction = string.Empty;

    [ObservableProperty]
    private string _entryRange = string.Empty;

    [ObservableProperty]
    private string _stopLoss = string.Empty;

    [ObservableProperty]
    private string _takeProfit = string.Empty;

    [ObservableProperty]
    private string _logic = string.Empty;

    [ObservableProperty]
    private bool _isTriggered;

    [ObservableProperty]
    private string _currentPrice = "-";

    [ObservableProperty]
    private string _triggerTime = "";

    [ObservableProperty]
    private DateTime _strategyCreatedAt;

    public string StatusDisplay => IsTriggered ? "已触发" : "监控中";
    public string StatusColor => IsTriggered ? "#F44336" : "#4CAF50";
    public string StrategyCreatedAtDisplay
    {
        get
        {
            var display = StrategyCreatedAt.ToString("MM-dd HH:mm");
            System.Diagnostics.Debug.WriteLine($"[策略时间显示] Id={Id}, Contract={Contract}, StrategyCreatedAt={StrategyCreatedAt:yyyy-MM-dd HH:mm:ss}, Display={display}");
            return display;
        }
    }
}

public partial class PositionViewModel : ObservableObject
{
    public Position Position { get; }

    public PositionViewModel(Position position)
    {
        Position = position;
    }

    public int Id => Position.Id;
    public string InstrumentId => Position.InstrumentId;
    public string Direction => Position.Direction;
    public string Status => Position.Status;
    public decimal OpenPrice => Position.OpenPrice;
    public decimal? ClosePrice => Position.ClosePrice;
    public decimal FloatingProfit => Position.FloatingProfit;
    public DateTime OpenDate => Position.OpenDate;
    public string? CloseReason => Position.CloseReason;
    public int OpenQuantity => Position.OpenQuantity;

    public string OpenDateStr => Position.OpenDate.ToString("MM-dd HH:mm");
    public string CloseDateStr => Position.CloseDate?.ToString("MM-dd HH:mm") ?? "-";

    public string ProfitDisplay => FloatingProfit >= 0 
        ? $"+{FloatingProfit:F2}" 
        : FloatingProfit.ToString("F2");

    public string ProfitColor => FloatingProfit >= 0 ? "#4CAF50" : "#F44336";
}
