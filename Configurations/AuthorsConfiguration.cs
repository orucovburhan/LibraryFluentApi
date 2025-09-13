using HomeWork5_Library.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeWork5_Library.Configurations;

public class AuthorsConfiguration: IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.HasMany(a => a.Books)
            .WithOne(b => b.IdAuthorNavigation)
            .HasForeignKey(b => b.Id_Author);   

    }
}