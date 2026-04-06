using GraphQLDirector.Data;
using GraphQLDirector.Models;

namespace GraphQLDirector.GraphQL.DataDirector;

public class DirectorType : ObjectType<Director>
{
    protected override void Configure(IObjectTypeDescriptor<Director> descriptor)
    {
        descriptor.Description("This model represents the director's data");

        descriptor.Field(x => x.Videos)
            .ResolveWith<Resolvers>(conf => conf.GetVideos(default!, default!))
            .Description("Represents the videos collection of the director's");

        descriptor.Field(x => x.FullName)
            .ResolveWith<Resolvers>(conf => conf.GetFullName(default!))
            .Description("Director's full name");

        // descriptor.Ignore(x => x.Id);

        base.Configure(descriptor);
    }

    private class Resolvers
    {
        public IQueryable<Video> GetVideos([Parent] Director director, ApiDbContext context)
        {
            return context.Videos.Where(v => v.DirectorId == director.Id);
        }

        public string GetFullName([Parent] Director director)
        {
            return $"{director.Name} {director.FullName}";
        }
    }
}
