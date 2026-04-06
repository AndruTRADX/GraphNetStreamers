using System;
using GraphQLDirector.Models;

namespace GraphQLDirector.GraphQL.Streamers;

public class StreamerType : ObjectType<Streamer>
{
    protected override void Configure(IObjectTypeDescriptor<Streamer> descriptor)
    {
        descriptor.Description("This model represents the streamer's company");

        base.Configure(descriptor);
    }
}
