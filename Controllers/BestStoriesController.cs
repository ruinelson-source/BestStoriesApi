using Microsoft.AspNetCore.Mvc;
using BestStoriesApi.Models;
using BestStoriesApi.Interfaces;

namespace BestStoriesApi.Controllers
{
    [ApiController]
    [Route("api")]
    public class BestStoriesController : ControllerBase
    {
        private readonly IHackerNewsService _hackerNewsService;

        public BestStoriesController(IHackerNewsService hackerNewsService)
        {
            _hackerNewsService = hackerNewsService;
        }

        [HttpGet("beststoriesdetails")]
        public async Task<IActionResult> BestStoriesDetails([FromQuery] int n = 5)
        {
            if (n < 0) return BadRequest("n must be non-negative!");

            var list = new List<Details>();
            var ids = await _hackerNewsService.GetBestStories();

            foreach (var id in ids)
            {
                var story = await _hackerNewsService.GetStoryDetails(id);

                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(story.Time);
                DateTime dataUtc = dateTimeOffset.UtcDateTime;

                list.Add(new Details
                {
                    Title = story.Title,
                    Uri = story.Url,
                    PostedBy = story.By,
                    Score = story.Score,
                    Time = dateTimeOffset,
                    CommentCount = story.Kids?.Length ?? 0
                });
            }

            list.Sort((a, b) => b.Score.CompareTo(a.Score));

            return Ok(list.Take(n));
        }

        [HttpGet("beststories")]
        public async Task<IActionResult> Get()
        {
            var ids = await _hackerNewsService.GetBestStories();
            return Ok(ids);
        }

        [HttpGet("storydetails/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var story = await _hackerNewsService.GetStoryDetails(id);
            return Ok(story);
        }
    }
}
