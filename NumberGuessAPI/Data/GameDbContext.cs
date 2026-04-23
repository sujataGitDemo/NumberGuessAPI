using Microsoft.EntityFrameworkCore;
using NumberGuessAPI.Model;

namespace NumberGuessAPI.Data
{
    public class GameDbContext: DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options): base(options)
        {
            
        }
        public DbSet<GameState> GameStates { get; set; }
    }
}
