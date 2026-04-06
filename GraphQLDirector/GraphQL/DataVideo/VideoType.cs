using GraphQLDirector.Models;

namespace GraphQLDirector.GraphQL.DataVideo;

public class VideoType : ObjectType<Video>
{
    protected override void Configure(IObjectTypeDescriptor<Video> descriptor)
    {
        descriptor.Description("This model is used as a base for the video's info");

        descriptor.Field(x => x.Director).Description("Video director");

        base.Configure(descriptor);
    }
}
