using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrategyFollow.Models;

[Table("AppSettings")]
public class AppSetting
{
    [Key]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Value { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

public static class SettingKeys
{
    public const string CtpBrokerId = "Ctp_BrokerId";
    public const string CtpUserId = "Ctp_UserId";
    public const string CtpPassword = "Ctp_Password";
    public const string CtpAppId = "Ctp_AppId";
    public const string CtpAuthCode = "Ctp_AuthCode";
    public const string CtpUserProductInfo = "Ctp_UserProductInfo";
    public const string CtpTradeAddress = "Ctp_TradeAddress";
    public const string CtpMdAddress = "Ctp_MdAddress";
    public const string ApiToken = "Api_Token";
    public const string ApiBaseUrl = "Api_BaseUrl";
    public const string TradingDefaultLot = "Trading_DefaultLot";
    public const string TradingAutoStart = "Trading_AutoStart";
    public const string HistoryDays = "History_Days";
    public const string UIRefreshInterval = "UI_RefreshInterval";
    public const string RefreshInterval = "Refresh_Interval";
    public const string DefaultStopLossPoints = "Trading_DefaultStopLoss";
    public const string DefaultTakeProfitPoints = "Trading_DefaultTakeProfit";
    public const string UseFixedStopLoss = "Trading_UseFixedStopLoss";
    public const string UseTrailingStop = "Trading_UseTrailingStop";
    public const string EnableAutoTrading = "Trading_EnableAutoTrading";
    public const string ShowProfitLoss = "UI_ShowProfitLoss";
    public const string ShowMaxProfitLoss = "UI_ShowMaxProfitLoss";
    public const string ShowCommission = "UI_ShowCommission";
    public const string EnableSoundAlert = "Alert_EnableSound";
    public const string EnablePopupAlert = "Alert_EnablePopup";
    public const string ProfitAlertThreshold = "Alert_ProfitThreshold";
    public const string HistoryRetentionDays = "History_RetentionDays";
    public const string FeishuWebhookUrl = "Feishu_WebhookUrl";
    public const string RiskAmountPerTrade = "Trading_RiskAmount";
}
