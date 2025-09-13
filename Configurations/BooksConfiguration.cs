using HomeWork5_Library.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;

namespace HomeWork5_Library.Configurations;

public class BooksConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);
        
        builder.HasOne(b => b.IdAuthorNavigation)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.Id_Author);

        builder.HasOne(b => b.IdThemesNavigation)
            .WithMany(t => t.Books)
            .HasForeignKey(b => b.Id_Themes);

        builder.HasOne(b => b.IdPressNavigation)
            .WithMany(p => p.Books)
            .HasForeignKey(b => b.Id_Press);

        builder.HasOne(b => b.IdCategoryNavigation)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.Id_Category);
    }
}