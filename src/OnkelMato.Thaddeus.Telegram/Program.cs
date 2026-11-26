using OnkelMato.Thaddeus.Telegram.BackgroundServices;
using OnkelMato.Thaddeus.Telegram.Config;
using Thaddeus.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.Configure<TelegramBotOptions>(builder.Configuration.GetSection("Bot"));
builder.Services.AddThaddeusInfrastructure(builder.Configuration);
builder.Services.AddHostedService<TelegramBotHostedService>();

var app = builder.Build();

if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
