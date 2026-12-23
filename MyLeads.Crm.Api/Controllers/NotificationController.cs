using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.Features.Notifications.Queries;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController(
        GetNotifications getNotifications) : ControllerBase
    {
        private readonly Guid companyId =
         Guid.Parse("11111111-1111-1111-1111-111111111111");

        //local tsting , acceptin companyid and userid from authenticated claims

        [HttpGet]
        public async Task<IActionResult> GetNotifications(
            [FromQuery] Guid userId,
            CancellationToken cancellationToken)
        {
            try
            {
                var notifications = await getNotifications.ExecuteAsync(
                   companyId,
                   userId,
                   cancellationToken);

                return Ok(notifications);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
           
        }
    }
}
