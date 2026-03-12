using EricDiaryApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace EricDiaryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        { 
        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var seedTime = new DateTime(2026, 1, 31, 3, 31, 9, 896, DateTimeKind.Local).AddTicks(1448);
            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry {  
                    Id = 1,
                    Title = "My First Diary",
                    Content = "This is the content of my first diary.",
                    DateTime = seedTime
                },
                new DiaryEntry
                {
                    Id = 2,
                    Title = "My Second Diary",
                    Content = "Second day of my diary...",
                    DateTime = seedTime
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "My Third Diary",
                    Content = "Third day of my diary...",
                    DateTime = seedTime
                }
                );
        }




        // four steps to add a table
        // 1. Create a model class
        // 2. Add DB set
        // 3. add-migration AddDiaryEntryTable
        // 4. update-database
    }
}
