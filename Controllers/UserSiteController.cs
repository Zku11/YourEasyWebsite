using Microsoft.AspNetCore.Mvc;
using YourEasyWebsite.Models.PublicSite;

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

            var userApps = new List<UserExternalApplicationViewModel>();
            userApps.Add(new UserExternalLinkViewModel() {Name = "Youtube", Link = "https://www.youtube.com/",
                Description = "15 Características importantes de un buen sitio web. Descubre los factores clave a tener en cuenta al crear un sitio web. Interfaz fácil de usar." });
            userApps.Add(new UserSeparatorViewModel() { Name = "Separador", Description = "Esto es la descripción de un separador" });
            userApps.Add(new UserExternalLinkViewModel() { Name = "Facebook", Link = "https://www.facebook.com/" });

            var userApps2 = new List<UserExternalApplicationViewModel>();
            userApps2.Add(new UserSeparatorViewModel() { Name = "Separador 2", Description = "Esto es la descripción de un separador" });

            pages[0].ExternalApplications = userApps;
            pages[1].ExternalApplications = userApps2;
            pages[2].ExternalApplications = userApps;

            var userPagesNavItems = pages.Select(x => new UserSiteNavItem() { Name = x.Name, Selected = false }).ToList();

            if (UserPageIndex >= pages.Count)
            {
                UserPageIndex = 0;
            }

            userPagesNavItems[UserPageIndex].Selected = true;

            var model = new UserSiteIndexViewModel()
            {
                UserSite = new UserSiteViewModel(),
                UserSiteNavItems = userPagesNavItems,
                UserPage = pages[UserPageIndex]
            };

            return View(model);
        }
    }
}
