using Azure.Core;
using SFA.DAS.CommitmentsV2.Shared.Interfaces;
using SFA.DAS.ProviderCommitments.Enums;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Apprentices;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Models.Apprentice;

namespace SFA.DAS.ProviderCommitments.Web.Mappers.Apprentice;

public class GetAllChangeHistoryRequestToViewModelMapper(IApprovalsOuterApiClient approvalsApiClient, ICacheStorageService cacheStorage) : IMapper<GetAllChangeHistoryRequest, GetAllChangeHistoryListViewModel>
{
    public async Task<GetAllChangeHistoryListViewModel> Map(GetAllChangeHistoryRequest source)
    {
        GetAllChangeHistoryListCache cacheItem = null;

        if (source.CacheKey.HasValue)
        {
            cacheItem = await cacheStorage.SafeRetrieveFromCache<GetAllChangeHistoryListCache>(source.CacheKey.ToString());
        }

        var pageNumber = Math.Max(source.PageNumber, 1);
        var apiRequest = new GetAllChangeHistoryApiRequest(source.ProviderId, pageNumber, Constants.ChangeHistory.NumberOfChangesPerPage, cacheItem?.ByAccountId, cacheItem?.ByChangeType, cacheItem?.SearchTerm);
        var changeHistory = await approvalsApiClient.GetAllChangeHistory(apiRequest);

        return new GetAllChangeHistoryListViewModel
        {
            ProviderId = source.ProviderId,
            PageNumber = pageNumber,
            TotalCount = changeHistory.TotalCount,
            ChangeHistory = changeHistory.ChangeHistory.ConvertAll(x => new GetAllChangeHistoryViewModel
            {
                Description = x.Description,
                AppliedDate = x.AppliedDate,
                ChangeType = (LearningChangeType)x.ChangeType,
                Id = x.Id,
                LearnerName = x.LearnerName,
                EmployerName = x.EmployerName
            }),
            AvailableFrom = changeHistory.AvailableFrom,
            EmployersToFilterBy = changeHistory.EmployersToFilterBy,
            ChangeTypesToFilterBy = Enum.GetValues(typeof(LearningChangeType)).Cast<LearningChangeType>().ToList(),
            SearchTerm = cacheItem?.SearchTerm,
            ByAccountId = cacheItem?.ByAccountId,
            ByChangeType = cacheItem?.ByChangeType,
            CacheKey = source.CacheKey
        };
    }
}