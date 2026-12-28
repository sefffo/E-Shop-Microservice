using Building_Blocks.Extensions;
using Carter;
using Catalog.APi.Data;
using Marten;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCarter();
builder.Services.AddBuildingBlocks(typeof(Program).Assembly);
builder.Services.AddMarten(config =>
{
    config.Connection(builder.Configuration.GetConnectionString("CatalogDb")!);
}).UseLightweightSessions(); // best practice for our case
if (builder.Environment.IsDevelopment())
{
    // we shall use a retry method, because what if DB isn't ready  
    builder.Services.InitializeMartenWith<CatalogInitialData>();
}
var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapCarter();


app.Run();