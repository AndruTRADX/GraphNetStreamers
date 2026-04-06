using GraphQL.Server.Ui.Voyager;
using GraphQLDirector.Data;
using GraphQLDirector.GraphQL;
using GraphQLDirector.GraphQL.DataDirector;
using GraphQLDirector.GraphQL.DataVideo;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddPooledDbContextFactory<ApiDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

Type[] types = [
    typeof(VideoType),
    typeof(DirectorType)
];

builder.Services.AddGraphQLServer()
    .AddQueryType<Query>()
    .AddTypes(types)
    .AddProjections()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();

app.MapGraphQL();
app.UseGraphQLVoyager("/graphql-ui", new VoyagerOptions
{
    GraphQLEndPoint = "/graphql"
});

app.UseHttpsRedirection();

app.Run();
