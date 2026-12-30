using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.Features.Dashboard.Queries;
using System.Security.Claims;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController(
        GetDashboardSummary getDashboardSummary,
        GetLeadsByPipeline getLeadsByPipeline,
        GetDealsByOutcome getDealsByOutcome,
        GetUpcomingActivities getUpcomingActivities,
        GetRecentActivities getRecentActivities) : ControllerBase
    {
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary(
           CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            var canViewAll = User.HasClaim(
               "permission", "Deals.ViewAll");

            Guid? assignedUserId = canViewAll ? null : userId;

            var result = await getDashboardSummary.ExecuteAsync(
                companyId,
                assignedUserId,
                cancellationToken);

            return Ok(result);
        }


        [HttpGet("leads-by-stage")]
        public async Task<IActionResult> GetLeadsByStage(
            [FromQuery] Guid pipelineId,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            if (pipelineId == Guid.Empty)
                return BadRequest("Valid pipelineId is required.");

            var canViewAll = User.HasClaim(
                "permission", "Leads.ViewAll");

            Guid? assignedUserId = canViewAll ? null : userId;

            var result = await getLeadsByPipeline.ExecuteAsync(
                companyId,
                pipelineId,
                assignedUserId,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("deals-by-outcome")]
        public async Task<IActionResult> GetDealsByOutcome(
             CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            var canViewAll = User.HasClaim(
                "permission", "Deals.ViewAll");

            Guid? assignedUserId = canViewAll ? null : userId;

            var result = await getDealsByOutcome.ExecuteAsync(
                companyId,
                assignedUserId,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("upcoming-activities")]
        public async Task<IActionResult> GetUpcomingActivities(
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            var canViewAll = User.HasClaim("permission", "Deals.ViewAll");

            Guid? assignedUserId = canViewAll ? null : userId;

            var result = await getUpcomingActivities.ExecuteAsync(
                companyId,
                assignedUserId,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("recent-activities")]
        public async Task<IActionResult> GetRecentActivities(
             CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            var canViewAll = User.HasClaim("permission", "Deals.ViewAll");

            Guid? assignedUserId = canViewAll ? null : userId;

            var result = await getRecentActivities.ExecuteAsync(
                companyId,
                assignedUserId,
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
