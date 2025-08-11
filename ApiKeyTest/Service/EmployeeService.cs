    using ApiKeyTest.Context.SalaryAPI.Data;
using ApiKeyTest.Dto;
using ApiKeyTest.Model;
    using Microsoft.EntityFrameworkCore;

    namespace ApiKeyTest.Service
    {
        public class EmployeeService
        {
            private readonly AppDbContext _context;

            public EmployeeService(AppDbContext context)
            {
                _context = context;
            }

            public async Task<List<Employee>> GetAllAsync() => await _context.Employees.ToListAsync();

            public async Task<Employee?> GetByIdAsync(int id) => await _context.Employees.FindAsync(id);
        public async Task<Employee> AddAsync(AddSalarydto salarydto)
        {
            var employee = new Employee
            {
                Name = salarydto.Name,
                Salary = salarydto.Salary
      
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return employee;
        }


        public async Task<bool> UpdateSalaryAsync(int id, decimal newSalary)
            {
                var emp = await _context.Employees.FindAsync(id);
                if (emp == null) return false;

                emp.Salary = newSalary;
                await _context.SaveChangesAsync();
                return true;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                var emp = await _context.Employees.FindAsync(id);
                if (emp == null) return false;

                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
                return true;
            }
        }
    }
