using System.Data;
using Dapper;
using NodaTime;

namespace OffsetTime.POC.Utilities;



public class OffsetTimeTypeHandler : SqlMapper.TypeHandler<NodaTime.OffsetTime>
{
    public override void SetValue(IDbDataParameter parameter, NodaTime.OffsetTime value)
    {
        // Store as DateTimeOffset (using today's date as a dummy since DB doesn't support OffsetTime)
        var today = DateTimeOffset.UtcNow.Date;
        var dateTimeOffset = new DateTimeOffset(
            today.Year, today.Month, today.Day,
            value.TimeOfDay.Hour, value.TimeOfDay.Minute, value.TimeOfDay.Second, value.TimeOfDay.Millisecond,
            value.Offset.ToTimeSpan()
        );
        parameter.Value = dateTimeOffset;
    }

    public override NodaTime.OffsetTime Parse(object value)
    {
        if (value is DateTimeOffset dto)
        {
            var timeOfDay = dto.TimeOfDay;
            var localTime = LocalTime.FromHourMinuteSecondMillisecondTick(
                timeOfDay.Hours,
                timeOfDay.Minutes,
                timeOfDay.Seconds,
                timeOfDay.Milliseconds,
                0 // ticks
            );

            var offset = Offset.FromTimeSpan(dto.Offset);
            return new NodaTime.OffsetTime(localTime, offset);
        }

        throw new DataException($"Unexpected database type {value?.GetType()} for OffsetTime.");
    }
}
