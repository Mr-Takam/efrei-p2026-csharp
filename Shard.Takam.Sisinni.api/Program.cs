using System.Reflection;
using Microsoft.AspNetCore.Authentication;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.Battle.Implementations;
using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Building.Implementations;
using Shard.Takam.Sisinni.Api.Managers.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.System.Implementations;
using Shard.Takam.Sisinni.Api.Managers.System.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.Unit.Implementations;
using Shard.Takam.Sisinni.Api.Managers.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Managers.User.Implementations;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Takam.Sisinni.Api.Services;
using Shard.Takam.Sisinni.Api.Services.Battle;
using Shard.Takam.Sisinni.Api.Services.Building.Implementations;
using Shard.Takam.Sisinni.Api.Services.Building.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Implementations;
using Shard.Takam.Sisinni.Api.Services.Unit.Implementations;
using Shard.Takam.Sisinni.Api.Services.Unit.Interfaces;
using Shard.Takam.Sisinni.Api.Services.User.Implementations;
using Shard.Takam.Sisinni.Api.Services.User.Interfaces;
using IResourceManager = Shard.Takam.Sisinni.Api.Managers.System.Interfaces.IResourceManager;
using SystemClock = Shard.Shared.Core.SystemClock;

var builder = WebApplication.CreateBuilder(args);


// Registering setup
var configuration = new ConfigurationManager();
builder.Services.Configure<MapGeneratorOptions>(configuration.GetSection("shard:MapGenerator")); //revoir...


//WormholeConfig Setup
builder.Services.AddSingleton<Wormhole>();
builder.Services.Configure<Wormhole>(options => 
    builder.Configuration.GetSection("Wormholes").Bind(options)); //still need some search

//Add backgroundService
builder.Services.AddHostedService<CombatHostedService>();
builder.Services.AddSingleton<IBattleShipManager, BattleShipManager>();

// Add Authentication for Basic Auth
builder.Services.AddAuthentication("BasicAuthentication")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);

// Add Authorization policies
builder.Services.AddAuthorization(options => {
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireAuthenticatedUser().RequireRole("Admin"));
});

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
builder.Services.AddSingleton<IUniversManager, UniversManager>();
builder.Services.AddSingleton<IBuildingManager, BuildingManager>();
builder.Services.AddSingleton<IStarportManager, StarportManager>();
builder.Services.AddSingleton<IUnitManager, UnitManager>();
builder.Services.AddSingleton<ITravelManager, TravelManager>();
builder.Services.AddSingleton<IUserManager, UserManager>();
builder.Services.AddSingleton<IUserResourceManager, UserResourceManager>();
builder.Services.AddSingleton<ICargoManager, CargoManager>();


// Registering validator
builder.Services.AddSingleton<IUserValidator, UserValidator>();
builder.Services.AddSingleton<IUnitValidator, UnitValidator>();
builder.Services.AddSingleton<IBuildingValidator, BuildingValidator>();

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


// Enable authentication and authorization
app.UseHttpsRedirection();
app.UseAuthentication(); //Added
app.UseAuthorization();

app.MapControllers();

app.Run();

namespace Shard.Takam.Sisinni.Api
{
    public partial class Program { }
}