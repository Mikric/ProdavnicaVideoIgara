using Application.Exceptions;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class RegisterCommand : IRequest<string>
{
    public string Ime { get; set; }
    public string Prezime { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
{
    private readonly UserManager<Korisnik> userManager;

    public RegisterCommandHandler(UserManager<Korisnik> userManager)
    {
        this.userManager = userManager;
    }

    public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByNameAsync(request.Username);
        if (user != null)
        {
            throw new AuthException();
        }

        Korisnik k = new Korisnik()
        {
            Ime = request.Ime,
            Prezime = request.Prezime,
            Email = request.Email,
            UserName = request.Username
        };

        var result = await userManager.CreateAsync(k, request.Password);

        if (!result.Succeeded)
        {
            var poruka = result.Errors.Select(e => e.Description);
        }

        await userManager.AddToRoleAsync(k, "Korisnik");

        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.Name, k.UserName),
            new Claim(ClaimTypes.Role, "Korisnik"),
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes("pavlenikolasupermegagigatajnikljuc"))
            , SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(claims: claims,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}