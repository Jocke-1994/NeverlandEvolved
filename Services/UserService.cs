using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NeverlandEvolved.Data;
using NeverlandEvolved.DTOs;
using NeverlandEvolved.Models;


namespace NeverlandEvolved.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }
        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }
        public async Task<UserDto> CreateUserAsync(UserCreateDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return _mapper.Map<UserDto>(user);
        }
        public async Task<UserDto?> UpdateUserAsync(int id, UserUpdateDto userDto)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null) return null;
            _mapper.Map(userDto, existingUser);
            
            // Update other properties as needed
            await _context.SaveChangesAsync();
            return _mapper.Map<UserDto>(existingUser);
        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
