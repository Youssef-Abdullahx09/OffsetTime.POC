namespace OffsetTime.POC.Features.Create;

public sealed record Request(
    NodaTime.OffsetTime ToTime);