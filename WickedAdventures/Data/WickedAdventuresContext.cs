using Microsoft.EntityFrameworkCore;
using WickedAdventures.Models;
namespace WickedAdventures.Data;
public class WickedAdventuresContext(DbContextOptions<WickedAdventuresContext> options) : DbContext(options)
{
    public DbSet<WickedAdventures.Models.Booking> Booking { get; set; } = default!;
    public DbSet<WickedAdventures.Models.AdventureType> AdventureType { get; set; } = default!;


}

