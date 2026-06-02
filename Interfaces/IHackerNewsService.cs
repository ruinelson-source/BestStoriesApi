using BestStoriesApi.Models;

namespace BestStoriesApi.Interfaces
{
    public interface IHackerNewsService
    {
        Task<int[]> GetBestStories();
        Task<StoryDetails> GetStoryDetails(int ID);
    }
}
