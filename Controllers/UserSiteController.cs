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

        public UserSiteController(ApplicationDBContext applicationDBContext, ICurrentUserService currentUserService)
        {
            this.applicationDBContext = applicationDBContext;
            this.currentUserService = currentUserService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(int UserPageIndex, string urlUserId)
        {
            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                //return Unauthorized("Usuario no identificado.");
                userId = urlUserId;
            }

            var userSite = await applicationDBContext.UserSites.Where(us => us.UserId == userId).FirstOrDefaultAsync();
            if (userSite is null)
            {
                //return RedirectToAction("Home", "Error");
            }

            var pages = await applicationDBContext.UserPages.Where(up => up.UserSiteId == userSite.Id).OrderBy(up => up.Order).ToListAsync();

            var pageViewModel = await applicationDBContext.UserPages
                .Where(up => up.UserSiteId == userSite.Id && up.Order == UserPageIndex)
                .Select(up => new UserPageViewModel()
            {
                Id = up.Id,
                Name = up.Name,
                UserSiteId = userSite.Id,
            }).FirstOrDefaultAsync();

            /*var page2 = await applicationDBContext.UserPages
                .Where(up => up.UserSiteId == userSite.Id && up.Order == UserPageIndex)
                .ToListAsync();

            var app2 = applicationDBContext.Add(
                new UserExternalLink()
                {
                    Name = "Youtube",
                    Link = "www.youtube.com",
                    Pages = page2
                }
                );
            applicationDBContext.SaveChanges();*/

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

            var userPagesNavItems = pages.Select(x => new UserSiteNavItem() { Name = x.Name, Selected = false }).ToList();

            userPagesNavItems[UserPageIndex].Selected = true;

            var model = new UserSiteIndexViewModel()
            {
                UserSite = new UserSiteViewModel() {Id = userSite.Id, Name = userSite.Name, UserId = userSite.UserId},
                UserSiteNavItems = userPagesNavItems,
                UserPage = pageViewModel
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

            var userLinkParaBorrar = await applicationDBContext.UserExternalApplications
                .FirstOrDefaultAsync(x => x.Id == id && x.Pages.Any(p => p.UserSite.UserId == userId));

            if (userLinkParaBorrar == null)
            {
                return NotFound("El enlace no existe o no tienes permisos para eliminarlo.");
            }

            applicationDBContext.UserExternalApplications.Remove(userLinkParaBorrar);
            await applicationDBContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
