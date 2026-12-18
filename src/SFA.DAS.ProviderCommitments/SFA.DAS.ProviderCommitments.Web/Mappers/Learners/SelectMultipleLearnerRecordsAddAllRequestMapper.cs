using SFA.DAS.CommitmentsV2.Shared.Interfaces;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Services;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.Mappers.Learners;

public class SelectMultipleLearnerRecordsAddAllRequestMapper(ICacheStorageService cacheStorage, ISelectMultipleLearnerRecordsService learnerRecordsService)
    : IMapper<SelectMultipleLearnerRecordsAddAllRequest, SelectMultipleLearnerRecordsRequest>
{
    public async Task<SelectMultipleLearnerRecordsRequest> Map(SelectMultipleLearnerRecordsAddAllRequest source)
    {
        var cacheItem = await cacheStorage.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(source.CacheKey.Value);

        var response = await learnerRecordsService.GetLearnerDetailsForPage(cacheItem, source.Page);

        foreach (var learner in response.Learners.Select(x => (LearnerSummary)x).Where(x => cacheItem.SelectedLearners.All(s => s.Id != x.Id)))
        {
            cacheItem.SelectedLearners.Add(learner);
        }

        await cacheStorage.SaveToCache(cacheItem.Key.ToString(), cacheItem, 1);

        return new SelectMultipleLearnerRecordsRequest
        {
            ProviderId = cacheItem.ProviderId,
            CacheKey = source.CacheKey,
            Page = 1
        };
    }
}
