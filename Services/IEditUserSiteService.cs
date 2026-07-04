using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using YourEasyWebsite.Entities;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Services
{
    public interface IEditUserSiteService
    {
        Task<bool> CreateUserApplication(string userId, UserApplicationType userApplicationType, Guid pageId);
        Task<bool> CreateUserPage(string userId);
        Task<bool> DeleteUserApplication(string userId, Guid userLinkId);
        Task<bool> DeleteUserPage(string userId, Guid pageId);
    }

    public class EditUserSiteService : IEditUserSiteService
    {
        private readonly ApplicationDBContext applicationDBContext;

        public EditUserSiteService(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task<bool> DeleteUserApplication(string userId, Guid userLinkId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userLinkToDelete = await applicationDBContext.UserExternalApplications
                    .FirstOrDefaultAsync(x => x.Id == userLinkId && x.Pages.Any(p => p.UserSite.UserId == userId));

                if (userLinkToDelete == null)
                {
                    return false;
                }

                applicationDBContext.UserExternalApplications.Remove(userLinkToDelete);
                await applicationDBContext.SaveChangesAsync();
                
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> DeleteUserPage(string userId, Guid pageId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userPageDelete = await applicationDBContext.UserPages.FirstOrDefaultAsync(x => x.Id == pageId && x.UserSite.UserId == userId);
                if (userPageDelete is null)
                {
                    return false;
                }
                applicationDBContext.UserPages.Remove(userPageDelete);
                await applicationDBContext.SaveChangesAsync();
                
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> CreateUserPage(string userId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var maxOrder = await applicationDBContext.UserPages
                    .Where(up => up.UserSite.UserId == userId)
                    .MaxAsync(up => (int?)up.Order) ?? -1;
                maxOrder++;

                var userSite = await applicationDBContext.UserSites.FirstOrDefaultAsync(x => x.UserId == userId);
                if (userSite is null)
                {
                    return false;
                }

                var userPage = new UserPage()
                {
                    Name = "Nueva Pagina",
                    Order = maxOrder,
                    UserSite = userSite
                };

                applicationDBContext.Add(userPage);
                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> CreateUserApplication(string userId, UserApplicationType userApplicationType, Guid pageId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId).FirstOrDefaultAsync();
                if (userPage is null)
                {
                    return false;
                }

                UserExternalApplication userExternalApplication;

                switch (userApplicationType)
                {
                    case UserApplicationType.link:
                        userExternalApplication = new UserExternalLink()
                        {
                            Pages = new List<UserPage> { userPage },
                            Name = "Nuevo enlace",
                            Link = "www",
                            Description = "Agregar descripción"
                        };
                        break;
                    case UserApplicationType.separator:
                        userExternalApplication = new UserSeparator()
                        {
                            Pages = new List<UserPage> { userPage },
                            Name = "Nuevo separador",
                            Description = "Agregar descripción"
                        };
                        break;
                    default:
                        return false;
                }

                applicationDBContext.Add(userExternalApplication);
                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}
