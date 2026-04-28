
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Core
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public override string ToString()
        {
            return $"{Name}";
        }
    }
    public class HabitTask
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }  
        public DateTime CreatedAt { get; set; }
        public Tag Tags { get; set; }
        public override string ToString()
        {
            return $"{Title}";
        }
    }
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class MyDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RabotaetDatabase");
        public DbSet<Person> Persons { get; set; }
        public DbSet<HabitTask> HabitTask { get; set; }
        public DbSet<Tag> Tag { get; set; }
    }
}