using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace MyLeads.Crm.Api.Hubs
{
    [Authorize(Policy = "CompanyAccessOnly")]
    public class NotificationsHub: Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var companyId = Context.User?
                .FindFirst("CompanyId").Value;

            if (string.IsNullOrEmpty(userId) ||
                string.IsNullOrEmpty(companyId))
            {
                Context.Abort();
                return;
            }

            var groupName = $"company:{companyId}:user:{userId}";

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                groupName);

            await base.OnConnectedAsync();

        }
    }
}
