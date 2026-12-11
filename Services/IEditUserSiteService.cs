using Microsoft.EntityFrameworkCore;
using System.Reflection;
using YourEasyWebsite.Entities;
using YourEasyWebsite.Models;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Services
{
    public interface IEditUserSiteService
    {
        Task<GenericServiceResponse<int>> ChangeUserApplicationOrder(string userId, Guid userApplicationId, Guid pageId, int orderOffset);
        Task<GenericServiceResponse<int>> ChangeUserPagerOrder(string userId, Guid pageId, int orderOffset);
        Task<GenericServiceResponse<List<StylableComponent>>> CreateDefaultStylesFor(string userId, UserComponentType userComponentType);
        Task<GenericServiceResponse<int>> CreateUserApplication(string userId, UserComponentType userApplicationType, Guid pageId);
        Task<GenericServiceResponse<UserPage>> CreateUserPage(string userId, string pageName);
        Task<GenericServiceResponse<int>> DeleteUserApplication(string userId, Guid userLinkId);
        Task<GenericServiceResponse<int>> DeleteUserPage(string userId, Guid pageId);
        Task<GenericServiceResponse<int>> EditComponentStyle(string userId, StylableComponent style);
        Task<GenericServiceResponse<int>> EditUserApplicationField(string userId, AppFieldEdit model);
        Task<GenericServiceResponse<UserPageHeader>> ChangeUserPageHeaderImage(string userId, UploadFileRequest model);
        Task<GenericServiceResponse<int>> PlaceUserApplication(string userId, Guid userApplicationId, Guid pageId);
        Task<GenericServiceResponse<int>> RegisterYoutubeChannel(string userId, Guid id, string Handle);
        Task<GenericServiceResponse<int>> RemoveUserApplication(string userId, Guid userApplicationId, Guid pageId);
        Task<GenericServiceResponse<UserYoutube>> UpdateYoutubeChannel(string userId, Guid id);
        Task<GenericServiceResponse<UserSite>> CreateUserSite(string userId);
        Task<GenericServiceResponse<int>> CreateNetworkFeaturedContent(string userId, UserNetworkFeaturedContentViewModel model);
        Task<GenericServiceResponse<int>> DeleteNetworkFeaturedContent(string userId, Guid Id);
        Task<GenericServiceResponse<UserAboutMe>> ChangeUserAboutMeImage(string userId, UploadFileRequest model);
    }

    public class EditUserSiteService : IEditUserSiteService
    {
        private readonly ApplicationDBContext applicationDBContext;
        private readonly IYouTubeDataApiService youTubeDataApiService;

        public EditUserSiteService(ApplicationDBContext applicationDBContext, IYouTubeDataApiService youTubeDataApiService)
        {
            this.applicationDBContext = applicationDBContext;
            this.youTubeDataApiService = youTubeDataApiService;
        }

        public async Task<GenericServiceResponse<UserSite>> CreateUserSite(string userId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                UserSite userSite = new UserSite()
                {
                    Id = Guid.NewGuid(),
                    Name = "Mi Sitio",
                    UserId = userId
                };

                applicationDBContext.Add(userSite);

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<UserSite>()
                {
                    Status = ServiceStatus.Success,
                    Data = userSite
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<UserSite>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al crear el sitio"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> DeleteUserApplication(string userId, Guid id)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var applicationToDelete = await applicationDBContext.UserExternalApplications
                    .Where(x => x.Id == id && x.UserSite.UserId == userId).ExecuteDeleteAsync();

                if (applicationToDelete == 0)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación no encontrada."
                    };
                }

                await applicationDBContext.SaveChangesAsync();
                
                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> DeleteUserPage(string userId, Guid pageId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userPageDelete = await applicationDBContext.UserPages.FirstOrDefaultAsync(x => x.Id == pageId && x.UserSite.UserId == userId);
                if (userPageDelete is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Página no encontrada."
                    };
                }

                var itemsToReorder = applicationDBContext.UserPages
                .Where(x => x.Order > userPageDelete.Order)
                .OrderBy(x => x.Order)
                .ToList();

                foreach (var item in itemsToReorder)
                {
                    item.Order -= 1;
                }

                applicationDBContext.UserPages.Remove(userPageDelete);
                await applicationDBContext.SaveChangesAsync();
                
                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error"
                };
            }
        }

        public async Task<GenericServiceResponse<UserPage>> CreateUserPage(string userId, string pageName)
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
                    return new GenericServiceResponse<UserPage>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Sitio no encontrado."
                    };
                }

                string newName = "";
                if (pageName != null)
                {
                    newName = pageName;
                }
                else
                {
                    newName = "Nueva Pagina";
                }

                var userPage = new UserPage()
                {
                    Name = newName,
                    Order = maxOrder,
                    UserSite = userSite
                };

                applicationDBContext.Add(userPage);
                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<UserPage>()
                {
                    Status = ServiceStatus.Success,
                    Data = userPage
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<UserPage>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> CreateUserApplication(string userId, UserComponentType userApplicationType, Guid pageId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId).FirstOrDefaultAsync();
                if (userPage is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Página no encontrada"
                    };
                }

                UserExternalApplication userExternalApplication;

                switch (userApplicationType)
                {
                    case UserComponentType.link:
                        userExternalApplication = UserExternalLink.CreateNewDefault(Guid.NewGuid(), new List<UserPage> { userPage });
                        break;
                    case UserComponentType.separator:
                        userExternalApplication = UserSeparator.CreateNewDefault(Guid.NewGuid(), new List<UserPage> { userPage });
                        break;
                    case UserComponentType.userYoutube:
                        userExternalApplication = UserYoutube.CreateNewDefault(Guid.NewGuid(), new List<UserPage> { userPage });
                        break;
                    case UserComponentType.pageHeader:
                        userExternalApplication = UserPageHeader.CreateNewDefault(Guid.NewGuid(), new List<UserPage> { userPage });
                        break;
                    case UserComponentType.userNetwork:
                        userExternalApplication = UserGenericNetworkProfile.CreateNewDefault(Guid.NewGuid(), new List<UserPage> { userPage });
                        break;
                    case UserComponentType.userAboutMe:
                        userExternalApplication = UserAboutMe.CreateNewDefault(Guid.NewGuid(), new List<UserPage> { userPage });
                        break;
                    default:
                        return new GenericServiceResponse<int>()
                        {
                            Status = ServiceStatus.Error,
                            Message = "Tipo de aplicación no especificado"
                        };
                }

                var maxOrder = await applicationDBContext.UserApplicationOrders
                    .Where(uo => uo.UserPageId == userPage.Id)
                    .MaxAsync(uo => (int?)uo.Order) ?? -1;
                maxOrder++;

                UserApplicationOrder order = new UserApplicationOrder()
                {
                    Id = Guid.NewGuid(),
                    Order = maxOrder,
                    UserPageId = userPage.Id,
                    UserExternalApplicationId = userExternalApplication.Id,
                    UserId = userId
                };

                applicationDBContext.Add(order);
                applicationDBContext.Add(userExternalApplication);

                await applicationDBContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = userPage.Order
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error: " + ex.Message
                };
            }
        }

        public async Task<GenericServiceResponse<int>> PlaceUserApplication(string userId, Guid userApplicationId, Guid pageId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userApplication = await applicationDBContext.UserExternalApplications
                    .Where(ua => ua.Id == userApplicationId && ua.UserSite.UserId == userId)
                    .Include(ua => ua.Pages)
                    .FirstOrDefaultAsync();

                if (userApplication is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación de usuario no encontrada"
                    };
                }

                var registeredorder = await applicationDBContext.UserApplicationOrders
                    .Where(ua => ua.UserExternalApplicationId == userApplicationId && ua.UserPageId == pageId).FirstOrDefaultAsync();

                if(registeredorder is not null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación ya ubicada"
                    };
                }

                var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId && up.UserSite.UserId == userId).FirstOrDefaultAsync();

                if (userPage is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Página no encontrada"
                    };
                }

                var maxOrder = await applicationDBContext.UserApplicationOrders
                    .Where(uo => uo.UserPageId == userPage.Id)
                    .MaxAsync(uo => (int?)uo.Order) ?? -1;
                maxOrder++;

                UserApplicationOrder order = new UserApplicationOrder()
                {
                    Id = Guid.NewGuid(),
                    Order = maxOrder,
                    UserPageId = userPage.Id,
                    UserExternalApplicationId = userApplication.Id,
                    UserId = userId
                };

                applicationDBContext.Add(order);
                userApplication.Pages.Add(userPage);

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = userPage.Order
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> RemoveUserApplication(string userId, Guid userApplicationId, Guid pageId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userApplication = await applicationDBContext.UserExternalApplications
                    .Where(ua => ua.Id == userApplicationId && ua.Pages.Any(p => p.UserSite.UserId == userId))
                    .Include(ua => ua.Pages)
                    .FirstOrDefaultAsync();

                if (userApplication is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación de usuario no encontrada"
                    };
                }

                var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId && up.UserSite.UserId == userId).FirstOrDefaultAsync();

                if (userPage is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Sección del sitio no encontrada"
                    };
                }

                await applicationDBContext.UserApplicationOrders.Where(x => x.UserExternalApplicationId == userApplication.Id && x.UserPageId == userPage.Id).ExecuteDeleteAsync();

                userApplication.Pages.Remove(userPage);

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = userPage.Order
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al remover la aplicación"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> EditUserApplicationField(string userId, AppFieldEdit model)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                switch (model.UserComponentType)
                {
                    case UserComponentType.link:
                        var response = await GetUserApplication(userId, model);
                        if (response.Status == ServiceStatus.Error)
                        {
                            return WrongFieldResponse();
                        }
                        else
                        {
                            SetField<UserExternalLink>(response.Data, model.FieldName, model.Value);
                        }
                        break;
                    case UserComponentType.separator:
                        response = await GetUserApplication(userId, model);
                        if (response.Status == ServiceStatus.Error)
                        {
                            return WrongFieldResponse();
                        }
                        else
                        {
                            SetField<UserSeparator>(response.Data, model.FieldName, model.Value);
                        }
                        break;
                    case UserComponentType.userYoutube:
                        response = await GetUserApplication(userId, model);
                        if (response.Status == ServiceStatus.Error)
                        {
                            return WrongFieldResponse();
                        }
                        else
                        {
                            SetField<UserYoutube>(response.Data, model.FieldName, model.Value);
                        }
                        break;
                    case UserComponentType.pageHeader:
                        response = await GetUserApplication(userId, model);
                        if (response.Status == ServiceStatus.Error)
                        {
                            return WrongFieldResponse();
                        }
                        else
                        {
                            SetField<UserPageHeader>(response.Data, model.FieldName, model.Value);
                        }
                        break;
                    case UserComponentType.userPage:
                        var responseUserPage = await GetUserPage(userId, model);
                        if (responseUserPage.Status == ServiceStatus.Error)
                        {
                            return WrongPageResponse();
                        }
                        else
                        {
                            SetField<UserPage>(responseUserPage.Data, model.FieldName, model.Value);
                        }
                        break;
                    case UserComponentType.userNetwork:
                        var responseUserNetwork = await GetUserApplication(userId, model);
                        if (responseUserNetwork.Status == ServiceStatus.Error)
                        {
                            return WrongPageResponse();
                        }
                        else
                        {
                            SetField<UserGenericNetworkProfile>(responseUserNetwork.Data, model.FieldName, model.Value);
                        }
                        break;
                    default:
                        return WrongFieldResponse();
                        break;
                }

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = 0
                };
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al editar el campo: " + e.Message
                };
            }
        }

        public async Task<GenericServiceResponse<int>> ChangeUserPagerOrder(string userId, Guid pageId, int orderOffset)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userPage = await applicationDBContext.UserPages.Where(up => up.Id == pageId && up.UserSite.UserId == userId).FirstOrDefaultAsync();

                if (userPage is null)
                {
                    return WrongPageResponse();
                }

                int newOrder = userPage.Order + orderOffset;

                var otherUserPage = await applicationDBContext.UserPages.Where(up => up.Order == newOrder && up.UserSite.UserId == userId).FirstOrDefaultAsync();

                if (otherUserPage is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Página objetivo incorrecta"
                    };
                }
                otherUserPage.Order = userPage.Order;
                userPage.Order = newOrder;
                
                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = newOrder
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al cambiar el orden de la página."
                };
            }
        }

        public async Task<GenericServiceResponse<int>> ChangeUserApplicationOrder(string userId, Guid userApplicationId, Guid pageId, int orderOffset)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userApplicationOrder = await applicationDBContext.UserApplicationOrders.
                    Where(ao => ao.UserExternalApplicationId == userApplicationId && ao.UserPageId == pageId && ao.UserId == userId)
                    .FirstOrDefaultAsync();

                if (userApplicationOrder is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación de usuario no encontrada"
                    };
                }

                int maxOrder = await applicationDBContext.UserApplicationOrders
                    .Where(ao => ao.UserPageId == pageId)
                    .MaxAsync(ao => ao.Order);

                int newOrder = userApplicationOrder.Order;
                newOrder += orderOffset;
                if(newOrder < 0)
                {
                    newOrder = 0;
                }

                if (newOrder > maxOrder)
                {
                    newOrder = maxOrder;
                }

                var otherUserApplicationOrder = await applicationDBContext.UserApplicationOrders.
                    Where(ao => ao.Order == newOrder && ao.UserPageId == pageId && ao.UserId == userId).FirstOrDefaultAsync();

                if(otherUserApplicationOrder is not null)
                {
                    otherUserApplicationOrder.Order = userApplicationOrder.Order;
                }
  
                userApplicationOrder.Order = newOrder;

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = 0
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al cambiar el orden de la aplicación"
                };
            }
        }

        public async Task<GenericServiceResponse<List<StylableComponent>>> CreateDefaultStylesFor(string userId, UserComponentType userComponentType)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                List<StylableComponent> stylableComponents = new List<StylableComponent>();

                foreach (var componentType in Enum.GetValues<StylableComponentType>())
                {
                    string color = "";
                    if (componentType == StylableComponentType.formInput)
                    {

                    }
                    switch (componentType)
                    {
                        case StylableComponentType.formInput:
                        case StylableComponentType.titleText:
                        case StylableComponentType.descriptionText:
                            color = "#000";
                            break;
                        case StylableComponentType.containerBox:
                            color = "#ddd";
                            break;
                    }
                    applicationDBContext.Add(new StylableComponent()
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId,
                        UserComponentType = userComponentType,
                        StylableComponentType = componentType,
                        ComponentShape = ComponentShape.lines,
                        Color = color
                    });
                }

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<List<StylableComponent>>()
                {
                    Status = ServiceStatus.Success,
                    Data = stylableComponents
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<List<StylableComponent>>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al crear los estilos"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> EditComponentStyle(string userId, StylableComponent style)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var stylableComponent = applicationDBContext.StylableComponents.Where(sc => sc.Id == style.Id && sc.UserId == userId).FirstOrDefault();

                if (stylableComponent is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Estilo no encontrado"
                    };
                }

                stylableComponent.ComponentShape = style.ComponentShape;
                stylableComponent.Margin = style.Margin;
                stylableComponent.Color = style.Color;
                stylableComponent.BackGroundImage = style.BackGroundImage;
                stylableComponent.BoxCorners = style.BoxCorners;
                stylableComponent.FontName = style.FontName;

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = 0
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al editar el estilo"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> RegisterYoutubeChannel(string userId, Guid id, string Handle)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userYoutube = await applicationDBContext.UserYoutubes
                    .Where(uy => uy.Pages.Any(p => p.UserSite.UserId == userId) && uy.Id == id).FirstOrDefaultAsync();

                if(userYoutube is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación de youtube de usuario no encontrada"
                    };
                }
                
                userYoutube.Handle = Handle;

                var channelIdResponse = await youTubeDataApiService.GetIdByHandle(Handle);
                if (channelIdResponse.Status == ServiceStatus.Error)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = channelIdResponse.Message
                    };
                }

                await applicationDBContext.YouTubeVideos.Where(yt => yt.UserYoutubeId == userYoutube.Id).ExecuteDeleteAsync();

                var response = await youTubeDataApiService.GetYouTubeChannelData(channelIdResponse.Data, userYoutube.VideosOrderParam);
                if (response.Status == ServiceStatus.Success)
                {
                    userYoutube.Followers = response.Data.Followers;
                    userYoutube.ChannelName = response.Data.ChannelName;
                    userYoutube.Name = response.Data.Handle;
                    userYoutube.ChannelId = response.Data.ChannelId;
                    userYoutube.PhotoUrl = response.Data.PhotoUrl;
                    userYoutube.Handle = response.Data.Handle;
                    userYoutube.VideosAmount = response.Data.VideosAmount;
                    userYoutube.Description = response.Data.Description;
                    userYoutube.LastUpdated = DateTime.Today;
                    userYoutube.YouTubeVideos = response.Data.YouTubeVideos;
                }
                else
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = response.Message
                    };
                }

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = 0
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al registrar el perfil de youtube: " + ex.Message
                };
            }
        }

        public async Task<GenericServiceResponse<UserYoutube>> UpdateYoutubeChannel(string userId, Guid id)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userYoutube = await applicationDBContext.UserYoutubes
                    .Where(uy => uy.Pages.Any(p => p.UserSite.UserId == userId) && uy.Id == id).FirstOrDefaultAsync();

                if (userYoutube is null)
                {
                    return new GenericServiceResponse<UserYoutube>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación de youtube de usuario no encontrada"
                    };
                }

                DateTime lastUpdated = (DateTime)userYoutube.LastUpdated;

                if ((lastUpdated - DateTime.Today.Date).Days > 1)
                {
                    return new GenericServiceResponse<UserYoutube>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "No es necesario actualizar la info del canal"
                    };
                }

                await applicationDBContext.YouTubeVideos.Where(yt => yt.UserYoutubeId == userYoutube.Id).ExecuteDeleteAsync();

                var response = await youTubeDataApiService.GetYouTubeChannelData(userYoutube.ChannelId, userYoutube.VideosOrderParam);
                if (response.Status == ServiceStatus.Success)
                {
                    userYoutube.Followers = response.Data.Followers;
                    userYoutube.ChannelName = response.Data.ChannelName;
                    userYoutube.Name = response.Data.Handle;
                    userYoutube.ChannelId = response.Data.ChannelId;
                    userYoutube.PhotoUrl = response.Data.PhotoUrl;
                    userYoutube.Handle = response.Data.Handle;
                    userYoutube.VideosAmount = response.Data.VideosAmount;
                    userYoutube.Description = response.Data.Description;
                    userYoutube.LastUpdated = DateTime.Today;
                    userYoutube.YouTubeVideos = response.Data.YouTubeVideos;
                }
                else
                {
                    return new GenericServiceResponse<UserYoutube>()
                    {
                        Status = ServiceStatus.Error,
                        Message = response.Message
                    };
                }

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return new GenericServiceResponse<UserYoutube>()
                {
                    Status = ServiceStatus.Success,
                    Data = userYoutube
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<UserYoutube>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al registrar el perfil de youtube"
                };
            }
        }

        public async Task<GenericServiceResponse<UserPageHeader>> ChangeUserPageHeaderImage(string userId, UploadFileRequest model)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();
            try
            {
                UserPageHeader pageHeader = (UserPageHeader) await  applicationDBContext.UserExternalApplications
                    .Where(ua => ua.Pages.Any(p => p.UserSite.UserId == userId) && ua.Id == model.userComponenetId).FirstOrDefaultAsync();
                if (pageHeader is null)
                {
                    return new GenericServiceResponse<UserPageHeader>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Error al encontrar el encabezado"
                    };
                }
                pageHeader.ImageFileContentType = model.iFormFile.ContentType;
                using (var memoryStream = new MemoryStream())
                {
                    await model.iFormFile.CopyToAsync(memoryStream);
                    pageHeader.BackgroundImageData = memoryStream.ToArray();
                }
                await applicationDBContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return new GenericServiceResponse<UserPageHeader>()
                {
                    Status = ServiceStatus.Success,
                    Data = (UserPageHeader)pageHeader
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<UserPageHeader>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error"
                };
            }
        }

        public async Task<GenericServiceResponse<UserAboutMe>> ChangeUserAboutMeImage(string userId, UploadFileRequest model)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();
            try
            {
                UserAboutMe aboutMe = (UserAboutMe)await applicationDBContext.UserExternalApplications
                    .Where(ua => ua.Pages.Any(p => p.UserSite.UserId == userId) && ua.Id == model.userComponenetId).FirstOrDefaultAsync();
                if (aboutMe is null)
                {
                    return new GenericServiceResponse<UserAboutMe>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Error al encontrar el componente de sobre mí"
                    };
                }
                aboutMe.ImageFileContentType = model.iFormFile.ContentType;
                using (var memoryStream = new MemoryStream())
                {
                    await model.iFormFile.CopyToAsync(memoryStream);
                    aboutMe.ProfileImageData = memoryStream.ToArray();
                }
                await applicationDBContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return new GenericServiceResponse<UserAboutMe>()
                {
                    Status = ServiceStatus.Success,
                    Data = (UserAboutMe)aboutMe
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<UserAboutMe>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error"
                };
            }
        }

        public async Task<GenericServiceResponse<int>> CreateNetworkFeaturedContent(string userId, UserNetworkFeaturedContentViewModel model)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userNetwork = await applicationDBContext.UserGenericNetworkProfiles
                    .Where(un => un.UserSite.UserId == userId && un.Id == model.UserGenericNetworkProfileId)
                    .FirstOrDefaultAsync();

                if(userNetwork is null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Red de usuario no encontrada"
                    };
                }

                var content = new UserNetworkFeaturedContent()
                {
                    Id = Guid.NewGuid(),
                    Name = model.Name,
                    NetworkType = model.NetworkType,
                    UserGenericNetworkProfileId = model.UserGenericNetworkProfileId,
                    ContentUrl = model.ContentUrl
                };

                content.ImageFileContentType = model.ImageFile.ContentType;

                using (var memoryStream = new MemoryStream())
                {
                    await model.ImageFile.CopyToAsync(memoryStream);
                    content.ImageData = memoryStream.ToArray();
                }

                applicationDBContext.Add(content);

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success,
                    Data = model.PageIndex
                };
            }
            catch (Exception err)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error:" + err.Message
                };
            }
        }

        public async Task<GenericServiceResponse<int>> DeleteNetworkFeaturedContent(string userId, Guid Id)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                await applicationDBContext.UserNetworkFeaturedContents
                    .Where(un => un.UserGenericNetworkProfile.UserSite.UserId == userId && un.Id == Id)
                    .ExecuteDeleteAsync();

                await applicationDBContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Success
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error"
                };
            }
        }

        //Private methods
        private GenericServiceResponse<int> WrongFieldResponse()
        {
            return new GenericServiceResponse<int>()
            {
                Status = ServiceStatus.Error,
                Message = "Campo especificado incorrecto"
            };
        }

        private GenericServiceResponse<int> WrongPageResponse()
        {
            return new GenericServiceResponse<int>()
            {
                Status = ServiceStatus.Error,
                Message = "Página especificada incorrecta"
            };
        }

        private GenericServiceResponse<int> SetField<T>(Object userApplication, string fielName, object value)
        {
            PropertyInfo property = typeof(T).GetProperty(fielName,
                            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (property is null)
            {
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Campo especificado incorrecto"
                };
            }
            object valorConvertido = Convert.ChangeType(value, property.PropertyType);
            property.SetValue(userApplication, valorConvertido);
            return new GenericServiceResponse<int>()
            {
                Status = ServiceStatus.Success
            };
        }

        private async Task<GenericServiceResponse<UserExternalApplication>> GetUserApplication(string userId, AppFieldEdit model)
        {
            var userComponent = await applicationDBContext.UserExternalApplications
                    .Where(ua => ua.Id == model.UserComponentId && ua.Pages.Any(p => p.UserSite.UserId == userId))
                    .Include(ua => ua.Pages)
                    .FirstOrDefaultAsync();
            if (userComponent is null)
            {
                return new GenericServiceResponse<UserExternalApplication>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Aplicación de usuario no encontrada"
                };
            }
            return new GenericServiceResponse<UserExternalApplication>()
            {
                Status = ServiceStatus.Success,
                Data = userComponent
            };
        }

        private async Task<GenericServiceResponse<UserPage>> GetUserPage(string userId, AppFieldEdit model)
        {
            var userPage = await applicationDBContext.UserPages.Where(up => up.UserSite.UserId == userId && up.Id == model.UserComponentId).FirstOrDefaultAsync();
            if (userPage is null)
            {
                return new GenericServiceResponse<UserPage>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Aplicación de usuario no encontrada"
                };
            }
            return new GenericServiceResponse<UserPage>()
            {
                Status = ServiceStatus.Success,
                Data = userPage
            };
        }
    }
}
