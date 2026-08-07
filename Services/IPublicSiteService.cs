using Microsoft.EntityFrameworkCore;
using YourEasyWebsite.Entities;

namespace YourEasyWebsite.Services
{
    public interface IPublicSiteService
    {
        Task<UserSite> GetUserSiteByUser(string userId);
        Task<List<UserPage>> GetUserPagesByUserSite(string userId, Guid UserSiteId);
        Task<UserPage> GetUserPageByUserSite(string userId, Guid userSiteId, int userPageIndex);
        Task<List<UserExternalApplication>> GetUserApplications(string userId, int userPageIndex);
        Task<List<UserExternalApplication>> GetAllUserApplications(string userId);
        Task<List<StylableComponent>> GetAllStyles(string userId);
        Task<List<YouTubeVideo>> GetYoutubeVideos(Guid userYoutubeId);
        Task<List<UserNetworkFeaturedContent>> GetFeaturedContents(Guid UserNetworkId);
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

        public async Task<List<UserPage>> GetUserPagesByUserSite(string userId, Guid UserSiteId)
        {
            return await applicationDBContext.UserPages.Where(up => up.UserSiteId == UserSiteId).OrderBy(up => up.Order).ToListAsync();
        }

        public async Task<UserPage> GetUserPageByUserSite(string userId, Guid userSiteId, int userPageIndex)
        {
            return await applicationDBContext.UserPages.Where(up => up.UserSiteId == userSiteId && up.Order == userPageIndex).FirstOrDefaultAsync();
        }

        public async Task<List<UserExternalApplication>> GetUserApplications(string userId, int userPageIndex)
        {
            return await applicationDBContext.UserApplicationOrders
                .Where(o => o.Page.Order == userPageIndex && o.Page.UserSite.UserId == userId)
                .OrderBy(o => o.Order)
                .Select(o => o.ExternalApplication)
                .ToListAsync();
        }

        public async Task<List<UserExternalApplication>> GetAllUserApplications(string userId)
        {
            return await applicationDBContext.UserExternalApplications.Where(s => s.UserSite.UserId == userId).ToListAsync();
        }

        public async Task<List<StylableComponent>> GetAllStyles(string userId)
        {
            return await applicationDBContext.StylableComponents.Where(sc => sc.UserId == userId).ToListAsync();
        }

        public async Task<List<YouTubeVideo>> GetYoutubeVideos(Guid userYoutubeId)
        {
            return await applicationDBContext.YouTubeVideos.Where(yv => yv.UserYoutubeId == userYoutubeId).ToListAsync();
        }

        public async Task<List<UserNetworkFeaturedContent>> GetFeaturedContents(Guid UserNetworkId)
        {
            return await applicationDBContext.UserNetworkFeaturedContents.Where(fc => fc.UserGenericNetworkProfileId == UserNetworkId).ToListAsync();
        }
    }
}
