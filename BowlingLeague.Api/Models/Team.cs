using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BowlingLeague.Api.Models;

[Table("Teams")]
public class Team
{
    [Key]
    public int TeamID { get; set; }

    [Required]
    [MaxLength(50)]
    public string TeamName { get; set; } = string.Empty;

    // We don't actually need CaptainID for this assignment, but we keep it
    // to accurately reflect the database schema.
    public int? CaptainID { get; set; }

    // Navigation collection of bowlers on this team.
    public ICollection<Bowler> Bowlers { get; set; } = new List<Bowler>();
}

