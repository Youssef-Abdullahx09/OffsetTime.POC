using Microsoft.AspNetCore.Mvc;
using OffsetTime.POC.Infra;

namespace OffsetTime.POC.Features.Create;

[ApiController]
public sealed class AController(
    AppDbContext dbContext) : ControllerBase
{
    [HttpPost]
    [Route("api/[controller]")]
    public async Task<IActionResult> Create(
        [FromBody] Request request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var a = new Domain.A
            {
                ToTime = request.ToTime
            };
            
            await dbContext.As.AddAsync(a, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Created();
        }
        catch(Exception ex)
        {
            throw ex;
        }
    }
}