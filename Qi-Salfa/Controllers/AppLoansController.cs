using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QiSalfa.Services;
using QiSalfa.Services.Interfaces;

namespace QiSalfa.Controllers;

[ApiController]
[Route("api/app/loans")]
[Authorize(Roles = "User")]
public class AppLoansController(IGroupMembershipService membershipService) : ControllerBase
{
    private Guid? SalfaUserId =>
        Guid.TryParse(User.FindFirst(AuthService.SalfaUserIdClaim)?.Value, out var id) ? id : null;

    [HttpGet]
    public async Task<IActionResult> GetMyLoans()
    {
        if (SalfaUserId is null) return Forbid();
        var loans = await membershipService.GetUserMembershipsAsync(SalfaUserId.Value);
        return Ok(loans);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetLoanById(Guid id)
    {
        if (SalfaUserId is null) return Forbid();
        var loan = await membershipService.GetMembershipByIdAsync(id, SalfaUserId.Value);
        if (loan is null) return NotFound();
        return Ok(loan);
    }
}
