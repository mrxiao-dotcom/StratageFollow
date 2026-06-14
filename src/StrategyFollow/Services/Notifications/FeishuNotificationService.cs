using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Text.Json;

namespace StrategyFollow.Services.Notifications;

public class FeishuNotificationService
{
    private readonly ILogger<FeishuNotificationService> _logger;
    private readonly Config.ConfigService _configService;
    private HttpClient? _httpClient;

    public FeishuNotificationService(ILogger<FeishuNotificationService> logger, Config.ConfigService configService)
    {
        _logger = logger;
        _configService = configService;
    }

    public async Task InitializeAsync()
    {
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        await Task.CompletedTask;
    }

    public async Task<string?> GetWebhookUrlAsync()
    {
        return await _configService.GetAsync(Models.SettingKeys.FeishuWebhookUrl);
    }

    public async Task SetWebhookUrlAsync(string url)
    {
        await _configService.SetAsync(Models.SettingKeys.FeishuWebhookUrl, url);
    }

    public async Task<bool> IsEnabledAsync()
    {
        var url = await GetWebhookUrlAsync();
        return !string.IsNullOrWhiteSpace(url);
    }

    public async Task SendTriggeredAsync(string contractCode, string direction, decimal triggerPrice, decimal lots)
    {
        if (!await IsEnabledAsync())
            return;

        var webhookUrl = await GetWebhookUrlAsync();
        if (string.IsNullOrWhiteSpace(webhookUrl))
            return;

        try
        {
            var message = new
            {
                msg_type = "interactive",
                card = new
                {
                    config = new { wide_screen_mode = true },
                    header = new
                    {
                        title = new { tag = "plain_text", content = "策略信号触发" },
                        template = direction == "多" ? "red" : "green"
                    },
                    elements = new object[]
                    {
                        new { tag = "div", text = new { tag = "lark_md", content = $"**合约:** {contractCode}" } },
                        new { tag = "div", text = new { tag = "lark_md", content = $"**方向:** {direction}" } },
                        new { tag = "div", text = new { tag = "lark_md", content = $"**触发价:** {triggerPrice:F2}" } },
                        new { tag = "div", text = new { tag = "lark_md", content = $"**开仓手数:** {lots}" } },
                        new { tag = "hr" },
                        new { tag = "note", elements = new[] { new { tag = "plain_text", content = $"触发时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}" } } }
                    }
                }
            };

            var json = JsonSerializer.Serialize(message);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient!.PostAsync(webhookUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("飞书通知发送成功: 合约={Contract}, 方向={Direction}", contractCode, direction);
            }
            else
            {
                _logger.LogWarning("飞书通知发送失败: {StatusCode}, {Response}", response.StatusCode, responseContent);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "发送飞书通知失败");
        }
    }

    public async Task SendOpenedAsync(string contractCode, string direction, decimal openPrice, decimal lots, decimal stopLoss)
    {
        if (!await IsEnabledAsync())
            return;

        var webhookUrl = await GetWebhookUrlAsync();
        if (string.IsNullOrWhiteSpace(webhookUrl))
            return;

        try
        {
            var message = new
            {
                msg_type = "interactive",
                card = new
                {
                    config = new { wide_screen_mode = true },
                    header = new
                    {
                        title = new { tag = "plain_text", content = "订单已开仓" },
                        template = direction == "多" ? "red" : "green"
                    },
                    elements = new object[]
                    {
                        new { tag = "div", text = new { tag = "lark_md", content = $"**合约:** {contractCode}" } },
                        new { tag = "div", text = new { tag = "lark_md", content = $"**方向:** {direction}" } },
                        new { tag = "div", text = new { tag = "lark_md", content = $"**开仓价:** {openPrice:F2}" } },
                        new { tag = "div", text = new { tag = "lark_md", content = $"**开仓手数:** {lots}" } },
                        new { tag = "div", text = new { tag = "lark_md", content = $"**止损价:** {stopLoss:F2}" } },
                        new { tag = "hr" },
                        new { tag = "note", elements = new[] { new { tag = "plain_text", content = $"开仓时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}" } } }
                    }
                }
            };

            var json = JsonSerializer.Serialize(message);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient!.PostAsync(webhookUrl, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("飞书开仓通知发送成功: 合约={Contract}, 方向={Direction}", contractCode, direction);
            }
            else
            {
                _logger.LogWarning("飞书开仓通知发送失败: {StatusCode}, {Response}", response.StatusCode, responseContent);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "发送飞书开仓通知失败");
        }
    }
}
