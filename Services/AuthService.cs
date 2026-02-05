using LibraryAPI.DTOs;
using LibraryAPI.Repositories;
using LibraryAPI.Models;

namespace LibraryAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
    }
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IMemberRepository _memberRepository;

        public AuthService(IUserRepository userRepository, IJwtService jwtService, IMemberRepository memberRepository)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _memberRepository = memberRepository;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            // Find user by username or email
            var user = await _userRepository.GetByUsernameOrEmailAsync(loginDto.UsernameOrEmail);

            if (user == null)
                return null;

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                return null;

            // Check if user is active
            if (!user.IsActive)
                throw new InvalidOperationException("User account is not active");

            // Update last login
            user.LastLogin = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            // Generate JWT token
            var token = _jwtService.GenerateToken(user);
            var expiresAt = DateTime.UtcNow.AddMinutes(1440); // 24 hours

            return new AuthResponseDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Token = token,
                ExpiresAt = expiresAt,
                FullName = user.FullName
            };
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            // Check if username or email already exists
            var existingUserByUsername = await _userRepository.GetByUsernameAsync(registerDto.Username);
            if (existingUserByUsername != null)
                throw new InvalidOperationException("Username already exists");
            var existingUserByEmail = await _userRepository.GetByEmailAsync(registerDto.Email);
            if (existingUserByEmail != null)
                throw new InvalidOperationException("Email already exists");
            // If MemberId is provided, verify it exists
            if (registerDto.MemberId.HasValue)
            {
                var member = await _memberRepository.GetByIdAsync(registerDto.MemberId.Value);
                if (member == null)
                    throw new InvalidOperationException("Member not found");
            }
            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            // Create new user
            var newUser = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                Role = UserRoles.Member,
                FullName = registerDto.FullName,
                IsActive = true,
                MemberId = registerDto.MemberId
            };
            var createdUser = await _userRepository.AddAsync(newUser);
            // Generate JWT token
            var token = _jwtService.GenerateToken(createdUser);
            var expiresAt = DateTime.UtcNow.AddMinutes(1440); // 24 hours
            return new AuthResponseDto
            {
                UserId = createdUser.Id,
                Username = createdUser.Username,
                Email = createdUser.Email,
                Role = createdUser.Role,
                Token = token,
                ExpiresAt = expiresAt,
                FullName = createdUser.FullName
            };
        }

        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return null;
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                FullName = user.FullName,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            };
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;
            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
                return false;
            // Hash new password
            var newHashedPassword = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
            user.PasswordHash = newHashedPassword;
            await _userRepository.UpdateAsync(user);
            return true;
        }
    }
}
