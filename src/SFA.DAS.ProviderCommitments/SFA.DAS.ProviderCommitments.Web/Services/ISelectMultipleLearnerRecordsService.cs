using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Ilr;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.Services;

public interface ISelectMultipleLearnerRecordsService
{
    Task<GetLearnerDetailsForProviderResponse> GetLearnerDetailsForPage(SelectMultipleLearnerRecordsCacheItem cacheItem, int page);
}