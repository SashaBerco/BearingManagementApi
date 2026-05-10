namespace BearingManagementApi.Application.Interfaces;

public interface ITokenService
{
    string CreateAccessToken(string username);
}