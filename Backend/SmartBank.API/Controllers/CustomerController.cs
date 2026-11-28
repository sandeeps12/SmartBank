
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SmartBank.API.DTOs;
using SmartBank.API.Interfaces;

namespace SmartBank.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly IValidator<CreateCustomerDto> _createValidator;
    private readonly IValidator<UpdateCustomerDto> _updateValidator;

    public CustomerController(ICustomerService customerService, IValidator<CreateCustomerDto> createValidator,IValidator<UpdateCustomerDto> updateValidator)
    {
        _customerService = customerService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    // POST: api/Customer
    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto customerDto)
    {
        var validationResult = await _createValidator.ValidateAsync(customerDto);

        if (!validationResult.IsValid)
        {
            return CreateValidationErrorResponse(validationResult);
        }

        var createdCustomer = await _customerService.CreateAsync(customerDto);

        var response = ApiResponseDto<CustomerResponseDto>.SuccessResponse(
                createdCustomer,
                "Customer created successfully.",
                StatusCodes.Status201Created,
                HttpContext.TraceIdentifier
            );

        return CreatedAtAction(nameof(GetCustomerById), new { id = createdCustomer.Id }, response);
    }

    // GET: api/Customer
    [HttpGet]
    public async Task<IActionResult> GetAllCustomers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var customers = await _customerService.GetAllAsync(pageNumber, pageSize);

        var response = ApiResponseDto<CustomerListDto>.SuccessResponse(
                customers,
                "Customers retrieved successfully.",
                StatusCodes.Status200OK,
                HttpContext.TraceIdentifier
            );

        return Ok(response);
    }

    // GET: api/Customer/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        var response = ApiResponseDto<CustomerResponseDto>.SuccessResponse(
                customer,
                "Customer retrieved successfully.",
                StatusCodes.Status200OK,
                HttpContext.TraceIdentifier
            );

        return Ok(response);
    }

    // PUT: api/Customer/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] UpdateCustomerDto customerDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(customerDto);

        if (!validationResult.IsValid)
        {
            return CreateValidationErrorResponse(validationResult);
        }

        var updatedCustomer = await _customerService.UpdateAsync(id, customerDto);

        var response = ApiResponseDto<CustomerResponseDto>.SuccessResponse(
                updatedCustomer,
                "Customer updated successfully.",
                StatusCodes.Status200OK,
                HttpContext.TraceIdentifier
            );

        return Ok(response);
    }

    // DELETE: api/Customer/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var result = await _customerService.DeleteAsync(id);

        var response = ApiResponseDto<bool>.SuccessResponse(
            result,
            "Customer deactivated successfully.",
            StatusCodes.Status200OK,
            HttpContext.TraceIdentifier
        );

        return Ok(response);
    }

    // Common validation response
    private IActionResult CreateValidationErrorResponse(FluentValidation.Results.ValidationResult validationResult)
    {
        var errors = validationResult.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(x => x.ErrorMessage).ToArray()
            );

        var response = new ApiResponseDto<object>
        {
            Success = false,
            Message = "One or more validation errors occurred.",
            Data = new { errors },
            StatusCode = StatusCodes.Status400BadRequest,
            TraceId = HttpContext.TraceIdentifier
        };

        return BadRequest(response);
    }
}
