using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrategyFollow.Models;

[Table("Positions")]
public class Position
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int StrategyItemId { get; set; }

    [Required]
    public int StrategyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string OrderId { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string InstrumentId { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Direction { get; set; } = string.Empty;

    [Required]
    public decimal OpenPrice { get; set; }

    [Required]
    public int OpenQuantity { get; set; }

    [Required]
    public DateTime OpenDate { get; set; }

    [Required]
    public TimeSpan OpenTime { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "持仓中";

    public decimal? ClosePrice { get; set; }

    public DateTime? CloseDate { get; set; }

    public TimeSpan? CloseTime { get; set; }

    [MaxLength(50)]
    public string? CloseReason { get; set; }

    public decimal FloatingProfit { get; set; }

    public decimal Commission { get; set; }

    public decimal? StopLoss { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("StrategyItemId")]
    public virtual StrategyItem? StrategyItem { get; set; }

    [ForeignKey("StrategyId")]
    public virtual Strategy? Strategy { get; set; }
}

public static class PositionStatus
{
    public const string Monitoring = "监控中";
    public const string Holding = "持仓中";
    public const string ClosedByStopLoss = "止损平仓";
    public const string ClosedByTakeProfit = "止盈平仓";
    public const string ClosedManually = "手动平仓";
}
