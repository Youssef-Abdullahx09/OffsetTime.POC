using Dapper;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace OffsetTime.POC.Features.List;

[ApiController]
public sealed class AController(
    NpgsqlConnection connection) : ControllerBase
{
    [Route("api/[controller]")]
    [HttpGet]
    public async Task<IActionResult> List(
        CancellationToken cancellationToken)
    {
        try
        {
            await connection.OpenAsync(cancellationToken);

            var sql = """SELECT "ToTime" FROM "Default"."As" """ ;
            
            var items = await connection.QueryAsync<NodaTime.OffsetTime>(sql);
            
            await connection.CloseAsync();
            return Ok(items);
        }
        catch(Exception ex)
        {
            throw ex;
        }
    }
}