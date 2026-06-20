using Microsoft.AspNetCore.Mvc;
using YourEasyWebsite.Entities;
using YourEasyWebsite.Models;

namespace YourEasyWebsite.Controllers
{
    public class UserSiteController : Controller
    {
        public IActionResult Index(int UserPageIndex)
        {
            var pages = new List<UserPageViewModel>();
            pages.Add(new UserPageViewModel() { Name = "Sobre mí" });
            pages.Add(new UserPageViewModel() { Name = "Redes" });
            pages.Add(new UserPageViewModel() { Name = "Proyectos" });

            var userApps = new List<UserExternalLinkViewModel>();
            userApps.Add(new UserExternalLinkViewModel() {Name = "Youtube", Link = "https://www.youtube.com/" });
            userApps.Add(new UserExternalLinkViewModel() { Name = "Facebook", Link = "https://www.facebook.com/" });

            pages[0].ExternalApplications = userApps;
            pages[1].ExternalApplications = userApps;
            pages[2].ExternalApplications = userApps;

            var model = new UserSiteIndexViewModel()
            {
                UserSite = new UserSiteViewModel(),
                UserPagesNames = pages.Select(x => x.Name).ToList(),
                UserPage = pages[UserPageIndex]
            };

            return View(model);
        }
    }
}
