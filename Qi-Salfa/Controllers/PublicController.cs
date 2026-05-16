using Microsoft.AspNetCore.Mvc;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/public")]
public class PublicController(ILotteryService lotteryService) : ControllerBase
{
    /// <summary>
    /// Publicly accessible — anyone can verify the lottery was not manipulated.
    /// Use the returned seed and member order to independently reproduce the hash.
    /// </summary>
    [HttpGet("groups/{id:guid}/lottery-verification")]
    public async Task<IActionResult> GetLotteryVerification(Guid id)
    {
        var result = await lotteryService.GetVerificationAsync(id);
        if (result is null) return NotFound(new { error = "No lottery data found for this group" });
        return Ok(result);
    }
}
