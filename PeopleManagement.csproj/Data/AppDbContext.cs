using Microsoft.EntityFrameworkCore;
using PeopleManagement.Models;

namespace PeopleManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Person> People => Set<Person>();
}
