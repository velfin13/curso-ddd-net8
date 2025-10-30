using CleanArchitecture.Data;
using CleanArchitecture.Domain;

StreamerDbContext dbContext = new();

Streamer streamer = new()
{
    Nombre = "amazon prime",
    Url = "www.amazonprime.com"
};

dbContext.Streamers.Add(streamer);

await dbContext.SaveChangesAsync();

var movies = new List<Video>()
{
    new(){
        Nombre="Video 1",
        StreamerId = streamer.Id
    },
    new(){
        Nombre="Video 2",
        StreamerId = streamer.Id
    },
};

await dbContext.AddRangeAsync(movies);
await dbContext.SaveChangesAsync();