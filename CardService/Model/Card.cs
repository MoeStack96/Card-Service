using System.ComponentModel.DataAnnotations;

namespace CardService.Model;

public class Card
{
    [Key]
    [StringLength(4, MinimumLength = 1)]
    public string Id { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string PlayerName { get; set; } = null!;
    
    [Range(0, 99)]
    public int Number { get; set; }

    [Required]
    [StringLength(50)]
    public string Team { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string Position { get; set; } = null!;

    [Required]
    [StringLength(20)]
    public string Rarity { get; set; } = null!;

    [StringLength(300)]
    public string ImageUrl { get; set; } = null!;

}
