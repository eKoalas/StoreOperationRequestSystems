using MainProject.Service.DTOs;

namespace MainProject.Service.Abstract;

public interface IAuthService
{
    string? Login(string username, string password);
    bool Register(string username, string password);
    List<UserResponseDto> GetAllUsers();
}
