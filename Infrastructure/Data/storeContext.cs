using System;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using System.Security.Cryptography;

namespace Infrastructure.Data;

public class storeContext : DbContext
{
    public storeContext(DbContextOptions options) : base(options)
    {
    
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(storeContext).Assembly);
    }
    public DbSet<Product> Products { get; set; }

    

   
}
