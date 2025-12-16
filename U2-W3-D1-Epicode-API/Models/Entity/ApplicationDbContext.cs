using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace U2_W3_D1_Epicode_API.Models.Entity
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<Student> Students { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }

        public ApplicationDbContext(DbContextOptions <ApplicationDbContext> options) : base(options)
        {


        }

         


    }
}
