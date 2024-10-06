using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.System.Implementations;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Registering setup
var configuration = new ConfigurationManager();
builder.Services.Configure<MapGeneratorOptions>(configuration.GetSection("shard:MapGenerator")); //revoir...
builder.Services.AddMemoryCache();

// Registering Shared Entity
builder.Services.AddSingleton<MapGenerator>();
builder.Services.AddSingleton<SectorSpecification>(provider => provider.GetRequiredService<MapGenerator>().Generate());
builder.Services.AddSingleton<IClock, SystemClock>();

// Registering services
builder.Services.AddSingleton<ISystemService, SystemService>();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<IUnitService, UnitService>();
builder.Services.AddSingleton<IBuildingService, BuildingService>();

// Registering managers
builder.Services.AddSingleton<ISystemManager, SystemManager>();
builder.Services.AddSingleton<IResourceManager, ResourceManager>();
builder.Services.AddSingleton<ICacheManager, CacheManager>();


builder.Services.AddControllers();



// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

namespace Shard.Takam.Sisinni.Api
{
    public partial class Program { }
}