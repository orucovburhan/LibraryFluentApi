using HomeWork5_Library.Configurations;
using HomeWork5_Library.Models;
using Microsoft.EntityFrameworkCore;

public class LibraryDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ShopAppConfigurationDB;Integrated Security=True;Connect Timeout=30;");
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration<Author>(new AuthorsConfiguration());
        modelBuilder.ApplyConfiguration<Book>(new BooksConfiguration());
        modelBuilder.ApplyConfiguration<Category>(new CategoriesConfiguration());
        modelBuilder.ApplyConfiguration<Department>(new DepartmentsConfiguration());
        modelBuilder.ApplyConfiguration<Faculty>(new FacultiesConfiguration());
        modelBuilder.ApplyConfiguration<Group>(new GroupsConfiguration());
        modelBuilder.ApplyConfiguration<Lib>(new LibsConfiguration());
        modelBuilder.ApplyConfiguration<Press>(new PressConfiguration());
        modelBuilder.ApplyConfiguration<SCard>(new SCardsConfiguration());
        modelBuilder.ApplyConfiguration<Student>(new StudentsConfiguration());
        modelBuilder.ApplyConfiguration<TCard>(new TCardsConfiguration());
        modelBuilder.ApplyConfiguration<Teacher>(new TeachersConfiguration());
        modelBuilder.ApplyConfiguration<Theme>(new ThemesConfigurations());
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Lib> Libs { get; set; }
    public DbSet<Press> Presses { get; set; }
    public DbSet<SCard> SCards { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<TCard> TCards { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Theme> Themes { get; set; }
    
}