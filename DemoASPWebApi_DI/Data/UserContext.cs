using DemoASPWebApi_DI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoASPWebApi_DI.Data
{
    public class UserContext : DbContext
    {
     
        //Här kan man skicka in options som är parametrar som styr en context tex connectionsträng
        public UserContext(DbContextOptions options) : base(options)
        {
        }

        //Detta är en mappning mellan en User tabell i databasen och en lista User object.
        public virtual DbSet<User>Users { get; set; }
        
    }
}
