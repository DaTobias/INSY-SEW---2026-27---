using Transaction_BlazorApp.Models;

namespace Transaction_BlazorApp.Context;

using Microsoft.EntityFrameworkCore;
    
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Account> Accounts => Set<Account>();
}