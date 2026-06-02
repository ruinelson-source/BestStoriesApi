using System.Net.Http;
using System.Net.Http.Json;
using BestStoriesApi.Interfaces;
using BestStoriesApi.Models;

namespace BestStoriesApi.Services
{
    public class HackerNewsService : IHackerNewsService
    {
        private readonly HttpClient _httpClient;
        private const string BestStoriesUrl = "v0/beststories.json";
        private const string StoryDetailsUrlTemplate = "v0/item/{0}.json";

        public HackerNewsService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public async Task<int[]> GetBestStories()
        {
            var stories = await _httpClient.GetFromJsonAsync<int[]>(BestStoriesUrl);
            return stories ?? Array.Empty<int>();
        }

        public async Task<StoryDetails> GetStoryDetails(int ID)
        {
            var url = string.Format(StoryDetailsUrlTemplate, ID);
            var story = await _httpClient.GetFromJsonAsync<StoryDetails>(url);
            return story ?? throw new InvalidOperationException($"Story details for ID {ID} could not be retrieved.");
        }
    }
}
