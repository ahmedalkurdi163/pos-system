using AutoMapper;
using Domain.Constract;
using Domain.Entities;
using Infrastructure.DbContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ITokenService _tokenService;
        private readonly AppDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        // Constructor for dependency injection
        public UserService(ITokenService tokenService, AppDbContext dbContext, ICurrentUserService currentUserService, UserManager<ApplicationUser> userManager, IMapper mapper, ILogger<UserService> logger)
        {
            _tokenService = tokenService;
            this._dbContext = dbContext;
            _currentUserService = currentUserService;
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
        }

        // Register a new user
        public async Task<UserResponse> RegisterAsync(UserRegisterRequest request)
        {
            _logger.LogInformation("Registering user");

            // Check if the email is already registered
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                _logger.LogError("Email already exists");
                throw new Exception("Email already exists");
            }

            // Map request data to the ApplicationUser model
            var newUser = _mapper.Map<ApplicationUser>(request);

            // Generate a unique username for the user
            newUser.UserName = GenerateUserName(request.FirstName, request.LastName);

            // Create the user in the database
            var result = await _userManager.CreateAsync(newUser, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to register {errors}", errors);
                throw new Exception($"Failed to register {errors}");
            }

            _logger.LogInformation("User created successfully");

            // Generate a token for the user
            await _tokenService.GenerateTokenAsync(newUser);

            // Set timestamps for user creation and update
            //newUser.CreatedAt = DateTime.Now;
            //newUser.UpdatedAt = DateTime.Now;

            // Map the user data to the response model
            return _mapper.Map<UserResponse>(newUser);
        }

        // Revoke a user's refresh token
        public async Task<RevokeRefreshTokenResponse> RevokeRefreshTokenAsync(RefreshTokenRequest request)
        {
            _logger.LogInformation("Revoking refresh token");

            try
            {
                using var sha256 = SHA256.Create();

                // Hash the provided refresh token
                var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.RefreshToken));
                var hashedRefreshToken = Convert.ToBase64String(refreshTokenHash);

                // Find the user by their refresh token
                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == hashedRefreshToken);
                if (user == null)
                {
                    _logger.LogError("Invalid refresh token");
                    throw new Exception("Invalid refresh token");
                }

                // Check if the refresh token has expired
                if (user.RefreshTokenExpiryTime < DateTime.Now)
                {
                    _logger.LogWarning("Refresh token expired for user Id : {UserId}", user.Id);
                    throw new Exception("Refresh token expired");
                }

                // Clear the refresh token and update the user
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = null;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    _logger.LogError("Failed to update user");
                    return new RevokeRefreshTokenResponse
                    {
                        Message = "Failed to revoke refresh token",
                    };
                }

                _logger.LogInformation("Refresh token revoked successfully");
                return new RevokeRefreshTokenResponse
                {
                    Message = "Refresh token revoked successfully",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to revoke refresh token {ex}", ex);
                throw new Exception("Failed to revoke refresh token");
            }
        }

        // Generate a unique username by appending a count if needed
        private string GenerateUserName(string firstName, string lastName)
        {
            var baseUsername = $"{firstName}{lastName}".ToLower();
            var userName = baseUsername;
            var count = 1;

            // Ensure the username is unique
            while (_userManager.Users.Any(u => u.UserName == userName))
            {
                userName = $"{baseUsername}{count}";
                count++;
            }

            return userName;
        }

        // User login logic
        public async Task<UserResponse> LoginAsync(UserLoginRequest request)
        {
            if (request == null)
            {
                _logger.LogError("Login request is null");
                throw new ArgumentNullException(nameof(request));
            }
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                _logger.LogError("Invalid email or password");
                throw new Exception("Invalid email or password");
            }
            var token = await _tokenService.GenerateTokenAsync(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            using var sha256 = SHA256.Create();
            var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
            user.RefreshToken = Convert.ToBase64String(refreshTokenHash);
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(2);
            //user.CreatedAt = DateTime.Now;
            //user.UpdatedAt = DateTime.Now;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to update user :{errors}", errors);
                throw new Exception($"Failed to update user : {errors}");
            }
            var userResponse = _mapper.Map<ApplicationUser, UserResponse>(user);
            userResponse.AccessToken = token;
            userResponse.RefreshToken = refreshToken;
            return userResponse;
        }

        // Fetch user by ID
        public async Task<UserResponse> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Getting user by id");

            // Find user by ID
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");
            }

            _logger.LogInformation("User found");
            return _mapper.Map<UserResponse>(user);
        }

        // Fetch current user
        public async Task<CurrentUserResponse> GetCurrentUserAsync()
        {
            var user = await _userManager.FindByIdAsync(_currentUserService.GetUserId());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");
            }

            return _mapper.Map<CurrentUserResponse>(user);
        }

        // Refresh access token
        public async Task<CurrentUserResponse> RefreshTokenAsync(RefreshTokenRequest request)
        {
            _logger.LogInformation("Refreshing token");

            using var sha256 = SHA256.Create();
            var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.RefreshToken));
            var hashedRefreshToken = Convert.ToBase64String(refreshTokenHash);

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == hashedRefreshToken);

            if (user == null)
            {
                _logger.LogError("Invalid refresh token");
                throw new Exception("Invalid refresh token");
            }

            if (user.RefreshTokenExpiryTime < DateTime.Now)
            {
                _logger.LogError("Refresh token expired for user Id {UserId}", user.Id);
                throw new Exception("Refresh token expired");
            }

            var newAccessToken = await _tokenService.GenerateTokenAsync(user);
            _logger.LogInformation("Access token generated successfully");

            var currentUserResponse = _mapper.Map<CurrentUserResponse>(user);
            currentUserResponse.AccessToken = newAccessToken;

            return currentUserResponse;
        }

        // Update user data
        public async Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            //user.Gender = request.Gender;
            //user.UpdatedAt = DateTime.Now;

            await _userManager.UpdateAsync(user);

            return _mapper.Map<UserResponse>(user);
        }

        // Delete user
        public async Task DeleteAsync(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");
            }

            await _userManager.DeleteAsync(user);
            _logger.LogInformation("User deleted");
        }

        // Assign a role to the user
        public async Task AssignRoleAsync(Guid userId, string roleName)
        {
            _logger.LogInformation("Assigning role {RoleName} to user with ID: {UserId}", roleName, userId);

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                _logger.LogError("User not found");
                throw new Exception("User not found");
            }

            var roleExists = await _userManager.IsInRoleAsync(user, roleName);
            if (roleExists)
            {
                _logger.LogWarning("User already has the role {RoleName}", roleName);
                throw new Exception($"User already has the role {roleName}");
            }

            var result = await _userManager.AddToRoleAsync(user, roleName);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to assign role: {Errors}", errors);
                throw new Exception($"Failed to assign role: {errors}");
            }

            _logger.LogInformation("Role {RoleName} assigned to user successfully", roleName);
        }

        public async Task<List<UserResponse>> GetAllAsync()
        {
            var users = await _dbContext.Users.ToListAsync();

            var resulte = _mapper.Map<List<UserResponse>>(users);

            return resulte;
        }
    }

}