using SFA.DAS.CommitmentsV2.Shared.Interfaces;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Ilr;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.Mappers.Learners;

public class SelectMultipleLearnerRecordsAddAllRequestMapper(ICacheStorageService cacheStorage, IOuterApiService client)
    : IMapper<SelectMultipleLearnerRecordsAddAllRequest, SelectMultipleLearnerRecordsRequest>
{
    public async Task<SelectMultipleLearnerRecordsRequest> Map(SelectMultipleLearnerRecordsAddAllRequest source)
    {
        var cacheItem = await cacheStorage.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(source.CacheKey.Value);

        var learnerRequest = new SelectLearnersRequest
        {
            AccountLegalEntityId = cacheItem.AccountLegalEntityId,
            CohortId = cacheItem.CohortId,
            SearchTerm = cacheItem.SearchTerm,
            SortColumn = cacheItem.SortField,
            SortDescending = cacheItem.SortDescending,
            Page = source.Page,
            StartMonth = int.TryParse(cacheItem.StartMonth, out var m) ? m : null,
            StartYear = int.Parse(cacheItem.StartYear),
            CourseCode = cacheItem.CourseCode,
            ExcludeUlns = cacheItem.SelectedLearners.Select(x => x.Uln).ToList(),
            LearningType = cacheItem.LearningType,
            AgreementId = cacheItem.OnlyShowLearnersLinkedToEmployer ? cacheItem.EmployerAccountLegalEntityPublicHashedId : ""
        };

        var response = await client.GetLearnerDetailsForProvider(cacheItem.ProviderId, learnerRequest);

        foreach (var learner in response.Learners.Select(x => (LearnerSummary)x).Where(x => cacheItem.SelectedLearners.All(s => s.Id != x.Id)))
        {
            cacheItem.SelectedLearners.Add(learner);
        }

        await cacheStorage.SaveToCache(cacheItem.Key.ToString(), cacheItem, 1);

        return new SelectMultipleLearnerRecordsRequest
        {
            ProviderId = cacheItem.ProviderId,
            CacheKey = source.CacheKey,
            Page = source.Page
        };
    }
}
