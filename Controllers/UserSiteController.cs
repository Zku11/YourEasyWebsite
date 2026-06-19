using Microsoft.AspNetCore.Mvc;
using YourEasyWebsite.Entities;
using YourEasyWebsite.Models;

namespace YourEasyWebsite.Controllers
{
    public class UserSiteController : Controller
    {
        public IActionResult Index()
        {
            var pages = new List<UserPage>();
            pages.Add(new UserPage() { Name = "Sobre mí" });
            pages.Add(new UserPage() { Name = "Redes" });
            pages.Add(new UserPage() { Name = "Proyectos" });

            var userApps = new List<UserExternalApplication>();
            userApps.Add(new UserExternalLink() {Name = "Youtube"});
            userApps.Add(new UserExternalLink() { Name = "Facebook"});

            pages[0].ExternalApplications = userApps;

            var model = new UserSiteIndexViewModel()
            {
                UserSite = new UserSite(),
                UserPages = pages
            };

            return View(model);
        }
    }
}
