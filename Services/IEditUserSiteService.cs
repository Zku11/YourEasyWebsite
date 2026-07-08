using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using YourEasyWebsite.Entities;
using YourEasyWebsite.Models;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Services
{
    public interface IEditUserSiteService
    {
        Task<GenericServiceResponse<int>> CreateUserApplication(string userId, UserApplicationType userApplicationType, Guid pageId);
        Task<GenericServiceResponse<int>> CreateUserPage(string userId);
        Task<GenericServiceResponse<int>> DeleteUserApplication(string userId, Guid userLinkId);
        Task<GenericServiceResponse<int>> DeleteUserPage(string userId, Guid pageId);
        Task<GenericServiceResponse<int>> EditUserApplicationField(string userId, AppFieldEditViewModel model);
        Task<GenericServiceResponse<int>> PlaceUserApplication(string userId, Guid userApplicationId, Guid pageId);
        Task<GenericServiceResponse<int>> RemoveUserApplication(string userId, Guid userApplicationId, Guid pageId);
    }

    public class EditUserSiteService : IEditUserSiteService
    {
        private readonly ApplicationDBContext applicationDBContext;

        public EditUserSiteService(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task<GenericServiceResponse<int>> DeleteUserApplication(string userId, Guid userLinkId)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var applicationToDelete = await applicationDBContext.UserExternalApplications
                    .FirstOrDefaultAsync(x => x.Id == userLinkId && x.Pages.Any(p => p.UserSite.UserId == userId));

                if (applicationToDelete == null)
                {
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Aplicación no encontrada."
                    };
                }

                applicationDBContext.UserExternalApplications.Remove(applicationToDelete);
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

        public async Task<GenericServiceResponse<int>> CreateUserPage(string userId)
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
                    return new GenericServiceResponse<int>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Sitio no encontrado."
                    };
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

        public async Task<GenericServiceResponse<int>> CreateUserApplication(string userId, UserApplicationType userApplicationType, Guid pageId)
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
                        return new GenericServiceResponse<int>()
                        {
                            Status = ServiceStatus.Error,
                            Message = "Tipo de aplicación no especificado"
                        };
                }

                applicationDBContext.Add(userExternalApplication);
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

        public async Task<GenericServiceResponse<int>> PlaceUserApplication(string userId, Guid userApplicationId, Guid pageId)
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
                        Message = "Página no encontrada"
                    };
                }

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

        public async Task<GenericServiceResponse<int>> EditUserApplicationField(string userId, AppFieldEditViewModel model)
        {
            using var transaction = await applicationDBContext.Database.BeginTransactionAsync();

            try
            {
                var userApplication = await applicationDBContext.UserExternalApplications
                    .Where(ua => ua.Id == model.UserAppId && ua.Pages.Any(p => p.UserSite.UserId == userId))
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

                switch (model.userApplicationType)
                {
                    case UserApplicationType.link:
                        SetField<UserExternalLink>(userApplication, model);
                        break;
                    case UserApplicationType.separator:
                        SetField<UserSeparator>(userApplication, model);
                        break;
                    default:
                        return new GenericServiceResponse<int>()
                        {
                            Status = ServiceStatus.Error,
                            Message = "Campo especificado incorrecto"
                        };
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
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al editar el campo"
                };
            }
        }

        private GenericServiceResponse<int> SetField<T>(UserExternalApplication userApplication, AppFieldEditViewModel model)
        {
            PropertyInfo property = typeof(T).GetProperty(model.FieldName,
                            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (property is null)
            {
                return new GenericServiceResponse<int>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Campo especificado incorrecto"
                };
            }
            object valorConvertido = Convert.ChangeType(model.Value, property.PropertyType);
            property.SetValue(userApplication, valorConvertido);
            return new GenericServiceResponse<int>()
            {
                Status = ServiceStatus.Success
            };
        }
    }
}
