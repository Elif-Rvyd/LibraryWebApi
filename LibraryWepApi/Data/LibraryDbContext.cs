using Microsoft.EntityFrameworkCore;
using LibraryWepApi.Models;


namespace LibraryWepApi.Data
{
    // LibraryDbContext, Entity Framework Core'un DbContext sınıfından türetilmiş bir sınıftır ve veritabanı işlemlerini yönetmek için kullanılır.
    public class LibraryDbContext : DbContext  // ← DbContext'ten miras almalı!
    {
        // Constructor, DbContextOptions parametresi alır ve base sınıfın constructor'ını çağırarak DbContext'i yapılandırır.
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options) { }



        public DbSet<BooksModels> books { get; set; }
        public DbSet<BorrowsModels> borrows { get; set; }
        public DbSet<UsersModels> users { get; set; }




        //korumalı yeni standart 

        //ModelBuilder (Data Typ): Entity Framework for toolbox.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<UsersModels>(entiy =>
            {
                //Fluent API "Clean code "
                entiy.ToTable("users");

                entiy.HasKey(e => e.Id);

                entiy.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasColumnType("TINYINT")
                .HasConversion<int>();


                entiy.Property(e => e.Role)
                .HasColumnName("Role")
                .HasConversion<string>();

            });



            
            modelBuilder.Entity<BooksModels>(entity =>
            {

                entity.ToTable("books");

                // Primary Key 
                entity.HasKey(e => e.Id);

                // ENUM 
                entity.Property(e => e.State)
                        .HasColumnName("state")
                        .HasConversion<string>();

            });


        }
    }
}




