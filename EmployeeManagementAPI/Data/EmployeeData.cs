using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Data;

public static class EmployeeData
{
    public static List<Employee> _employees = new List<Employee>
    {
        new Employee { Id = 1, FullName = "Olalekan Olaoye", Department = "HR", Salary = 120000 },
        new Employee { Id = 2, FullName = "Barakah C#", Department = "IT", Salary = 200000 },
        new Employee { Id = 3, FullName = "David Lawal", Department = "Finance", Salary = 180000 },
        new Employee { Id = 4, FullName = "Joseph Adams", Department = "IT", Salary = 250000 },
        new Employee { Id = 5, FullName = "Michael Awopetu", Department = "HR", Salary = 150000 },
        new Employee { Id = 6, FullName = "Ayinde Taiwo", Department = "Marketing", Salary = 170000 },
        new Employee { Id = 7, FullName = "Grace C#", Department = "Finance", Salary = 220000 },
        new Employee { Id = 8, FullName = "Tobi Olaonipekun", Department = "IT", Salary = 300000 },
        new Employee { Id = 9, FullName = "Badmus Tawio", Department = "Marketing", Salary = 140000 },
        new Employee { Id = 10, FullName = "Mariam Afolabi", Department = "HR", Salary = 160000 },
        new Employee { Id = 11, FullName = "Qaothar Yusuf", Department = "IT", Salary = 280000 },
        new Employee { Id = 12, FullName = "Samuel Alao", Department = "Finance", Salary = 190000 },
        new Employee { Id = 13, FullName = "Emma Olayemi", Department = "Marketing", Salary = 130000 },
        new Employee { Id = 14, FullName = "Badmus kenny", Department = "IT", Salary = 320000 },
        new Employee { Id = 15, FullName = "Akanni Taiwo", Department = "Engineering", Salary = 500000 },
        new Employee { Id = 16, FullName = "Adewale Yusuf", Department = "Engineering", Salary = 450000 },
        new Employee { Id = 17, FullName = "Abiodun Shupo", Department = "HR", Salary = 175000 },
        new Employee { Id = 18, FullName = "Dapo Suberu", Department = "Finance", Salary = 260000 },
        new Employee { Id = 19, FullName = "Oloaye Yemisi", Department = "IT", Salary = 240000 },
        new Employee { Id = 20, FullName = "Abiodun Samuel", Department = "Marketing", Salary = 210000 }
    };
}