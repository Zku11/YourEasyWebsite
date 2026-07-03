using Microsoft.EntityFrameworkCore;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Services
{
    public interface IPublicSiteService
    {
        Task<UserSite> GetUserSiteByUser(string userId);
        Task<List<UserPage>> GetUserPageByUserSite(Guid UserSiteId);
    }

    public class PublicSiteService : IPublicSiteService
    {
        private readonly ApplicationDBContext applicationDBContext;

        public PublicSiteService(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task<UserSite> GetUserSiteByUser(string userId)
        {
            return await applicationDBContext.UserSites.Where(us => us.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task<List<UserPage>> GetUserPageByUserSite(Guid UserSiteId)
        {
            return await applicationDBContext.UserPages.Where(up => up.UserSiteId == UserSiteId).OrderBy(up => up.Order).ToListAsync();
        }
    }
}
