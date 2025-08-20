using System.Text.Json;
using System.Text.Json.Serialization;
using Dapper;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;
using OffsetTime.POC;
using OffsetTime.POC.Infra;
using OffsetTime.POC.Utilities;
using Swashbuckle.AspNetCore.SwaggerUI;
using Npgsql;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>((sp, options) =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Default"),
            o => o.UseNodaTime()  // 👈 enable NodaTime mapping
        ));

builder.Services.AddScoped<NpgsqlConnection>(_ =>
    new NpgsqlConnection(builder.Configuration.GetConnectionString("Default")));

SqlMapper.AddTypeHandler(new OffsetTimeTypeHandler());
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Configure enums to be serialized as strings
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        options.JsonSerializerOptions.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);

        // Make enum deserialization case-insensitive
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocExpansion(DocExpansion.None);
        options.DefaultModelExpandDepth(-1);
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();