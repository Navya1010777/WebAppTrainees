using Microsoft.EntityFrameworkCore;

namespace WebAppTrainees.Models
{
    public class TraineeContext: DbContext
    {
        public TraineeContext() { }

        public TraineeContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Trainee> Trainees { get; set; } = null;

        //static string connectionstring = @"Data Source=IBM-8MT3SB4\SQLEXPRESS; Initial Catalog=TraineeDB; TrustServerCertificate=True; Integrated Security=True;";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
                base.OnConfiguring(optionsBuilder);
                //optionsBuilder.UseSqlServer(connectionstring);
            
        }

    }
}
