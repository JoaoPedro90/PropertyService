using PropertyService.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using PropertyService.Application.Interfaces;
using PropertyService.Application.Service;
using PropertyService.Infrastructure.Data;
using PropertyService.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMq"));
builder.Services.AddSingleton<ITalhaoEventsPublisher, RabbitMqTalhaoEventsPublisher>();


builder.Services.AddScoped<IPropriedadeService, PropriedadeService>();
builder.Services.AddScoped<IVerifyPropriedadeService, VerifyPropriedadeService>();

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
