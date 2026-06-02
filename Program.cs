using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using BestStoriesApi;
using BestStoriesApi.Services;
using BestStoriesApi.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<IHackerNewsService, HackerNewsService>(client =>
{
    client.BaseAddress = new Uri("https://hacker-news.firebaseio.com/");
});

builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
