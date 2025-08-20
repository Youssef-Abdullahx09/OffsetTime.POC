using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NodaTime;
using OffsetTime.POC.Domain;

namespace OffsetTime.POC.Infra.Configuration;

public sealed class AConfiguration : IEntityTypeConfiguration<Domain.A>
{
    public void Configure(EntityTypeBuilder<A> builder)
    {
        builder.ToTable("As", "Default");

        builder
            .Property(x => x.ToTime)
            .HasConversion(
                v => new DateTimeOffset(
                    1, 1, 1,
                    v.TimeOfDay.Hour, v.TimeOfDay.Minute, v.TimeOfDay.Second, v.TimeOfDay.Millisecond,
                    v.Offset.ToTimeSpan()), // OffsetTime → DateTimeOffset
                v => new NodaTime.OffsetTime(
                    LocalTime.FromHourMinuteSecondMillisecondTick(
                        v.Hour, v.Minute, v.Second, v.Millisecond, 0),
                    Offset.FromTimeSpan(v.Offset)))
            .HasColumnType("time with time zone");
    }
}