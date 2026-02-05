using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Borrowing> Borrowings { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<BookReview> BookReviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Book entity
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasIndex(e => e.ISBN).IsUnique();
            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.Author).IsRequired();

            entity.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure Member entity
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.FullName).IsRequired();
            entity.Property(e => e.Email).IsRequired();
        });

        // Configure Borrowing entity
        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.Property(e => e.FineAmount).HasPrecision(10, 2);

            entity.HasOne(b => b.Book)
                .WithMany(bk => bk.Borrowings)
                .HasForeignKey(b => b.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Member)
                .WithMany(m => m.Borrowings)
                .HasForeignKey(b => b.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.Name).IsRequired();
        });

        // Configure Users entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Username).IsRequired();
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).IsRequired();

            entity.HasOne(u => u.Member)
                .WithMany()
                .HasForeignKey(u => u.MemberId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure Reservation entity
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasOne(r => r.Book)
                .WithMany()
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Member)
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.CancelledByUser)
                .WithMany()
                .HasForeignKey(r => r.CancelledBy)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.BookId);
            entity.HasIndex(e => e.MemberId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => new { e.BookId, e.Status });
        });

        // Configure BookReview entity
        modelBuilder.Entity<BookReview>(entity =>
        {
            entity.Property(e => e.Rating).IsRequired();
            entity.Property(e => e.ReviewText).IsRequired();
            entity.HasOne(br => br.Book)
                .WithMany(b => b.BookReviews)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(br => br.Member)
                .WithMany(m => m.BookReviews)
                .HasForeignKey(br => br.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new
            {
                e.BookId,
                e.MemberId
            });
        });



        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Fiksi", Description = "Buku-buku fiksi dan novel", CreatedAt = seedDate },
            new Category { Id = 2, Name = "Non-Fiksi", Description = "Buku-buku non-fiksi", CreatedAt = seedDate },
            new Category { Id = 3, Name = "Teknologi", Description = "Buku tentang teknologi dan pemrograman", CreatedAt = seedDate },
            new Category { Id = 4, Name = "Sejarah", Description = "Buku sejarah", CreatedAt = seedDate },
            new Category { Id = 5, Name = "Sains", Description = "Buku sains dan ilmu pengetahuan", CreatedAt = seedDate }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@library.com",
                PasswordHash = "$2a$11$XdGHkkGKVzJ5EZN5F5xO7e8rK7qK5vY5p5F5P5F5P5F5P5F5P5F5P.", // Admin@123
                Role = UserRoles.Admin,
                FullName = "System Administrator",
                IsActive = true,
                CreatedAt = seedDate
            }
        );
    } 
}
