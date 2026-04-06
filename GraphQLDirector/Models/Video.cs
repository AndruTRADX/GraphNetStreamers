using GraphQLDirector.Models.Common;

namespace GraphQLDirector.Models;

public class Video : BaseDomainModel
{
    public string Name { get; set; } = string.Empty;
    public int StreamerId { get; set; }
    public int DirectorId { get; set; }

    public virtual Streamer? Streamer { get; set; }
    public virtual Director? Director { get; set; }
}
