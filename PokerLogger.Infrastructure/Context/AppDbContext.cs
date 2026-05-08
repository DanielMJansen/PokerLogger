using Microsoft.EntityFrameworkCore;
using PokerLogger.Domain.Entities;

namespace PokerLogger.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<Participation> Participations { get; set; }
    
}

