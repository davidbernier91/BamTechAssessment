using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace StargateAPI.Business.Data;

[ExcludeFromCodeCoverage]

[Table("AstronautDetail")]
public class AstronautDetail : IValidatableObject
{
    [Column("Id")]
    public int Id { get; set; }
    [Column("PersonId")]
    [ForeignKey("PersonId")]
    public int PersonId { get; set; }
    [Column("CurrentRank")]
    public string CurrentRank { get; set; } = string.Empty;
    [Column("CurrentDutyTitle")]
    public string CurrentDutyTitle { get; set; } = string.Empty;
    [Column("CareerStartDate")]
    public DateTime CareerStartDate { get; set; }

    // Backing field retained so the value can be persisted by EF.

    private DateTime? _careerEndDate;
    [Column("CareerEndDate")]
    public DateTime? CareerEndDate
    {
        get => _careerEndDate;
        set => _careerEndDate = value;
    }
    [Column("Person")]
    public virtual Person Person { get; set; }

    /// <summary>
    /// Finds the earliest duty whose title contains "retired" (case-insensitive).
    /// If found, sets CareerEndDate = RetiredDutyStartDate - 1 day.
    /// Does nothing if no such duty exists or required data is missing.
    /// </summary>
    public void AlignCareerEndWithRetiredDuty()
    {
        if (Person?.AstronautDuties == null) return;

        var retiredStart = Person.AstronautDuties
            .Where(d => !string.IsNullOrWhiteSpace(d?.DutyTitle) &&
                        d.DutyTitle.Contains("retired", StringComparison.OrdinalIgnoreCase))
            .Select(d => d.DutyStartDate)
            .OrderBy(d => d)
            .FirstOrDefault();

        if (retiredStart != default)
        {
            _careerEndDate = retiredStart.AddDays(-1);
        }
    }

    /// <summary>
    /// Validates that when a "Retired" duty exists, CareerEndDate equals RetiredDutyStartDate - 1 day.
    /// Returns a ValidationResult if they do not match.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Person?.AstronautDuties == null) yield break;

        var retiredDuties = Person.AstronautDuties
            .Where(d => !string.IsNullOrWhiteSpace(d?.DutyTitle) &&
                        d.DutyTitle.Contains("retired", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!retiredDuties.Any()) yield break;

        var earliestRetiredStart = retiredDuties
            .Select(d => d.DutyStartDate)
            .OrderBy(d => d)
            .First();

        var expectedCareerEnd = earliestRetiredStart.AddDays(-1);

        if (_careerEndDate != expectedCareerEnd)
        {
            yield return new ValidationResult(
                $"CareerEndDate must be one day before the 'Retired' duty start date ({earliestRetiredStart:yyyy-MM-dd}).",
                new[] { nameof(CareerEndDate) });
        }
    }
}

public class AstronautDetailConfiguration : IEntityTypeConfiguration<AstronautDetail>
{
    public void Configure(EntityTypeBuilder<AstronautDetail> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
    }
}
