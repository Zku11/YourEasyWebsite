using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using YourEasyWebsite.Models;
using YourEasyWebsite.Models.PublicSite;

namespace YourEasyWebsite.Services
{
    public interface IYouTubeDataApiService
    {
        Task<GenericServiceResponse<UserYoutubeViewModel>> GetYouTubeChannelData(string channelId);
        Task<GenericServiceResponse<string>> GetIdByHandle(string handle);
    }

    public class YouTubeDataApiV3Service : IYouTubeDataApiService
    {
        private const string ApiKey = "AIzaSyBOkbFNrHlWYKaar3kzc2JYsuu_ZV6GPe8";


        public async Task<GenericServiceResponse<UserYoutubeViewModel>> GetYouTubeChannelData(string channelId)
        {
            var youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = ApiKey,
                ApplicationName = "YourEasyWebsite"
            });

            var channelListRequest = youtubeService.Channels.List("snippet,statistics,contentDetails");
            channelListRequest.Id = channelId;

            try
            {
                var response = await channelListRequest.ExecuteAsync();
                if (response.Items != null && response.Items.Count > 0)
                {
                    var channel = response.Items[0];
                    long? suscriptores = (long)channel.Statistics.SubscriberCount;

                    return new GenericServiceResponse<UserYoutubeViewModel>()
                    {
                        Status = ServiceStatus.Success,
                        Data = new UserYoutubeViewModel() {
                            Followers = suscriptores.Value,
                            ChannelName = channel.Snippet.Title,
                            Description = channel.Snippet.Description,
                            Handle = channel.Snippet.CustomUrl,
                            VideosAmount = channel.Statistics.VideoCount,
                            ChannelId = channelId,
                            PhotoUrl = channel.Snippet.Thumbnails.High?.Url
                        }
                    };
                }
                else
                {
                    return new GenericServiceResponse<UserYoutubeViewModel>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Error al encontrar el canal"
                    };
                }
            }
            catch (Exception ex)
            {
                return new GenericServiceResponse<UserYoutubeViewModel>()
                {
                    Status = ServiceStatus.Error,
                    Message = $"Error al consultar la API de YouTube"
                };
            }
        }

        public async Task<GenericServiceResponse<string>> GetIdByHandle(string handle)
        {
            if (!handle.StartsWith("@")) handle = "@" + handle;

            var youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = ApiKey,
                ApplicationName = "YourEasyWebsite"
            });

            var request = youtubeService.Channels.List("id");
            request.ForHandle = handle;

            try
            {
                var response = await request.ExecuteAsync();

                if (response.Items != null && response.Items.Count > 0)
                {
                    return new GenericServiceResponse<string>()
                    {
                        Status = ServiceStatus.Success,
                        Data = response.Items[0].Id
                    };
                }
                return new GenericServiceResponse<string>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Id no encontrado"
                };
            }
            catch (Exception ex)
            {
                return new GenericServiceResponse<string>()
                {
                    Status = ServiceStatus.Error,
                    Message = $"Error al consultar la API de YouTube"
                };
            }
        }
    }
}
