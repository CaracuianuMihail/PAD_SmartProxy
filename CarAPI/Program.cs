using CarAPI.Repositories;
using CarAPI.Services;
using CarAPI.Settings;
using Common.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
// ✅ Configurare MongoDB Settings + Repository
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.Configure<SyncServiceSettings>(
    builder.Configuration.GetSection("SyncServiceSettings"));

builder.Services.AddSingleton<IMongoDbSettings>(sp =>
    sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoDbSettings>>().Value);

builder.Services.AddSingleton<ISyncServiceSettings>(sp =>
    sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<SyncServiceSettings>>().Value);

builder.Services.AddScoped(typeof(IMongoRepository<>), typeof(MongoRepository<>));
builder.Services.AddScoped(typeof(ISyncService<Car>), typeof(SyncService<Car>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
