using MechanicShop.domain.Customers;
using MechanicShop.domain.Customers.Vehicles;
using MechanicShop.domain.Employees;
using MechanicShop.domain.Identity;
using MechanicShop.domain.RepairTasks;
using MechanicShop.domain.RepairTasks.Parts;
using MechanicShop.domain.Workorders;
using MechanicShop.domain.Workorders.Billing;
using Microsoft.EntityFrameworkCore;



namespace MechanicShop.Application.Common.Interfaces;

public interface IAppDbContext
{
    public DbSet<Customer> Customers { get; }
    public DbSet<Part> Parts { get; }
    public DbSet<RepairTask> RepairTasks { get; }
    public DbSet<Vehicle> Vehicles { get; }
    public DbSet<WorkOrder> WorkOrders { get; }
    public DbSet<Employee> Employees { get; }
    public DbSet<Invoice> Invoices { get; }
    public DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}