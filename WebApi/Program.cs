using Application.VideoIgre.Queries;
using Domain;
using FluentValidation;
using Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.AI;
using Microsoft.IdentityModel.Tokens;
using OllamaSharp;
using System.Text;
using WebApi.ErrorHandling;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
    new OllamaApiClient(new Uri("http://localhost:11434"), "nomic-embed-text"));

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

builder.Services.AddIdentityCore<Korisnik>(c =>
{
    c.Password.RequireDigit = false;
    c.Password.RequireNonAlphanumeric = false;
    c.Password.RequireUppercase = false;
}).AddRoles<IdentityRole>()
.AddEntityFrameworkStores<VideoIgreContext>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = false,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("pavlenikolasupermegagigatajnikljuc"))
        };
    });

var app = builder.Build();

var scope = app.Services.CreateScope();

var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Korisnik>>();
var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

if (!userManager.Users.Any())
{
    Korisnik k = new Korisnik()
    {
        Ime = "Admin",
        Prezime = "Admin",
        Email = "admin@admin.com",
        UserName = "admin"
    };

    var result = await userManager.CreateAsync(k, "admin123");

    if (!result.Succeeded)
    {
        var poruka = result.Errors.Select(e => e.Description);
    }

    IdentityRole rolaAdmin = new() { Name = "Admin" };
    IdentityRole rolaKorisnik = new() { Name = "Korisnik" };

    await roleManager.CreateAsync(rolaAdmin);
    await roleManager.CreateAsync(rolaKorisnik);

    await userManager.AddToRoleAsync(k, "Admin");
}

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
