using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Services;

public class EmployeeService : IEmployeeService
{
     // GET ALL
    public List<Employee> GetAllEmployees()
    {
        return EmployeeData._employees;
    }

    // GET BY ID
    public Employee GetEmployeeById(int id)
    {
        var employee = EmployeeData._employees
            .FirstOrDefault(x => x.Id == id);

        return employee;
    }

    // CREATE
    public Employee CreateEmployee(CreateEmployeeDto request)
    {
        var newEmployee = new Employee
        {
            Id = EmployeeData._employees.Count + 1,
            FullName = request.FullName,
            Department = request.Department,
            Salary = request.Salary
        };

        EmployeeData._employees.Add(newEmployee);

        return newEmployee;
    }

    // UPDATE
    public Employee UpdateEmployee(int id, CreateEmployeeDto request)
    {
        var employee = EmployeeData._employees
            .FirstOrDefault(x => x.Id == id);

        if (employee == null)
        {
            return null;
        }

        employee.FullName = request.FullName;
        employee.Department = request.Department;
        employee.Salary = request.Salary;

        return employee;
    }

    // DELETE
    public bool DeleteEmployee(int id)
    {
        var employee = EmployeeData._employees
            .FirstOrDefault(x => x.Id == id);

        if (employee == null)
        {
            return false;
        }

        EmployeeData._employees.Remove(employee);

        return true;
    }

    // GET BY DEPARTMENT
    public List<Employee> GetEmployeesByDepartment(string department)
    {
        return EmployeeData._employees
            .Where(x => x.Department.ToLower() == department.ToLower())
            .ToList();
    }

    // GET EMPLOYEES WITH SALARY ABOVE
    public List<Employee> GetEmployeesWithSalaryAbove(decimal amount)
    {
        return EmployeeData._employees
            .Where(x => x.Salary > amount)
            .ToList();
    }

    // TOTAL EMPLOYEES
    public int GetTotalEmployees()
    {
        return EmployeeData._employees.Count;
    }
}