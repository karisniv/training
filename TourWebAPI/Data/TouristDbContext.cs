
using Microsoft.EntityFrameworkCore;
using TourWebAPI.Models;

namespace TourWebAPI.Data

{

    public class TouristDbContext : DbContext
    {

      


        public TouristDbContext(DbContextOptions<TouristDbContext> options) : base(options)

        {


        }
        public DbSet<Place> Places { get; set; }
        public DbSet<User> Users { get; set; }


    }

}
