using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using TaskFlow.Application;
using TaskFlow.Infrastructure;
using TaskFlow.Infrastructure.Persistence;
using TaskFlow.Infrastructure.Seeder;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);

    options.AssumeDefaultVersionWhenUnspecified = true;

    options.ReportApiVersions = true;
});

builder.Services.AddInfrastructureServices(builder.Configuration).AddApplicationServices();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =
        builder.Configuration["Redis:ConnectionString"];

    options.InstanceName = "Tripix_";
});

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var configuration = ConfigurationOptions.Parse(
        builder.Configuration["Redis:ConnectionString"],
        true
    );

    return ConnectionMultiplexer.Connect(configuration);    
});


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(cg =>
{
    cg.SwaggerDoc("v1", new()
    {
        Title = "TaskFlow API",
        Version = "v1",
        Description = "API Documentation for TaskFlow System"
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

using (var scope = app.Services.CreateScope())
{
    var Scopeservices = scope.ServiceProvider;
    var Scopelogger = Scopeservices.GetRequiredService<ILogger<Program>>();
    var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
    try
    {
        var db = Scopeservices.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
        await seeder.SeedAsync();

        Scopelogger.LogInformation("Database And Seeded migrated successfully");
    }
    catch (Exception ex)
    {
        Scopelogger.LogError(ex, "An error occurred while migrating the database");
    }

}

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
