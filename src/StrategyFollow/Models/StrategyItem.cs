using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrategyFollow.Models;

[Table("StrategyItems")]
public class StrategyItem
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int StrategyId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Contract { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string ContractCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Direction { get; set; } = string.Empty;

    [Required]
    public decimal EntryRangeMin { get; set; }

    [Required]
    public decimal EntryRangeMax { get; set; }

    public decimal? StopLoss { get; set; }

    public decimal? TakeProfit { get; set; }

    public string? Logic { get; set; }

    /// <summary>监控中 / 已开仓 / 已过期 / 已平仓</summary>
    [MaxLength(20)]
    public string Status { get; set; } = "监控中";

    /// <summary>策略产生时间（服务器创建时间）</summary>
    public DateTime StrategyCreatedAt { get; set; } = DateTime.Now;

    /// <summary>策略生效日期（即TradeDate）</summary>
    public DateTime EffectiveDate { get; set; }

    /// <summary>品种过期日期（20:00自动更新或手动刷新时设置）</summary>
    public DateTime? ExpiredDate { get; set; }

    /// <summary>是否已触发（价格达到进场条件）</summary>
    public bool IsTriggered { get; set; }

    /// <summary>触发时间</summary>
    public DateTime? TriggerTime { get; set; }

    /// <summary>当前价格</summary>
    public decimal? CurrentPrice { get; set; }

    [ForeignKey("StrategyId")]
    public virtual Strategy? Strategy { get; set; }
}
