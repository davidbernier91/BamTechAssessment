using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace StargateAPI.Business.Data;

[ExcludeFromCodeCoverage]
[Table("Person")]
public class Person
{
    [Key] // Marks this property as the primary key
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Explicitly sets auto-increment
    [Column("Id")]
    public int Id { get; set; }
    [Column("Name")]
    public string Name { get; set; } = string.Empty;
    [Column("AstronautDetail")]
    public virtual AstronautDetail? AstronautDetail { get; set; }
    [Column("AstronautDuty")]
    public virtual ICollection<AstronautDuty> AstronautDuties { get; set; } = new HashSet<AstronautDuty>();

}

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasOne(z => z.AstronautDetail).WithOne(z => z.Person).HasForeignKey<AstronautDetail>(z => z.PersonId);
        builder.HasMany(z => z.AstronautDuties).WithOne(z => z.Person).HasForeignKey(z => z.PersonId);
    }
}
