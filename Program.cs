using FernandoRivera20251900154.Services.App;
using FernandoRivera20251900154.Services.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAiModelDomainService, AiModelDomainService>();
builder.Services.AddScoped<IAiModelAppService, AiModelAppService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
