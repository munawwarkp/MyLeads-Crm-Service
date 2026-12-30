using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.Features.Search.Queries;
using System.Security.Claims;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController(
        GlobalSearch globalSearch) : ControllerBase
    {


        [HttpGet]
        public async Task<IActionResult> Search(
          [FromQuery] string searchTerm,
          CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            var canViewAll = User.HasClaim("permission", "Deals.ViewAll");

            Guid? assignedUserId = canViewAll ? null : userId;

            var result = await globalSearch.ExecuteAsync(
                companyId,
                assignedUserId,
                searchTerm,
                cancellationToken);

            return Ok(result);
        }




        private (Guid CompanyId, Guid UserId) GetCurrentUserContext()
        {

            var companyIdClaim = User.FindFirst("CompanyId")?.Value;

            var userIdClaim = User.FindFirst("sub")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (companyIdClaim == null)
                throw new UnauthorizedAccessException("CompanyId claim is missing.");

            if (userIdClaim == null)
                throw new UnauthorizedAccessException("UserId claim is missing.");

            var companyId = Guid.Parse(companyIdClaim);
            var userId = Guid.Parse(userIdClaim);

            return (companyId, userId);
        }
    }
}
