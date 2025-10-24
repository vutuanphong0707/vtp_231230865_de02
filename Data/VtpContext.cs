using Microsoft.EntityFrameworkCore;
namespace vtp_231230865_de02.Data
{
    public class VtpContext : DbContext
    {
        public VtpContext(DbContextOptions<VtpContext> options)
            : base(options)
        {
        }
        public DbSet<vtp_231230865_de02.Models.VtpCatalog> VtpCatalog { get; set; } = default!;

    }
}

