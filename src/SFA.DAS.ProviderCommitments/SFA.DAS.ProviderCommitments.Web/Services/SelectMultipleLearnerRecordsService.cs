using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Ilr;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.Services;

public class SelectMultipleLearnerRecordsService(IOuterApiService client) : ISelectMultipleLearnerRecordsService
{
    public async Task<GetLearnerDetailsForProviderResponse> GetLearnerDetailsForPage(SelectMultipleLearnerRecordsCacheItem cacheItem, int page)
    {
        var learnerRequest = new SelectLearnersRequest
        {
            AccountLegalEntityId = cacheItem.AccountLegalEntityId,
            CohortId = cacheItem.CohortId,
            SearchTerm = cacheItem.SearchTerm,
            SortColumn = cacheItem.SortField,
            SortDescending = cacheItem.SortDescending,
            Page = page,
            StartMonth = int.TryParse(cacheItem.StartMonth, out var m) ? m : null,
            StartYear = int.Parse(cacheItem.StartYear),
            CourseCode = cacheItem.CourseCode,
            ExcludeUlns = cacheItem.SelectedLearners.Select(x => x.Uln).ToList(),
            LearningType = cacheItem.LearningType,
            AgreementId = cacheItem.OnlyShowLearnersLinkedToEmployer ? cacheItem.EmployerAccountLegalEntityPublicHashedId : "",
            IsFundsTransfer = cacheItem.TransferSenderAccountId.HasValue
        };

        return await client.GetLearnerDetailsForProvider(cacheItem.ProviderId, learnerRequest);
    }
}