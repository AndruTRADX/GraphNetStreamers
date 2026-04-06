using GraphQLDirector.Data;
using GraphQLDirector.GraphQL.Streamers;
using GraphQLDirector.Models;

namespace GraphQLDirector.GraphQL;

public class Mutation
{

    public async Task<AddStreamerPayload> AddStreamer(AddStreamerInput input, ApiDbContext context)
    {
        var streamer = new Streamer
        {
            Name = input.Name,
            Url = input.Url,
        };

        context.Streamers.Add(streamer);

        await context.SaveChangesAsync();

        return new AddStreamerPayload(streamer);
    }
}
