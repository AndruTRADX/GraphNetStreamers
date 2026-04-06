using GraphQLDirector.Data;
using GraphQLDirector.Models;

namespace GraphQLDirector.GraphQL;

public class Query
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Video> GetVideos([Service] ApiDbContext context)
    {
        return context.Videos;
    }

    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Director> GetDirectors([Service] ApiDbContext context)
    {
        return context.Directors;
    }

    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Streamer> GetStreamers([Service] ApiDbContext context)
    {
        return context.Streamers;
    }
}
