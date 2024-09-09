using Shard.Shared.Core;
using Shard.Takam.Sisini.Api.Services.Interfaces;
using Shard.Takam.Sisinni.Api.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);


var sectorspecification = new MapGenerator(new MapGeneratorOptions()
{
    Seed = "Enzo"
}).Generate();
builder.Services.AddSingleton(sectorspecification);

builder.Services.AddSingleton<ISystemService, SystemService>();
//builder.Services.AddScoped<ISystemService, SystemService>();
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