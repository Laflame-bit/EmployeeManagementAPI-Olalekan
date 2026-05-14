using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    // GET ALL EMPLOYEES
    [HttpGet]
    public IActionResult GetAll()
    {
        var employees = _employeeService.GetAllEmployees();

        return Ok(employees);
    }

    // GET EMPLOYEE BY ID
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var employee = _employeeService.GetEmployeeById(id);

        if (employee == null)
        {
            return NotFound("Employee not found");
        }

        return Ok(employee);
    }

    // CREATE EMPLOYEE
    [HttpPost]
    public IActionResult CreateEmployee(CreateEmployeeDto request)
    {
        var employee = _employeeService.CreateEmployee(request);

        return Ok(employee);
    }

    // UPDATE EMPLOYEE
    [HttpPut("{id}")]
    public IActionResult UpdateEmployee(int id, CreateEmployeeDto request)
    {
        var employee = _employeeService.UpdateEmployee(id, request);

        if (employee == null)
        {
            return NotFound("Employee not found");
        }

        return Ok(employee);
    }

    // DELETE EMPLOYEE
    [HttpDelete("{id}")]
    public IActionResult DeleteEmployee(int id)
    {
        var employee = _employeeService.DeleteEmployee(id);

        if (!employee)
        {
            return NotFound("Employee not found");
        }

        return Ok("Employee deleted successfully");
    }

    // GET BY DEPARTMENT
    [HttpGet("department/{department}")]
    public IActionResult GetByDepartment(string department)
    {
        var employees = _employeeService
            .GetEmployeesByDepartment(department);

        return Ok(employees);
    }

    // GET EMPLOYEES WITH SALARY ABOVE
    [HttpGet("salary/{amount}")]
    public IActionResult GetSalaryAbove(decimal amount)
    {
        var employees = _employeeService
            .GetEmployeesWithSalaryAbove(amount);

        return Ok(employees);
    }

    // TOTAL EMPLOYEES
    [HttpGet("count")]
    public IActionResult GetTotalEmployees()
    {
        var total = _employeeService.GetTotalEmployees();

        return Ok(total);
    }
}