using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Services
{
    public class IdentityMembershipClient(
        HttpClient httpClient) : IIdentityMembershipClient
    {
        public async Task<bool> IsActiveMemberAsync(
            Guid companyId,
            Guid userId, 
            CancellationToken cancellationToken = default)
        {
            var response = await httpClient.GetAsync(
                $"internal/companies/{companyId}/members/{userId}/status",
                cancellationToken
                );

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<MembershipStatusResponse>(
                cancellationToken);

            return result?.IsActive == true;

        }

        private sealed class MembershipStatusResponse
        {
            public bool IsActive { get; set; }
        }
    }
}
