using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.Features.Notifications.Commands;
using MyLeads.Crm.Application.Features.Notifications.Queries;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController(
        GetNotifications getNotifications,
        MarkNotificationAsRead markNotificationAsRead,
        GetUnreadNotificationCount getUnreadNotificationCount) : ControllerBase
    {
        private readonly Guid companyId =
         Guid.Parse("E1325268-636F-44C3-87DF-438D6C540534");

        private readonly Guid userId =
            Guid.Parse("6D3EC8DB-3AC3-4CFC-B6EF-772B829EAA95"); //user test@company.com

        //local tsting , acceptin companyid and userid from authenticated claims

        [HttpGet]
        public async Task<IActionResult> GetNotifications(
             [FromQuery] Guid userId,
             [FromQuery] int pageNumber = 1,
             [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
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
    }
}
