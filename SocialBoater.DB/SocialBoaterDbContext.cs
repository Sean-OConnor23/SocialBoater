using Microsoft.EntityFrameworkCore;
using SocialBoater.Shared.Models;

namespace SocialBoater.DB
{
    public class SocialBoaterDbContext : DbContext
    {
        public SocialBoaterDbContext(DbContextOptions<SocialBoaterDbContext> options) : base(options) { }
        public DbSet<UserProfile> UserProfiles { get; set; }
    }
}
