using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private static readonly List<EmployeeDto> _employees = new()
    {
        new EmployeeDto(1, "Alice Johnson", "Engineering", "Engineer"),
        new EmployeeDto(2, "Bob Smith", "Sales", "Sales Rep"),
        new EmployeeDto(3, "Carol Lee", "HR", "HR Manager")
    };

    [HttpGet]
    [Authorize]
    public IActionResult GetAll() => Ok(_employees);
}

public record EmployeeDto(int Id, string FullName, string Department, string Title);
