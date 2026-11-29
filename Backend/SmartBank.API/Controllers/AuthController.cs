
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBank.API.Constants;
using SmartBank.API.DTOs;
using SmartBank.API.Interfaces;
using System.Security.Claims;

namespace SmartBank.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponseDto<RegisterResponseDto>), 201)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _authenticationService.RegisterAsync(dto);

        var response = new ApiResponseDto<RegisterResponseDto>
        {
            Success = true,
            Message = "Customer registered successfully.",
            Data = result,
            StatusCode = StatusCodes.Status201Created,
            TraceId = HttpContext.TraceIdentifier
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponseDto<LoginResponseDto>), 200)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authenticationService.LoginAsync(dto);

        var response = new ApiResponseDto<LoginResponseDto>
        {
            Success = true,
            Message = "Login successful.",
            Data = result,
            StatusCode = StatusCodes.Status200OK,
            TraceId = HttpContext.TraceIdentifier
        };

        return Ok(response);
    }


    [Authorize]
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        var userName = User.Identity?.Name;

        var email = User.FindFirst(
            ClaimTypes.Email)?.Value;

        var role = User.FindFirst(
            ClaimTypes.Role)?.Value;

        var customerId = User.FindFirst(
            "customerId")?.Value;

        var response = new ApiResponseDto<object>
        {
            Success = true,
            Message = "Authenticated user details.",
            Data = new
            {
                UserId = userId,
                UserName = userName,
                Email = email,
                Role = role,
                CustomerId = customerId
            },
            StatusCode = StatusCodes.Status200OK,
            TraceId = HttpContext.TraceIdentifier
        };

        return Ok(response);
    }




    //[Authorize(Roles = RoleConstants.Customer)]
    //[HttpGet("customer-area")]
    //public IActionResult CustomerArea()
    //{
    //    var response = new ApiResponseDto<object>
    //    {
    //        Success = true,
    //        Message = "Customer access granted.",
    //        Data = new
    //        {
    //            Area = "Customer",
    //            Message = "You are authorized as a Customer."
    //        },
    //        StatusCode = StatusCodes.Status200OK,
    //        TraceId = HttpContext.TraceIdentifier
    //    };

    //    return Ok(response);
    //}


    //// ========================================
    //// ADMIN ONLY API
    //// ========================================

    //[Authorize(Roles = RoleConstants.Admin)]
    //[HttpGet("admin-area")]
    //public IActionResult AdminArea()
    //{
    //    var response = new ApiResponseDto<object>
    //    {
    //        Success = true,
    //        Message = "Admin access granted.",
    //        Data = new
    //        {
    //            Area = "Admin",
    //            Message = "You are authorized as an Admin."
    //        },
    //        StatusCode = StatusCodes.Status200OK,
    //        TraceId = HttpContext.TraceIdentifier
    //    };

    //    return Ok(response);
    //}


    //// ========================================
    //// POLICY BASED API
    //// ========================================

    //[Authorize(Policy = "ActiveCustomer")]
    //[HttpGet("customer-profile-access")]
    //public IActionResult CustomerProfileAccess()
    //{
    //    var response = new ApiResponseDto<object>
    //    {
    //        Success = true,
    //        Message = "Active customer policy passed.",
    //        Data = new
    //        {
    //            Message = "Customer role and CustomerId claim verified."
    //        },
    //        StatusCode = StatusCodes.Status200OK,
    //        TraceId = HttpContext.TraceIdentifier
    //    };

    //    return Ok(response);
    //}
}
