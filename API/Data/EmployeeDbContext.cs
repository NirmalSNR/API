using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using API.Models;


public class EmployeeDbContext : DbContext
{
    public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
        : base(options)
    {
    }

    public DbSet<EmpDetail> Empdetails { get; set; }
}
