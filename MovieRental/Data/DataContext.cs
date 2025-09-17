using Microsoft.EntityFrameworkCore;
using MovieRental.Entity;
using System.Collections.Generic;

namespace MovieRental.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }
        public DbSet<Person> Persons { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Person>().ToTable("Persons");
        }
    }
}
