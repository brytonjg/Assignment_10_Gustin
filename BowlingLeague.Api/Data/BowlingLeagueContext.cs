using BowlingLeague.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BowlingLeague.Api.Data;

// This DbContext is the EF Core representation of the BowlingLeague database.
// #TODO: If you add more tables later (e.g., tournaments), add DbSet<T> properties here.
public class BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options) : DbContext(options)
{
    public DbSet<Bowler> Bowlers { get; set; }
    public DbSet<Team> Teams { get; set; }
}

