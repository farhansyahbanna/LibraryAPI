using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Repositories;

namespace LibraryAPI.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto> CreateUserAsync(CreateUserDto createUser);
        Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<bool> DeleteUserAsync(int id);

    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMemberRepository _memberRepository;

        public UserService(IUserRepository userRepository, IMemberRepository memberRepository)
        {
            _userRepository = userRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToDto);
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive,
                MemberId = user.MemberId
            };
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : MapToDto(user);
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            // Check if username or email already exists
            var exists = await _userRepository.ExistsAsync(createUserDto.Username, createUserDto.Email);
            if (exists)
                throw new InvalidOperationException("Username or email already exists");

            // Validate role
            if (!IsValidRole(createUserDto.Role))
                throw new ArgumentException("Invalid role");

            // Verify member exists if MemberId is provided
            if (createUserDto.MemberId.HasValue)
            {
                var memberExists = await _memberRepository.ExistsAsync(createUserDto.MemberId.Value);
                if (!memberExists)
                    throw new ArgumentException("Member not found");
            }

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password);

            var user = new User
            {
                Username = createUserDto.Username,
                Email = createUserDto.Email,
                PasswordHash = passwordHash,
                Role = createUserDto.Role,
                FullName = createUserDto.FullName,
                MemberId = createUserDto.MemberId,
                IsActive = true
            };

            var createdUser = await _userRepository.AddAsync(user);
            return MapToDto(createdUser);
        }

        private static bool IsValidRole(string role)
        {
            return role == UserRoles.Admin ||
                   role == UserRoles.Librarian ||
                   role == UserRoles.Member;
        }

        
        public async Task<UserDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return null;

            // Check if username or email already exists (excluding current user)
            if (updateUserDto.Username != null || updateUserDto.Email != null)
            {
                var exists = await _userRepository.ExistsAsync(
                    updateUserDto.Username ?? user.Username,
                    updateUserDto.Email ?? user.Email,
                    id
                );
                if (exists)
                    throw new InvalidOperationException("Username or email already exists");
            }

            // Validate role
            if (updateUserDto.Role != null && !IsValidRole(updateUserDto.Role))
                throw new ArgumentException("Invalid role");

            if (updateUserDto.Username != null)
                user.Username = updateUserDto.Username;
            if (updateUserDto.Email != null)
                user.Email = updateUserDto.Email;
            if (updateUserDto.FullName != null)
                user.FullName = updateUserDto.FullName;
            if (updateUserDto.Role != null)
                user.Role = updateUserDto.Role;
            if (updateUserDto.IsActive.HasValue)
                user.IsActive = updateUserDto.IsActive.Value;

            var updatedUser = await _userRepository.UpdateAsync(user);
            return updatedUser == null ? null : MapToDto(updatedUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            // Prevent deleting admin user with id 1
            if (id == 1)
                throw new InvalidOperationException("Cannot delete default admin user");

            return await _userRepository.DeleteAsync(id);
        }
    }
}
