using BearingManagementApi.Application.Contracts;
using BearingManagementApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BearingManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ITokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public ActionResult<string> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return Unauthorized();
        }

        var username = request.Username.Trim();
        var accessToken = tokenService.CreateAccessToken(username);
        
        return Ok(new LoginResponse
        {
            AccessToken = accessToken,
            Username = username,
            Role = "Admin"
        });
    }
}