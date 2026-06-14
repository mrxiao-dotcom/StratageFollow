using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StrategyFollow.Models;

[Table("Instruments")]
public class Instrument
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string InstrumentId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string ProductClass { get; set; } = string.Empty;

    [MaxLength(20)]
    public string ExchangeId { get; set; } = string.Empty;

    public decimal? LastPrice { get; set; }

    public decimal? BidPrice1 { get; set; }

    public int? BidVolume1 { get; set; }

    public decimal? AskPrice1 { get; set; }

    public int? AskVolume1 { get; set; }

    public DateTime LastUpdateTime { get; set; } = DateTime.Now;
}
