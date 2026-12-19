using Infrastructure;
using Application.VideoIgre.Queries;
using Microsoft.AspNetCore.Identity;
using FluentValidation;
using WebApi.ErrorHandling;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<VideoIgreContext>();

builder.Services.AddMediatR(conf =>
{
    conf.RegisterServicesFromAssemblyContaining<SearchVideoIgraQuery>();
});

builder.Services.AddValidatorsFromAssemblyContaining<SearchVideoIgraQuery>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
