using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace StargateAPI.Business.Data;

[ExcludeFromCodeCoverage]
[Table("AstronautDuty")]
public class AstronautDuty
{   
    [Column("Id")]
    public int Id { get; set; }
    [Column("PersonId")]
    public int PersonId { get; set; }
    [Column("Rank")]
    public string Rank { get; set; } = string.Empty;
    [Column("DutyTitle")]
    public string DutyTitle { get; set; } = string.Empty;
    [Column("DutyStartDate")]
    public DateTime DutyStartDate { get; set; }
    [Column("DutyEndDate")]
    public DateTime? DutyEndDate { get; set; }
    [Column("Person")]
    public virtual Person Person { get; set; }
}

public class AstronautDutyConfiguration : IEntityTypeConfiguration<AstronautDuty>
{
    public void Configure(EntityTypeBuilder<AstronautDuty> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
    }
}
