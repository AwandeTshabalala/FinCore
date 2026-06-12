using FinCore.Models;
using Microsoft.EntityFrameworkCore;
using FinCore.ViewModels;
using FinCore.Controllers;


namespace FinCore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Persons> Persons { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<Accounts> Accounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Accounts>()
                .HasOne(a => a.Persons)
                .WithMany(p => p.Account)
                .HasForeignKey(a => a.person_code);

            modelBuilder.Entity<Transactions>()
                .HasOne(a => a.Account)
                .WithMany(t => t.Transactions)
                .HasForeignKey(a => a.account_code);
        }
        
    }


    }



