using ApiCatalogo.App.Mapping;
using ApiCatalogo.App.Persistence;
using ApiCatalogo.App.Services;
using ApiCatalogo.Shared.Logging;
using ApiCatalogo.Shared.Extensions.Filters;
using ApiCatalogo.Shared.Extensions.MIddlewareExtensions;
using Microsoft.EntityFrameworkCore;
using ApiCatalogo.Repository.Database.Context;
using ApiCatalogo.Repository.Repositories;
using ApiCatalogo.Domain.Interfaces.Repository;
using ApiCatalogo.Repository.Database.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    options.Filters.Add(typeof(ApiExceptionFilter)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ICategoriasRepository, CategoriasRepository>();
builder.Services.AddScoped<IProdutosRepository, ProdutosRepository>();
builder.Services.AddScoped<ICategoriasService, CategoriasService>();
builder.Services.AddScoped<IProdutosService, ProdutosService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ApiLoggingFilter>();
builder.Services.AddAutoMapper(c => c.AddProfile<ApiCatalogoMappingProfile>());
builder.Logging.AddProvider(new CustomerLoggerProvider(new CustomLoggerProviderConfiguration { LogLevel = LogLevel.Information }));

var databasePassword = builder.Configuration["DbSecrets:CatalogoDbPassword"];
var connectionStringWithPlaceholder = builder.Configuration.GetConnectionString("DefaultConnection");
string mySqlConnectionString = connectionStringWithPlaceholder!.Replace("{PasswordPlaceholder}", databasePassword);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(mySqlConnectionString, ServerVersion.AutoDetect(mySqlConnectionString)));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ConfigureExceptionHandler();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
