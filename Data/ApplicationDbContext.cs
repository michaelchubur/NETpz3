using BankCreditAudit.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using System.Collections.Generic;

namespace BankCreditAudit.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customers { get; set; }
    }
}