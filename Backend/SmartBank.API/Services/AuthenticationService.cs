
using Microsoft.AspNetCore.Identity;
using SmartBank.API.Configurations;
using SmartBank.API.Constants;
using SmartBank.API.DTOs;
using SmartBank.API.Exceptions;
using SmartBank.API.Interfaces;
using SmartBank.API.Models;
using System.Net;

namespace SmartBank.API.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
    //private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly AuthCookieSettings _cookieSettings;
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationService(IUnitOfWork unitOfWork, IPasswordHasher<ApplicationUser> passwordHasher, IJwtTokenService jwtTokenService, IRefreshTokenService refreshTokenService, AuthCookieSettings cookieSettings, IAuthenticationService authenticationService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _refreshTokenService = refreshTokenService;
        _cookieSettings = cookieSettings;
        _authenticationService = authenticationService;
        //_jwtTokenService = jwtTokenService;
    }

    public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        // Normalize input
        string email = dto.Email.Trim().ToLowerInvariant();
        string userName = dto.UserName.Trim();
        string mobile = dto.MobileNumber.Trim();

        // 1. Verify existing active customer
        var customer =await _unitOfWork.Customers.GetActiveCustomerByEmailAndMobileAsync(email, mobile);

        if (customer == null)
        {
            throw new BusinessRuleException("No active customer found with the provided email and mobile number.");
        }

        // 2. Check whether customer already has a login account
        bool customerAccountExists =await _unitOfWork.Users.CustomerAccountExistsAsync(customer.Id);

        if (customerAccountExists)
        {
            throw new InvalidOperationException( "This customer already has a login account.");
        }

        // 3. Check duplicate email
        bool emailExists = await _unitOfWork.Users.EmailExistsAsync(email);

        if (emailExists)
        {
            throw new InvalidOperationException( "Email is already registered.");
        }

        // 4. Check duplicate username
        bool userNameExists =await _unitOfWork.Users.UserNameExistsAsync(userName);

        if (userNameExists)
        {
            throw new InvalidOperationException("Username is already taken.");
        }

        // 5. Create ApplicationUser
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            Role = RoleConstants.Customer,
            CustomerId = customer.Id,
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = null
        };

        // 6. Generate secure password hash
        user.PasswordHash = _passwordHasher.HashPassword(user,dto.Password);

        // 7. Add user through repository
        await _unitOfWork.Users.AddAsync(user);

        // 8. Save using Unit of Work
        await _unitOfWork.SaveChangesAsync();

        // 9. Return safe response
        return new RegisterResponseDto
        {
            UserId = user.Id,
            CustomerId = customer.Id,
            UserName = user.UserName,
            Email = user.Email,
            Role = user.Role,
            Message = "Customer registered successfully."
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        // Normalize input
        string email = dto.Email.Trim().ToLowerInvariant();
        // 1. Retrieve user by email
        var user = await _unitOfWork.Users.GetByEmailAsync(email);
        if (user == null || !user.IsActive)
        {
            throw new BusinessRuleException("Invalid email or password.");
        }
        // 2. Verify password
        var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (passwordVerificationResult != PasswordVerificationResult.Success)
        {
            throw new BusinessRuleException("Invalid email or password.");
        }
        // 3. Return safe response

        // Generate JWT after successful password verification


        var session = await _refreshTokenService.CreateRefreshTokenAsync(
            user,
            ipAddress);

        return new LoginSessionResult
        {
            LoginResponse = new LoginResponseDto
            {
                UserId = user.Id,
                CustomerId = user.CustomerId,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                Message = "Login successful.",
                AccessToken = session.AccessToken,
                TokenType = "Bearer",
                ExpiresAtUtc = session.AccessTokenExpiresAtUtc
            },

            RefreshToken = session.RefreshToken,

            RefreshTokenExpiresAtUtc =
                session.RefreshTokenExpiresAtUtc
        };


    }
}
