using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite
{
    public class ApplicationDBContext : IdentityDbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> dbContextOptions) : base(dbContextOptions){}

        public DbSet<UserExternalApplication> UserExternalApplications { get; set; }
        public DbSet<UserSite> UserSites { get; set; }
        public DbSet<UserPage> UserPages { get; set; }
        public DbSet<UserExternalLink> UserExternalLinks { get; set; }
        public DbSet<UserSeparator> UserSeparators { get; set; }
        public DbSet<UserApplicationOrder> UserApplicationOrders { get; set; }
        public DbSet<StylableComponent> StylableComponents { get; set; }
        public DbSet<UserYoutube> UserYoutubes { get; set; }
        public DbSet<YouTubeVideo> YouTubeVideos { get; set; }
        public DbSet<UserPageHeader> UserPageHeaders { get; set; }
        public DbSet<UserGenericNetworkProfile> UserGenericNetworkProfiles { get; set; }
        public DbSet<UserNetworkFeaturedContent> UserNetworkFeaturedContents { get; set; }
        public DbSet<UserAboutMe> UserAboutMes { get; set; }
    }
}
