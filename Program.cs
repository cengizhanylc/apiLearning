using Microsoft.EntityFrameworkCore;
using webApi;
using webApi.Filters;
using webApi.Profiles;
using webApi.Repository;
using webApi.Servicies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>(); // Adds the GlobalExceptionFilter to the MVC filters collection, which will handle exceptions globally for all controllers
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(); // Registers the services required for generating OpenAPI documents
builder.Services.AddEndpointsApiExplorer(); // Registers the services required for generating OpenAPI documents for minimal APIs
builder.Services.AddControllers(); // Registers the services required for using controllers

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>(); // Registers the MappingProfile for AutoMapper
}); // Registers AutoMapper and scans the current domain assemblies for mapping profiles


builder.Services.AddScoped<ApiKeyAuthorizationFilter>(); // Registers the ApiKeyAuthorizationFilter for dependency injection
builder.Services.AddScoped<ResourceLogFilter>(); // Registers the ResourceLogFilter for dependency injection
builder.Services.AddScoped<ActionLogFilter>(); // Registers the ActionLogFilter for dependency injection
builder.Services.AddScoped<WrapResponseFilter>(); // Registers the WrapResponseFilter for dependency injection


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))); // Registers the AppDbContext with a PostgreSQL database connection


builder.Services.AddScoped<IProductService, ProductService>(); // Registers the IProductService and its implementation ProductService for dependency injection
builder.Services.AddScoped(typeof(IgenericRepository<>), typeof(GenericRepository<>)); // Registers the generic

var app = builder.Build(); // Builds the application and its services

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) // Checks if the application is running in the development environment
{
    app.MapOpenApi(); // Maps the OpenAPI document to the /openapi endpoint
}

//app.UseHttpsRedirection(); // Adds middleware to redirect HTTP requests to HTTPS
app.UseAuthorization(); // Adds middleware to handle authorization
app.MapControllers(); // Maps controller endpoints to the request pipeline

app.Run(); // Runs the application and starts listening for incoming HTTP requests