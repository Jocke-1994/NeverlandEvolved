using NeverlandEvolved.Models;
using NeverlandEvolved.DTOs;

namespace NeverlandEvolved.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?>GetUserByIdAsync(int id);
        Task<UserDto>CreateUserAsync(UserCreateDto userDto);
        Task<UserDto?> UpdateUserAsync(int id, UserUpdateDto userDto);
        Task<bool> DeleteUserAsync(int id);
    }
}
