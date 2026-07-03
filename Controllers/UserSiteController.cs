using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Xml.Linq;
using YourEasyWebsite.Entities;
using YourEasyWebsite.Models.PublicSite;
using YourEasyWebsite.Services;

namespace YourEasyWebsite.Controllers
{
    public class UserSiteController : Controller
    {
        private readonly ApplicationDBContext applicationDBContext;
        private readonly ICurrentUserService currentUserService;
        private readonly IPublicSiteService publicSiteService;

        public UserSiteController(ApplicationDBContext applicationDBContext, ICurrentUserService currentUserService, IPublicSiteService publicSiteService)
        {
            this.applicationDBContext = applicationDBContext;
            this.currentUserService = currentUserService;
            this.publicSiteService = publicSiteService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(int UserPageIndex, string urlUserId)
        {
            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                if (string.IsNullOrEmpty(urlUserId))
                {
                    return BadRequest("Usuario no especificado");
                }
                userId = urlUserId;
            }

            var userSite = await publicSiteService.GetUserSiteByUser(userId);
            if (userSite is null)
            {
                return NotFound();
            }

            var pages = await publicSiteService.GetUserPageByUserSite(userSite.Id);

            var userPage = await applicationDBContext.UserPages
                .Where(up => up.UserSiteId == userSite.Id && up.Order == UserPageIndex)
                .FirstOrDefaultAsync();

            var pageViewModel = new UserPageViewModel(userPage);

            var userApps = await applicationDBContext.UserPages
                .Where(s => s.Order == UserPageIndex)
                .SelectMany(s => s.ExternalApplications)
                .ToListAsync();

            var userAppsViewModel = new List<UserExternalApplicationViewModel>();

            if (userApps is not null)
            {
                foreach (var userApp in userApps)
                {
                    if (userApp is UserExternalLink)
                    {
                        var externallink = (UserExternalLink)userApp;
                        userAppsViewModel.Add(new UserExternalLinkViewModel()
                        {
                            Id = userApp.Id,
                            Name = externallink.Name,
                            Link = externallink.Link,
                        });
                    }
                    else if (userApp is UserSeparator)
                    {
                        var separator = (UserSeparator)userApp;
                        userAppsViewModel.Add(new UserSeparatorViewModel()
                        {
                            Id = userApp.Id,
                            Name = separator.Name
                        });
                    }
                }
            }

            bool userLogged = false;

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                userLogged = true;
            }

            foreach (var userAppVM in userAppsViewModel)
            {
                userAppVM.isEditable = userLogged;
            }

            pageViewModel.ExternalApplications = userAppsViewModel;

            var userPagesNavItems = pages.Select(x => new UserSiteNavItem()
            {
                Name = x.Name,
                Selected = false,
                Order = x.Order,
                PageId = x.Id,
                IsEditable = userLogged
            }).ToList();

            userPagesNavItems[UserPageIndex].Selected = true;

            List<UserExternalApplication> externalApplications = null;

            if (userLogged)
            {
                externalApplications = await applicationDBContext.UserExternalApplications
                    .Where(s => s.Pages.Any(p => p.UserSite.UserId == userId))
                    .ToListAsync();
            }

            List<UserExternalApplicationViewModel> externalApps = new List<UserExternalApplicationViewModel>();

            foreach (var ki in externalApplications)
            {
                if (ki is UserExternalLink)
                {
                    var name = (UserExternalLink)ki;
                    externalApps.Add(new UserExternalLinkViewModel()
                    {
                        Id = ki.Id,
                        Name = ki.Name,
                        Link = name.Link
                    });
                }
                else if (ki is UserSeparator)
                {
                    var name = (UserSeparator)ki;
                    externalApps.Add(new UserSeparatorViewModel()
                    {
                        Id = ki.Id,
                        Name = ki.Name
                    });
                }
            }

            var model = new UserSiteIndexViewModel()
            {
                UserSite = new UserSiteViewModel() {Id = userSite.Id, Name = userSite.Name, UserId = userSite.UserId},
                UserSiteNavItems = userPagesNavItems,
                UserPage = pageViewModel,
                UserId = urlUserId,
                AllUserApplications = externalApps
            };

            return View(model);
        }

        public async Task<IActionResult> DeleteUserLink(Guid id)
        {
            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            var userLinkToDelete = await applicationDBContext.UserExternalApplications
                .FirstOrDefaultAsync(x => x.Id == id && x.Pages.Any(p => p.UserSite.UserId == userId));

            if (userLinkToDelete == null)
            {
                return NotFound("El enlace no existe o no tienes permisos para eliminarlo.");
            }

            applicationDBContext.UserExternalApplications.Remove(userLinkToDelete);
            await applicationDBContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteUserPage(Guid PageId)
        {
            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            var userPageToDelete = await applicationDBContext.UserPages.FirstOrDefaultAsync(x => x.Id == PageId && x.UserSite.UserId == userId);
            if (userPageToDelete == null)
            {
                return NotFound("El enlace no existe o no tienes permisos para eliminarlo.");
            }

            applicationDBContext.UserPages.Remove(userPageToDelete);
            await applicationDBContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> CreateUserPage()
        {
            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }
            var maxOrder = await applicationDBContext.UserPages.Where(up => up.UserSite.UserId == userId).MaxAsync(up => (int?)up.Order) ?? 0;
            maxOrder++;

            var userSite = await applicationDBContext.UserSites.FirstOrDefaultAsync(x => x.UserId == userId);
            if (userSite is null) {
                return StatusCode(500);
            }

            var userPage = new UserPage()
            {
                Name = "Nueva Pagina",
                Order = maxOrder,
                UserSite = userSite
            };

            applicationDBContext.Add(userPage);

            await applicationDBContext.SaveChangesAsync();

            return RedirectToAction("Index", new { UserPageIndex = userPage.Order });
        }

        public async Task<IActionResult> CreateUserApplication(UserApplicationType userApplicationType, Guid pageId)
        {
            var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId).FirstOrDefaultAsync();
            if (userPage is null)
            {
                return NotFound("Pagina no encontrada");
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
                    return BadRequest();
            }

            applicationDBContext.Add(userExternalApplication);
            await applicationDBContext.SaveChangesAsync();
            return RedirectToAction("Index", new { UserPageIndex = userPage.Order});
        }

        public async Task<IActionResult> PlaceUserApplication(Guid userApplicationId, Guid pageId)
        {
            var userApplication = await applicationDBContext.UserExternalApplications
                .Where(ua => ua.Id == userApplicationId)
                .Include(ua => ua.Pages)
                .FirstOrDefaultAsync();

            if (userApplication is null)
            {
                return BadRequest();
            }

            var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId).FirstOrDefaultAsync();

            if (userPage is null)
            {
                return BadRequest();
            }

            userApplication.Pages.Add(userPage);
            await applicationDBContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> RemoveUserApplication(Guid userApplicationId, Guid pageId)
        {
            var userApplication = await applicationDBContext.UserExternalApplications
                .Where(ua => ua.Id == userApplicationId)
                .Include(ua => ua.Pages)
                .FirstOrDefaultAsync();

            if (userApplication is null)
            {
                return BadRequest();
            }

            var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId).FirstOrDefaultAsync();

            if (userPage is null)
            {
                return BadRequest();
            }

            userApplication.Pages.Remove(userPage);
            await applicationDBContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
