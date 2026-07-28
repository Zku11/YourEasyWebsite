using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using YourEasyWebsite.Models;
using YourEasyWebsite.Models.PublicSite;
using YourEasyWebsite.Entities;
using static Google.Apis.YouTube.v3.CommentThreadsResource.ListRequest;


namespace YourEasyWebsite.Services
{
    public interface IYouTubeDataApiService
    {
        Task<GenericServiceResponse<UserYoutube>> GetYouTubeChannelData(string channelId, VideosOrderParam videosOrderParam);
        Task<GenericServiceResponse<string>> GetIdByHandle(string handle);
    }

    public class YouTubeDataApiV3Service : IYouTubeDataApiService
    {
        private const string ApiKey = "AIzaSyBOkbFNrHlWYKaar3kzc2JYsuu_ZV6GPe8";

        public async Task<GenericServiceResponse<UserYoutube>> GetYouTubeChannelData(string channelId, VideosOrderParam videosOrderParam)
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
                    long? suscribers = (long)channel.Statistics.SubscriberCount;

                    var videosList = await GetChannelVideos(channelId, 5, ConvertOrderParams(videosOrderParam));

                    return new GenericServiceResponse<UserYoutube>()
                    {
                        Status = ServiceStatus.Success,
                        Data = new UserYoutube() {
                            Followers = suscribers.Value,
                            ChannelName = channel.Snippet.Title,
                            Description = channel.Snippet.Description,
                            Handle = channel.Snippet.CustomUrl,
                            VideosAmount = channel.Statistics.VideoCount,
                            ChannelId = channelId,
                            PhotoUrl = channel.Snippet.Thumbnails.High?.Url,
                            YouTubeVideos = videosList
                        }
                    };
                }
                else
                {
                    return new GenericServiceResponse<UserYoutube>()
                    {
                        Status = ServiceStatus.Error,
                        Message = "Error al encontrar el canal"
                    };
                }
            }
            catch (Exception ex)
            {
                return new GenericServiceResponse<UserYoutube>()
                {
                    Status = ServiceStatus.Error,
                    Message = $"Error al consultar la API de YouTube" + ex.Message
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
                    Message = "Canal no encontrado"
                };
            }
            catch (Exception ex)
            {
                return new GenericServiceResponse<string>()
                {
                    Status = ServiceStatus.Error,
                    Message = "Error al consultar la API de YouTube"
                };
            }
        }

        private async Task<List<YouTubeVideo>> GetChannelVideos(string channelId, int maxResults, SearchResource.ListRequest.OrderEnum orderVideosBy)
        {
            var youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = ApiKey,
                ApplicationName = "YourEasyWebsite"
            });

            var searchRequest = youtubeService.Search.List("snippet");

            searchRequest.ChannelId = channelId;
            searchRequest.Type = "video";        // Trae solo videos individuales (ignora listas y canales)
            searchRequest.Order = orderVideosBy;
            searchRequest.MaxResults = maxResults;

            var searchResponse = await searchRequest.ExecuteAsync();

            if (!searchResponse.Items.Any()) 
            {
                return null;
            }

            var videoIds = searchResponse.Items.Select(item => item.Id.VideoId).ToList();
            var videoRequest = youtubeService.Videos.List("statistics,snippet");
            videoRequest.Id = string.Join(",", videoIds);
            var videoResponse = await videoRequest.ExecuteAsync();

            return videoResponse.Items.Select(v => new YouTubeVideo
            {
                Id = v.Id,
                Title = v.Snippet.Title,
                Channel = v.Snippet.ChannelTitle,
                ThumbnailUrl = v.Snippet.Thumbnails.High?.Url ?? v.Snippet.Thumbnails.Medium?.Url
            }).ToList();
        }

        private SearchResource.ListRequest.OrderEnum ConvertOrderParams (VideosOrderParam videosOrderParam)
        {
            switch (videosOrderParam)
            {
                case VideosOrderParam.Date:
                    return SearchResource.ListRequest.OrderEnum.Date;
                case VideosOrderParam.Rating:
                    return SearchResource.ListRequest.OrderEnum.Rating;
                case VideosOrderParam.Views:
                    return SearchResource.ListRequest.OrderEnum.ViewCount;
                case VideosOrderParam.Relevance:
                    return SearchResource.ListRequest.OrderEnum.Relevance;
                case VideosOrderParam.Title:
                    return SearchResource.ListRequest.OrderEnum.Title;
                default:
                    return SearchResource.ListRequest.OrderEnum.SearchSortUnspecified;
            }
        }

    }
}
