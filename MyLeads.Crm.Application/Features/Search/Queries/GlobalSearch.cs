using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Search.Queries
{
    public class GlobalSearch(
        ILeadRepository leadRepository,
        IDealRepository dealRepository,
        IContactRepository contactRepository)
    {
        public async Task<GlobalSearchResponse> ExecuteAsync(
            Guid companyId,
            Guid? assignedToUserId,
            string searchTerm,
            CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Valid companyId is required.");

            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new ArgumentException("Search term is required.");

            searchTerm = searchTerm.Trim();

            var leads = await leadRepository.SearchLeadsAsync(
               companyId, assignedToUserId, searchTerm, 5, cancellationToken);

            var contacts = await contactRepository.SearchContactsAsync(
                companyId, searchTerm, 5, cancellationToken);

            var deals = await dealRepository.SearchDealsAsync(
                companyId, assignedToUserId, searchTerm, 5, cancellationToken);

            return new GlobalSearchResponse
            {
                Leads = leads,
                Contacts = contacts,
                Deals = deals
            };
        }
    }
}
