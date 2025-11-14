using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace StargateAPI.Business.Data;
[ExcludeFromCodeCoverage]
[Table("Log")]
public class Log
{
    [Column("Id")]
    public int Id { get; set; }

    [Column("Message")]
    public string Message { get; set; } = string.Empty;

    //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    //public bool Success { get; set; } = true;
    //public int ResponseCode { get; set; } = (int)HttpStatusCode.OK;

}

public class LogConfiguration : IEntityTypeConfiguration<Log>
{
    public void Configure(EntityTypeBuilder<Log> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
    }
}
