using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YourEasyWebsite.Entities;
using YourEasyWebsite.Migrations;
using YourEasyWebsite.Models;
using YourEasyWebsite.Models.PublicSite;
using YourEasyWebsite.Services;

namespace YourEasyWebsite.Controllers
{
    public class UserSiteController : Controller
    {
        private readonly ICurrentUserService currentUserService;
        private readonly IPublicSiteService publicSiteService;
        private readonly IEditUserSiteService editUserSiteService;

        public UserSiteController(
            ICurrentUserService currentUserService,
            IPublicSiteService publicSiteService,
            IEditUserSiteService editUserSiteService,
            IYouTubeDataApiService youTubeDataApiService)
        {
            this.currentUserService = currentUserService;
            this.publicSiteService = publicSiteService;
            this.editUserSiteService = editUserSiteService;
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

            if (userSite is null && currentUserService.IsAuthenticated())
            {
                await editUserSiteService.CreateUserSite(userId);
                await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.userPage);
                await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.userSite);
                await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.separator);
                await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.link);
                await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.userYoutube);
                await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.pageHeader);
                await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.userNetwork);
                await editUserSiteService.CreateUserPage(userId);
            }

            if (userSite is null)
            {
                return NotFound("Sitio no encontrado");
            }

            List<UserPage> pages = await publicSiteService.GetUserPagesByUserSite(userId, userSite.Id);

            UserPage userPage = pages.Where(p => p.Order == UserPageIndex).FirstOrDefault();

            if (userPage is null)
            {
                return NotFound("UserPage no encontrada");
            }

            UserPageViewModel pageViewModel = new UserPageViewModel(userPage);

            List<UserExternalApplication> userApps = await publicSiteService.GetUserApplications(userId, UserPageIndex);

            List<StylableComponent> stylableComponents = await publicSiteService.GetAllStyles(userId);

            List<UserExternalApplicationViewModel>? userAppsViewModel = null;

            bool userLogged = false;

            if (currentUserService.IsAuthenticated())
            {
                userLogged = true;
            }

            if (userApps is not null)
            {
                userAppsViewModel = new List<UserExternalApplicationViewModel>();
                foreach (var userApp in userApps)
                {
                    if (userApp is UserExternalLink)
                    {
                        var externallink = (UserExternalLink)userApp;
                        var styles = stylableComponents.Where(sc => sc.UserComponentType == UserComponentType.link).ToList();
                        userAppsViewModel.Add(new UserExternalLinkViewModel(externallink, userLogged, UserPageIndex, styles));
                    }
                    else if (userApp is UserSeparator)
                    {
                        var separator = (UserSeparator)userApp;
                        var styles = stylableComponents.Where(sc => sc.UserComponentType == UserComponentType.separator).ToList();
                        userAppsViewModel.Add(new UserSeparatorViewModel(separator, userLogged, UserPageIndex, styles));
                    }
                    else if (userApp is UserGenericNetworkProfile)
                    {
                        var userNetwork = (UserGenericNetworkProfile)userApp;
                        var styles = stylableComponents.Where(sc => sc.UserComponentType == UserComponentType.userNetwork).ToList();
                        var featuredContents = await publicSiteService.GetFeaturedContents(userNetwork.Id);
                        userNetwork.UserNetworkFeaturedContents = featuredContents;
                        userAppsViewModel.Add(new UserGenericNetworkProfileViewModel(userNetwork, userLogged, UserPageIndex, styles));
                    }
                    else if (userApp is UserPageHeader)
                    {
                        var userPageHeader = (UserPageHeader)userApp;
                        var styles = stylableComponents.Where(sc => sc.UserComponentType == UserComponentType.pageHeader).ToList();
                        string base64Image = "";
                        if (userPageHeader.BackgroundImageData is not null)
                        {
                            base64Image = $"data:{userPageHeader.ImageFileContentType};base64,{Convert.ToBase64String(userPageHeader.BackgroundImageData)}";
                        }
                        userAppsViewModel.Add(new UserPageHeaderViewModel(userPageHeader, userLogged, UserPageIndex, base64Image, styles));
                    }
                    else if (userApp is UserYoutube)
                    {
                        UserYoutube userYoutube;
                        var tryUpdateChannelInfo = await editUserSiteService.UpdateYoutubeChannel(userId, userApp.Id);
                        if (tryUpdateChannelInfo.Status == ServiceStatus.Success)
                        {
                            userYoutube = tryUpdateChannelInfo.Data;
                        }
                        else
                        {
                            userYoutube = (UserYoutube)userApp;
                        }
                        userYoutube.YouTubeVideos = await publicSiteService.GetYoutubeVideos(userApp.Id);
                        var styles = stylableComponents.Where(sc => sc.UserComponentType == UserComponentType.userYoutube).ToList();
                        if(styles.Count == 0)
                        {
                            var stylesResponse = await editUserSiteService.CreateDefaultStylesFor(userId, UserComponentType.userYoutube);
                            if (stylesResponse.Status == ServiceStatus.Success)
                            {
                                styles = stylesResponse.Data;
                            }
                        }
                        var usey = new UserYoutubeViewModel(userYoutube, userLogged, UserPageIndex, styles);
                        userAppsViewModel.Add(usey);
                    }
                }
                foreach (var externalApplication in userAppsViewModel)
                {
                    externalApplication.currentPageId = userPage.Id;
                }
            }

            pageViewModel.ExternalApplications = userAppsViewModel;

            var navStyles = stylableComponents.Where(sc => sc.UserComponentType == UserComponentType.userPage).ToList();

            var userPagesNavItems = pages.Select(x => new UserSiteNavItem(x, userId, false, userLogged, navStyles)).ToList();

            userPagesNavItems[UserPageIndex].Selected = true;

            List<UserExternalApplicationViewModel> externalApps = null;

            if (userLogged)
            {
                externalApps = new List<UserExternalApplicationViewModel>();
                List<UserExternalApplication> allExternalApplications = await publicSiteService.GetAllUserApplications(userId);
                foreach (var externalApplication in allExternalApplications)
                {
                    if (externalApplication is UserExternalLink)
                    {
                        var userLink= (UserExternalLink)externalApplication;
                        externalApps.Add(new UserExternalLinkViewModel(userLink, userLogged, UserPageIndex, null));
                    }
                    else if (externalApplication is UserSeparator)
                    {
                        var userSeparator= (UserSeparator)externalApplication;
                        externalApps.Add(new UserSeparatorViewModel(userSeparator, userLogged, UserPageIndex, null));
                    }
                    else if (externalApplication is UserYoutube)
                    {
                        var userYoutube = (UserYoutube)externalApplication;
                        externalApps.Add(new UserYoutubeViewModel(userYoutube, userLogged, UserPageIndex, null));
                    }
                    else if (externalApplication is UserPageHeader)
                    {
                        var userPageHeader = (UserPageHeader)externalApplication;
                        externalApps.Add(new UserPageHeaderViewModel(userPageHeader, userLogged, UserPageIndex, "", null));
                    }
                    else if (externalApplication is UserGenericNetworkProfile)
                    {
                        var userNetwork = (UserGenericNetworkProfile)externalApplication;
                        externalApps.Add(new UserGenericNetworkProfileViewModel(userNetwork, userLogged, UserPageIndex, null));
                    }
                }
                foreach (var externalApplication in externalApps)
                {
                    externalApplication.currentPageId = userPage.Id;
                }
            }

            var siteStyles = stylableComponents.Where(sc => sc.UserComponentType == UserComponentType.userSite).ToList();

            var model = new UserSiteIndexViewModel()
            {
                UserSite = new UserSiteViewModel() {Id = userSite.Id, Name = userSite.Name, UserId = userSite.UserId},
                UserSiteNavItems = userPagesNavItems,
                UserPage = pageViewModel,
                UserId = userId,
                AllUserApplications = externalApps,
                IsEditable = userLogged,
                Styles = siteStyles
            };

            return View(model);
        }

        public async Task<IActionResult> DeleteUserApplication(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Id de aplicación no especificado");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.DeleteUserApplication(userId, id);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> DeleteUserPage(Guid PageId)
        {
            if (PageId == Guid.Empty)
            {
                return BadRequest("Id de UserPage no especificado");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.DeleteUserPage(userId, PageId);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> CreateUserPage()
        {
            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.CreateUserPage(userId);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> CreateUserApplication(UserComponentType userApplicationType, Guid pageId)
        {
            if (pageId == Guid.Empty)
            {
                return BadRequest("Id de UserPage no especificado");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.CreateUserApplication(userId, userApplicationType, pageId);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> PlaceUserApplication(Guid id, Guid currentPageId)
        {
            if (id == Guid.Empty || currentPageId == Guid.Empty)
            {
                return BadRequest("Id de aplicación o página no especificados");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.PlaceUserApplication(userId, id, currentPageId);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> RemoveUserApplication(Guid id, Guid currentPageId)
        {
            if (id == Guid.Empty || currentPageId == Guid.Empty)
            {
                return BadRequest("Id de aplicación o página no especificados");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.RemoveUserApplication(userId, id, currentPageId);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data});
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> EditUserApplicationFieldYouTube(YoutubeVideoFieldEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Error en el modelo");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.EditUserApplicationField(userId, new AppFieldEdit(model));

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = model.pageIndex });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> EditUserApplicationField(AppFieldEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Error en el modelo");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.EditUserApplicationField(userId, new AppFieldEdit(model));

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = model.pageIndex });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> EditUserApplicationFieldInteger(AppFieldEditViewModelInteger model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Error en el modelo");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.EditUserApplicationField(userId, new AppFieldEdit(model));

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = model.pageIndex });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> EditUserApplicationFieldNetworks(UserNetworkFieldEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Error en el modelo");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.EditUserApplicationField(userId, new AppFieldEdit(model));

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = model.pageIndex });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> ChangeUserPageOrder(Guid PageId, int orderOffset)
        {
            if (PageId == Guid.Empty)
            {
                return BadRequest("Id de página no especificados");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.ChangeUserPagerOrder(userId, PageId, orderOffset);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> ChangeUserApplicationOrder(Guid id, Guid currentPageId, int orderOffset, int pageIndex)
        {
            if (id == Guid.Empty || currentPageId == Guid.Empty)
            {
                return BadRequest("Id de aplicación o página no especificados");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.ChangeUserApplicationOrder(userId, id, currentPageId, orderOffset);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = pageIndex });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> EditComponentStyle(StylableComponent component, int pageIndex)
        {
            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.EditComponentStyle(userId, component);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = pageIndex });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> RegisterYoutubeChannel(Guid Id, string Handle, int pageIndex)
        {
            if (Id == Guid.Empty || string.IsNullOrEmpty(Handle))
            {
                return BadRequest("Id de aplicación de youtube o handle no especificados");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.RegisterYoutubeChannel(userId, Id, Handle);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = pageIndex });
            }
            else
            {
                return NotFound(result.Message);
            }
        }

        public async Task<IActionResult> ChangeUserPageHeaderImage([FromForm] UserPageHeaderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                //return BadRequest("Datos enviados incorrectos");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<UserPageHeader> result = await editUserSiteService.ChangeUserPageHeaderImage(userId, model);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = model.pageIndex });
            }
            else
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> CreateNetworkFeaturedContent(UserNetworkFeaturedContentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Datos enviados incorrectos");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.CreateNetworkFeaturedContent(userId, model);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> DeleteNetworkFeaturedContent(UserNetworkFeaturedContentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Datos enviados incorrectos");
            }

            string? userId = currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Usuario no identificado.");
            }

            GenericServiceResponse<int> result = await editUserSiteService.DeleteNetworkFeaturedContent(userId, model);

            if (result.Status == ServiceStatus.Success)
            {
                return RedirectToAction("Index", new { UserPageIndex = result.Data });
            }
            else
            {
                return NotFound();
            }
        }
    }
}
