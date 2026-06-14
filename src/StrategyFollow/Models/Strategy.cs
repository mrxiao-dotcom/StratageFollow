using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrategyFollow.Models;

[Table("Strategies")]
public class Strategy
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int ExternalId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime TradeDate { get; set; }

    [Required]
    public string Summary { get; set; } = "[]";

    public string? Content { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime ImportedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 是否为精选策略（false=普通策略）
    /// </summary>
    public bool IsSelected { get; set; } = true;

    public virtual ICollection<StrategyItem> Items { get; set; } = new List<StrategyItem>();

    public virtual ICollection<Position> Positions { get; set; } = new List<Position>();
}
