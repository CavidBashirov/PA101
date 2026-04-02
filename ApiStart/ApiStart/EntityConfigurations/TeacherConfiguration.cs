using ApiStart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiStart.EntityConfigurations
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.Property(p => p.FullName).IsRequired().HasMaxLength(200);
            builder.ToTable(t => t.HasCheckConstraint("CK_Age_Range", "[Age] >= 25 AND [Age] <= 65"));
        }
    }
}
