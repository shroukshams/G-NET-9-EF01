using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using ConsoleApp12.Models;
namespace ConsoleApp12.Models

{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=G_NET_9_EF01;Trusted_Connection=True;TrustServerCertificate=True;");
        }



        public DbSet<Models.Categories> Categories { get; set; }    
        public DbSet<Models.Books> Books { get; set; }
        public DbSet<Models.Authors> Authors     { get; set; }

    }
}

