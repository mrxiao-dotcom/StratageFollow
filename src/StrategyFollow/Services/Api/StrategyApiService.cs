using System.Net.Http.Headers;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using StrategyFollow.Models;

namespace StrategyFollow.Services.Api;

public class StrategyApiService : IDisposable
{
    private HttpClient _httpClient;
    private readonly ILogger<StrategyApiService> _logger;
    private string _token = string.Empty;
    private string _baseUrl = "http://localhost:8082";

    public StrategyApiService(ILogger<StrategyApiService> logger)
    {
        _logger = logger;
        _httpClient = CreateHttpClient();
    }

    private HttpClient CreateHttpClient()
    {
        return new HttpClient { BaseAddress = new Uri(_baseUrl) };
    }

    public void SetBaseUrl(string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            _logger.LogWarning("SetBaseUrl 被调用时传入空值，跳过设置");
            return;
        }
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
        {
            _logger.LogWarning("SetBaseUrl 无效的URL: {Url}", baseUrl);
            return;
        }
        _baseUrl = baseUrl;
        _httpClient?.Dispose();
        _httpClient = CreateHttpClient();
        _logger.LogInformation("HttpClient 已重新创建，BaseAddress: {Url}", baseUrl);
    }

    public void SetToken(string token)
    {
        _token = token ?? string.Empty;
    }

    private void AddAuthHeader(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(_token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        }
    }

    public async Task<List<StrategyInfo>> GetStrategiesAsync(DateTime? startDate = null, DateTime? endDate = null, bool isSelected = false)
    {
        try
        {
            // 自动判断：如果未指定日期，根据当前时间判断查询哪天的策略
            // 18:00 之前 → 只能获取昨天的策略（今天的尚未发布）
            // 18:00 之后 → 获取今天的策略
            var now = DateTime.Now;
            if (!startDate.HasValue && !endDate.HasValue)
            {
                if (now.Hour < 18)
                {
                    // 18点前：取昨天
                    startDate = DateTime.Today.AddDays(-1);
                    endDate = DateTime.Today.AddDays(-1);
                }
                else
                {
                    // 18点后：取今天
                    startDate = DateTime.Today;
                    endDate = DateTime.Today;
                }
            }

            // 构建查询参数
            var queryParams = new List<string>();
            if (startDate.HasValue)
                queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue)
                queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            queryParams.Add("page=1");
            queryParams.Add("pageSize=100"); // 获取足够多的数据

            var queryString = string.Join("&", queryParams);
            var url = $"/api/strategy?{queryString}";

            _logger.LogInformation("获取策略列表: {Url}", url);

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            AddAuthHeader(request);
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            _logger.LogDebug("API原始响应: {Content}", content);

            // API返回的是 {success, message, data: [...]} 格式
            var result = JsonSerializer.Deserialize<ApiResponseWithListData>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var strategies = result?.Data ?? new List<StrategyInfo>();
            if (result?.Success != true)
            {
                _logger.LogWarning("API返回失败: {Message}", result?.Message);
            }
            _logger.LogInformation("获取到 {Count} 条策略", strategies.Count);
            return strategies;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON解析失败，请检查API响应格式");
            return new List<StrategyInfo>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取策略列表失败");
            return new List<StrategyInfo>();
        }
    }

    /// <summary>
    /// 获取服务器上最新有策略的日期
    /// </summary>
    public async Task<DateTime?> GetLatestServerDateAsync()
    {
        var now = DateTime.Now;
        var targetDate = now.Hour < 18 ? DateTime.Today.AddDays(-1) : DateTime.Today;

        // 最多回溯查找7天
        for (int i = 0; i < 7; i++)
        {
            var checkDate = targetDate.AddDays(-i);
            var strategies = await GetStrategiesAsync(checkDate, checkDate);
            if (strategies.Count > 0)
            {
                _logger.LogInformation("服务器最新有策略的日期: {Date}, 策略数: {Count}", checkDate.ToString("yyyy-MM-dd"), strategies.Count);
                return checkDate;
            }
        }

        _logger.LogWarning("服务器最近7天内没有找到任何策略");
        return null;
    }

    /// <summary>
    /// 根据当前时间返回目标策略日期。
    /// 18:00 前返回昨天(T-1)，18:00后返回今天(T)。
    /// 如果今天没有策略，自动回退到昨天。
    /// </summary>
    public DateTime GetTargetDate()
    {
        return DateTime.Now.Hour < 18 ? DateTime.Today.AddDays(-1) : DateTime.Today;
    }

    public async Task<StrategyDetail?> GetStrategyDetailAsync(int strategyId, bool isSelected = true)
    {
        try
        {
            var url = $"/api/strategy/{strategyId}";
            
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            AddAuthHeader(request);
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            _logger.LogDebug("策略详情原始响应: {Content}", content);
            
            var result = JsonSerializer.Deserialize<ApiResponse<StrategyDetail>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result?.Data;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取策略详情失败, ID: {StrategyId}", strategyId);
            return null;
        }
    }

    public async Task<List<StrategyItem>> ParseStrategyItemsAsync(string summaryJson, DateTime strategyCreatedAt)
    {
        try
        {
            _logger.LogInformation("解析策略摘要 JSON: {Json}", summaryJson);
            
            var items = JsonSerializer.Deserialize<List<SummaryItem>>(summaryJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (items == null)
            {
                _logger.LogWarning("策略摘要反序列化为 null");
                return new List<StrategyItem>();
            }

            _logger.LogInformation("解析出 {Count} 个品种", items.Count);
            
            return items.Select(item => new StrategyItem
            {
                Contract = item.Contract ?? string.Empty,
                ContractCode = ExtractContractCode(item.Contract ?? string.Empty),
                Direction = item.Direction ?? string.Empty,
                EntryRangeMin = ParsePriceRange(item.EntryRange).min,
                EntryRangeMax = ParsePriceRange(item.EntryRange).max,
                StopLoss = string.IsNullOrEmpty(item.StopLoss) ? null : ParseDecimal(item.StopLoss),
                TakeProfit = string.IsNullOrEmpty(item.TakeProfit) ? null : ParseDecimal(item.TakeProfit),
                Logic = item.Logic,
                StrategyCreatedAt = strategyCreatedAt
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "解析策略摘要失败: {Summary}", summaryJson);
            return new List<StrategyItem>();
        }
    }

    private string ExtractContractCode(string contract)
    {
        if (string.IsNullOrWhiteSpace(contract))
            return string.Empty;
            
        var match = System.Text.RegularExpressions.Regex.Match(contract, @"\((\w+)\d*\)");
        if (match.Success)
            return match.Groups[1].Value;
            
        var parts = contract.Split(' ');
        // parts[^1] 表示最后一个元素
        return parts.Length > 0 ? parts[^1] : contract;
    }

    private (decimal min, decimal max) ParsePriceRange(string? range)
    {
        if (string.IsNullOrEmpty(range))
            return (0, 0);

        var parts = range.Split('-');
        if (parts.Length == 2)
        {
            var min = ParseDecimal(parts[0].Trim());
            var max = ParseDecimal(parts[1].Trim());
            return (min, max);
        }

        var single = ParseDecimal(range.Trim());
        return (single, single);
    }

    private decimal ParseDecimal(string value)
    {
        if (decimal.TryParse(value.Trim(), out var result))
            return result;
        return 0;
    }

    public async Task<Strategy?> FetchAndImportStrategyAsync(int externalId, bool isSelected = true, string? title = null)
    {
        var detail = await GetStrategyDetailAsync(externalId, isSelected);
        if (detail == null) return null;

        _logger.LogInformation("获取策略详情: Id={Id}, Title={Title}, Summary长度={Len}", 
            detail.Id, detail.Title, detail.Summary?.Length ?? 0);

        // 优先使用 Date 字段，其次使用 TradeDate
        var tradeDateStr = !string.IsNullOrEmpty(detail.Date) ? detail.Date : detail.TradeDate;
        var tradeDate = string.IsNullOrEmpty(tradeDateStr) 
            ? DateTime.Today 
            : DateTime.TryParse(tradeDateStr, out var td) ? td : DateTime.Today;

        // 从标题中提取策略时间（标题格式: "2026-06-12|品种..."）
        DateTime strategyCreatedAt;
        
        if (!TryExtractTimeFromTitle(title ?? detail.Title ?? "", out strategyCreatedAt))
        {
            // 如果提取失败，使用当前时间
            strategyCreatedAt = DateTime.Now;
            _logger.LogWarning("策略 {Id} 无法从标题提取时间，使用当前时间: {Title}", detail.Id, title);
        }
        else
        {
            _logger.LogInformation("策略 {Id} 从标题提取时间: {Time} <- {Title}", detail.Id, strategyCreatedAt, title);
        }

        var strategy = new Strategy
        {
            ExternalId = detail.Id,
            Title = detail.Title,
            TradeDate = tradeDate,
            Summary = detail.Summary ?? "[]",
            Content = detail.Content,
            CreatedAt = strategyCreatedAt,
            UpdatedAt = string.IsNullOrEmpty(detail.UpdatedAt) ? null : DateTimeOffset.Parse(detail.UpdatedAt).LocalDateTime,
            IsSelected = isSelected  // 标记是精选还是普通
        };

        var items = await ParseStrategyItemsAsync(detail.Summary ?? "[]", strategyCreatedAt);
        _logger.LogInformation("策略 {Id} 解析出 {Count} 个品种", externalId, items.Count);
        strategy.Items = items;

        return strategy;
    }

    /// <summary>
    /// 从标题中提取策略生成时间
    /// 标题格式: "2026-06-12|品种|策略精选" -> 提取 2026-06-12
    /// </summary>
    private bool TryExtractTimeFromTitle(string title, out DateTime result)
    {
        result = DateTime.Now;
        
        if (string.IsNullOrEmpty(title))
            return false;

        // 匹配格式: "2026-06-12|品种" -> 提取日期部分
        var match = System.Text.RegularExpressions.Regex.Match(title, @"^(\d{4}-\d{2}-\d{2})\|");
        if (match.Success && DateTime.TryParse(match.Groups[1].Value, out result))
        {
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public string? Timestamp { get; set; }
}

public class ApiResponseWithListData
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public List<StrategyInfo>? Data { get; set; }
    public string? Timestamp { get; set; }
}

public class PagedData<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class StrategyInfo
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Date { get; set; }
    public string? TradeDate { get; set; }
    public string? CreatedAt { get; set; }
    public int ItemCount { get; set; }
}

public class StrategyDetail
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Date { get; set; }
    public string? Summary { get; set; }
    public string? Content { get; set; }
    public string? TradeDate { get; set; }
    public string? CreatedAt { get; set; }
    public string? UpdatedAt { get; set; }
}

public class SummaryItem
{
    public string? Contract { get; set; }
    public string? Direction { get; set; }
    public string? EntryRange { get; set; }
    public string? StopLoss { get; set; }
    public string? TakeProfit { get; set; }
    public string? Logic { get; set; }
}
