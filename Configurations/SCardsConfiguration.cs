using HomeWork5_Library.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeWork5_Library.Configurations;

public class SCardsConfiguration: IEntityTypeConfiguration<SCard>

{
    public void Configure(EntityTypeBuilder<SCard> builder)
    {
        
    }
}