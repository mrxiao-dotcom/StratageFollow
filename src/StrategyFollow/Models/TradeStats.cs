using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrategyFollow.Models;

[Table("TradeStats")]
public class TradeStats
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string StatDate { get; set; } = string.Empty;

    public int TotalStrategies { get; set; }

    public int TotalSignals { get; set; }

    public int TotalPositions { get; set; }

    public int TotalProfit { get; set; }

    public int TotalLoss { get; set; }

    public decimal TotalProfitAmount { get; set; }

    public decimal TotalLossAmount { get; set; }

    public decimal MaxProfit { get; set; }

    public decimal MaxLoss { get; set; }

    public decimal NetProfit { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
