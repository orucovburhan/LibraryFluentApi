using HomeWork5_Library.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeWork5_Library.Configurations;

public class TCardsConfiguration: IEntityTypeConfiguration<TCard>
{

    public void Configure(EntityTypeBuilder<TCard> builder)
    {
    }
}