using Microsoft.AspNetCore.Mvc;
using API.Models;
using API.Models.DTO;
using Microsoft.EntityFrameworkCore;
namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpdetailsController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmpdetailsController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var emps = await _context.Empdetails.ToListAsync();

            if (emps == null || emps.Count == 0)
            {
                return NotFound(new
                {
                    status = false,
                    message = "No employees found",
                    data = new List<EmpDetail>()
                });
            }

            return Ok(new
            {
                status = true,
                message = "Employees fetched successfully",
                data = emps
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmpDetail>> GetById(int id)
        {
            var emp = await _context.Empdetails.FindAsync(id);

            if (emp == null)
            {
                return NotFound(new
                {
                    status = false,
                    message = "Employee not found",
                    data = (object)null
                });
            }

            return Ok(new
            {
                status = true,
                message = "Employee fetched successfully",
                data = emp
            });
        }


        [HttpPost]
        public async Task<ActionResult> newAdd(EmpCreateDto emp)
        {
            var entity = new EmpDetail
            {
                EmpName = emp.EmpName,
                EmpMobile = emp.EmpMobile,
                EmpEmail = emp.EmpEmail,
                Salary = emp.Salary
            };

            _context.Empdetails.Add(entity);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                status = true,
                message = "Employee created successfully",
                data = entity
            });
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateEmp(EmpCreateDto emp, int id)
        {
            var existEmp = await _context.Empdetails.FindAsync(id);
            if (existEmp == null)
            {
                return NotFound(new
                {
                    status = false,
                    message = "Employee Not Found"
                });
            }
            existEmp.EmpName = emp.EmpName;
            existEmp.EmpMobile = emp.EmpMobile;
            existEmp.EmpEmail = emp.EmpEmail;
            existEmp.Salary = emp.Salary;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                status = true,
                Message = "Employee Updated Successfully",
                data = existEmp
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmp(int id)
        {
            var emp = await _context.Empdetails.FindAsync(id);
            if (emp == null)
            {
                return BadRequest(new
                {
                    status = false,
                    message = "Employee Not Found"
                });
            }
            _context.Empdetails.Remove(emp);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                status = true,
                message = "Employee Deleted Suceesfully"

            });
        }
    }
}
