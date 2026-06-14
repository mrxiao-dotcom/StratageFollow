using Microsoft.Extensions.Logging;
using StrategyFollow.Models;
using StrategyFollow.Services.Database;

namespace StrategyFollow.Services.Config;

public class ConfigService
{
    private readonly ILogger<ConfigService> _logger;
    private readonly DatabaseService _dbService;
    private Dictionary<string, string> _settings = new();

    public ConfigService(ILogger<ConfigService> logger, DatabaseService dbService)
    {
        _logger = logger;
        _dbService = dbService;
    }

    public async Task LoadAsync()
    {
        _settings = await _dbService.GetAllSettingsAsync();
        _logger.LogInformation("配置加载完成，共 {Count} 项", _settings.Count);
    }

    public async Task<string?> GetAsync(string key)
    {
        if (_settings.TryGetValue(key, out var value))
            return value;

        return await _dbService.GetSettingAsync(key);
    }

    public async Task SetAsync(string key, string value)
    {
        await _dbService.SetSettingAsync(key, value);
        _settings[key] = value;
    }

    public async Task<Ctp.CtpConfig> GetCtpConfigAsync()
    {
        return new Ctp.CtpConfig
        {
            BrokerId = await GetAsync(SettingKeys.CtpBrokerId) ?? string.Empty,
            UserId = await GetAsync(SettingKeys.CtpUserId) ?? string.Empty,
            Password = await GetAsync(SettingKeys.CtpPassword) ?? string.Empty,
            AppId = await GetAsync(SettingKeys.CtpAppId) ?? "simnow_client_test",
            AuthCode = await GetAsync(SettingKeys.CtpAuthCode) ?? string.Empty,
            UserProductInfo = await GetAsync(SettingKeys.CtpUserProductInfo) ?? string.Empty,
            TradeAddress = await GetAsync(SettingKeys.CtpTradeAddress) ?? string.Empty,
            MdAddress = await GetAsync(SettingKeys.CtpMdAddress) ?? string.Empty
        };
    }

    public async Task SaveCtpConfigAsync(Ctp.CtpConfig config)
    {
        await SetAsync(SettingKeys.CtpBrokerId, config.BrokerId);
        await SetAsync(SettingKeys.CtpUserId, config.UserId);
        await SetAsync(SettingKeys.CtpPassword, config.Password);
        await SetAsync(SettingKeys.CtpAppId, config.AppId);
        await SetAsync(SettingKeys.CtpAuthCode, config.AuthCode);
        await SetAsync(SettingKeys.CtpUserProductInfo, config.UserProductInfo);
        await SetAsync(SettingKeys.CtpTradeAddress, config.TradeAddress);
        await SetAsync(SettingKeys.CtpMdAddress, config.MdAddress);
    }

    public async Task<string> GetApiTokenAsync()
    {
        return await GetAsync(SettingKeys.ApiToken) ?? string.Empty;
    }

    public async Task<string> GetApiBaseUrlAsync()
    {
        return await GetAsync(SettingKeys.ApiBaseUrl) ?? "http://localhost:8082";
    }

    public async Task<int> GetDefaultLotAsync()
    {
        var value = await GetAsync(SettingKeys.TradingDefaultLot);
        return int.TryParse(value, out var lot) ? lot : 1;
    }

    public async Task<bool> GetAutoStartAsync()
    {
        var value = await GetAsync(SettingKeys.TradingAutoStart);
        return bool.TryParse(value, out var autoStart) && autoStart;
    }

    public async Task<int> GetHistoryRetentionDaysAsync()
    {
        var value = await GetAsync(SettingKeys.HistoryRetentionDays);
        return int.TryParse(value, out var days) ? days : 5;
    }

    public async Task<decimal> GetRiskAmountPerTradeAsync()
    {
        var value = await GetAsync(SettingKeys.RiskAmountPerTrade);
        return decimal.TryParse(value, out var amount) ? amount : 10000m;
    }
}
