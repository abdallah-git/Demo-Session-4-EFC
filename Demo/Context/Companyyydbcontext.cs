using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo {

    internal class Companyyydbcontext : DbContext
    {

        public Companyyydbcontext():base()
        {
            
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-JBNFP8S;Database=CompanyG01;Trusted_Connection=True;TrustServerCertificate=True");
        }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empolyee>()
                       .HasOne(e => e.managedepartment)
                       .WithOne(b => b.Manager)
                       .HasForeignKey<Department>(e => e.Managefk)
                
                       .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Empolyee>()
            //    .HasOne<Department>()
            //    .WithOne(); 

            //modelBuilder.Entity<Department>()
            //           .HasOne(e => e.Manager)
            //           .WithOne(b => b.managedepartment)
            //           .HasForeignKey<Department>(e => e.Managefk)
            //           .IsRequired(true)
            //           .OnDelete(DeleteBehavior.SetNull);


            //modelBuilder.Entity<Empolyee>()
            //    .HasOne(b => b.empoloyeedepartment)
            //    .WithMany(b => b.Empolyees)
            //    .HasForeignKey(d => d.foreignkey);







            modelBuilder.Entity<Department>()
                .HasData(new Department() {DeptId=10, Deptname = "design", DateOfcreation = new DateOnly(2024, 11, 1) },
                         new Department (){DeptId=11, Deptname = "software ", DateOfcreation = new DateOnly(2024, 2, 10) }); 



        }

        public DbSet<Empolyee> empolyees { get; set; } 

    }
}
