using Microsoft.EntityFrameworkCore;
using IDP.DocumentProcessing.API.Models;

namespace IDP.DocumentProcessing.API.Data
{
    public class IDPDbContext : DbContext
    {
        public IDPDbContext(DbContextOptions<IDPDbContext> options) : base(options)
        {
        }
        public DbSet<Document> Documents { get; set; }

    }

}