using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.Features.Notifications.Commands;
using MyLeads.Crm.Application.Features.Notifications.Queries;
using System.Security.Claims;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController(
        GetNotifications getNotifications,
        MarkNotificationAsRead markNotificationAsRead,
        GetUnreadNotificationCount getUnreadNotificationCount) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetNotifications(
             //[FromQuery] Guid userId,
             [FromQuery] int pageNumber = 1,
             [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var notifications = await getNotifications.ExecuteAsync(
                   companyId,
                   userId,
                   pageNumber,
                   pageSize,
                   cancellationToken);

                return Ok(notifications);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
           
        }

        [HttpPatch("{notificationId:guid}/read")]
        public async Task<IActionResult> MarkAsRead(
            Guid notificationId,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                await markNotificationAsRead.ExecuteAsync(
                  notificationId,
                  companyId,
                  userId,
                  cancellationToken);

                return NoContent();
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });

            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount(
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var count = await getUnreadNotificationCount.ExecuteAsync(
                    companyId,
                    userId,
                    cancellationToken);

                return Ok(new { unreadCount = count });
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        private (Guid CompanyId, Guid UserId) GetCurrentUserContext()
        {
            //var companyId = Guid.Parse(
            //    User.FindFirst("CompanyId")!.Value);

            ////var userId = Guid.Parse(
            ////    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            //var userId = Guid.Parse(
            //    User.FindFirst("sub")?.Value
            //    ?? User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            //return (companyId, userId);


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
