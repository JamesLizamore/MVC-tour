using Microsoft.EntityFrameworkCore;
using MyApp.Models;

namespace MyApp.Data
{
    public class MyAppContext : DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ItemClient>().HasKey(ic => new
            {
                ic.ItemId,
                ic.ClientId
            });

            modelBuilder.Entity<ItemClient>()
                .HasOne(i => i.Item)
                .WithMany(ic => ic.ItemClients)
                .HasForeignKey(ic => ic.ItemId);

            modelBuilder.Entity<ItemClient>()
                .HasOne(c => c.Client)
                .WithMany(ic => ic.ItemClients)
                .HasForeignKey(ic => ic.ClientId);

            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 4, Name = "Guitar", Price = 10.0 },
                new Item { Id = 5, Name = "Glue", Price = 20.0 },
                new Item { Id = 6, Name = "Biscuit", Price = 30.0 }
            );

            modelBuilder.Entity<SerialNumber>().HasData(
                new SerialNumber { Id = 4, Number = "A123", ItemId = 4 },
                new SerialNumber { Id = 5, Number = "B456", ItemId = 5 },
                new SerialNumber { Id = 6, Number = "C789", ItemId = 6 }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Music" },
                new Category { Id = 2, Name = "Stationery" },
                new Category { Id = 3, Name = "Food" }
            );




            base.OnModelCreating(modelBuilder);
            // Additional model configuration can go here
        }
        public DbSet<Item> Items { get; set; }
        public DbSet<SerialNumber> SerialNumbers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ItemClient> ItemClients { get; set; }


    }
}
