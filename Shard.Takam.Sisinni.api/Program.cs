using Microsoft.OpenApi.Models;
using Shard.Shared.Core;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Implementations;
using Shard.Takam.Sisinni.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

var configuration = new ConfigurationManager();

builder.Services.Configure<MapGeneratorOptions>(configuration.GetSection("shard:MapGenerator")); //revoir...

builder.Services.AddMemoryCache();

builder.Services.AddSingleton<MapGenerator>();
builder.Services.AddSingleton<SectorSpecification>(provider => provider.GetRequiredService<MapGenerator>().Generate());
builder.Services.AddSingleton<ISystemService, SystemService>();
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<IUnitService, UnitService>();
builder.Services.AddSingleton<IBuildingService, BuildingService>();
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