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

public class LoginCommand : IRequest<string>
{
    public string Username { get; set; }
    public string Password { get; set; }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
{
    private readonly UserManager<Korisnik> userManager;

    public LoginCommandHandler(UserManager<Korisnik> userManager)
    {
        this.userManager = userManager;
    }

    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByNameAsync(request.Username);
        if (user == null)
        {
            throw new AuthException();
        }

        var res = await userManager.CheckPasswordAsync(user, request.Password);

        if (res == false)
        {
            throw new AuthException();
        }
        var userRoles = await userManager.GetRolesAsync(user);
        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, userRoles[0]),
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes("pavlenikolasupermegagigatajnikljuc"))
            , SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(claims: claims,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);

    }
}
